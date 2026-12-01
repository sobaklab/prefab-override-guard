<div align="center">

[English](../../README.md) · **简体中文** · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard 图标">

# Prefab Override Guard

### 别让 Unity 在你放置预制体实例的那一刻就给它加上覆盖。

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[快速开始](#quick-start) · [功能](#features) · [设置](#settings) · [清理](#cleanup) · [常见问题](#faq)

</div>

---

当你把预制体拖进场景或另一个预制体时，Unity 会悄悄把实例根节点的位置、旋转和名称记录为**覆盖（override）**。此后再修改这个预制体，实例就不会跟着移动或改名：你得手动找到它并点击 **Revert**，漏掉的实例就会变成 bug。

Prefab Override Guard 会在实例被放置的瞬间移除这些自动产生的覆盖，让实例继续跟随它的预制体。如果你确实希望某个实例与预制体不同，自己修改即可，这个覆盖会被保留。它还提供一键清理，用来处理项目里已经存在的多余覆盖。

## 之前 / 之后

<table>
  <tr>
    <th>之前：Unity 默认行为</th>
    <th>之后：使用 Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="之前：放置的实例带有 Position 覆盖"></td>
    <td><img src="../assets/after.gif" width="288" alt="之后：放置的实例保持预制体的数值"></td>
  </tr>
</table>

<a id="quick-start"></a>
## 快速开始

1. 在 Unity 中打开 **Window > Package Manager**，点击 **+**，选择 **Add package from git URL...**。
2. 粘贴下面的 URL 并点击 **Add**：

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. 完成：守卫默认已开启。把预制体拖进场景或预制体后，它的根 Transform 不会带有任何覆盖。
4. 可选：打开 **Tools > Prefab Override Guard > Settings** 调整要处理的操作，并运行一次 **清理多余的覆盖 (Clean Up Redundant Overrides)** 来整理现有项目。

需要 Unity 2022.3 或更高版本。仅限 Editor，不会向你的构建中添加任何内容。

<a id="features"></a>
## 功能

- **放置守卫。** 放置预制体实例时，Unity 会记录其根 Transform/RectTransform 和根名称。守卫会立即还原它们，同时还原已放置实例上其他数值与预制体相同的覆盖。处理的操作如下：
  - **从 Project 窗口拖入 (Drag from Project window)**（默认开启）：还原所有根 Transform 覆盖，包括拖到 Scene 视图中的情况。实例会放在预制体自身的位置，而不是鼠标位置。
  - **脚本实例化 (Instantiated by script)**（默认开启）：只还原与预制体相同的覆盖，因此脚本有意设置的值会保留。
  - **复制 / 粘贴 (Duplicate / Paste)**（默认关闭）：只还原与预制体相同的覆盖；副本上有意设置的覆盖会保留。
  - **更改父级 (Reparent)**（默认关闭）：实例被移到新的父级下时，还原所有根 Transform 覆盖。在同一父级下调整顺序不算更改父级。
- **名称不添加编号 (Don't number names)**（默认关闭）。把预制体拖到同名对象旁边，或者复制、粘贴时，Unity 会添加 "(1)" 这样的编号。启用此选项后，拖入的实例沿用预制体的名称，副本沿用原对象的名称；当该名称与预制体名称相同时，不会产生名称覆盖。
- **一步撤销。** 还原操作属于放置操作的同一个 Undo 步骤，按一次 Ctrl+Z 就能同时撤销两者。Undo 和 Redo 本身不会触发守卫。
- **场景与 Prefab Mode。** 两者都支持，任意嵌套深度均可。
- **清理。** 一条命令即可移除 `Assets/` 下所有场景和预制体中的多余覆盖（数值与预制体相同的覆盖），执行前会先给出试运行的统计数量并要求确认。
- **适合团队。** 设置保存在 `ProjectSettings/` 下的一个 JSON 文件中，可以提交到版本控制。
- **本地化界面。** 设置窗口提供英语、日语、韩语、简体中文和繁体中文，默认跟随编辑器的语言。

<a id="how-it-works"></a>
## 工作原理

- 守卫监听 Unity 的 `ObjectChangeEvents`（针对新建和更改父级的对象），以及 Hierarchy 与 Scene 视图上的拖放操作，以判断实例是如何被放置的。
- 然后它用 `PrefabUtility.SetPropertyModifications` 编辑实例的属性修改列表，移除 Unity 添加的记录。除了该操作本应还原的数值之外，你看到的内容不会有任何变化。
- 复制 / 粘贴通过 Unity 的 Undo 组名称来识别。对于本地化的编辑器，会读取编辑器自带 `.po` 文件中的译名来支持。
- 无论数值如何都会被还原的根 Transform 属性（拖入、更改父级）：`m_LocalPosition`、`m_LocalRotation`、`m_LocalEulerAnglesHint`、`m_LocalScale`，以及 RectTransform 上的 `m_AnchoredPosition`、`m_SizeDelta`、`m_AnchorMin`、`m_AnchorMax` 和 `m_Pivot`。其他属性只有在数值与预制体相同时才会被还原。
- 被放置的预制体内部的嵌套预制体实例不会被改动，它们的覆盖属于那个预制体资源。

<a id="settings"></a>
## 设置

打开 **Tools > Prefab Override Guard > Settings**。更改会立即保存。

| 设置项 | 默认值 | 说明 |
|--------|--------|------|
| 启用 (Enabled) | 开 | 开启或关闭放置守卫。关闭后不处理任何内容。 |
| 从 Project 窗口拖入 (Drag from Project window) | 开 | 对从 Project 窗口拖入 Hierarchy 或 Scene 视图的实例，还原所有根 Transform 覆盖。 |
| 脚本实例化 (Instantiated by script) | 开 | 对脚本创建的实例，还原与预制体相同的覆盖。只有通过 `Undo.RegisterCreatedObjectUndo` 注册的创建操作（这样 Ctrl+Z 才能移除它们）才会被检测到。 |
| 复制 / 粘贴 (Duplicate / Paste) | 关 | 对通过 Duplicate (Ctrl+D) 或 Copy 与 Paste 创建的实例，还原与预制体相同的覆盖。 |
| 名称不添加编号 (Don't number names) | 关 | 拖入的实例沿用预制体名称，复制 / 粘贴的副本沿用原对象名称，不添加 "(1)" 之类的编号。同一父级下的同名对象更难区分，而且 `Transform.Find` 只会返回第一个。 |
| 更改父级 (Reparent) | 关 | 实例被移到新的父级下时，还原所有根 Transform 覆盖。实例会恢复为预制体的本地值，因此世界位置会改变，有意设置的覆盖也会丢失。 |
| 将极小的浮点差异视为相等 (Treat tiny float differences as equal) | 开 | 与预制体比较时，差值不超过容差的数值视为相等。 |
| 容差 (Tolerance) | 0.0001 | 被视为相等的最大差值，范围为 0 到 0.01。 |

设置保存在 `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`。**请提交这个文件**，以便与团队共享设置。共享是双向的：如果某个人关闭了守卫并提交了该文件，那么所有人都会关闭。磁盘上该文件的变化（例如拉取之后）会被自动读取。如果文件是只读或被锁定的，Unity 会尝试签出；否则会在 Console 中输出警告，且更改不会被保存。

窗口顶部的 **语言 (Language)** 菜单是保存在 `EditorPrefs` 中的个人偏好，不会与团队共享。**自动 (跟随编辑器) (Auto (Editor))** 会跟随 Unity Editor 的语言，找不到时回退到英语。Console 消息始终为英语。

<a id="cleanup"></a>
## 清理

在设置窗口中点击 **清理多余的覆盖 (Clean Up Redundant Overrides)**。

1. 它不会在 Play Mode 下运行。未保存的场景和预制体必须先保存；如果还有任何未保存的内容，清理会停止并提示你。
2. 先扫描 `Assets/` 下的每个预制体和场景（不做任何更改），并统计多余的覆盖数量。你可以取消扫描。
3. 确认对话框会显示将被更改的覆盖和文件数量、所使用的容差，以及有多少文件不可编辑。未打开的场景无法撤销，所以请先提交你的工作。
4. 确认之后，对不可编辑的文件会尽量签出；仍为只读的文件会被跳过，绝不写入。其余文件会被清理并保存，同时显示可取消的进度条。
5. 你之前打开的场景会被恢复，并在 Console 中输出一份摘要。

**会还原的：** 预制体实例上任何对象和组件的覆盖（场景和预制体资源中，任意嵌套深度，包括 Prefab Variant 的根），只要其数值与源预制体相同，或差值不超过容差。旋转提示 `m_LocalEulerAnglesHint` 会与同一对象的旋转一起还原。

**不会还原的：** 数值与预制体不同的覆盖；预制体已不再拥有的属性所对应的记录；`[SerializeReference]` 数据；添加或移除的组件和 GameObject；`Packages/` 下的资源；无法签出的文件。

<a id="faq"></a>
## 常见问题

<details>
<summary><b>Unity 为什么要创建这些覆盖？</b></summary>

Unity 把每个预制体实例的根位置、旋转和名称视为“默认覆盖”：即使它们与预制体相同，也始终保存在实例上，并且不会显示在 Overrides 菜单中。这就是为什么之后修改预制体，不会移动先前放置的实例，也不会给它们改名。
</details>

<details>
<summary><b>它会移除我有意设置的覆盖吗？</b></summary>

放置时不会，唯一的例外是需要主动启用的 **更改父级 (Reparent)** 来源，它会还原所有根 Transform 覆盖。放置实例之后你自己做的覆盖会被保留。清理只会移除数值与预制体相同的覆盖；你有意设置为与预制体相同数值的覆盖，无法与意外产生的覆盖区分开，所以也会被移除。
</details>

<details>
<summary><b>为什么预制体内部的实例上仍然保留一条记录？</b></summary>

在预制体资源内部，如果嵌套实例（或变体根）保存时完全没有覆盖，Unity 会重写它的每一个默认覆盖。为了避免这种情况，会保留一条记录：根旋转提示的 x 分量（`m_LocalEulerAnglesHint.x`），其值设为预制体自身的值。它只是编辑器内的显示值，不会显示在 Overrides 菜单中，也不会以粗体显示。旋转仍然跟随预制体。在场景中则不会保留任何记录。
</details>

<details>
<summary><b>它能用于我的编辑器工具创建的实例吗？</b></summary>

可以，前提是工具用 `Undo.RegisterCreatedObjectUndo` 注册了新对象，大多数工具为了让 Ctrl+Z 生效都会这样做。没有注册 Undo 就创建的对象不会被 Unity 报告，所以守卫看不到它们。
</details>

<details>
<summary><b>它会影响我的构建或 Play Mode 吗？</b></summary>

不会。所有内容都在仅限 Editor 的程序集中，不会向构建添加任何东西，清理在 Play Mode 下也会拒绝运行。
</details>

<details>
<summary><b>如何与团队共享守卫的设置，或为团队关闭它？</b></summary>

提交 `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`。所有拉取它的人都会得到相同的设置，包括 **启用 (Enabled)**。
</details>

## 限制

- 脚本创建的实例只有在通过 `Undo.RegisterCreatedObjectUndo` 注册时才会被检测到。
- 复制 / 粘贴 (Duplicate / Paste) 是根据 Unity 的 Undo 组名称检测的。如果某个 Unity 版本重命名了它们，副本会被当作脚本创建的实例处理；Undo 组名称类似 "Paste ..." 的工具会被当作复制 / 粘贴处理。
- 如果脚本在 `Undo.RegisterCreatedObjectUndo` 与该帧结束之间调用了 `Undo.IncrementCurrentGroup`，放置和还原会变成两个独立的 Undo 步骤。
- 放在新建的、本身不是预制体实例的父级之下的预制体实例（例如脚本创建一个空 GameObject 并一次性填充内容）不会被处理。
- 在预制体资源内部，本来不带任何覆盖的实例会保留一条旋转提示记录（见常见问题）。如果之后预制体的旋转发生变化，Inspector 可能会用不同但等价的角度显示相同的旋转。
- 名称不添加编号 (Don't number names) 会按预制体和去掉 Unity 编号的名称查找副本的原对象：先找副本正前方的对象（Duplicate 放置副本的位置），再找最后一次选择的对象，最后在副本的同级对象中查找。如果都找不到，副本会得到不带编号的名称。
- 清理会把每个有更改的预制体和场景整体重新保存，所以版本控制的 diff 中可能包含 Unity 重新序列化带来的无关改动。

## 参与贡献

欢迎在 [Issues](https://github.com/sobaklab/prefab-override-guard/issues) 提交 bug 报告和 pull request。

## 许可证

[MIT](../../LICENSE)。Copyright (c) 2026 Sobak Lab.
