using System;
using System.Globalization;
using System.Linq;
using UnityEditor;

namespace SobakLab.PrefabOverrideGuard
{
    internal static class TransformOverrideFilter
    {
        const string Rotation = "m_LocalRotation", Hint = "m_LocalEulerAnglesHint";

        static readonly string[] Targets =
        {
            "m_LocalPosition", Rotation, Hint, "m_LocalScale",
            "m_AnchoredPosition", "m_SizeDelta", "m_AnchorMin", "m_AnchorMax", "m_Pivot",
        };

        public static bool IsTargetPath(string propertyPath) => Targets.Any(t => Matches(propertyPath, t));
        public static bool IsRotationPath(string propertyPath) => Matches(propertyPath, Rotation);
        public static bool IsHintPath(string propertyPath) => Matches(propertyPath, Hint);

        // [SerializeReference] data is stored by reference id; comparing it value by value is not reliable.
        public static bool IsManagedReference(string propertyPath) =>
            propertyPath != null && (propertyPath.StartsWith("managedReferences", StringComparison.Ordinal) ||
                                     propertyPath.StartsWith("references.", StringComparison.Ordinal));

        static bool Matches(string path, string name) =>
            path != null && path.StartsWith(name, StringComparison.Ordinal) &&
            (path.Length == name.Length || path[name.Length] == '.');

        // Compares the modification value with the same property on mod.target (the source object).
        public static bool ValuesEqual(PropertyModification mod, float? tolerance)
        {
            if (mod?.target == null) return false;
            using (var so = new SerializedObject(mod.target))
            {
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
                default: return null;
            }
        }
    }
}
