using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SobakLab.PrefabOverrideGuard
{
    // Project-wide settings, stored as JSON under ProjectSettings/ so they can be committed and shared.
    [Serializable]
    internal sealed partial class GuardSettings
    {
        public const string DefaultPath = "ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json";
        public const float DefaultTolerance = 0.0001f, MaxTolerance = 0.01f;

        public bool Enabled = true, Drag = true, Script = true, DuplicatePaste = false, Reparent = false;
        public bool NoNameNumbers = false; // No "(1)": dragged instances keep the prefab name, copies keep the original name.
        public bool UseTolerance = true;
        public float Tolerance = DefaultTolerance;

        static string CurrentPath
        {
            get
            {
                var path = DefaultPath;
                RedirectPath(ref path);
                return path;
            }
        }

        static partial void RedirectPath(ref string path);

        static GuardSettings current;
        static DateTime currentWriteTime;

        // Reloaded when the file changes on disk, e.g. after a version control update brings a teammate's settings.
        public static GuardSettings Current
        {
            get
            {
                var t = File.GetLastWriteTimeUtc(CurrentPath); // A fixed 1601 date when the file is missing.
                if (current == null || t != currentWriteTime)
                {
                    current = Load(CurrentPath);
                    currentWriteTime = t;
                }
                return current;
            }
        }

        public static GuardSettings Load(string path)
        {
            var s = new GuardSettings();
            try
            {
                if (File.Exists(path))
                    s = JsonUtility.FromJson<GuardSettings>(File.ReadAllText(path)) ?? s;
            }
            catch (Exception)
            {
                // Missing or corrupt file falls back to defaults.
            }
            if (!(s.Tolerance >= 0f && s.Tolerance <= MaxTolerance)) s.Tolerance = DefaultTolerance; // Also NaN.
            return s;
        }

        // Returns false (after one warning) when the file cannot be written, e.g. read-only or locked by version control.
        public bool Save(string path)
        {
            var json = JsonUtility.ToJson(this, true);
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
                    File.WriteAllText(path, json);
                    return true;
                }
                catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
                {
                    if (attempt == 0 && TryMakeEditable(path)) continue;
                    Debug.LogWarning($"{Product.Name}: could not save settings to {path}. Is the file read-only or locked by version control?");
                    return false;
                }
            }
        }

        static bool TryMakeEditable(string path)
        {
            try { return AssetDatabase.MakeEditable(path); }
            catch (Exception) { return false; }
        }

        public bool SaveCurrent() => Save(CurrentPath);

        public bool IsSourceEnabled(PlacementSource s) => Enabled && s switch
        {
            PlacementSource.Drag => Drag,
            PlacementSource.Script => Script,
            PlacementSource.DuplicatePaste => DuplicatePaste,
            PlacementSource.Reparent => Reparent,
            _ => false,
        };
    }
}
