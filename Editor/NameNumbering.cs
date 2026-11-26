using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace SobakLab.PrefabOverrideGuard
{
    // The "Don't number names" option: removes the number Unity adds to a name ("B (1)") when an object is dropped
    // next to one with the same name, or duplicated / pasted.
    internal static class NameNumbering
    {
        // Removes Unity's number in the project's naming scheme (Project Settings > Editor > Numbering Scheme).
        // Returns the name unchanged if it has no such number.
        internal static string StripNumber(string name, EditorSettings.NamingScheme scheme)
        {
            var pattern = scheme == EditorSettings.NamingScheme.Dot ? @"^(.+)\.[0-9]+$"
                : scheme == EditorSettings.NamingScheme.Underscore ? @"^(.+)_[0-9]+$"
                : @"^(.+) \([0-9]+\)$";
            var m = Regex.Match(name ?? "", pattern);
            return m.Success ? m.Groups[1].Value : name;
        }

        // A dropped instance has no other name to keep than the prefab's: only Unity's number is removed.
        // Returns true if the instance changed.
        public static bool KeepPrefabName(GameObject placed)
        {
            var source = PrefabUtility.GetCorrespondingObjectFromSource(placed);
            var renamed = source != null && placed.name != source.name
                && StripNumber(placed.name, EditorSettings.gameObjectNamingScheme) == source.name
                && Rename(placed, source.name);
            return OverrideReverter.RevertNameIfEqual(placed) || renamed;
        }

        // A copy keeps its original's exact name. Returns true if the copy changed.
        // selected: recently selected objects (the originals of a paste). createdNow: objects created by the same
        // operation, which are never an original.
        public static bool KeepOriginalName(GameObject copy, ICollection<GameObject> selected, ICollection<int> createdNow)
        {
            var name = OriginalName(copy, selected, createdNow);
            var renamed = name != copy.name && Rename(copy, name);
            return OverrideReverter.RevertNameIfEqual(copy) || renamed; // Same name as the prefab: no name override.
        }

        // The original is an object of the same prefab whose name differs only by Unity's number: first the object
        // right before the copy (Duplicate puts the copy just after its original), then a recently selected one
        // (Paste with the copied objects still selected), then the nearest sibling. None found: the copy's name
        // without the number.
        // ponytail: name + prefab matching; two such originals that are neither adjacent nor selected resolve to the nearest sibling.
        static string OriginalName(GameObject copy, ICollection<GameObject> selected, ICollection<int> createdNow)
        {
            var scheme = EditorSettings.gameObjectNamingScheme;
            var baseName = StripNumber(copy.name, scheme);
            var source = PrefabUtility.GetCorrespondingObjectFromSource(copy);
            var parent = copy.transform.parent;
            var siblings = parent ? parent.Cast<Transform>().Select(t => t.gameObject) : copy.scene.GetRootGameObjects();
            var index = copy.transform.GetSiblingIndex();

            var original = selected.Concat(siblings)
#pragma warning disable CS0618 // GetInstanceID is obsolete in Unity 6.3 (EntityId) but is the only API that also exists in 2022.3.
                .Where(o => o != null && o != copy && !createdNow.Contains(o.GetInstanceID())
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

        static bool Rename(GameObject go, string name)
        {
            Undo.RecordObject(go, Product.CurrentUndoName());
            go.name = name;
            PrefabUtility.RecordPrefabInstancePropertyModifications(go);
            return true;
        }
    }
}
