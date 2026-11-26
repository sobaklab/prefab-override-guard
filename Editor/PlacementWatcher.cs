using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SobakLab.PrefabOverrideGuard
{
    // Removes the overrides Unity records automatically (root Transform, root name) right after an instance is placed.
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
        // Objects created in the stream being handled; never their own "original".
        static readonly HashSet<int> createdInStream = new HashSet<int>();

        static PlacementWatcher()
        {
            ObjectChangeEvents.changesPublished += OnChangesPublished;
            Selection.selectionChanged += () => { previousSelection = currentSelection; currentSelection = Selection.gameObjects; };
            Undo.undoRedoPerformed += () => replayTicks = 2;
            EditorApplication.update += () => { if (replayTicks > 0) replayTicks--; };
#if UNITY_6000_3_OR_NEWER
            DragAndDrop.AddDropHandlerV2((EntityId target, HierarchyDropFlags mode, Transform parent, bool perform) => OnDrop(perform));
            DragAndDrop.AddDropHandlerV2((UnityEngine.Object upon, Vector3 world, Vector2 view, Transform parent, bool perform) => OnDrop(perform));
#else
            DragAndDrop.AddDropHandler((int target, HierarchyDropFlags mode, Transform parent, bool perform) => OnDrop(perform));
            DragAndDrop.AddDropHandler((UnityEngine.Object upon, Vector3 world, Vector2 view, Transform parent, bool perform) => OnDrop(perform));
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

        // Edit > Duplicate and Edit > Paste record "Paste <name>" or "Paste <n> Objects" (verified on 6000.3).
        // The editor translates these with its .po files (Editor/Data/Localization/*.po),
        // so the names of every installed language are matched.
        internal static PlacementSource Classify(string undoGroupName, bool dropInProgress)
        {
            if (dropInProgress) return PlacementSource.Drag;
            return undoGroupName != null && PasteNames.IsMatch(undoGroupName)
                ? PlacementSource.DuplicatePaste : PlacementSource.Script;
        }

        static readonly string[] PasteTemplates = { "Paste %s", "Paste %d Objects" };
        static Regex pasteNames;
        static Regex PasteNames => pasteNames ??= BuildPasteNames(InstalledPasteTemplates());

        // Whole-string match: %s is any text, %d is digits, everything else literal.
        // A template with fewer than 2 literal characters (e.g. a translation of just "%s") would match almost
        // any Undo name, so it is dropped.
        internal static Regex BuildPasteNames(IEnumerable<string> templates) => new Regex(
            "^(?:" + string.Join("|", templates.Distinct()
                .Where(t => t.Replace("%s", "").Replace("%d", "").Trim().Length >= 2)
                .Select(t => Regex.Escape(t).Replace("%s", ".*").Replace("%d", "[0-9]+"))) + ")$");

        // English templates plus their translations from Editor/Data/Localization/*.po. Any problem falls back to English.
        static List<string> InstalledPasteTemplates()
        {
            var all = new List<string>(PasteTemplates);
            var dir = Path.Combine(EditorApplication.applicationContentsPath, "Localization");
            if (!Directory.Exists(dir)) return all;
            foreach (var file in Directory.GetFiles(dir, "*.po"))
            {
                try
                {
                    var po = ParsePo(File.ReadLines(file));
                    foreach (var t in PasteTemplates)
                        if (po.TryGetValue(t, out var tr) && tr.Length > 0) all.Add(tr);
                }
                catch (Exception) { } // Unreadable file: skip it.
            }
            return all;
        }

        // Minimal .po reader: msgid -> msgstr, quoted values with continuation lines and \-escapes.
        // Other keywords (msgctxt, msgid_plural, msgstr[n]) and comments end the current value and are ignored.
        internal static Dictionary<string, string> ParsePo(IEnumerable<string> lines)
        {
            var map = new Dictionary<string, string>();
            string key = null, id = null;
            var sb = new StringBuilder();
            void End()
            {
                if (key == "msgid") id = sb.ToString();
                else if (key == "msgstr" && id != null) { map[id] = sb.ToString(); id = null; }
                key = null;
                sb.Clear();
            }
            foreach (var raw in lines)
            {
                var line = raw.Trim();
                if (line.Length >= 2 && line[0] == '"' && line[line.Length - 1] == '"')
                {
                    if (key != null) sb.Append(Unquote(line));
                    continue;
                }
                End();
                int sp = line.IndexOf(' ');
                if (sp <= 0) continue;
                var value = line.Substring(sp + 1).Trim();
                if (value.Length < 2 || value[0] != '"' || value[value.Length - 1] != '"') continue;
                key = line.Substring(0, sp);
                sb.Append(Unquote(value));
            }
            End();
            return map;
        }

        static string Unquote(string quoted)
        {
            var sb = new StringBuilder();
            for (int i = 1; i < quoted.Length - 1; i++)
            {
                var c = quoted[i];
                if (c == '\\' && i + 1 < quoted.Length - 1)
                {
                    c = quoted[++i];
                    c = c == 'n' ? '\n' : c == 't' ? '\t' : c;
                }
                sb.Append(c);
            }
            return sb.ToString();
        }

        static void OnChangesPublished(ref ObjectChangeEventStream stream)
        {
            // ponytail: the whole next stream is skipped; a placement published in the same tick as an undo is missed.
            if (replayTicks > 0) { replayTicks = 0; return; }

            // Only creation and reparent events. Our own revert publishes property-change events, which are ignored.
            // A creation wins over a reparent of the same object in one stream.
            // The stream arrives while the creating operation's Undo group is still current, so its name is the operation's.
            // Classified lazily: the first classification parses the editor's .po files.
            PlacementSource? created = null;
            var placed = new Dictionary<int, PlacementSource>();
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

            createdInStream.Clear();
            foreach (var kv in placed)
                if (kv.Value != PlacementSource.Reparent) createdInStream.Add(kv.Key);

            // InstanceIDToObject is obsolete in Unity 6.3 (EntityId) but is the only API that also exists in 2022.3.
#pragma warning disable CS0618
            foreach (var kv in placed)
                Handle(EditorUtility.InstanceIDToObject(kv.Key) as GameObject, kv.Value);
#pragma warning restore CS0618
            createdInStream.Clear();
        }

        // Removes the number Unity appends to a duplicated or pasted object's name, in the project's naming scheme
        // (Project Settings > Editor > Numbering Scheme). Returns the name unchanged if it has no such number.
        internal static string StripNumber(string name, EditorSettings.NamingScheme scheme)
        {
            var pattern = scheme == EditorSettings.NamingScheme.Dot ? @"^(.+)\.[0-9]+$"
                : scheme == EditorSettings.NamingScheme.Underscore ? @"^(.+)_[0-9]+$"
                : @"^(.+) \([0-9]+\)$";
            var m = Regex.Match(name ?? "", pattern);
            return m.Success ? m.Groups[1].Value : name;
        }

        // The name a copy should keep: the exact name of the object it was copied from, otherwise the copy's name
        // without Unity's number. The original is an object of the same prefab whose name differs only by Unity's
        // number, looked up first right before the copy (Duplicate places the copy just after its original), then
        // among the last two selections (Paste with the copied objects still selected), then among the copy's siblings.
        // ponytail: name + prefab matching; two such originals that are neither adjacent nor selected resolve to the nearest sibling.
        static string OriginalName(GameObject copy)
        {
            var scheme = EditorSettings.gameObjectNamingScheme;
            var baseName = StripNumber(copy.name, scheme);
            var source = PrefabUtility.GetCorrespondingObjectFromSource(copy);
            var parent = copy.transform.parent;
            var siblings = parent ? parent.Cast<Transform>().Select(t => t.gameObject) : copy.scene.GetRootGameObjects();
            var selected = new HashSet<GameObject>(currentSelection.Concat(previousSelection).Where(o => o != null));
            var index = copy.transform.GetSiblingIndex();

            var original = selected.Concat(siblings)
#pragma warning disable CS0618 // GetInstanceID: see InstanceIDToObject below.
                .Where(o => o != null && o != copy && !createdInStream.Contains(o.GetInstanceID())
#pragma warning restore CS0618
                            && PrefabUtility.GetCorrespondingObjectFromSource(o) == source
                            && StripNumber(o.name, scheme) == baseName)
                .Distinct()
                .OrderBy(o => o.transform.parent == parent && o.transform.GetSiblingIndex() == index - 1 ? 0
                    : selected.Contains(o) ? 1 : 2)
                .ThenBy(o => o.transform.parent == parent ? Math.Abs(o.transform.GetSiblingIndex() - index) : int.MaxValue)
                .FirstOrDefault();
            return original != null ? original.name : baseName;
        }

        // A drop into a parent that already holds an object of the same name gets Unity's number ("B (1)").
        // Only that number is removed: a dropped instance has no other name to keep.
        static void KeepPrefabName(GameObject placed)
        {
            var source = PrefabUtility.GetCorrespondingObjectFromSource(placed);
            if (source != null && placed.name != source.name && StripNumber(placed.name, EditorSettings.gameObjectNamingScheme) == source.name)
                Rename(placed, source.name);
            OverrideReverter.RevertNameIfEqual(placed);
        }

        static void Rename(GameObject go, string name)
        {
            var group = Undo.GetCurrentGroupName();
            Undo.RecordObject(go, string.IsNullOrEmpty(group) ? "Prefab Override Guard" : group);
            go.name = name;
            PrefabUtility.RecordPrefabInstancePropertyModifications(go);
        }

        static void KeepOriginalName(GameObject copy)
        {
            var name = OriginalName(copy);
            if (name != copy.name) Rename(copy, name);
            OverrideReverter.RevertNameIfEqual(copy); // Same name as the prefab: no name override at all.
        }

        // A parent event that keeps the same parent in the same scene (e.g. a drop onto the current parent) is not a reparent.
        internal static bool IsReparent(in ChangeGameObjectParentEventArgs r) =>
            r.previousParentInstanceId != r.newParentInstanceId || r.previousScene != r.newScene;

        internal static void Handle(GameObject go, PlacementSource source)
        {
            var s = GuardSettings.Current;
            SelectSettings(ref s);
            if (go == null || !s.Enabled || !IsPlacedRoot(go)) return;
            var keepName = s.NoNameNumbers && (source == PlacementSource.DuplicatePaste || source == PlacementSource.Drag);
            var revert = s.IsSourceEnabled(source);
            if (!keepName && !revert) return;
            OnHandled();

            if (keepName)
            {
                if (source == PlacementSource.Drag) KeepPrefabName(go);
                else KeepOriginalName(go);
            }
            if (!revert) return;

            var mode = source == PlacementSource.Drag || source == PlacementSource.Reparent
                ? RevertMode.All : RevertMode.EqualOnly;
            // The revert is recorded in the current Undo group. Script, duplicate/paste and reparent streams arrive
            // while their operation's group is still current, so one Ctrl+Z undoes both. A drop may span input
            // events that start new groups, so it is collapsed into the group captured when the drop was performed.
            if (OverrideReverter.RevertRoot(go, mode, s.UseTolerance ? s.Tolerance : (float?)null) > 0
                && source == PlacementSource.Drag && dropGroup.HasValue)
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
