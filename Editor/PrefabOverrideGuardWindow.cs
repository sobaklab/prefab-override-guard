using System;
using System.Globalization;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SobakLab.PrefabOverrideGuard
{
    internal sealed class PrefabOverrideGuardWindow : EditorWindow
    {
        const string Title = Product.Name;
        const string RepoUrl = "https://github.com/sobaklab/prefab-override-guard";

        [MenuItem("Tools/Prefab Override Guard/Settings", false, 0)]
        static void Open()
        {
            var w = GetWindow<PrefabOverrideGuardWindow>(Title);
            w.minSize = new Vector2(380, 460);
        }

        internal static string ConfirmBody(CleanupReport r, float? tolerance) =>
            string.Format(L.T("ConfirmBody"), r.TotalOverrides, r.Files.Count)
            + (tolerance.HasValue
                ? string.Format(L.T("ConfirmTolerance"), tolerance.Value.ToString("0.##########", CultureInfo.InvariantCulture))
                : L.T("ConfirmExact"))
            + (r.NotEditable > 0 ? string.Format(L.T("ConfirmNotEditable"), r.NotEditable) : "");

        const string IconDir = "Packages/com.sobaklab.prefab-override-guard/Editor/Icons/";

        Vector2 scroll;
        string version;
        Texture2D icon, iconSmall, cleanupIcon;
        static Texture2D infoIcon;

        void OnEnable()
        {
            var fallback = (Texture2D)EditorGUIUtility.IconContent("Prefab Icon").image;
            icon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "PrefabOverrideGuard.png") ?? fallback;
            iconSmall = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "PrefabOverrideGuardSmall.png") ?? fallback;
            cleanupIcon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "Cleanup.png");
            infoIcon = AssetDatabase.LoadAssetAtPath<Texture2D>(IconDir + "Info.png");
            titleContent = new GUIContent(Title, iconSmall);
            version = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(PrefabOverrideGuardWindow).Assembly)?.version;
        }

        void OnGUI()
        {
            Styles.Init();
            var s = GuardSettings.Current;

            DrawHeader(s);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.Space(6);

            EditorGUI.BeginChangeCheck();
            using (Card(L.T("General"), null, info: L.T("SharedNote")))
                s.Enabled = Row(s.Enabled, L.T("Enabled"), L.T("EnabledDesc"));

            using (Card(L.T("Sources"), L.T("SourcesDesc")))
            using (new EditorGUI.DisabledScope(!s.Enabled))
            {
                s.Drag = Row(s.Drag, L.T("Drag"), L.T("DragDesc"));
                s.Script = Row(s.Script, L.T("Script"), L.T("ScriptDesc"), info: L.T("ScriptInfo"));
                s.DuplicatePaste = Row(s.DuplicatePaste, L.T("Duplicate"), L.T("DuplicateDesc"));
                s.NoNameNumbers = Row(s.NoNameNumbers, L.T("KeepNames"), L.T("KeepNamesDesc"), info: L.T("KeepNamesInfo"));
                s.Reparent = Row(s.Reparent, L.T("Reparent"), L.T("ReparentDesc"), Badge.Warning);
            }

            // The cleanup is a one-shot tool, not a setting: it gets its own section, colour and icon.
            ToolsDivider();
            using (Card(L.T("Cleanup"), L.T("CleanupDesc"), Styles.Tool, cleanupIcon))
            {
                s.UseTolerance = Row(s.UseTolerance, L.T("UseTolerance"), null);
                using (new EditorGUI.DisabledScope(!s.UseTolerance))
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Space(Styles.RowIndent);
                    var t = EditorGUILayout.FloatField(L.T("Tolerance"), s.Tolerance);
                    s.Tolerance = float.IsNaN(t) ? GuardSettings.DefaultTolerance : Mathf.Clamp(t, 0f, GuardSettings.MaxTolerance);
                }
                if (EditorGUI.EndChangeCheck()) s.SaveCurrent();

                EditorGUILayout.Space(6);
                var playing = EditorApplication.isPlayingOrWillChangePlaymode;
                using (new EditorGUI.DisabledScope(playing))
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.FlexibleSpace();
                    var bg = GUI.backgroundColor;
                    GUI.backgroundColor = Styles.Tool;
                    // Deferred: cleanup opens scenes and dialogs, which must not happen in the middle of a layout pass.
                    if (GUILayout.Button(L.T("CleanupTitle"), Styles.ToolButton, GUILayout.ExpandWidth(false)))
                        EditorApplication.delayCall += () => CleanUp(s);
                    GUI.backgroundColor = bg;
                }
                if (playing) EditorGUILayout.LabelField(L.T("PlayModeHint"), Styles.Note);
            }

            EditorGUILayout.Space(4);
            DrawFooter(s);
            EditorGUILayout.EndScrollView();
        }

        void DrawHeader(GuardSettings s)
        {
            var rect = EditorGUILayout.BeginVertical(Styles.Header);
            EditorGUI.DrawRect(rect, Styles.HeaderBg);
            EditorGUI.DrawRect(new Rect(rect.x, rect.yMax - 2, rect.width, 2), Styles.Accent);

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Label(icon, GUILayout.Width(40), GUILayout.Height(40));
                using (new EditorGUILayout.VerticalScope())
                {
                    GUILayout.Label(Title, Styles.Title);
                    GUILayout.Label(L.T("Subtitle"), Styles.Subtitle);
                }
                GUILayout.FlexibleSpace();
                using (new EditorGUILayout.VerticalScope(GUILayout.Width(120)))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        GUILayout.FlexibleSpace();
                        Pill(s.Enabled ? L.T("Active") : L.T("Disabled"), s.Enabled ? Styles.On : Styles.Off);
                    }
                    if (!string.IsNullOrEmpty(version)) GUILayout.Label("v" + version, Styles.Version);
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.FlexibleSpace();
                GUILayout.Label(L.T("Language"), Styles.Subtitle, GUILayout.ExpandWidth(false));
                var names = (string[])L.LanguageNames.Clone();
                names[0] = L.T("Auto");
                var picked = (UiLanguage)EditorGUILayout.Popup((int)L.Chosen, names, GUILayout.Width(140));
                if (picked != L.Chosen) L.Chosen = picked;
            }
            EditorGUILayout.Space(4);
            EditorGUILayout.EndVertical();
        }

        void DrawFooter(GuardSettings s)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(8);
                if (EditorGUILayout.LinkButton(L.T("Docs"))) Application.OpenURL(RepoUrl + "#readme");
                GUILayout.Label("|", Styles.Subtitle, GUILayout.ExpandWidth(false));
                if (EditorGUILayout.LinkButton(L.T("Issue"))) Application.OpenURL(RepoUrl + "/issues");
                GUILayout.FlexibleSpace();
                if (GUILayout.Button(L.T("Reset"), EditorStyles.miniButton) &&
                    EditorUtility.DisplayDialog(Title, L.T("ResetConfirm"), L.T("Reset"), L.T("Cancel")))
                {
                    EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(new GuardSettings()), s);
                    s.SaveCurrent();
                }
                GUILayout.Space(8);
            }
            EditorGUILayout.Space(8);
        }

        enum Badge { None, Warning }

        static bool Row(bool value, string label, string description, Badge badge = Badge.None, string info = null)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                // A toggle style sizes itself to checkbox + label, so the info icon sits right after the text.
                value = GUILayout.Toggle(value, label, Styles.RowToggle, GUILayout.ExpandWidth(false));
                if (!string.IsNullOrEmpty(info)) InfoTip(info);
                GUILayout.FlexibleSpace();
                if (badge == Badge.Warning) Pill("!", Styles.Warn);
            }
            if (!string.IsNullOrEmpty(description))
                using (new EditorGUILayout.HorizontalScope())
                {
                    GUILayout.Space(Styles.RowIndent);
                    GUILayout.Label(description, badge == Badge.Warning ? Styles.WarnNote : Styles.Note);
                }
            EditorGUILayout.Space(4);
            return value;
        }

        static void Pill(string text, Color color)
        {
            var content = new GUIContent(text);
            var rect = GUILayoutUtility.GetRect(content, Styles.Pill, GUILayout.ExpandWidth(false));
            EditorGUI.DrawRect(rect, color);
            GUI.Label(rect, content, Styles.Pill);
        }

        // A small outlined (i) that shows its text on hover. White texture, tinted to suit the editor skin.
        static void InfoTip(string tooltip)
        {
            var image = infoIcon != null ? infoIcon : EditorGUIUtility.IconContent("console.infoicon.sml").image;
            var color = GUI.color;
            if (infoIcon != null) GUI.color = Styles.InfoTint;
            GUILayout.Label(new GUIContent(image, tooltip), Styles.InfoIcon);
            GUI.color = color;
        }

        static void ToolsDivider()
        {
            EditorGUILayout.Space(10);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUILayout.Space(10);
                GUILayout.Label(L.T("Tools").ToUpperInvariant(), Styles.SectionLabel, GUILayout.ExpandWidth(false));
                var label = GUILayoutUtility.GetLastRect();
                if (Event.current.type == EventType.Repaint)
                    EditorGUI.DrawRect(new Rect(label.xMax + 6, label.center.y, EditorGUIUtility.currentViewWidth - label.xMax - 24, 1), Styles.Divider);
                GUILayout.FlexibleSpace();
            }
        }

        static IDisposable Card(string title, string description, Color? accent = null, Texture icon = null, string info = null)
        {
            var scope = new EditorGUILayout.VerticalScope(Styles.Card);
            if (accent.HasValue && Event.current.type == EventType.Repaint)
            {
                var r = scope.rect;
                EditorGUI.DrawRect(new Rect(r.x, r.y, 3, r.height), accent.Value);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (icon != null) GUILayout.Label(icon, GUILayout.Width(20), GUILayout.Height(20));
                GUILayout.Label(title, Styles.CardTitle, GUILayout.ExpandWidth(false));
                if (!string.IsNullOrEmpty(info))
                    InfoTip(info);
                GUILayout.FlexibleSpace();
            }
            if (!string.IsNullOrEmpty(description)) GUILayout.Label(description, Styles.Note);
            var line = GUILayoutUtility.GetRect(1, 1, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(line, Styles.Divider);
            EditorGUILayout.Space(6);
            return scope;
        }

        static void CleanUp(GuardSettings s)
        {
            var result = RedundantOverrideCleaner.Run(s, EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo,
                r => EditorUtility.DisplayDialog(L.T("CleanupTitle"), ConfirmBody(r, s.UseTolerance ? s.Tolerance : (float?)null), L.T("CleanUpButton"), L.T("Cancel")));
            var message = result == CleanupResult.NothingFound ? L.T("NothingFound")
                : result == CleanupResult.Unsaved ? L.T("Unsaved")
                : result == CleanupResult.PlayMode ? L.T("PlayMode")
                : null;
            if (message != null) EditorUtility.DisplayDialog(Title, message, L.T("OK"));
        }

        static class Styles
        {
            public const float RowIndent = 18;
            public static GUIStyle Header, Title, Subtitle, Version, Card, CardTitle, RowLabel, Note, WarnNote, Pill, ToolButton, SectionLabel, InfoIcon, RowToggle;
            public static Color HeaderBg, Accent, Divider, On, Off, Muted, Warn, Tool, InfoTint;
            static bool ready, pro;

            public static void Init()
            {
                if (ready && pro == EditorGUIUtility.isProSkin) return;
                ready = true;
                pro = EditorGUIUtility.isProSkin;

                HeaderBg = pro ? new Color(0.16f, 0.16f, 0.17f) : new Color(0.86f, 0.86f, 0.88f);
                Accent = new Color(0.23f, 0.56f, 0.95f);
                Divider = pro ? new Color(1, 1, 1, 0.08f) : new Color(0, 0, 0, 0.1f);
                On = new Color(0.22f, 0.62f, 0.36f);
                Off = new Color(0.45f, 0.45f, 0.47f);
                Muted = pro ? new Color(0.32f, 0.32f, 0.34f) : new Color(0.62f, 0.62f, 0.65f);
                Warn = new Color(0.85f, 0.55f, 0.12f);
                Tool = new Color(0.93f, 0.52f, 0.16f);
                InfoTint = pro ? new Color(0.75f, 0.75f, 0.78f) : new Color(0.3f, 0.3f, 0.33f);
                var noteColor = pro ? new Color(0.68f, 0.68f, 0.7f) : new Color(0.32f, 0.32f, 0.35f);

                Header = new GUIStyle { padding = new RectOffset(12, 12, 10, 4) };
                Title = new GUIStyle(EditorStyles.boldLabel) { fontSize = 16 };
                Subtitle = new GUIStyle(EditorStyles.miniLabel) { wordWrap = true };
                Subtitle.normal.textColor = noteColor;
                Version = new GUIStyle(EditorStyles.miniLabel) { alignment = TextAnchor.MiddleRight };
                Version.normal.textColor = noteColor;
                Card = new GUIStyle(EditorStyles.helpBox) { padding = new RectOffset(12, 12, 10, 10), margin = new RectOffset(8, 8, 4, 6) };
                CardTitle = new GUIStyle(EditorStyles.boldLabel) { fontSize = 13 };
                RowLabel = new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Bold };
                RowToggle = new GUIStyle(EditorStyles.toggle); // Regular weight: CalcSize under-measures synthetic-bold CJK text.
                Note = new GUIStyle(EditorStyles.wordWrappedMiniLabel);
                Note.normal.textColor = noteColor;
                WarnNote = new GUIStyle(Note);
                WarnNote.normal.textColor = Warn;
                Pill = new GUIStyle(EditorStyles.miniBoldLabel) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset(6, 6, 1, 1), margin = new RectOffset(4, 0, 3, 0) };
                Pill.normal.textColor = Color.white;
                ToolButton = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold, padding = new RectOffset(14, 14, 4, 4), fixedHeight = 24 };
                ToolButton.normal.textColor = ToolButton.hover.textColor = ToolButton.active.textColor = ToolButton.focused.textColor = Color.white;
                SectionLabel = new GUIStyle(EditorStyles.miniBoldLabel);
                SectionLabel.normal.textColor = noteColor;
                InfoIcon = new GUIStyle { fixedWidth = 14, fixedHeight = 14, margin = new RectOffset(2, 0, 3, 0) };
            }
        }
    }
}
