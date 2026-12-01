<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · **繁體中文** · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard 圖示">

# Prefab Override Guard

### 別讓 Unity 在你放置預製物件實例的那一刻就替它加上覆寫。

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[快速開始](#quick-start) · [功能](#features) · [設定](#settings) · [清理](#cleanup) · [常見問題](#faq)

</div>

---

當你把預製物件拖進場景或另一個預製物件時，Unity 會悄悄把實例根物件的位置、旋轉和名稱記錄為**覆寫（override）**。此後再修改這個預製物件，實例就不會跟著移動或改名：你得手動找到它並按下 **Revert**，漏掉的實例就會變成 bug。

Prefab Override Guard 會在實例被放置的瞬間移除這些自動產生的覆寫，讓實例持續跟隨它的預製物件。如果你確實希望某個實例與預製物件不同，自行修改即可，該覆寫會被保留。它也提供一鍵清理，用來處理專案中已經存在的多餘覆寫。

## 之前 / 之後

<table>
  <tr>
    <th>之前：Unity 預設行為</th>
    <th>之後：使用 Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="之前：放置的實例帶有 Position 覆寫"></td>
    <td><img src="../assets/after.gif" width="288" alt="之後：放置的實例保持預製物件的數值"></td>
  </tr>
</table>

<a id="quick-start"></a>
## 快速開始

1. 在 Unity 中開啟 **Window > Package Manager**，按一下 **+**，選擇 **Add package from git URL...**。
2. 貼上下方的 URL 並按一下 **Add**：

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. 完成：守衛預設已啟用。把預製物件拖進場景或預製物件後，它的根 Transform 不會帶有任何覆寫。
4. 選用：開啟 **Tools > Prefab Override Guard > Settings** 調整要處理的操作，並執行一次 **清理多餘的覆寫 (Clean Up Redundant Overrides)** 來整理既有專案。

需要 Unity 2022.3 或更新版本。僅限 Editor，不會對你的建置加入任何內容。

<a id="features"></a>
## 功能

- **放置守衛。** 放置預製物件實例時，Unity 會記錄其根 Transform/RectTransform 與根名稱。守衛會立即還原它們，同時還原已放置實例上其他數值與預製物件相同的覆寫。處理的操作如下：
  - **從 Project 視窗拖入 (Drag from Project window)**（預設開啟）：還原所有根 Transform 覆寫，包括拖到 Scene 檢視中的情況。實例會放在預製物件自身的位置，而不是滑鼠位置。
  - **腳本實例化 (Instantiated by script)**（預設開啟）：只還原與預製物件相同的覆寫，因此腳本刻意設定的值會保留。
  - **複製 / 貼上 (Duplicate / Paste)**（預設關閉）：只還原與預製物件相同的覆寫；副本上刻意設定的覆寫會保留。
  - **變更父物件 (Reparent)**（預設關閉）：實例被移到新的父物件下時，還原所有根 Transform 覆寫。在同一個父物件下調整順序不算變更父物件。
- **名稱不加編號 (Don't number names)**（預設關閉）。把預製物件拖到同名物件旁邊，或是複製、貼上時，Unity 會加上 "(1)" 這類編號。啟用此選項後，拖入的實例沿用預製物件的名稱，副本沿用原物件的名稱；當該名稱與預製物件的名稱相同時，不會產生名稱覆寫。
- **一步復原。** 還原動作屬於放置動作的同一個 Undo 步驟，按一次 Ctrl+Z 就能同時復原兩者。Undo 和 Redo 本身不會觸發守衛。
- **場景與 Prefab Mode。** 兩者都支援，任何巢狀深度皆可。
- **清理。** 一個指令就能移除 `Assets/` 下所有場景和預製物件中的多餘覆寫（數值與預製物件相同的覆寫），執行前會先提供試跑的統計數量並要求確認。
- **適合團隊。** 設定儲存在 `ProjectSettings/` 下的單一 JSON 檔案中，可以提交到版本控制。
- **在地化介面。** 設定視窗提供英文、日文、韓文、簡體中文和繁體中文，預設跟隨編輯器的語言。

<a id="how-it-works"></a>
## 運作方式

- 守衛會監聽 Unity 的 `ObjectChangeEvents`（針對新建和變更父物件的物件），以及 Hierarchy 與 Scene 檢視上的拖放操作，以判斷實例是如何被放置的。
- 接著它用 `PrefabUtility.SetPropertyModifications` 編輯實例的屬性修改清單，移除 Unity 加入的記錄。除了該操作本來就要還原的數值之外，你看到的內容不會有任何變化。
- 複製 / 貼上是透過 Unity 的 Undo 群組名稱來辨識。對於在地化的編輯器，會讀取編輯器自帶 `.po` 檔案中的譯名來支援。
- 無論數值為何都會被還原的根 Transform 屬性（拖入、變更父物件）：`m_LocalPosition`、`m_LocalRotation`、`m_LocalEulerAnglesHint`、`m_LocalScale`，以及 RectTransform 上的 `m_AnchoredPosition`、`m_SizeDelta`、`m_AnchorMin`、`m_AnchorMax` 和 `m_Pivot`。其他屬性只有在數值與預製物件相同時才會被還原。
- 被放置的預製物件內部的巢狀預製物件實例不會被改動，它們的覆寫屬於那個預製物件資產。

<a id="settings"></a>
## 設定

開啟 **Tools > Prefab Override Guard > Settings**。變更會立即儲存。

| 設定 | 預設值 | 說明 |
|------|--------|------|
| 啟用 (Enabled) | 開 | 開啟或關閉放置守衛。關閉後不處理任何內容。 |
| 從 Project 視窗拖入 (Drag from Project window) | 開 | 對從 Project 視窗拖入 Hierarchy 或 Scene 檢視的實例，還原所有根 Transform 覆寫。 |
| 腳本實例化 (Instantiated by script) | 開 | 對腳本建立的實例，還原與預製物件相同的覆寫。只有透過 `Undo.RegisterCreatedObjectUndo` 註冊的建立操作（這樣 Ctrl+Z 才能移除它們）才會被偵測到。 |
| 複製 / 貼上 (Duplicate / Paste) | 關 | 對透過 Duplicate (Ctrl+D) 或 Copy 與 Paste 建立的實例，還原與預製物件相同的覆寫。 |
| 名稱不加編號 (Don't number names) | 關 | 拖入的實例沿用預製物件名稱，複製 / 貼上的副本沿用原物件名稱，不加 "(1)" 這類編號。同一父物件下的同名物件更難區分，而且 `Transform.Find` 只會回傳第一個。 |
| 變更父物件 (Reparent) | 關 | 實例被移到新的父物件下時，還原所有根 Transform 覆寫。實例會恢復為預製物件的本地值，因此世界位置會改變，刻意設定的覆寫也會遺失。 |
| 將極小的浮點差異視為相等 (Treat tiny float differences as equal) | 開 | 與預製物件比較時，差值不超過容差的數值視為相等。 |
| 容差 (Tolerance) | 0.0001 | 被視為相等的最大差值，範圍為 0 到 0.01。 |

設定儲存在 `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`。**請提交這個檔案**，以便與團隊共享設定。共享是雙向的：如果某個人關閉了守衛並提交了該檔案，那麼所有人都會關閉。磁碟上該檔案的變更（例如拉取之後）會被自動讀取。如果檔案是唯讀或被鎖定，Unity 會嘗試簽出；否則會在 Console 中輸出警告，且變更不會被儲存。

視窗頂端的 **語言 (Language)** 選單是儲存在 `EditorPrefs` 中的個人偏好，不會與團隊共享。**自動 (跟隨編輯器) (Auto (Editor))** 會跟隨 Unity Editor 的語言，找不到時回退為英文。Console 訊息一律為英文。

<a id="cleanup"></a>
## 清理

在設定視窗中按一下 **清理多餘的覆寫 (Clean Up Redundant Overrides)**。

1. 它不會在 Play Mode 下執行。未儲存的場景和預製物件必須先儲存；如果還有任何未儲存的內容，清理會停止並提示你。
2. 先掃描 `Assets/` 下的每個預製物件和場景（不做任何變更），並統計多餘的覆寫數量。你可以取消掃描。
3. 確認對話框會顯示將被變更的覆寫和檔案數量、所使用的容差，以及有多少檔案無法編輯。未開啟的場景無法復原，所以請先提交你的工作。
4. 確認之後，對無法編輯的檔案會盡量簽出；仍為唯讀的檔案會被略過，絕不寫入。其餘檔案會被清理並儲存，同時顯示可取消的進度列。
5. 你原本開啟的場景會被還原，並在 Console 中輸出一份摘要。

**會還原的：** 預製物件實例上任何物件和元件的覆寫（場景和預製物件資產中，任何巢狀深度，包括 Prefab Variant 的根），只要其數值與來源預製物件相同，或差值不超過容差。旋轉提示 `m_LocalEulerAnglesHint` 會與同一物件的旋轉一起還原。

**不會還原的：** 數值與預製物件不同的覆寫；預製物件已不再擁有的屬性所對應的記錄；`[SerializeReference]` 資料；新增或移除的元件和 GameObject；`Packages/` 下的資產；無法簽出的檔案。

<a id="faq"></a>
## 常見問題

<details>
<summary><b>Unity 為什麼要建立這些覆寫？</b></summary>

Unity 把每個預製物件實例的根位置、旋轉和名稱視為「預設覆寫」：即使它們與預製物件相同，也一律儲存在實例上，而且不會顯示在 Overrides 選單中。這就是為什麼之後修改預製物件，不會移動先前放置的實例，也不會替它們改名。
</details>

<details>
<summary><b>它會移除我刻意設定的覆寫嗎？</b></summary>

放置時不會，唯一的例外是需要主動啟用的 **變更父物件 (Reparent)** 來源，它會還原所有根 Transform 覆寫。放置實例之後你自己做的覆寫會被保留。清理只會移除數值與預製物件相同的覆寫；你刻意設定為與預製物件相同數值的覆寫，無法與意外產生的覆寫區分，所以也會被移除。
</details>

<details>
<summary><b>為什麼預製物件內部的實例上仍然保留一筆記錄？</b></summary>

在預製物件資產內部，如果巢狀實例（或變體根）儲存時完全沒有覆寫，Unity 會重寫它的每一個預設覆寫。為了避免這種情況，會保留一筆記錄：根旋轉提示的 x 分量（`m_LocalEulerAnglesHint.x`），其值設為預製物件自身的值。它只是編輯器內的顯示值，不會顯示在 Overrides 選單中，也不會以粗體顯示。旋轉仍然跟隨預製物件。在場景中則不會保留任何記錄。
</details>

<details>
<summary><b>它能用於我的編輯器工具建立的實例嗎？</b></summary>

可以，前提是工具用 `Undo.RegisterCreatedObjectUndo` 註冊了新物件，大多數工具為了讓 Ctrl+Z 生效都會這樣做。沒有註冊 Undo 就建立的物件不會被 Unity 回報，所以守衛看不到它們。
</details>

<details>
<summary><b>它會影響我的建置或 Play Mode 嗎？</b></summary>

不會。所有內容都在僅限 Editor 的組件中，不會對建置加入任何東西，清理在 Play Mode 下也會拒絕執行。
</details>

<details>
<summary><b>如何與團隊共享守衛的設定，或為團隊關閉它？</b></summary>

提交 `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`。所有拉取它的人都會得到相同的設定，包括 **啟用 (Enabled)**。
</details>

## 限制

- 腳本建立的實例只有在透過 `Undo.RegisterCreatedObjectUndo` 註冊時才會被偵測到。
- 複製 / 貼上 (Duplicate / Paste) 是根據 Unity 的 Undo 群組名稱偵測的。如果某個 Unity 版本重新命名了它們，副本會被當作腳本建立的實例處理；Undo 群組名稱類似 "Paste ..." 的工具會被當作複製 / 貼上處理。
- 如果腳本在 `Undo.RegisterCreatedObjectUndo` 與該影格結束之間呼叫了 `Undo.IncrementCurrentGroup`，放置和還原會變成兩個獨立的 Undo 步驟。
- 放在新建立的、本身不是預製物件實例的父物件之下的預製物件實例（例如腳本建立一個空的 GameObject 並一次填入內容）不會被處理。
- 在預製物件資產內部，本來不帶任何覆寫的實例會保留一筆旋轉提示記錄（見常見問題）。如果之後預製物件的旋轉發生變化，Inspector 可能會用不同但等價的角度顯示相同的旋轉。
- 名稱不加編號 (Don't number names) 會依預製物件和去掉 Unity 編號的名稱尋找副本的原物件：先找副本正前方的物件（Duplicate 放置副本的位置），再找最後一次的選取物件，最後在副本的同層物件中尋找。如果都找不到，副本會得到不帶編號的名稱。
- 清理會把每個有變更的預製物件和場景整體重新儲存，所以版本控制的 diff 中可能包含 Unity 重新序列化帶來的無關變更。

## 參與貢獻

歡迎在 [Issues](https://github.com/sobaklab/prefab-override-guard/issues) 提交 bug 回報和 pull request。

## 授權

[MIT](../../LICENSE)。Copyright (c) 2026 Sobak Lab.
