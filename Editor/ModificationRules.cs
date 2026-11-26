using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using Object = UnityEngine.Object;

namespace SobakLab.PrefabOverrideGuard
{
    // Which property paths a rule applies to.
    internal static class ModificationRules
    {
        public const string NamePath = "m_Name";
        const string Rotation = "m_LocalRotation", Hint = "m_LocalEulerAnglesHint";

        // Root Transform / RectTransform properties that Unity records on placement.
        static readonly string[] TransformPaths =
        {
            "m_LocalPosition", Rotation, Hint, "m_LocalScale",
            "m_AnchoredPosition", "m_SizeDelta", "m_AnchorMin", "m_AnchorMax", "m_Pivot",
        };

        public static bool IsTransformPath(string propertyPath)
        {
            foreach (var t in TransformPaths)
                if (Matches(propertyPath, t)) return true;
            return false;
        }

        public static bool IsRotationPath(string propertyPath) => Matches(propertyPath, Rotation);
        public static bool IsHintPath(string propertyPath) => Matches(propertyPath, Hint);

        // [SerializeReference] data is stored by reference id; comparing it value by value is not reliable.
        public static bool IsManagedReference(string propertyPath) =>
            propertyPath != null && (propertyPath.StartsWith("managedReferences", StringComparison.Ordinal) ||
                                     propertyPath.StartsWith("references.", StringComparison.Ordinal));

        // The property itself or one of its sub-paths (".x", ".y", ...).
        static bool Matches(string path, string name) =>
            path != null && path.StartsWith(name, StringComparison.Ordinal) &&
            (path.Length == name.Length || path[name.Length] == '.');
    }

    // Compares modification values with the source prefab. One SerializedObject per source object is reused for
    // every modification that targets it; dispose the comparer when the pass is done.
    internal sealed class SourceComparer : IDisposable
    {
        readonly float? tolerance;
        readonly Dictionary<Object, SerializedObject> sources = new Dictionary<Object, SerializedObject>();

        // null tolerance: values must match exactly.
        public SourceComparer(float? tolerance) => this.tolerance = tolerance;

        public static bool ValuesEqual(PropertyModification mod, float? tolerance)
        {
            using (var comparer = new SourceComparer(tolerance)) return comparer.Equal(mod);
        }

        // Compares the modification value with the same property on mod.target (the source object).
        public bool Equal(PropertyModification mod)
        {
            if (mod?.target == null) return false;
            if (!sources.TryGetValue(mod.target, out var so))
                sources[mod.target] = so = new SerializedObject(mod.target);

            var prop = so.FindProperty(mod.propertyPath);
            if (prop == null) return false; // The source no longer has this property: nothing to compare with.
            if (prop.propertyType == SerializedPropertyType.ObjectReference)
                return mod.objectReference == prop.objectReferenceValue;
            if (prop.propertyType != SerializedPropertyType.Float)
                return mod.value == AsString(prop);

            if (!float.TryParse(mod.value, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return false;
            var src = prop.floatValue;
            if (tolerance == null) return v == src;
            // Relative slack of ~8 ulps so that a difference written as exactly the tolerance (e.g. 1.0001 vs 1) counts as equal.
            var slack = Math.Max(Math.Abs(v), Math.Abs(src)) * 1e-6f;
            return Math.Abs(v - src) <= tolerance.Value + slack;
        }

        static string AsString(SerializedProperty p)
        {
            switch (p.propertyType)
            {
                case SerializedPropertyType.Integer:
                case SerializedPropertyType.Enum:
                case SerializedPropertyType.LayerMask:
                case SerializedPropertyType.ArraySize:
                case SerializedPropertyType.Character: return p.intValue.ToString(CultureInfo.InvariantCulture);
                case SerializedPropertyType.Boolean: return p.boolValue ? "1" : "0";
                case SerializedPropertyType.String: return p.stringValue;
                default: return null; // Other types are never treated as equal.
            }
        }

        public void Dispose()
        {
            foreach (var so in sources.Values) so.Dispose();
            sources.Clear();
        }
    }
}
