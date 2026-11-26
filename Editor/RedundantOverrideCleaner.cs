using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SobakLab.PrefabOverrideGuard
{
    internal sealed class CleanupReport
    {
        // Only files with at least one redundant override.
        public readonly List<(string path, int count)> Files = new List<(string path, int count)>();
        public int TotalOverrides => Files.Sum(f => f.count);
        // How many of Files are read-only or locked by version control. Set by Run before confirming.
        public int NotEditable;
    }

    // Cancelled: the user cancelled a prompt or the scan. Unsaved: open scenes or prefabs have unsaved changes.
    // PlayMode: the editor is in (or entering) Play Mode. Nothing is written in any of these cases.
    internal enum CleanupResult { Cancelled, Unsaved, PlayMode, NothingFound, Cleaned }

    // The cleanup command: removes overrides whose value equals the source prefab from every prefab and scene
    // under Assets/, through OverrideReverter.RevertRedundant.
    internal static partial class RedundantOverrideCleaner
    {
        const string Title = Product.Name;

        internal const string UnsavedMessage = "Save open scenes and prefabs before cleaning up.";
        internal const string PlayModeMessage = "Exit Play Mode before cleaning up.";

        static bool Playing()
        {
            var playing = EditorApplication.isPlayingOrWillChangePlaymode;
            AdjustPlaying(ref playing);
            return playing;
        }

        static partial void AdjustPlaying(ref bool playing);

        // Prefabs and scenes under Assets/, read-only ones included: they are scanned, then checked out or skipped
        // before anything is written. Packages/ is never searched.
        internal static IEnumerable<string> FindTargetAssetPaths() => AllAssetPaths();

        static List<string> AllAssetPaths() =>
            AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" })
                .Concat(AssetDatabase.FindAssets("t:SceneAsset", new[] { "Assets" }))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => IsScene(p) || p.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                .Distinct()
                .ToList();

        // Read-only on disk, or locked by version control.
        static bool IsWritable(string p) =>
            AssetDatabase.IsOpenForEdit(p) && (File.GetAttributes(p) & FileAttributes.ReadOnly) == 0;

        // Dry run. Scenes are opened in Single mode (unsaved scene changes are lost); the scene setup is restored after.
        internal static CleanupReport Scan(IEnumerable<string> paths, float? tolerance) =>
            Process(paths, tolerance, false, null);

        // Removes the overrides and saves changed files. progress(path, fraction) returning true cancels.
        // Scenes are opened in Single mode (unsaved scene changes are lost); the scene setup is restored after.
        internal static CleanupReport Apply(IEnumerable<string> paths, float? tolerance, Func<string, float, bool> progress) =>
            Process(paths, tolerance, true, progress);

        internal static CleanupResult Run(GuardSettings s, Func<bool> savePrompt, Func<CleanupReport, bool> confirm) =>
            Run(s, AllAssetPaths(), savePrompt, confirm);

        // Cleaned means Apply ran (possibly cancelled part way). scanCancel replaces the scan's progress bar.
        internal static CleanupResult Run(GuardSettings s, IEnumerable<string> paths, Func<bool> savePrompt,
            Func<CleanupReport, bool> confirm, Func<string, float, bool> scanCancel = null)
        {
            // Opening scenes and saving assets fails in Play Mode.
            if (Playing())
            {
                Debug.LogWarning(PlayModeMessage);
                return CleanupResult.PlayMode;
            }
            if (!savePrompt()) return CleanupResult.Cancelled;
            // "Don't Save" also returns true; scanning opens scenes in Single mode, which would discard the edits.
            if (HasUnsavedChanges())
            {
                Debug.LogWarning(UnsavedMessage);
                return CleanupResult.Unsaved;
            }
            var tolerance = s.UseTolerance ? s.Tolerance : (float?)null;
            var list = paths.ToList();
            scanCancel ??= (p, t) => EditorUtility.DisplayCancelableProgressBar(Title, "Scanning " + p, t);

            var cancelled = false;
            CleanupReport found;
            try
            {
                found = Process(list, tolerance, false, (p, t) => cancelled = scanCancel(p, t));
            }
            finally { EditorUtility.ClearProgressBar(); }
            if (cancelled) return CleanupResult.Cancelled;

            if (found.TotalOverrides == 0)
            {
                var locked = list.Count(p => !IsWritable(p));
                Debug.Log("No redundant overrides were found."
                    + (locked > 0 ? $" {locked} scanned file(s) are not editable (read-only or locked by version control)." : ""));
                return CleanupResult.NothingFound;
            }
            found.NotEditable = found.Files.Count(f => !IsWritable(f.path));
            if (!confirm(found)) return CleanupResult.Cancelled;

            // Check out what version control can, then never write a file that is still not editable.
            var toChange = found.Files.Select(f => f.path).ToArray();
            if (found.NotEditable > 0) AssetDatabase.MakeEditable(toChange, null, new List<string>());
            var editable = toChange.Where(IsWritable).ToList();
            var skipped = toChange.Except(editable).ToList();

            CleanupReport done;
            try
            {
                done = Apply(editable, tolerance,
                    (p, t) => cancelled = EditorUtility.DisplayCancelableProgressBar(Title, "Cleaning " + p, t));
            }
            finally { EditorUtility.ClearProgressBar(); }

            Debug.Log($"{Title}: removed {done.TotalOverrides} redundant override(s) in {done.Files.Count} file(s)"
                + (cancelled ? " (cancelled before finishing)." : ".")
                + (skipped.Count > 0 ? $" Skipped {skipped.Count} read-only or locked file(s)." : "")
                + string.Concat(done.Files.Select(f => $"\n{f.path}: {f.count}"))
                + string.Concat(skipped.Select(p => $"\n{p}: skipped, not editable")));
            return CleanupResult.Cleaned;
        }

        // A dirty loaded scene, an untitled scene with content, or a dirty Prefab Mode stage.
        static bool HasUnsavedChanges()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                var scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && (scene.isDirty || (string.IsNullOrEmpty(scene.path) && scene.rootCount > 0)))
                    return true;
            }
            var stage = PrefabStageUtility.GetCurrentPrefabStage();
            return stage != null && stage.scene.isDirty;
        }

        static CleanupReport Process(IEnumerable<string> paths, float? tolerance, bool apply, Func<string, float, bool> progress)
        {
            var report = new CleanupReport();
            var list = paths.ToList();
            SceneSetup[] setup = null;
            try
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var path = list[i];
                    if (progress != null && progress(path, (float)i / list.Count)) break;
                    if (!MayHoldInstances(path)) continue;
                    int n;
                    try
                    {
                        if (IsScene(path))
                        {
                            if (setup == null) setup = EditorSceneManager.GetSceneManagerSetup();
                            n = ProcessScene(path, tolerance, apply);
                        }
                        else n = ProcessPrefab(path, tolerance, apply);
                    }
                    catch (Exception e)
                    {
                        // One broken asset must not stop the rest.
                        Debug.LogError($"{Title}: skipped {path}: {e.Message}");
                        n = 0;
                    }
                    if (n > 0) report.Files.Add((path, n));
                }
            }
            finally
            {
                if (setup != null) RestoreSetup(setup);
            }
            return report;
        }

        static int ProcessPrefab(string path, float? tolerance, bool apply)
        {
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                // The contents root itself is an instance when the prefab is a Variant.
                var n = RevertInHierarchy(root, tolerance, apply);
                if (apply && n > 0)
                {
                    PrefabUtility.SaveAsPrefabAsset(root, path, out var saved);
                    if (!saved) throw new IOException("could not save the prefab");
                }
                return n;
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        static int ProcessScene(string path, float? tolerance, bool apply)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var n = scene.GetRootGameObjects().Sum(r => RevertInHierarchy(r, tolerance, apply));
            if (apply && n > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                if (!EditorSceneManager.SaveScene(scene)) throw new IOException("could not save the scene");
            }
            return n;
        }

        // Each outermost instance root handles the roots nested inside it, so nested ones are not visited twice.
        static int RevertInHierarchy(GameObject root, float? tolerance, bool apply) =>
            root.GetComponentsInChildren<Transform>(true)
                .Select(t => t.gameObject)
                .Where(go => PrefabUtility.GetOutermostPrefabInstanceRoot(go) == go)
                .ToList()
                .Sum(go => OverrideReverter.RevertRedundant(go, tolerance, apply));

        // RestoreSceneManagerSetup cannot reopen an untitled scene; an empty new scene stands in for it.
        internal static void RestoreSetup(SceneSetup[] setup)
        {
            var saved = setup.Where(s => !string.IsNullOrEmpty(s.path)).ToArray();
            if (saved.Length == 0)
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                return;
            }
            if (!saved.Any(s => s.isActive))
            {
                var active = saved.FirstOrDefault(s => s.isLoaded) ?? saved[0];
                active.isActive = active.isLoaded = true;
            }
            EditorSceneManager.RestoreSceneManagerSetup(saved);
        }

        // An asset can hold a prefab instance only if it depends directly on a prefab or a model (a variant depends
        // on its base). Reading dependencies is far cheaper than opening a scene or loading prefab contents.
        static bool MayHoldInstances(string path) =>
            AssetDatabase.GetDependencies(path, false)
                .Any(d => d != path && AssetDatabase.GetMainAssetTypeAtPath(d) == typeof(GameObject));

        static bool IsScene(string path) => path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase);
    }
}
