using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SobakLab.PrefabOverrideGuard
{
    // All: every root Transform override is removed. EqualOnly: only overrides equal to the prefab are removed.
    internal enum RevertMode { All, EqualOnly }

    // Edits a prefab instance's list of property modifications (its overrides). This is the only place that
    // decides which records are removed; PlacementWatcher and RedundantOverrideCleaner call it.
    internal static class OverrideReverter
    {
        // Unity rewrites every default override (root Transform and name) of an instance inside a prefab asset
        // (nested instance, variant root) when that instance is saved with no modifications at all; in scenes an
        // empty list is kept (verified on 2022.3 and 6000.3). So inside a prefab one record is kept: the x component
        // of the root's rotation hint, set to the prefab's own value. The hint is an editor-only display value; the
        // record is a default override (hidden from the Overrides menu) and shows nothing in bold, unlike the name.
        internal const string SentinelPath = "m_LocalEulerAnglesHint.x";

        // Placement. instanceRoot must be the outermost instance root. Root Transform overrides are removed per
        // mode; every other override equal to the prefab (for example the root name Unity records on every
        // placement) is removed too. Recorded in the current Undo group. Returns the number of records removed.
        public static int RevertRoot(GameObject instanceRoot, RevertMode mode, float? tolerance)
        {
            if (instanceRoot == null) return 0;
            var source = PrefabUtility.GetCorrespondingObjectFromSource(instanceRoot.transform);
            var mods = source != null ? PrefabUtility.GetPropertyModifications(instanceRoot) : null;
            if (mods == null) return 0;

            var kept = Filter(mods, t => t == source, mode == RevertMode.All, tolerance, out var removed);
            kept = KeepOneInsidePrefab(instanceRoot, mods, kept, ref removed);
            if (removed > 0) ApplyWithUndo(instanceRoot, kept);
            return removed;
        }

        // Removes the root name override when it equals the prefab's name. Returns true if one was removed.
        public static bool RevertNameIfEqual(GameObject instanceRoot)
        {
            var source = instanceRoot ? PrefabUtility.GetCorrespondingObjectFromSource(instanceRoot) : null;
            var mods = source ? PrefabUtility.GetPropertyModifications(instanceRoot) : null;
            if (mods == null) return false;

            var kept = mods.Where(m => !(m.target == source && m.propertyPath == ModificationRules.NamePath && m.value == source.name)).ToArray();
            var removed = mods.Length - kept.Length;
            kept = KeepOneInsidePrefab(instanceRoot, mods, kept, ref removed);
            if (removed == 0) return false;
            ApplyWithUndo(instanceRoot, kept);
            return true;
        }

        // Cleanup. Removes every override of the instance whose value equals the prefab, on any object or
        // component. Records no Undo. Returns the count removed (or that would be, if !apply).
        public static int RevertRedundant(GameObject instanceRoot, float? tolerance, bool apply)
        {
            var mods = instanceRoot ? PrefabUtility.GetPropertyModifications(instanceRoot) : null;
            if (mods == null) return 0;

            var kept = Filter(mods, _ => false, false, tolerance, out var removed);
            kept = KeepOneInsidePrefab(instanceRoot, mods, kept, ref removed);
            if (apply && removed > 0) PrefabUtility.SetPropertyModifications(instanceRoot, kept);
            return removed;
        }

        static void ApplyWithUndo(GameObject instanceRoot, PropertyModification[] kept)
        {
            // The modification list lives on the PrefabInstance object; the root's name and Transform change with it.
            var handle = PrefabUtility.GetPrefabInstanceHandle(instanceRoot);
            var targets = handle ? new Object[] { instanceRoot, instanceRoot.transform, handle } : new Object[] { instanceRoot, instanceRoot.transform };
            Undo.RegisterCompleteObjectUndo(targets, Product.CurrentUndoName());
            PrefabUtility.SetPropertyModifications(instanceRoot, kept);
        }

        // allRoot: remove every root Transform override (targets matching isRootTarget) whatever its value.
        // Any other override is removed only when its value equals the prefab.
        static PropertyModification[] Filter(PropertyModification[] mods, Func<Transform, bool> isRootTarget,
            bool allRoot, float? tolerance, out int removed)
        {
            bool IsRotation(PropertyModification m) => m.target is Transform && ModificationRules.IsRotationPath(m.propertyPath);
            bool IsRootTransform(PropertyModification m) =>
                m.target is Transform t && isRootTarget(t) && ModificationRules.IsTransformPath(m.propertyPath);

            var drop = new HashSet<PropertyModification>();
            using (var comparer = new SourceComparer(tolerance))
                foreach (var m in mods)
                    if (m.target != null && !ModificationRules.IsManagedReference(m.propertyPath)
                        && ((allRoot && IsRootTransform(m)) || comparer.Equal(m)))
                        drop.Add(m);

            // Rotation is all-or-nothing per Transform: if any rotation component survives, keep all of them.
            var partialRotation = new HashSet<Object>(mods.Where(m => IsRotation(m) && !drop.Contains(m)).Select(m => m.target));
            drop.RemoveWhere(m => IsRotation(m) && partialRotation.Contains(m.target));

            // Hint rule: dropping a Transform's rotation drops its euler hint too, whatever the hint's value.
            var rotationTargets = new HashSet<Object>(drop.Where(IsRotation).Select(m => m.target));
            foreach (var m in mods)
                if (m.target is Transform && ModificationRules.IsHintPath(m.propertyPath) && rotationTargets.Contains(m.target))
                    drop.Add(m);

            removed = drop.Count;
            return mods.Where(m => !drop.Contains(m)).ToArray();
        }

        static PropertyModification[] KeepOneInsidePrefab(GameObject instanceRoot, PropertyModification[] all,
            PropertyModification[] kept, ref int removed)
        {
            if (kept.Length > 0 || all.Length == 0 || !EditorSceneManager.IsPreviewScene(instanceRoot.scene)) return kept;
            var source = PrefabUtility.GetCorrespondingObjectFromSource(instanceRoot.transform);
            if (source == null) { removed--; return new[] { all[0] }; }

            var existing = all.FirstOrDefault(m => m.target == source && m.propertyPath == SentinelPath);
            if (existing != null) { removed--; return new[] { existing }; } // It was dropped; keep it instead.
            using (var so = new SerializedObject(source))
            {
                var value = so.FindProperty(SentinelPath).floatValue.ToString("R", CultureInfo.InvariantCulture);
                return new[] { new PropertyModification { target = source, propertyPath = SentinelPath, value = value } };
            }
        }
    }
}
