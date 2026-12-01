<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · **Bahasa Indonesia** · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Ikon Prefab Override Guard">

# Prefab Override Guard

### Cegah Unity menimpa instance prefab Anda begitu instance itu ditempatkan.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Mulai cepat](#quick-start) · [Fitur](#features) · [Pengaturan](#settings) · [Pembersihan](#cleanup) · [FAQ](#faq)

</div>

---

Saat Anda menjatuhkan prefab ke dalam scene atau ke prefab lain, Unity diam-diam mencatat posisi root, rotasi, dan nama instance sebagai **override**. Sejak saat itu, mengedit prefab tersebut tidak lagi memindahkan atau mengganti nama instance: Anda harus mencarinya dan menekan **Revert** secara manual, dan setiap instance yang terlewat menjadi bug.

Prefab Override Guard menghapus override otomatis itu begitu instance ditempatkan, sehingga instance tetap mengikuti prefab-nya. Jika Anda memang ingin sebuah instance berbeda, ubah sendiri dan override tersebut akan tetap ada. Alat ini juga menyediakan pembersihan satu klik untuk override berlebih yang sudah ada di proyek Anda.

## Before / After

<table>
  <tr>
    <th>Sebelum: bawaan Unity</th>
    <th>Sesudah: dengan Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Sebelum: instance yang ditempatkan mendapat override Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Sesudah: instance yang ditempatkan mempertahankan nilai dari prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Mulai cepat

1. Di Unity, buka **Window > Package Manager**, klik **+** lalu pilih **Add package from git URL...**.
2. Tempel URL berikut dan klik **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Selesai: guard aktif secara default. Seret prefab ke scene atau ke prefab lain, dan Transform root-nya tidak memiliki override.
4. Opsional: buka **Tools > Prefab Override Guard > Settings** untuk mengubah apa saja yang ditangani, dan jalankan **Clean Up Redundant Overrides** sekali untuk merapikan proyek yang sudah ada.

Membutuhkan Unity 2022.3 atau lebih baru. Hanya untuk Editor; tidak ada yang ditambahkan ke build Anda.

<a id="features"></a>
## Fitur

- **Placement guard (penjaga penempatan).** Saat instance prefab ditempatkan, Unity mencatat Transform/RectTransform root dan nama root-nya. Guard langsung me-revert semuanya, beserta override lain pada instance yang baru ditempatkan yang nilainya sama dengan prefab. Aksi yang ditangani:
  - **Drag from Project window** (aktif secara default): semua override Transform root di-revert, termasuk saat menjatuhkan ke Scene view. Instance ditempatkan di posisi prefab, bukan di posisi mouse.
  - **Instantiated by script** (aktif secara default): hanya override yang nilainya sama dengan prefab yang di-revert, sehingga nilai yang sengaja diatur oleh skrip tetap dipertahankan.
  - **Duplicate / Paste** (nonaktif secara default): hanya override yang nilainya sama dengan prefab yang di-revert; override yang disengaja pada salinan tetap dipertahankan.
  - **Reparent** (nonaktif secara default): semua override Transform root di-revert saat instance dipindahkan ke parent baru. Mengubah urutannya di bawah parent yang sama bukan reparent.
- **Don't number names** (nonaktif secara default). Unity menambahkan angka seperti "(1)" saat Anda menjatuhkan prefab di dekat objek dengan nama yang sama, dan saat Anda menduplikasi atau menempel. Dengan opsi ini, instance yang dijatuhkan mempertahankan nama prefab dan salinan mempertahankan nama objek aslinya, tanpa override nama jika nama tersebut sama dengan nama prefab.
- **Satu langkah Undo.** Revert menjadi bagian dari langkah Undo penempatan, jadi satu kali Ctrl+Z membatalkan keduanya. Undo dan Redo sendiri tidak pernah memicu guard.
- **Scene dan Prefab Mode.** Berfungsi di keduanya, pada kedalaman nesting berapa pun.
- **Pembersihan.** Satu perintah menghapus override berlebih (nilai yang sama dengan prefab) dari setiap scene dan prefab di bawah `Assets/`, didahului hitungan dry-run dan konfirmasi.
- **Ramah tim.** Pengaturan disimpan dalam satu file JSON di bawah `ProjectSettings/` yang bisa Anda commit.
- **UI yang dilokalkan.** Jendela pengaturan tersedia dalam bahasa Inggris, Jepang, Korea, Mandarin Sederhana, dan Mandarin Tradisional, dan mengikuti bahasa editor secara default.

<a id="how-it-works"></a>
## Cara kerja

- Guard mendengarkan `ObjectChangeEvents` Unity untuk objek yang dibuat dan dipindahkan parent-nya, serta drag-and-drop di Hierarchy dan Scene view, untuk mengetahui bagaimana sebuah instance ditempatkan.
- Setelah itu, guard mengedit daftar modifikasi properti instance dengan `PrefabUtility.SetPropertyModifications`, menghapus catatan yang ditambahkan Unity. Tidak ada yang berubah di tampilan Anda kecuali nilai yang memang dimaksudkan untuk di-revert oleh aksi tersebut.
- Duplicate / Paste dikenali dari nama grup Undo Unity. Editor yang dilokalkan didukung dengan membaca nama terjemahan dari file `.po` milik editor itu sendiri.
- Properti Transform root yang di-revert apa pun nilainya (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, ditambah `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax`, dan `m_Pivot` pada RectTransform. Setiap properti lain hanya di-revert jika nilainya sama dengan prefab.
- Instance prefab bersarang di dalam prefab yang ditempatkan tidak disentuh; override-nya milik aset prefab tersebut.

<a id="settings"></a>
## Pengaturan

Buka **Tools > Prefab Override Guard > Settings**. Perubahan langsung disimpan.

| Pengaturan | Default | Deskripsi |
|---------|---------|-------------|
| Enabled | On | Mengaktifkan atau menonaktifkan placement guard. Jika nonaktif, tidak ada yang ditangani. |
| Drag from Project window | On | Me-revert semua override Transform root pada instance yang diseret dari jendela Project ke Hierarchy atau Scene view. |
| Instantiated by script | On | Me-revert override yang sama dengan prefab pada instance yang dibuat oleh skrip. Hanya pembuatan yang didaftarkan dengan `Undo.RegisterCreatedObjectUndo` (sehingga Ctrl+Z dapat menghapusnya) yang terdeteksi. |
| Duplicate / Paste | Off | Me-revert override yang sama dengan prefab pada instance yang dibuat dengan Duplicate (Ctrl+D) atau Copy dan Paste. |
| Don't number names | Off | Instance yang diseret mempertahankan nama prefab dan salinan Duplicate / Paste mempertahankan nama objek aslinya, tanpa angka seperti "(1)". Objek dengan nama yang sama di bawah satu parent lebih sulit dibedakan, dan `Transform.Find` hanya mengembalikan yang pertama. |
| Reparent | Off | Me-revert semua override Transform root saat instance dipindahkan ke parent baru. Instance akan kembali ke nilai lokal prefab, sehingga posisi dunianya berubah dan override yang disengaja hilang. |
| Treat tiny float differences as equal | On | Saat membandingkan dengan prefab, nilai yang selisihnya tidak lebih dari toleransi dianggap sama. |
| Tolerance | 0.0001 | Selisih terbesar yang dianggap sama, dari 0 hingga 0.01. |

Pengaturan disimpan di `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Commit file ini** untuk membagikan pengaturan ke tim Anda. Berlaku dua arah: jika satu orang menonaktifkan guard dan meng-commit file tersebut, guard nonaktif untuk semua orang. Perubahan pada file di disk (misalnya setelah pull) diambil secara otomatis. Jika file bersifat read-only atau terkunci, Unity mencoba melakukan check out; jika tidak berhasil, peringatan ditulis ke Console dan perubahan tidak disimpan.

Menu **Language** di bagian atas jendela adalah preferensi pribadi yang disimpan di `EditorPrefs`, tidak dibagikan ke tim. **Auto (Editor)** mengikuti bahasa Unity Editor dan kembali ke bahasa Inggris jika tidak tersedia. Pesan Console selalu dalam bahasa Inggris.

<a id="cleanup"></a>
## Pembersihan

Klik **Clean Up Redundant Overrides** di jendela pengaturan.

1. Pembersihan tidak berjalan di Play Mode. Scene dan prefab yang belum disimpan harus disimpan terlebih dahulu; jika masih ada yang belum disimpan, pembersihan berhenti dan memberi tahu Anda.
2. Setiap prefab dan scene di bawah `Assets/` dipindai tanpa mengubah apa pun, dan override berlebih dihitung. Anda dapat membatalkan pemindaian.
3. Dialog konfirmasi menampilkan jumlah override dan file yang akan berubah, toleransi yang digunakan, dan jumlah file yang tidak dapat diedit. Scene yang tertutup tidak dapat di-undo, jadi commit pekerjaan Anda terlebih dahulu.
4. Setelah Anda mengonfirmasi, file yang tidak dapat diedit di-check out jika memungkinkan; file yang tetap read-only dilewati, tidak pernah ditulis. File lainnya dibersihkan dan disimpan, dengan progress bar yang dapat Anda batalkan.
5. Scene yang tadinya Anda buka dipulihkan dan ringkasan ditulis ke Console.

**Di-revert:** override pada objek dan komponen mana pun dari instance prefab (di scene dan aset prefab, pada kedalaman nesting berapa pun, termasuk root Prefab Variant) yang nilainya sama dengan prefab sumber, atau selisihnya tidak lebih dari toleransi. Rotation hint `m_LocalEulerAnglesHint` di-revert bersama rotasi objek yang sama.

**Tidak di-revert:** override yang nilainya berbeda dari prefab; catatan untuk properti yang sudah tidak dimiliki prefab; data `[SerializeReference]`; komponen dan GameObject yang ditambahkan atau dihapus; aset di bawah `Packages/`; file yang tidak dapat di-check out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Mengapa Unity membuat override ini sejak awal?</b></summary>

Unity memperlakukan posisi root, rotasi, dan nama setiap instance prefab sebagai "default override": nilai-nilai ini selalu disimpan pada instance, bahkan saat sama dengan prefab, dan disembunyikan dari menu Overrides. Itulah sebabnya mengubah prefab kemudian tidak memindahkan atau mengganti nama instance yang ditempatkan sebelumnya.
</details>

<details>
<summary><b>Apakah ini akan menghapus override yang sengaja saya buat?</b></summary>

Tidak saat penempatan, kecuali dengan sumber opt-in **Reparent**, yang me-revert semua override Transform root. Override yang Anda buat setelah menempatkan instance tetap dipertahankan. Pembersihan hanya menghapus override yang nilainya sama dengan prefab; override yang sengaja Anda atur ke nilai yang sama dengan prefab tidak dapat dibedakan dari yang tidak disengaja, sehingga ikut dihapus.
</details>

<details>
<summary><b>Mengapa masih ada satu catatan pada instance di dalam prefab?</b></summary>

Di dalam aset prefab, Unity menulis ulang setiap default override dari instance bersarang (atau root variant) yang disimpan tanpa override sama sekali. Untuk mencegahnya, satu catatan dipertahankan: komponen x dari rotation hint root (`m_LocalEulerAnglesHint.x`), diatur ke nilai milik prefab itu sendiri. Ini adalah nilai tampilan khusus editor, disembunyikan dari menu Overrides, dan tidak ada yang ditampilkan dengan huruf tebal. Rotasi tetap mengikuti prefab. Di scene, tidak ada catatan yang dipertahankan.
</details>

<details>
<summary><b>Apakah ini berfungsi dengan instance yang dibuat oleh alat editor saya?</b></summary>

Ya, jika alat tersebut mendaftarkan objek baru dengan `Undo.RegisterCreatedObjectUndo`, yang dilakukan sebagian besar alat agar Ctrl+Z berfungsi. Objek yang dibuat tanpa pendaftaran Undo tidak dilaporkan oleh Unity, sehingga guard tidak dapat melihatnya.
</details>

<details>
<summary><b>Apakah ini memengaruhi build atau Play Mode saya?</b></summary>

Tidak. Semuanya berada di assembly khusus editor. Tidak ada yang ditambahkan ke build, dan pembersihan menolak berjalan di Play Mode.
</details>

<details>
<summary><b>Bagaimana cara membagikan atau menonaktifkan guard untuk tim saya?</b></summary>

Commit `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Semua orang yang menariknya mendapatkan pengaturan yang sama, termasuk **Enabled**.
</details>

## Keterbatasan

- Instance yang dibuat skrip hanya terdeteksi jika didaftarkan dengan `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste dideteksi dari nama grup Undo Unity. Jika suatu versi Unity mengganti namanya, salinan ditangani sebagai instance yang dibuat skrip; alat yang grup Undo-nya bernama seperti "Paste ..." ditangani sebagai Duplicate / Paste.
- Jika skrip memanggil `Undo.IncrementCurrentGroup` di antara `Undo.RegisterCreatedObjectUndo` dan akhir frame, penempatan dan revert menjadi langkah Undo yang terpisah.
- Instance prefab yang ditempatkan di bawah parent yang baru dibuat dan bukan instance prefab itu sendiri (misalnya skrip yang membuat GameObject kosong dan mengisinya dalam satu langkah) tidak diproses.
- Di dalam aset prefab, instance yang jika tidak begitu tidak akan memiliki override mempertahankan satu catatan rotation hint (lihat FAQ). Jika rotasi prefab berubah kemudian, Inspector mungkin menampilkan rotasi yang sama dengan sudut yang berbeda tetapi setara.
- Don't number names menemukan objek asli sebuah salinan berdasarkan prefab dan nama tanpa angka Unity: pertama tepat sebelum salinan (tempat Duplicate meletakkannya), lalu di seleksi terakhir, lalu di antara sibling salinan. Jika tidak ditemukan, salinan mendapat namanya tanpa angka.
- Pembersihan menyimpan ulang setiap prefab dan scene yang berubah secara utuh, sehingga diff version control dapat memuat reserialisasi Unity yang tidak terkait.

## Berkontribusi

Laporan bug dan pull request diterima di [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Lisensi

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
