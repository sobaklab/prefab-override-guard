# Changelog

## [Unreleased]

- Dialog-free commands for automation and AI agents: menu items under `Tools/Prefab Override Guard/` (Enable Guard, Disable Guard, Count Redundant Overrides, Clean Up Redundant Overrides (No Dialog)) and the public `PrefabOverrideGuardCommands` class.
- The settings window moved to `Tools/Prefab Override Guard/Settings`.
- README: "Install with an AI agent" section with a prompt to paste into a coding agent.

## [0.1.0] - 2026-11-25

- Reverts root Transform/RectTransform overrides when a prefab instance is placed by dragging from the Project window (all values) or created by an Undo-registered script (values equal to the prefab only).
- Optional handling for Duplicate / Paste (values equal to the prefab only) and Reparent (all values). Both are off by default.
- Reordering an instance under the same parent is not treated as a reparent.
- The revert keeps the name of the placement's Undo step in the Edit menu.
- Cleanup command that removes redundant root Transform overrides from every prefab and scene under `Assets/`, with a cancelable dry-run count, confirmation (showing the tolerance and the number of files that are not editable), progress bar and console summary. It does not run in Play Mode or while scenes or prefabs have unsaved changes, and tells you why in a dialog.
- Cleanup scans read-only and version-control-locked files, tries to check them out after you confirm, and skips and reports any that stay read-only. They are never written.
- Settings window under `Tools/Prefab Override Guard`, stored in `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Changes to the file on disk are picked up automatically; a read-only settings file is reported with a warning instead of an error. Tolerance is limited to 0 to 0.01.
- The root name Unity records on every placement is reverted too, and any other override on the placed instance that equals the prefab is removed.
- Don't number names option (off by default): dropped instances keep the prefab's name and Duplicate / Paste copies keep the original object's name instead of "(1)".
- Cleanup covers every override whose value equals the prefab, on any object and component, not only root Transforms.
- Inside prefab assets one hidden record per instance (the root's rotation hint x) is kept, because Unity rewrites all default overrides of an instance saved with none.
- Redesigned settings window with a header, status badge, grouped sections, descriptions for every option, documentation links and Reset to Defaults.
- The settings window and dialogs can be shown in English, Japanese, Korean, Simplified Chinese or Traditional Chinese. Auto follows the Unity Editor's language and falls back to English.
- README with a before/after demo, quick start and FAQ, translated into 23 languages.
