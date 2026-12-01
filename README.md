<div align="center">

**English** · [简体中文](Documentation~/readme/README_zh.md) · [繁體中文](Documentation~/readme/README_zh-TW.md) · [日本語](Documentation~/readme/README_ja.md) · [한국어](Documentation~/readme/README_ko.md) · [Türkçe](Documentation~/readme/README_tr.md) · [Русский](Documentation~/readme/README_ru.md) · [Tiếng Việt](Documentation~/readme/README_vi.md) · [ไทย](Documentation~/readme/README_th.md) · [Deutsch](Documentation~/readme/README_de.md) · [Español](Documentation~/readme/README_es.md) · [Français](Documentation~/readme/README_fr.md) · [Українська](Documentation~/readme/README_uk.md) · [Polski](Documentation~/readme/README_pl.md) · [Português (Brasil)](Documentation~/readme/README_pt-BR.md) · [العربية](Documentation~/readme/README_ar.md) · [فارسی](Documentation~/readme/README_fa.md) · [Bahasa Indonesia](Documentation~/readme/README_id.md) · [Italiano](Documentation~/readme/README_it.md) · [Ελληνικά](Documentation~/readme/README_el.md) · [മലയാളം](Documentation~/readme/README_ml.md) · [Urdu (Roman)](Documentation~/readme/README_ur-Latn.md) · [Română](Documentation~/readme/README_ro.md) · [Български](Documentation~/readme/README_bg.md)

<img src="Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard icon">

# Prefab Override Guard

### Stop Unity from overriding your prefab instances the moment you place them.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Quick start](#quick-start) · [Features](#features) · [Settings](#settings) · [Cleanup](#cleanup) · [FAQ](#faq)

</div>

---

When you drop a prefab into a scene or into another prefab, Unity silently records the instance's root position, rotation and name as **overrides**. From then on, editing that prefab no longer moves or renames the instance: you have to find it and press **Revert** by hand, and any instance you miss becomes a bug.

Prefab Override Guard removes those automatic overrides as soon as an instance is placed, so instances keep following their prefab. If you really want an instance to differ, change it yourself and that override stays. It also has a one-click cleanup for the redundant overrides already sitting in your project.

## Before / After

<table>
  <tr>
    <th>Before: Unity's default</th>
    <th>After: with Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="Documentation~/assets/before.gif" width="288" alt="Before: the placed instance gets Position overrides"></td>
    <td><img src="Documentation~/assets/after.gif" width="288" alt="After: the placed instance keeps the prefab's values"></td>
  </tr>
</table>

## Quick start

1. In Unity, open **Window > Package Manager**, click **+** and choose **Add package from git URL...**.
2. Paste the URL and click **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. That's it: the guard is on by default. Drag a prefab into a scene or a prefab and its root Transform has no overrides.
4. Optional: open **Tools > Prefab Override Guard > Settings** to change what is handled, and run **Clean Up Redundant Overrides** once to tidy up an existing project.

Requires Unity 2022.3 or later. Editor only; nothing is added to your builds.

### Install with an AI agent

Using Claude Code, Codex, Cursor or another coding agent? Paste this into it:

```text
Add the Unity package Prefab Override Guard to this project.
In Packages/manifest.json, add this entry to "dependencies":
"com.sobaklab.prefab-override-guard": "https://github.com/sobaklab/prefab-override-guard.git"
Settings are in ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json
(keys: Enabled, Drag, Script, DuplicatePaste, Reparent, NoNameNumbers, UseTolerance, Tolerance).
The open editor reloads that file automatically when it changes.
For automation without dialogs, use the menu items under Tools > Prefab Override Guard
(Enable Guard, Disable Guard, Count Redundant Overrides, Clean Up Redundant Overrides (No Dialog))
or call SobakLab.PrefabOverrideGuard.PrefabOverrideGuardCommands.SetEnabled(bool) and
CleanUpRedundantOverrides(bool apply) from editor code.
```

## Features

- **Placement guard.** When a prefab instance is placed, Unity records its root Transform/RectTransform and its root name. The guard reverts them right away, together with any other override on the placed instance whose value equals the prefab. Handled actions:
  - **Drag from Project window** (on by default): all root Transform overrides are reverted, including drops into the Scene view. The instance is placed at the prefab's position, not at the mouse position.
  - **Instantiated by script** (on by default): only overrides equal to the prefab are reverted, so values the script set on purpose are kept.
  - **Duplicate / Paste** (off by default): only overrides equal to the prefab are reverted; intentional overrides on the copy are kept.
  - **Reparent** (off by default): all root Transform overrides are reverted when an instance is moved under a new parent. Reordering it under the same parent is not a reparent.
- **Don't number names** (off by default). Unity adds a number such as "(1)" when you drop a prefab next to an object with the same name, and when you duplicate or paste. With this option a dropped instance keeps the prefab's name and a copy keeps the original object's name, with no name override when that name equals the prefab's.
- **One Undo step.** The revert is part of the placement's Undo step, so one Ctrl+Z undoes both. Undo and Redo themselves never trigger the guard.
- **Scenes and Prefab Mode.** Works in both, at any nesting depth.
- **Cleanup.** One command removes redundant overrides (values equal to the prefab) from every scene and prefab under `Assets/`, with a dry-run count and a confirmation first.
- **Team-friendly.** Settings live in one JSON file under `ProjectSettings/` that you can commit.
- **Localized UI.** The settings window is available in English, Japanese, Korean, Simplified Chinese and Traditional Chinese, and follows the editor's language by default.

## How it works

- The guard listens to Unity's `ObjectChangeEvents` for created and re-parented objects, and to drag-and-drop on the Hierarchy and the Scene view, to tell how an instance was placed.
- It then edits the instance's property modification list with `PrefabUtility.SetPropertyModifications`, removing the records Unity added. Nothing you see changes except for values the action itself was meant to revert.
- Duplicate / Paste is recognised by Unity's Undo group name. Localized editors are supported by reading the translated names from the editor's own `.po` files.
- Root Transform properties that are reverted whatever their value (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, plus `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` and `m_Pivot` on a RectTransform. Every other property is only reverted when its value equals the prefab.
- Nested prefab instances inside the placed prefab are not touched; their overrides belong to that prefab asset.

## Settings

Open **Tools > Prefab Override Guard > Settings**. Changes are saved immediately.

| Setting | Default | Description |
|---------|---------|-------------|
| Enabled | On | Turns the placement guard on or off. When off, nothing is handled. |
| Drag from Project window | On | Revert all root Transform overrides on instances dragged from the Project window into the Hierarchy or Scene view. |
| Instantiated by script | On | Revert overrides equal to the prefab on instances created by scripts. Only creations registered with `Undo.RegisterCreatedObjectUndo` (so Ctrl+Z can remove them) are detected. |
| Duplicate / Paste | Off | Revert overrides equal to the prefab on instances created with Duplicate (Ctrl+D) or Copy and Paste. |
| Don't number names | Off | Dragged instances keep the prefab's name and Duplicate / Paste copies keep the original object's name, without a number such as "(1)". Objects with the same name under one parent are harder to tell apart, and `Transform.Find` returns only the first one. |
| Reparent | Off | Revert all root Transform overrides when an instance is moved under a new parent. The instance snaps to the prefab's local values, so its world position changes and intentional overrides are lost. |
| Treat tiny float differences as equal | On | When comparing with the prefab, values that differ by no more than the tolerance count as equal. |
| Tolerance | 0.0001 | The largest difference treated as equal, from 0 to 0.01. |

Settings are stored in `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Commit this file** to share the settings with your team. It works both ways: if one person turns the guard off and commits the file, it is off for everyone. Changes to the file on disk (for example after a pull) are picked up automatically. If the file is read-only or locked, Unity tries to check it out; otherwise a warning is written to the Console and the change is not saved.

The **Language** menu at the top of the window is a personal preference stored in `EditorPrefs`, not shared with the team. **Auto (Editor)** follows the Unity Editor's language and falls back to English. Console messages are always in English.

## Cleanup

Click **Clean Up Redundant Overrides** in the settings window.

1. It does not run in Play Mode. Unsaved scenes and prefabs must be saved first; if anything is still unsaved, the cleanup stops and tells you.
2. Every prefab and scene under `Assets/` is scanned without changing anything, and the redundant overrides are counted. You can cancel the scan.
3. A confirmation dialog shows how many overrides and files will change, the tolerance in use, and how many files are not editable. Closed scenes cannot be undone, so commit your work first.
4. After you confirm, files that are not editable are checked out if possible; files that stay read-only are skipped, never written. The other files are cleaned and saved, with a progress bar you can cancel.
5. The scenes you had open are restored and a summary is written to the Console.

**Reverted:** overrides on any object and component of a prefab instance (in scenes and prefab assets, at any nesting depth, including Prefab Variant roots) whose value equals the source prefab, or differs by no more than the tolerance. The rotation hint `m_LocalEulerAnglesHint` is reverted together with the rotation of the same object.

**Not reverted:** overrides whose value differs from the prefab; records for properties the prefab no longer has; `[SerializeReference]` data; added or removed components and GameObjects; assets under `Packages/`; files that could not be checked out.

## FAQ

<details>
<summary><b>Why does Unity create these overrides at all?</b></summary>

Unity treats the root position, rotation and name of every prefab instance as "default overrides": they are always stored on the instance, even when they equal the prefab, and they are hidden from the Overrides menu. That is why changing the prefab later does not move or rename instances that were placed earlier.
</details>

<details>
<summary><b>Will it remove overrides I made on purpose?</b></summary>

Not on placement, except with the opt-in **Reparent** source, which reverts all root Transform overrides. Overrides you make after placing an instance are kept. The cleanup removes only overrides whose value equals the prefab; an override you deliberately set to the same value as the prefab cannot be told apart from an accidental one, so it is removed too.
</details>

<details>
<summary><b>Why is there still one record on instances inside a prefab?</b></summary>

Inside a prefab asset, Unity rewrites every default override of a nested instance (or variant root) that is saved with no overrides at all. To prevent that, one record is kept: the x component of the root's rotation hint (`m_LocalEulerAnglesHint.x`), set to the prefab's own value. It is an editor-only display value, it is hidden from the Overrides menu, and nothing is shown in bold. The rotation still follows the prefab. In scenes no record is kept.
</details>

<details>
<summary><b>Does it work with instances created by my editor tools?</b></summary>

Yes, if the tool registers the new object with `Undo.RegisterCreatedObjectUndo`, which most tools do so that Ctrl+Z works. Objects created without Undo registration are not reported by Unity, so the guard cannot see them.
</details>

<details>
<summary><b>Does it affect my builds or Play Mode?</b></summary>

No. Everything is in an editor-only assembly. Nothing is added to builds, and the cleanup refuses to run in Play Mode.
</details>

<details>
<summary><b>How do I share or turn off the guard for my team?</b></summary>

Commit `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Everyone who pulls it gets the same settings, including **Enabled**.
</details>

## Limitations

- Script-created instances are detected only when registered with `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste is detected from Unity's Undo group names. If a Unity version renames them, copies are handled as script-created instances; a tool whose Undo group is named like "Paste ..." is handled as Duplicate / Paste.
- If a script calls `Undo.IncrementCurrentGroup` between `Undo.RegisterCreatedObjectUndo` and the end of the frame, the placement and the revert become separate Undo steps.
- Prefab instances placed under a newly created parent that is not itself a prefab instance (for example a script that creates an empty GameObject and fills it in one step) are not processed.
- Inside a prefab asset, an instance that would otherwise have no overrides keeps one rotation hint record (see the FAQ). If the prefab's rotation changes later, the Inspector may show the same rotation with different but equivalent angles.
- Don't number names finds a copy's original by prefab and by name without Unity's number: right before the copy first (where Duplicate puts it), then in the last selection, then among the copy's siblings. If none is found, the copy gets its name without the number.
- The cleanup re-saves each changed prefab and scene as a whole, so version control diffs can include unrelated reserialization by Unity.

## Contributing

Bug reports and pull requests are welcome in [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## License

[MIT](LICENSE). Copyright (c) 2026 Sobak Lab.
