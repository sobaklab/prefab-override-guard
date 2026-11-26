using System.Collections.Generic;
using UnityEditor;

namespace SobakLab.PrefabOverrideGuard
{
    internal enum UiLanguage { Auto, English, Japanese, Korean, ChineseSimplified, ChineseTraditional }

    // UI strings for the settings window and its dialogs. Console logs stay English on purpose (searchable bug reports).
    internal static partial class L
    {
        const string PrefKey = "SobakLab.PrefabOverrideGuard.Language"; // Per user: the language is personal, Settings.json is shared.
        internal const string EditorLocaleKey = "Editor.kEditorLocale"; // Where the editor stores its own UI language.

        // Column order: English, Japanese, Korean, Simplified Chinese, Traditional Chinese (the editor's own order).
        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            ["Subtitle"] = new[] {
                "Keeps prefab instances free of automatic overrides.",
                "プレハブインスタンスにオーバーライドが自動で付かないようにします。",
                "프리팹 인스턴스에 오버라이드가 자동으로 생기지 않게 합니다.",
                "防止预制体实例自动产生覆盖。",
                "防止預製物件實例自動產生覆寫。" },
            ["Active"] = new[] { "Active", "有効", "사용 중", "已启用", "已啟用" },
            ["Disabled"] = new[] { "Disabled", "無効", "꺼짐", "已停用", "已停用" },
            ["Language"] = new[] { "Language", "言語", "언어", "语言", "語言" },
            ["Auto"] = new[] { "Auto (Editor)", "自動 (エディター設定)", "자동 (에디터 설정)", "自动 (跟随编辑器)", "自動 (跟隨編輯器)" },

            ["General"] = new[] { "General", "全般", "일반", "常规", "一般" },
            ["Enabled"] = new[] { "Enabled", "有効にする", "기능 사용", "启用", "啟用" },
            ["EnabledDesc"] = new[] {
                "Turns automatic cleanup on placement on or off for the whole project.",
                "配置時の自動クリーンアップをプロジェクト全体で切り替えます。",
                "배치할 때 오버라이드를 자동으로 정리하는 기능을 프로젝트 전체에서 켜거나 끕니다.",
                "为整个项目开启或关闭放置时的自动清理。",
                "為整個專案開啟或關閉放置時的自動清理。" },
            ["SharedNote"] = new[] {
                "Settings are stored in ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json. Commit that file to share them with your team.",
                "設定は ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json に保存されます。チームと共有するにはこのファイルをコミットしてください。",
                "설정은 ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json에 저장됩니다. 팀과 공유하려면 이 파일을 커밋하세요.",
                "设置保存在 ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json。提交该文件即可与团队共享。",
                "設定儲存在 ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json。提交該檔案即可與團隊共享。" },

            ["Sources"] = new[] { "Placement Sources", "検出する操作", "감지할 동작", "检测的操作", "偵測的操作" },
            ["SourcesDesc"] = new[] {
                "Choose which actions clean up the placed instance. Overrides equal to the prefab, such as the name Unity records, are removed as well.",
                "どの操作で配置したときにクリーンアップするかを選びます。Unity が記録する名前のように、プレハブと同じ値のオーバーライドも削除します。",
                "어떤 동작으로 배치했을 때 정리할지 고릅니다. Unity가 기록하는 이름처럼 프리팹과 같은 값의 오버라이드도 함께 지웁니다.",
                "选择哪些操作在放置后进行清理。Unity 记录的名称等与预制体相同的覆盖也会一并移除。",
                "選擇哪些操作在放置後進行清理。Unity 記錄的名稱等與預製物件相同的覆寫也會一併移除。" },
            ["Drag"] = new[] { "Drag from Project window", "Project ウィンドウからドラッグ", "Project 창에서 드래그", "从 Project 窗口拖入", "從 Project 視窗拖入" },
            ["DragDesc"] = new[] {
                "Removes all root Transform overrides. The instance lands at the prefab's own position.",
                "ルートの Transform オーバーライドをすべて削除します。インスタンスはプレハブ本来の位置に置かれます。",
                "루트 Transform 오버라이드를 모두 지웁니다. 인스턴스는 프리팹 원본의 위치에 놓입니다.",
                "移除所有根 Transform 覆盖，实例会放在预制体自身的位置。",
                "移除所有根 Transform 覆寫，實例會放在預製物件自身的位置。" },
            ["Script"] = new[] { "Instantiated by script", "スクリプトで生成", "스크립트로 생성", "脚本实例化", "腳本實例化" },
            ["ScriptDesc"] = new[] {
                "Keeps values the script changed; removes only overrides equal to the prefab.",
                "スクリプトが変更した値は残し、プレハブと同じ値のオーバーライドだけを削除します。",
                "스크립트가 바꾼 값은 유지하고, 프리팹과 같은 값의 오버라이드만 지웁니다.",
                "保留脚本修改的值，只移除与预制体相同的覆盖。",
                "保留腳本修改的值，只移除與預製物件相同的覆寫。" },
            ["ScriptInfo"] = new[] {
                "Only Undo-registered creations are detected (scripts whose result Ctrl+Z can remove).",
                "Undo に登録された生成のみ検出します (Ctrl+Z で取り消せるスクリプト)。",
                "Undo에 등록된 생성만 감지합니다. (Ctrl+Z로 취소할 수 있게 만든 스크립트)",
                "仅检测已注册 Undo 的创建 (可用 Ctrl+Z 撤销的脚本)。",
                "僅偵測已註冊 Undo 的建立 (可用 Ctrl+Z 復原的腳本)。" },
            ["Duplicate"] = new[] { "Duplicate / Paste", "複製 / 貼り付け", "복제 / 붙여넣기", "复制 / 粘贴", "複製 / 貼上" },
            ["DuplicateDesc"] = new[] {
                "Removes only overrides equal to the source prefab. Copies keep any values you changed on purpose.",
                "元のプレハブと同じ値のオーバーライドだけを削除します。意図的に変更した値はコピーにも残ります。",
                "원본 프리팹과 같은 값의 오버라이드만 지웁니다. 일부러 바꾼 값은 복사본에도 남습니다.",
                "只移除与源预制体相同的覆盖，副本会保留你有意修改的值。",
                "只移除與來源預製物件相同的覆寫，副本會保留你刻意修改的值。" },
            ["KeepNames"] = new[] { "Don't number names", "名前に番号を付けない", "이름에 번호 붙이지 않기", "名称不添加编号", "名稱不加編號" },
            ["KeepNamesDesc"] = new[] {
                "Dragged instances keep the prefab's name and Duplicate / Paste copies keep the original object's name, without a number such as \"(1)\".",
                "ドラッグで配置したインスタンスはプレハブ名のまま、複製 / 貼り付けのコピーは元のオブジェクト名のままにし、\"(1)\" などの番号を付けません。",
                "드래그로 배치한 인스턴스는 프리팹 이름을, 복제 / 붙여넣기한 복사본은 원래 오브젝트 이름을 그대로 쓰고 \"(1)\" 같은 번호를 붙이지 않습니다.",
                "拖入的实例沿用预制体名称，复制 / 粘贴的副本沿用原对象名称，不添加 \"(1)\" 之类的编号。",
                "拖入的實例沿用預製物件名稱，複製 / 貼上的副本沿用原物件名稱，不加 \"(1)\" 之類的編號。" },
            ["KeepNamesInfo"] = new[] {
                "Objects with the same name under one parent are harder to tell apart, and Transform.Find returns only the first one.",
                "同じ親の下に同名のオブジェクトが並ぶと見分けにくく、Transform.Find は最初の 1 つしか返しません。",
                "같은 부모 아래에 이름이 같은 오브젝트가 생기면 구분하기 어렵고, Transform.Find는 첫 번째 것만 찾습니다.",
                "同一父级下出现同名对象时不易区分，且 Transform.Find 只会返回第一个。",
                "同一父物件下出現同名物件時不易區分，且 Transform.Find 只會回傳第一個。" },
            ["Reparent"] = new[] { "Reparent", "親の変更", "부모 변경", "更改父级", "變更父物件" },
            ["ReparentDesc"] = new[] {
                "Reverts all root Transform overrides when a prefab instance is moved under a new parent. The instance snaps to the prefab's local values, so its world position changes and intentional overrides are lost.",
                "プレハブインスタンスを別の親の下へ移すと、ルートの Transform オーバーライドをすべて元に戻します。プレハブのローカル値に戻るため、ワールド位置が変わり、意図したオーバーライドも失われます。",
                "프리팹 인스턴스를 다른 부모 아래로 옮기면 루트 Transform 오버라이드를 모두 되돌립니다. 인스턴스가 프리팹의 로컬 값으로 돌아가므로 월드 위치가 바뀌고, 의도한 오버라이드도 사라집니다.",
                "将预制体实例移到新的父级下时，还原所有根 Transform 覆盖。实例会恢复为预制体的本地值，因此世界位置会改变，有意设置的覆盖也会丢失。",
                "將預製物件實例移到新的父物件下時，還原所有根 Transform 覆寫。實例會恢復為預製物件的本地值，因此世界位置會改變，刻意設定的覆寫也會遺失。" },

            ["Tools"] = new[] { "Tools", "ツール", "도구", "工具", "工具" },
            ["Cleanup"] = new[] { "Cleanup", "クリーンアップ", "정리", "清理", "清理" },
            ["CleanupDesc"] = new[] {
                "Reverts overrides whose values equal the source prefab, in every scene and prefab under Assets/.",
                "Assets/ 以下のすべてのシーンとプレハブで、元のプレハブと同じ値のオーバーライドを元に戻します。",
                "Assets/ 아래의 모든 씬과 프리팹에서, 값이 원본 프리팹과 같은 오버라이드를 되돌립니다.",
                "在 Assets/ 下的所有场景和预制体中，还原与源预制体数值相同的覆盖。",
                "在 Assets/ 下的所有場景和預製物件中，還原與來源預製物件數值相同的覆寫。" },
            ["UseTolerance"] = new[] { "Treat tiny float differences as equal", "ごくわずかな浮動小数点の差を同じ値とみなす", "아주 작은 실수 차이는 같은 값으로 보기", "将极小的浮点差异视为相等", "將極小的浮點差異視為相等" },
            ["Tolerance"] = new[] { "Tolerance", "許容誤差", "허용 오차", "容差", "容差" },
            ["PlayModeHint"] = new[] {
                "Cleanup is not available in Play Mode.",
                "プレイモード中はクリーンアップできません。",
                "플레이 모드에서는 정리할 수 없습니다.",
                "播放模式下无法清理。",
                "播放模式下無法清理。" },

            ["CleanupTitle"] = new[] { "Clean Up Redundant Overrides", "不要なオーバーライドのクリーンアップ", "불필요한 오버라이드 정리", "清理多余的覆盖", "清理多餘的覆寫" },
            ["ConfirmBody"] = new[] {
                "{0} redundant overrides in {1} files will be reverted. Only overrides whose values equal the source prefab are affected. Overrides intentionally set to the same value as the source are also reverted. Closed scenes cannot be undone, so make sure your work is committed to version control.",
                "{1} 個のファイルで不要なオーバーライド {0} 個を元に戻します。対象は元のプレハブと同じ値のオーバーライドだけです。元と同じ値を意図的に設定したオーバーライドも元に戻ります。閉じているシーンは Undo できないため、作業をバージョン管理にコミットしてから実行してください。",
                "파일 {1}개에서 불필요한 오버라이드 {0}개를 되돌립니다. 값이 원본 프리팹과 같은 오버라이드만 대상입니다. 원본과 같은 값으로 일부러 설정한 오버라이드도 되돌립니다. 열려 있지 않은 씬은 Undo로 되돌릴 수 없으니, 작업을 버전 관리에 커밋했는지 확인하세요.",
                "将还原 {1} 个文件中的 {0} 个多余覆盖。仅影响与源预制体数值相同的覆盖。有意设置为与源相同数值的覆盖也会被还原。未打开的场景无法撤销，请确认已将工作提交到版本控制。",
                "將還原 {1} 個檔案中的 {0} 個多餘覆寫。僅影響與來源預製物件數值相同的覆寫。刻意設定為與來源相同數值的覆寫也會被還原。未開啟的場景無法復原，請確認已將工作提交到版本控制。" },
            ["ConfirmTolerance"] = new[] {
                " Values within a tolerance of {0} count as equal.",
                " 差が {0} 以下の値は同じ値とみなします。",
                " 차이가 {0} 이하인 값은 같은 값으로 봅니다.",
                " 差值在 {0} 以内的数值视为相等。",
                " 差值在 {0} 以內的數值視為相等。" },
            ["ConfirmExact"] = new[] {
                " Values must be an exact match.",
                " 値が完全に一致する必要があります。",
                " 값이 정확히 같아야 합니다.",
                " 数值必须完全一致。",
                " 數值必須完全一致。" },
            ["ConfirmNotEditable"] = new[] {
                " {0} of these files are not editable (read-only or locked by version control); they will be checked out if possible, and skipped if they stay read-only.",
                " このうち {0} 個のファイルは編集できません (読み取り専用、またはバージョン管理でロック中)。可能ならチェックアウトし、読み取り専用のままならスキップします。",
                " 이 중 {0}개 파일은 수정할 수 없습니다(읽기 전용이거나 버전 관리에서 잠김). 가능하면 체크아웃하고, 계속 읽기 전용이면 건너뜁니다.",
                " 其中 {0} 个文件不可编辑 (只读或被版本控制锁定)。会尽量签出，仍为只读的文件将被跳过。",
                " 其中 {0} 個檔案無法編輯 (唯讀或被版本控制鎖定)。會盡量簽出，仍為唯讀的檔案將被略過。" },
            ["CleanUpButton"] = new[] { "Clean Up", "クリーンアップ", "정리", "清理", "清理" },
            ["Cancel"] = new[] { "Cancel", "キャンセル", "취소", "取消", "取消" },
            ["OK"] = new[] { "OK", "OK", "확인", "确定", "確定" },
            ["NothingFound"] = new[] {
                "No redundant overrides were found.",
                "不要なオーバーライドは見つかりませんでした。",
                "정리할 불필요한 오버라이드가 없습니다.",
                "未发现多余的覆盖。",
                "未發現多餘的覆寫。" },
            ["Unsaved"] = new[] {
                "Save open scenes and prefabs before cleaning up.",
                "クリーンアップの前に、開いているシーンとプレハブを保存してください。",
                "정리하기 전에 열려 있는 씬과 프리팹을 저장하세요.",
                "清理前请先保存已打开的场景和预制体。",
                "清理前請先儲存已開啟的場景和預製物件。" },
            ["PlayMode"] = new[] {
                "Exit Play Mode before cleaning up.",
                "クリーンアップの前にプレイモードを終了してください。",
                "정리하기 전에 플레이 모드를 종료하세요.",
                "清理前请先退出播放模式。",
                "清理前請先退出播放模式。" },

            ["Docs"] = new[] { "Documentation", "ドキュメント", "문서", "文档", "說明文件" },
            ["Issue"] = new[] { "Report an Issue", "不具合を報告", "문제 신고", "报告问题", "回報問題" },
            ["Reset"] = new[] { "Reset to Defaults", "デフォルトに戻す", "기본값으로 초기화", "恢复默认值", "還原預設值" },
            ["ResetConfirm"] = new[] {
                "Reset all Prefab Override Guard settings to their defaults? This changes the shared Settings.json.",
                "Prefab Override Guard のすべての設定をデフォルトに戻しますか? 共有の Settings.json が変更されます。",
                "Prefab Override Guard의 모든 설정을 기본값으로 되돌릴까요? 팀이 공유하는 Settings.json이 바뀝니다.",
                "要将 Prefab Override Guard 的所有设置恢复为默认值吗? 这会修改共享的 Settings.json。",
                "要將 Prefab Override Guard 的所有設定還原為預設值嗎? 這會修改共享的 Settings.json。" },
        };

        internal static readonly string[] LanguageNames = { null, "English", "日本語", "한국어", "简体中文", "繁體中文" };

        static UiLanguage? chosen;

        internal static UiLanguage Chosen
        {
            get => chosen ??= (UiLanguage)EditorPrefs.GetInt(PrefKey, (int)UiLanguage.Auto);
            set { chosen = value; EditorPrefs.SetInt(PrefKey, (int)value); }
        }

        internal static UiLanguage Effective
        {
            get
            {
                var lang = Chosen;
                SelectLanguage(ref lang);
                return lang == UiLanguage.Auto ? FromEditorLocale(EditorLocale()) : lang;
            }
        }

        static partial void SelectLanguage(ref UiLanguage language);

        static string editorLocale;
        static double editorLocaleReadAt = double.MinValue;

        static string EditorLocale()
        {
            var now = EditorApplication.timeSinceStartup;
            if (editorLocale == null || now - editorLocaleReadAt > 1.0)
            {
                editorLocale = EditorPrefs.GetString(EditorLocaleKey, "");
                editorLocaleReadAt = now;
            }
            return editorLocale;
        }

        // The editor stores its language as a SystemLanguage name; anything unknown falls back to English.
        internal static UiLanguage FromEditorLocale(string locale)
        {
            switch ((locale ?? "").Trim().Replace(" ", "").ToLowerInvariant())
            {
                case "korean": return UiLanguage.Korean;
                case "japanese": return UiLanguage.Japanese;
                case "chinese":
                case "chinesesimplified": return UiLanguage.ChineseSimplified;
                case "chinesetraditional": return UiLanguage.ChineseTraditional;
                default: return UiLanguage.English;
            }
        }

        internal static IEnumerable<string> Keys => Table.Keys;

        internal static string Get(string key, UiLanguage lang)
        {
            if (!Table.TryGetValue(key, out var row)) return key;
            var i = lang == UiLanguage.Auto ? 0 : (int)lang - 1;
            return i >= 0 && i < row.Length && !string.IsNullOrEmpty(row[i]) ? row[i] : row[0];
        }

        internal static string T(string key) => Get(key, Effective);
    }
}
