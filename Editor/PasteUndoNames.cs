using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;

namespace SobakLab.PrefabOverrideGuard
{
    // Recognises the Undo group names Unity gives Edit > Duplicate and Edit > Paste: "Paste <name>" and
    // "Paste <n> Objects" (verified on 2022.3 and 6000.3). The editor translates these with its .po files
    // (Editor/Data/Localization/*.po), so the names of every installed language are matched.
    internal static class PasteUndoNames
    {
        static readonly string[] Templates = { "Paste %s", "Paste %d Objects" };
        static Regex names;

        // Built on first use: reading the .po files takes a moment, and most change streams never need it.
        public static bool IsMatch(string undoGroupName) =>
            undoGroupName != null && (names ??= Build(InstalledTemplates())).IsMatch(undoGroupName);

        // Whole-string match: %s is any text, %d is digits, everything else literal. A template with fewer than
        // 2 literal characters (e.g. a translation of just "%s") would match almost any Undo name, so it is dropped.
        internal static Regex Build(IEnumerable<string> templates) => new Regex(
            "^(?:" + string.Join("|", templates.Distinct()
                .Where(t => t.Replace("%s", "").Replace("%d", "").Trim().Length >= 2)
                .Select(t => Regex.Escape(t).Replace("%s", ".*").Replace("%d", "[0-9]+"))) + ")$");

        // English templates plus their translations. Any problem falls back to English.
        static List<string> InstalledTemplates()
        {
            var all = new List<string>(Templates);
            var dir = Path.Combine(EditorApplication.applicationContentsPath, "Localization");
            if (!Directory.Exists(dir)) return all;
            foreach (var file in Directory.GetFiles(dir, "*.po"))
            {
                try
                {
                    var po = ParsePo(File.ReadLines(file));
                    foreach (var t in Templates)
                        if (po.TryGetValue(t, out var translated) && translated.Length > 0) all.Add(translated);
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
            var sb = new StringBuilder(quoted.Length);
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
    }
}
