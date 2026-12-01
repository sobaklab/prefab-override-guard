<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · **Tiếng Việt** · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Biểu tượng Prefab Override Guard">

# Prefab Override Guard

### Ngăn Unity tạo override cho các prefab instance ngay khi bạn đặt chúng vào.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Bắt đầu nhanh](#quick-start) · [Tính năng](#features) · [Cài đặt](#settings) · [Dọn dẹp](#cleanup) · [FAQ](#faq)

</div>

---

Khi bạn thả một prefab vào scene hoặc vào một prefab khác, Unity âm thầm ghi lại vị trí, góc xoay và tên của root instance dưới dạng **override**. Từ đó, việc chỉnh sửa prefab không còn di chuyển hay đổi tên instance nữa: bạn phải tự tìm và bấm **Revert** thủ công, và bất kỳ instance nào bị bỏ sót sẽ trở thành một bug.

Prefab Override Guard gỡ các override tự động đó ngay khi một instance được đặt vào, nhờ vậy các instance tiếp tục đi theo prefab của chúng. Nếu bạn thực sự muốn một instance khác biệt, hãy tự thay đổi nó và override đó sẽ được giữ lại. Công cụ cũng có chức năng dọn dẹp bằng một cú nhấp chuột cho những override dư thừa đã có sẵn trong dự án của bạn.

## Trước / Sau

<table>
  <tr>
    <th>Trước: mặc định của Unity</th>
    <th>Sau: với Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Trước: instance được đặt vào bị tạo override Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Sau: instance được đặt vào giữ nguyên giá trị của prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>

## Bắt đầu nhanh

1. Trong Unity, mở **Window > Package Manager**, nhấp **+** rồi chọn **Add package from git URL...**.
2. Dán URL và nhấp **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Xong: tính năng bảo vệ được bật sẵn theo mặc định. Kéo một prefab vào scene hoặc vào một prefab, và Transform gốc của nó sẽ không có override nào.
4. Tùy chọn: mở **Tools > Prefab Override Guard > Settings** để thay đổi những gì được xử lý, và chạy **Clean Up Redundant Overrides** một lần để dọn dẹp dự án hiện có.

Yêu cầu Unity 2022.3 trở lên. Chỉ dùng trong Editor; không có gì được thêm vào bản build của bạn.

<a id="features"></a>

## Tính năng

- **Bảo vệ khi đặt vào.** Khi một prefab instance được đặt vào, Unity ghi lại Transform/RectTransform gốc và tên gốc của nó. Guard hoàn tác chúng ngay lập tức, cùng với mọi override khác trên instance vừa đặt mà có giá trị bằng với prefab. Các hành động được xử lý:
  - **Drag from Project window** (bật theo mặc định): mọi override Transform gốc đều được hoàn tác, kể cả khi thả vào Scene view. Instance được đặt tại vị trí của prefab, không phải vị trí con trỏ chuột.
  - **Instantiated by script** (bật theo mặc định): chỉ các override bằng với prefab được hoàn tác, nên những giá trị mà script cố ý đặt sẽ được giữ lại.
  - **Duplicate / Paste** (tắt theo mặc định): chỉ các override bằng với prefab được hoàn tác; các override có chủ đích trên bản sao được giữ lại.
  - **Reparent** (tắt theo mặc định): mọi override Transform gốc được hoàn tác khi một instance được chuyển xuống dưới một parent mới. Sắp xếp lại thứ tự dưới cùng một parent không được tính là reparent.
- **Don't number names** (tắt theo mặc định). Unity thêm một con số như "(1)" khi bạn thả prefab cạnh một object trùng tên, cũng như khi bạn duplicate hoặc paste. Với tùy chọn này, instance được thả giữ tên của prefab và bản sao giữ tên của object gốc, và không có override tên khi tên đó bằng tên của prefab.
- **Một bước Undo.** Việc hoàn tác override là một phần của bước Undo của thao tác đặt vào, nên một lần Ctrl+Z hoàn tác cả hai. Bản thân Undo và Redo không bao giờ kích hoạt guard.
- **Scene và Prefab Mode.** Hoạt động ở cả hai, ở mọi độ sâu lồng nhau.
- **Dọn dẹp.** Một lệnh duy nhất gỡ các override dư thừa (giá trị bằng với prefab) khỏi mọi scene và prefab trong `Assets/`, có đếm thử (dry-run) và xác nhận trước.
- **Thân thiện với nhóm.** Cài đặt nằm trong một tệp JSON duy nhất dưới `ProjectSettings/` mà bạn có thể commit.
- **Giao diện được bản địa hóa.** Cửa sổ cài đặt có sẵn bằng tiếng Anh, tiếng Nhật, tiếng Hàn, tiếng Trung giản thể và tiếng Trung phồn thể, và mặc định theo ngôn ngữ của Editor.

<a id="how-it-works"></a>

## Cách hoạt động

- Guard lắng nghe `ObjectChangeEvents` của Unity đối với các object được tạo và được đổi parent, cũng như thao tác kéo thả trên Hierarchy và Scene view, để biết instance được đặt vào bằng cách nào.
- Sau đó nó chỉnh sửa danh sách thay đổi thuộc tính của instance bằng `PrefabUtility.SetPropertyModifications`, gỡ các bản ghi mà Unity đã thêm. Không có gì bạn nhìn thấy bị thay đổi, ngoại trừ những giá trị mà chính hành động đó được thiết kế để hoàn tác.
- Duplicate / Paste được nhận biết qua tên nhóm Undo của Unity. Các Editor đã bản địa hóa được hỗ trợ bằng cách đọc các tên đã dịch từ chính các tệp `.po` của Editor.
- Các thuộc tính Transform gốc được hoàn tác bất kể giá trị (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, cộng với `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` và `m_Pivot` trên RectTransform. Mọi thuộc tính khác chỉ được hoàn tác khi giá trị của nó bằng với prefab.
- Các nested prefab instance bên trong prefab được đặt vào không bị đụng đến; override của chúng thuộc về asset prefab đó.

<a id="settings"></a>

## Cài đặt

Mở **Tools > Prefab Override Guard > Settings**. Thay đổi được lưu ngay lập tức.

| Cài đặt | Mặc định | Mô tả |
|---------|---------|-------------|
| Enabled | On | Bật hoặc tắt tính năng bảo vệ khi đặt vào. Khi tắt, không có gì được xử lý. |
| Drag from Project window | On | Hoàn tác mọi override Transform gốc trên các instance được kéo từ cửa sổ Project vào Hierarchy hoặc Scene view. |
| Instantiated by script | On | Hoàn tác các override bằng với prefab trên các instance do script tạo ra. Chỉ phát hiện được những lần tạo có đăng ký bằng `Undo.RegisterCreatedObjectUndo` (để Ctrl+Z có thể xóa chúng). |
| Duplicate / Paste | Off | Hoàn tác các override bằng với prefab trên các instance được tạo bằng Duplicate (Ctrl+D) hoặc Copy rồi Paste. |
| Don't number names | Off | Các instance được kéo giữ tên của prefab và các bản sao Duplicate / Paste giữ tên của object gốc, không có con số như "(1)". Các object trùng tên dưới cùng một parent khó phân biệt hơn, và `Transform.Find` chỉ trả về object đầu tiên. |
| Reparent | Off | Hoàn tác mọi override Transform gốc khi một instance được chuyển xuống dưới một parent mới. Instance sẽ bám vào các giá trị local của prefab, nên vị trí world của nó thay đổi và các override có chủ đích bị mất. |
| Treat tiny float differences as equal | On | Khi so sánh với prefab, các giá trị chênh lệch không quá mức dung sai được coi là bằng nhau. |
| Tolerance | 0.0001 | Chênh lệch lớn nhất được coi là bằng nhau, từ 0 đến 0.01. |

Cài đặt được lưu trong `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Hãy commit tệp này** để chia sẻ cài đặt với nhóm của bạn. Nó hoạt động theo cả hai chiều: nếu một người tắt guard và commit tệp, guard sẽ tắt với mọi người. Các thay đổi của tệp trên đĩa (ví dụ sau khi pull) được tự động nhận. Nếu tệp ở chế độ chỉ đọc hoặc bị khóa, Unity sẽ cố check out; nếu không được, một cảnh báo được ghi vào Console và thay đổi không được lưu.

Menu **Language** ở đầu cửa sổ là tùy chọn cá nhân được lưu trong `EditorPrefs`, không chia sẻ với nhóm. **Auto (Editor)** theo ngôn ngữ của Unity Editor và quay về tiếng Anh nếu không có. Thông báo trong Console luôn bằng tiếng Anh.

<a id="cleanup"></a>

## Dọn dẹp

Nhấp **Clean Up Redundant Overrides** trong cửa sổ cài đặt.

1. Nó không chạy trong Play Mode. Các scene và prefab chưa lưu phải được lưu trước; nếu vẫn còn thứ chưa lưu, việc dọn dẹp sẽ dừng lại và thông báo cho bạn.
2. Mọi prefab và scene trong `Assets/` được quét mà không thay đổi gì, và các override dư thừa được đếm. Bạn có thể hủy lần quét.
3. Một hộp thoại xác nhận cho biết sẽ có bao nhiêu override và tệp bị thay đổi, mức dung sai đang dùng, và có bao nhiêu tệp không thể chỉnh sửa. Các scene đang đóng không thể hoàn tác, vì vậy hãy commit công việc của bạn trước.
4. Sau khi bạn xác nhận, các tệp không thể chỉnh sửa sẽ được check out nếu có thể; các tệp vẫn ở chế độ chỉ đọc sẽ bị bỏ qua, không bao giờ bị ghi. Các tệp còn lại được dọn dẹp và lưu, kèm thanh tiến trình mà bạn có thể hủy.
5. Các scene bạn đang mở được khôi phục và bản tóm tắt được ghi vào Console.

**Được hoàn tác:** các override trên bất kỳ object và component nào của một prefab instance (trong scene và asset prefab, ở mọi độ sâu lồng nhau, kể cả root của Prefab Variant) mà giá trị bằng với prefab nguồn, hoặc chênh lệch không quá mức dung sai. Gợi ý góc xoay `m_LocalEulerAnglesHint` được hoàn tác cùng với góc xoay của cùng object.

**Không được hoàn tác:** các override có giá trị khác với prefab; các bản ghi cho thuộc tính mà prefab không còn nữa; dữ liệu `[SerializeReference]`; các component và GameObject được thêm hoặc xóa; các asset dưới `Packages/`; các tệp không thể check out.

<a id="faq"></a>

## FAQ

<details>
<summary><b>Tại sao Unity lại tạo ra các override này?</b></summary>

Unity coi vị trí, góc xoay và tên của root mỗi prefab instance là "default override": chúng luôn được lưu trên instance, ngay cả khi bằng với prefab, và bị ẩn khỏi menu Overrides. Vì vậy, việc thay đổi prefab sau này không làm di chuyển hay đổi tên các instance đã được đặt trước đó.
</details>

<details>
<summary><b>Nó có xóa các override mà tôi cố ý tạo không?</b></summary>

Khi đặt vào thì không, ngoại trừ nguồn **Reparent** (phải chủ động bật), vốn hoàn tác mọi override Transform gốc. Các override bạn tạo sau khi đặt instance sẽ được giữ lại. Việc dọn dẹp chỉ gỡ các override có giá trị bằng với prefab; một override mà bạn cố ý đặt bằng đúng giá trị của prefab không thể phân biệt với override ngẫu nhiên, nên nó cũng bị gỡ.
</details>

<details>
<summary><b>Tại sao các instance bên trong prefab vẫn còn một bản ghi?</b></summary>

Bên trong một asset prefab, Unity ghi lại mọi default override của một nested instance (hoặc root của variant) được lưu mà không có override nào. Để ngăn điều đó, một bản ghi được giữ lại: thành phần x của gợi ý góc xoay của root (`m_LocalEulerAnglesHint.x`), được đặt bằng giá trị của chính prefab. Đó là giá trị chỉ dùng để hiển thị trong Editor, bị ẩn khỏi menu Overrides, và không có gì được in đậm. Góc xoay vẫn đi theo prefab. Trong scene không có bản ghi nào được giữ lại.
</details>

<details>
<summary><b>Nó có hoạt động với các instance do công cụ Editor của tôi tạo ra không?</b></summary>

Có, nếu công cụ đăng ký object mới bằng `Undo.RegisterCreatedObjectUndo`, điều mà hầu hết các công cụ đều làm để Ctrl+Z hoạt động. Các object được tạo mà không đăng ký Undo sẽ không được Unity báo cáo, nên guard không thể thấy chúng.
</details>

<details>
<summary><b>Nó có ảnh hưởng đến bản build hoặc Play Mode của tôi không?</b></summary>

Không. Mọi thứ nằm trong một assembly chỉ dành cho Editor. Không có gì được thêm vào bản build, và việc dọn dẹp từ chối chạy trong Play Mode.
</details>

<details>
<summary><b>Làm thế nào để chia sẻ hoặc tắt guard cho nhóm của tôi?</b></summary>

Commit `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Mọi người pull về sẽ có cùng cài đặt, bao gồm cả **Enabled**.
</details>

## Hạn chế

- Các instance do script tạo ra chỉ được phát hiện khi được đăng ký bằng `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste được phát hiện từ tên nhóm Undo của Unity. Nếu một phiên bản Unity đổi tên chúng, các bản sao sẽ được xử lý như instance do script tạo; một công cụ có nhóm Undo đặt tên kiểu "Paste ..." sẽ được xử lý như Duplicate / Paste.
- Nếu một script gọi `Undo.IncrementCurrentGroup` giữa `Undo.RegisterCreatedObjectUndo` và cuối frame, việc đặt vào và việc hoàn tác override sẽ trở thành các bước Undo riêng biệt.
- Các prefab instance được đặt dưới một parent mới tạo mà bản thân nó không phải là prefab instance (ví dụ một script tạo GameObject rỗng và điền nội dung vào trong một bước) sẽ không được xử lý.
- Bên trong một asset prefab, một instance mà nếu không sẽ không có override nào vẫn giữ một bản ghi gợi ý góc xoay (xem FAQ). Nếu góc xoay của prefab thay đổi sau đó, Inspector có thể hiển thị cùng một góc xoay với các góc khác nhưng tương đương.
- Don't number names tìm bản gốc của một bản sao theo prefab và theo tên không có số của Unity: trước hết ngay trước bản sao (nơi Duplicate đặt nó), rồi đến vùng chọn gần nhất, rồi trong số các object anh em của bản sao. Nếu không tìm thấy, bản sao nhận tên không có số.
- Việc dọn dẹp lưu lại toàn bộ từng prefab và scene đã thay đổi, nên diff trong hệ thống quản lý phiên bản có thể bao gồm các thay đổi tuần tự hóa lại không liên quan do Unity.

## Đóng góp

Báo cáo lỗi và pull request được chào đón tại [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Giấy phép

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
