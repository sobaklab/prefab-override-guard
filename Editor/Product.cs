using UnityEditor;

namespace SobakLab.PrefabOverrideGuard
{
    // Names shared by every part of the package.
    internal static class Product
    {
        public const string Name = "Prefab Override Guard";

        // The Undo group being recorded (e.g. "Paste Cube"), so the Edit menu keeps the user's operation name.
        public static string CurrentUndoName()
        {
            var name = Undo.GetCurrentGroupName();
            return string.IsNullOrEmpty(name) ? Name : name;
        }
    }
}
