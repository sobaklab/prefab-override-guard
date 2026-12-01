using UnityEditor;
using UnityEngine;

namespace SobakLab.PrefabOverrideGuard
{
    // Dialog-free entry points for automation: AI agents through a Unity MCP server (menu items run with
    // EditorApplication.ExecuteMenuItem) or through scripts run in the editor (the public methods).
    public static class PrefabOverrideGuardCommands
    {
        const string Menu = "Tools/Prefab Override Guard/";

        [MenuItem(Menu + "Enable Guard", false, 100)]
        static void EnableMenu() => SetEnabled(true);

        [MenuItem(Menu + "Disable Guard", false, 101)]
        static void DisableMenu() => SetEnabled(false);

        [MenuItem(Menu + "Count Redundant Overrides", false, 200)]
        static void CountMenu() => CleanUpRedundantOverrides(false);

        [MenuItem(Menu + "Clean Up Redundant Overrides (No Dialog)", false, 201)]
        static void CleanMenu() => CleanUpRedundantOverrides(true);

        // Turns the placement guard on or off and saves the shared settings file. False when the file could not be written.
        public static bool SetEnabled(bool enabled)
        {
            var s = GuardSettings.Current;
            s.Enabled = enabled;
            var saved = s.SaveCurrent();
            if (saved) Debug.Log($"{Product.Name}: guard {(enabled ? "enabled" : "disabled")}.");
            return saved;
        }

        // Same cleanup as the settings window, without prompts. apply = false only counts.
        // Returns the number of redundant overrides found, or -1 when it did not run
        // (Play Mode, or unsaved scenes or prefabs). The result is also written to the Console.
        public static int CleanUpRedundantOverrides(bool apply)
        {
            var found = 0;
            var result = RedundantOverrideCleaner.Run(GuardSettings.Current,
                RedundantOverrideCleaner.FindTargetAssetPaths(), () => true,
                report =>
                {
                    found = report.TotalOverrides;
                    return apply;
                },
                (p, t) => false);
            switch (result)
            {
                case CleanupResult.PlayMode:
                case CleanupResult.Unsaved:
                    return -1;
                case CleanupResult.Cancelled: // Only reached when apply is false.
                    Debug.Log($"{Product.Name}: {found} redundant override(s) found. Nothing was changed.");
                    break;
            }
            return found;
        }
    }
}
