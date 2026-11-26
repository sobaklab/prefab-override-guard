using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SobakLab.PrefabOverrideGuard
{
    // Detects placements (drag, script, duplicate / paste, reparent), classifies them, and hands each placed
    // instance root to OverrideReverter (and NameNumbering) under the matching rule.
    [InitializeOnLoad]
    internal static partial class PlacementWatcher
    {
        // Undo/Redo replays re-create and re-parent objects; those streams are not placements.
        // Counts editor ticks left in which a change stream is treated as a replay. The replayed stream arrives
        // within one tick; an undo that changes no object (e.g. a selection undo) publishes none, so the count
        // runs out instead of swallowing a later placement. delayCall is not used: it does not run in batch mode.
        static int replayTicks;

        // Undo group of a prefab-asset drop in progress; null when no drop is in progress.
        static int? dropGroup;

        // The last two selections. Duplicate replaces the selection with the copies, so the originals are in one of
        // these when the copies' change stream arrives (whichever order Unity raises the two callbacks in).
        static GameObject[] currentSelection = new GameObject[0], previousSelection = new GameObject[0];

        // Reused for every change stream: streams arrive for every edit in the editor, most of them irrelevant.
        static readonly Dictionary<int, PlacementSource> placed = new Dictionary<int, PlacementSource>();
        static readonly HashSet<int> createdInStream = new HashSet<int>();

        static PlacementWatcher()
        {
            ObjectChangeEvents.changesPublished += OnChangesPublished;
            Selection.selectionChanged += () => { previousSelection = currentSelection; currentSelection = Selection.gameObjects; };
            Undo.undoRedoPerformed += () => replayTicks = 2;
            EditorApplication.update += () => { if (replayTicks > 0) replayTicks--; };
#if UNITY_6000_3_OR_NEWER
            DragAndDrop.AddDropHandlerV2((EntityId target, HierarchyDropFlags mode, Transform parent, bool perform) => OnDrop(perform));
            DragAndDrop.AddDropHandlerV2((Object upon, Vector3 world, Vector2 view, Transform parent, bool perform) => OnDrop(perform));
#else
            DragAndDrop.AddDropHandler((int target, HierarchyDropFlags mode, Transform parent, bool perform) => OnDrop(perform));
            DragAndDrop.AddDropHandler((Object upon, Vector3 world, Vector2 view, Transform parent, bool perform) => OnDrop(perform));
#endif
        }

        // Only records that a prefab-asset drop is happening; returning None lets Unity's default drop run.
        static DragAndDropVisualMode OnDrop(bool perform)
        {
            if (perform && DragAndDrop.objectReferences.Any(o => o is GameObject && PrefabUtility.IsPartOfPrefabAsset(o)))
            {
                dropGroup = Undo.GetCurrentGroup();
                // delayCall can run before the drop's change stream is published, so clear one delayCall later.
                // ponytail: a script placement in the next two ticks after a drop would count as Drag.
                EditorApplication.delayCall += () => EditorApplication.delayCall += () => dropGroup = null;
            }
            return DragAndDropVisualMode.None;
        }

        internal static PlacementSource Classify(string undoGroupName, bool dropInProgress)
        {
            if (dropInProgress) return PlacementSource.Drag;
            return PasteUndoNames.IsMatch(undoGroupName) ? PlacementSource.DuplicatePaste : PlacementSource.Script;
        }

        // A parent event that keeps the same parent in the same scene (e.g. a drop onto the current parent) is not a reparent.
        internal static bool IsReparent(in ChangeGameObjectParentEventArgs r) =>
            r.previousParentInstanceId != r.newParentInstanceId || r.previousScene != r.newScene;

        static void OnChangesPublished(ref ObjectChangeEventStream stream)
        {
            // ponytail: the whole next stream is skipped; a placement published in the same tick as an undo is missed.
            if (replayTicks > 0) { replayTicks = 0; return; }

            // Only creation and reparent events. Our own revert publishes property-change events, which are ignored.
            // A creation wins over a reparent of the same object in one stream. The stream arrives while the
            // creating operation's Undo group is still current, so its name is the operation's. Classified lazily:
            // the first classification reads the editor's .po files.
            PlacementSource? created = null;
            placed.Clear();
            for (int i = 0; i < stream.length; i++)
            {
                switch (stream.GetEventType(i))
                {
                    case ObjectChangeKind.CreateGameObjectHierarchy:
                        stream.GetCreateGameObjectHierarchyEvent(i, out var c);
                        placed[c.instanceId] = created ??= Classify(Undo.GetCurrentGroupName(), dropGroup.HasValue);
                        break;
                    case ObjectChangeKind.ChangeGameObjectParent:
                        stream.GetChangeGameObjectParentEvent(i, out var r);
                        if (IsReparent(r) && !placed.ContainsKey(r.instanceId))
                            placed[r.instanceId] = PlacementSource.Reparent;
                        break;
                }
            }
            if (placed.Count == 0) return;

            createdInStream.Clear();
            foreach (var kv in placed)
                if (kv.Value != PlacementSource.Reparent) createdInStream.Add(kv.Key);

            // InstanceIDToObject is obsolete in Unity 6.3 (EntityId) but is the only API that also exists in 2022.3.
#pragma warning disable CS0618
            foreach (var kv in placed.ToList())
                Handle(EditorUtility.InstanceIDToObject(kv.Key) as GameObject, kv.Value);
#pragma warning restore CS0618
            createdInStream.Clear();
        }

        internal static void Handle(GameObject go, PlacementSource source)
        {
            var s = GuardSettings.Current;
            SelectSettings(ref s);
            if (go == null || !s.Enabled || !IsPlacedRoot(go)) return;
            var keepName = s.NoNameNumbers && (source == PlacementSource.DuplicatePaste || source == PlacementSource.Drag);
            var revert = s.IsSourceEnabled(source);
            if (!keepName && !revert) return;
            OnHandled();

            var changed = false;
            if (keepName)
                changed = source == PlacementSource.Drag
                    ? NameNumbering.KeepPrefabName(go)
                    : NameNumbering.KeepOriginalName(go, currentSelection.Concat(previousSelection).Where(o => o != null).ToList(), createdInStream);
            if (revert)
            {
                var mode = source == PlacementSource.Drag || source == PlacementSource.Reparent ? RevertMode.All : RevertMode.EqualOnly;
                changed |= OverrideReverter.RevertRoot(go, mode, s.UseTolerance ? s.Tolerance : (float?)null) > 0;
            }

            // Every change is recorded in the current Undo group. Script, duplicate/paste and reparent streams arrive
            // while their operation's group is still current, so one Ctrl+Z undoes both. A drop may span input
            // events that start new groups, so it is collapsed into the group captured when the drop was performed.
            if (changed && source == PlacementSource.Drag && dropGroup.HasValue)
                Undo.CollapseUndoOperations(dropGroup.Value);
        }

        static partial void SelectSettings(ref GuardSettings settings);
        static partial void OnHandled();

        static bool IsPlacedRoot(GameObject go)
        {
            if (!PrefabUtility.IsAnyPrefabInstanceRoot(go)) return false;
            if (PrefabUtility.GetOutermostPrefabInstanceRoot(go) == go) return true;
            // In Prefab Mode the edited root may itself be an instance (variant); its direct children still count.
            var stage = PrefabStageUtility.GetPrefabStage(go);
            return stage != null && go.transform.parent == stage.prefabContentsRoot.transform;
        }
    }
}
