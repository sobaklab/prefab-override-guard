<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · **日本語** · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard のアイコン">

# Prefab Override Guard

### プレハブインスタンスを配置した瞬間に、Unity がオーバーライドを付けてしまうのを防ぎます。

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[クイックスタート](#quick-start) · [機能](#features) · [設定](#settings) · [クリーンアップ](#cleanup) · [FAQ](#faq)

</div>

---

プレハブをシーンや別のプレハブにドロップすると、Unity はインスタンスのルートの位置、回転、名前を**オーバーライド**として黙って記録します。その結果、あとでそのプレハブを編集してもインスタンスは動いたり名前が変わったりせず、手作業で見つけて **Revert** を押す必要があります。見落としたインスタンスは不具合のもとになります。

Prefab Override Guard は、インスタンスが配置された時点でこうした自動のオーバーライドを取り除き、インスタンスがプレハブに追従し続けるようにします。インスタンスを意図的にプレハブと変えたいときは、自分で値を変更すればそのオーバーライドは残ります。さらに、プロジェクト内にすでにある不要なオーバーライドをワンクリックで整理するクリーンアップ機能もあります。

## Before / After

<table>
  <tr>
    <th>Before: Unity のデフォルト</th>
    <th>After: Prefab Override Guard を使用</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Before: 配置したインスタンスに Position のオーバーライドが付く"></td>
    <td><img src="../assets/after.gif" width="288" alt="After: 配置したインスタンスがプレハブの値を保つ"></td>
  </tr>
</table>

<a id="quick-start"></a>
## クイックスタート

1. Unity で **Window > Package Manager** を開き、**+** をクリックして **Add package from git URL...** を選びます。
2. 次の URL を貼り付けて **Add** をクリックします。

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. これで完了です。ガードは最初から有効になっています。プレハブをシーンやプレハブにドラッグすると、ルートの Transform にオーバーライドが付きません。
4. 任意: **Tools > Prefab Override Guard > Settings** を開いて処理の対象を変更できます。既存のプロジェクトを整理するには、**不要なオーバーライドのクリーンアップ (Clean Up Redundant Overrides)** を一度実行してください。

Unity 2022.3 以降が必要です。エディター専用で、ビルドには何も追加されません。

<a id="features"></a>
## 機能

- **配置ガード。** プレハブインスタンスを配置すると、Unity はそのルートの Transform/RectTransform とルートの名前を記録します。ガードはこれらをすぐに元へ戻し、配置したインスタンス上でプレハブと値が同じ他のオーバーライドも合わせて戻します。対象の操作は次のとおりです。
  - **Project ウィンドウからドラッグ (Drag from Project window)** (デフォルトで有効): ルートの Transform オーバーライドをすべて元に戻します。Scene ビューへのドロップも含みます。インスタンスはマウス位置ではなく、プレハブ本来の位置に置かれます。
  - **スクリプトで生成 (Instantiated by script)** (デフォルトで有効): プレハブと同じ値のオーバーライドだけを元に戻すため、スクリプトが意図して設定した値は残ります。
  - **複製 / 貼り付け (Duplicate / Paste)** (デフォルトで無効): プレハブと同じ値のオーバーライドだけを元に戻し、コピーに意図して付けたオーバーライドは残ります。
  - **親の変更 (Reparent)** (デフォルトで無効): インスタンスを新しい親の下へ移したときに、ルートの Transform オーバーライドをすべて元に戻します。同じ親の下で順序を入れ替えるだけなら親の変更には当たりません。
- **名前に番号を付けない (Don't number names)** (デフォルトで無効)。同名のオブジェクトの隣にプレハブをドロップしたときや、複製・貼り付けをしたときに、Unity は "(1)" のような番号を付けます。このオプションを使うと、ドロップしたインスタンスはプレハブ名のまま、コピーは元のオブジェクト名のままになり、その名前がプレハブの名前と同じなら名前のオーバーライドも付きません。
- **Undo は 1 回で済みます。** 元に戻す処理は配置の Undo ステップに含まれるため、Ctrl+Z 1 回で両方を取り消せます。Undo や Redo そのものがガードを動かすことはありません。
- **シーンと Prefab Mode。** どちらでも、どれだけ深い入れ子でも動作します。
- **クリーンアップ。** 1 つのコマンドで、`Assets/` 以下のすべてのシーンとプレハブから不要なオーバーライド (プレハブと同じ値のもの) を削除します。先にドライランで件数を数え、確認も行います。
- **チームで使いやすい。** 設定は `ProjectSettings/` 以下の 1 つの JSON ファイルに保存され、コミットできます。
- **UI のローカライズ。** 設定ウィンドウは英語、日本語、韓国語、簡体字中国語、繁体字中国語に対応し、デフォルトではエディターの言語に従います。

<a id="how-it-works"></a>
## 仕組み

- ガードは、作成されたオブジェクトと親が変わったオブジェクトについて Unity の `ObjectChangeEvents` を監視し、Hierarchy と Scene ビューでのドラッグ&ドロップも監視して、インスタンスがどのように配置されたかを判別します。
- そのうえで `PrefabUtility.SetPropertyModifications` を使ってインスタンスのプロパティ変更リストを編集し、Unity が追加したレコードを取り除きます。その操作が元に戻すはずだった値を除いて、見た目が変わることはありません。
- 複製 / 貼り付けは Unity の Undo グループ名で判別します。ローカライズされたエディターには、エディター自身の `.po` ファイルから翻訳名を読み取ることで対応しています。
- 値に関係なく元に戻すルートの Transform プロパティ (ドラッグ、親の変更) は、`m_LocalPosition`、`m_LocalRotation`、`m_LocalEulerAnglesHint`、`m_LocalScale`、および RectTransform の `m_AnchoredPosition`、`m_SizeDelta`、`m_AnchorMin`、`m_AnchorMax`、`m_Pivot` です。それ以外のプロパティは、値がプレハブと同じときだけ元に戻します。
- 配置したプレハブの内側にあるネストしたプレハブインスタンスには手を加えません。そのオーバーライドはそのプレハブアセットのものだからです。

<a id="settings"></a>
## 設定

**Tools > Prefab Override Guard > Settings** を開きます。変更はすぐに保存されます。

| 設定 | デフォルト | 説明 |
|------|-----------|------|
| 有効にする (Enabled) | オン | 配置ガードのオン/オフを切り替えます。オフの間は何も処理しません。 |
| Project ウィンドウからドラッグ (Drag from Project window) | オン | Project ウィンドウから Hierarchy や Scene ビューへドラッグしたインスタンスの、ルートの Transform オーバーライドをすべて元に戻します。 |
| スクリプトで生成 (Instantiated by script) | オン | スクリプトで作成したインスタンスの、プレハブと同じ値のオーバーライドを元に戻します。`Undo.RegisterCreatedObjectUndo` に登録された生成 (Ctrl+Z で取り除けるもの) だけが検出されます。 |
| 複製 / 貼り付け (Duplicate / Paste) | オフ | Duplicate (Ctrl+D) や Copy と Paste で作成したインスタンスの、プレハブと同じ値のオーバーライドを元に戻します。 |
| 名前に番号を付けない (Don't number names) | オフ | ドラッグしたインスタンスはプレハブ名のまま、複製 / 貼り付けのコピーは元のオブジェクト名のままにし、"(1)" のような番号を付けません。同じ親の下に同名のオブジェクトが並ぶと見分けにくく、`Transform.Find` は最初の 1 つしか返しません。 |
| 親の変更 (Reparent) | オフ | インスタンスを新しい親の下へ移したときに、ルートの Transform オーバーライドをすべて元に戻します。インスタンスはプレハブのローカル値に戻るため、ワールド位置が変わり、意図したオーバーライドも失われます。 |
| ごくわずかな浮動小数点の差を同じ値とみなす (Treat tiny float differences as equal) | オン | プレハブと比較するとき、差が許容誤差以下の値は同じ値として扱います。 |
| 許容誤差 (Tolerance) | 0.0001 | 同じ値として扱う差の最大値で、0 から 0.01 の範囲です。 |

設定は `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` に保存されます。チームと設定を共有するには、**このファイルをコミットしてください**。共有は双方向です。誰かがガードをオフにしてこのファイルをコミットすれば、全員でオフになります。ディスク上のファイルが変わった場合 (たとえば pull のあと) は自動で反映されます。ファイルが読み取り専用またはロックされている場合、Unity はチェックアウトを試みます。それができなければ Console に警告を出し、変更は保存されません。

ウィンドウ上部の **言語 (Language)** メニューは `EditorPrefs` に保存される個人設定で、チームとは共有されません。**自動 (エディター設定) (Auto (Editor))** は Unity エディターの言語に従い、対応していなければ英語になります。Console のメッセージは常に英語です。

<a id="cleanup"></a>
## クリーンアップ

設定ウィンドウで **不要なオーバーライドのクリーンアップ (Clean Up Redundant Overrides)** をクリックします。

1. プレイモード中は実行できません。未保存のシーンとプレハブは先に保存する必要があり、未保存のものが残っているとクリーンアップは中止してその旨を知らせます。
2. `Assets/` 以下のすべてのプレハブとシーンを、何も変更せずにスキャンし、不要なオーバーライドを数えます。スキャンはキャンセルできます。
3. 確認ダイアログに、変更されるオーバーライドとファイルの数、使用する許容誤差、編集できないファイルの数が表示されます。閉じているシーンは Undo できないため、先に作業をコミットしてください。
4. 確認すると、編集できないファイルは可能ならチェックアウトされ、読み取り専用のままのファイルはスキップされて書き込まれません。それ以外のファイルはクリーンアップして保存され、キャンセルできる進行状況バーが表示されます。
5. 開いていたシーンは元に戻り、要約が Console に出力されます。

**元に戻すもの:** プレハブインスタンスの任意のオブジェクトとコンポーネントのオーバーライドで (シーンでもプレハブアセットでも、入れ子の深さを問わず、Prefab Variant のルートを含む)、値が元のプレハブと同じか、差が許容誤差以下のもの。回転のヒント `m_LocalEulerAnglesHint` は、同じオブジェクトの回転と一緒に元に戻します。

**元に戻さないもの:** 値がプレハブと異なるオーバーライド、プレハブにもう存在しないプロパティのレコード、`[SerializeReference]` のデータ、追加または削除されたコンポーネントと GameObject、`Packages/` 以下のアセット、チェックアウトできなかったファイル。

<a id="faq"></a>
## FAQ

<details>
<summary><b>そもそも Unity はなぜこれらのオーバーライドを作るのですか?</b></summary>

Unity は、すべてのプレハブインスタンスのルートの位置、回転、名前を「デフォルトのオーバーライド」として扱います。プレハブと同じ値でも常にインスタンスに保存され、Overrides メニューには表示されません。そのため、あとでプレハブを変更しても、先に配置したインスタンスは動いたり名前が変わったりしません。
</details>

<details>
<summary><b>意図して付けたオーバーライドも削除されますか?</b></summary>

配置時には削除されません。ただし、オプトインの **親の変更 (Reparent)** だけは例外で、ルートの Transform オーバーライドをすべて元に戻します。インスタンスを配置したあとに付けたオーバーライドは残ります。クリーンアップが削除するのは、値がプレハブと同じオーバーライドだけです。意図してプレハブと同じ値にしたオーバーライドは、うっかり付いたものと区別できないため、同じように削除されます。
</details>

<details>
<summary><b>プレハブ内のインスタンスに、なぜレコードが 1 つ残るのですか?</b></summary>

プレハブアセットの内部では、オーバーライドがまったくない状態で保存されたネストしたインスタンス (またはバリアントのルート) について、Unity がデフォルトのオーバーライドをすべて書き直します。これを防ぐため、レコードを 1 つだけ残します。ルートの回転ヒントの x 成分 (`m_LocalEulerAnglesHint.x`) で、値はプレハブ自身のものに設定されます。これはエディター専用の表示用の値で、Overrides メニューには表示されず、太字にもなりません。回転は引き続きプレハブに追従します。シーンではレコードは残りません。
</details>

<details>
<summary><b>自作のエディターツールで作成したインスタンスにも使えますか?</b></summary>

はい。ツールが新しいオブジェクトを `Undo.RegisterCreatedObjectUndo` に登録していれば使えます。Ctrl+Z が効くように、ほとんどのツールはそうしています。Undo に登録せずに作成されたオブジェクトは Unity から通知されないため、ガードには見えません。
</details>

<details>
<summary><b>ビルドやプレイモードに影響しますか?</b></summary>

いいえ。すべてエディター専用のアセンブリに入っています。ビルドには何も追加されず、クリーンアップもプレイモード中は実行を拒否します。
</details>

<details>
<summary><b>ガードをチームで共有したり、オフにしたりするには?</b></summary>

`ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` をコミットします。それを pull した全員に、**有効にする (Enabled)** を含めて同じ設定が適用されます。
</details>

## 制限事項

- スクリプトで作成したインスタンスは、`Undo.RegisterCreatedObjectUndo` に登録されている場合にだけ検出されます。
- 複製 / 貼り付け (Duplicate / Paste) は Unity の Undo グループ名から検出します。Unity のバージョンで名前が変わると、コピーはスクリプトで作成したインスタンスとして処理されます。また、Undo グループ名が "Paste ..." のようなツールは複製 / 貼り付けとして処理されます。
- スクリプトが `Undo.RegisterCreatedObjectUndo` からフレーム終了までの間に `Undo.IncrementCurrentGroup` を呼ぶと、配置と元に戻す処理が別々の Undo ステップになります。
- 新しく作成された親 (それ自身はプレハブインスタンスではないもの) の下に置かれたプレハブインスタンスは処理されません (たとえば、スクリプトが空の GameObject を作って 1 ステップで中身を入れる場合)。
- プレハブアセットの内部では、本来オーバーライドがなくなるはずのインスタンスに回転ヒントのレコードが 1 つ残ります (FAQ を参照)。あとでプレハブの回転が変わると、Inspector では同じ回転が別の等価な角度で表示されることがあります。
- 名前に番号を付けない (Don't number names) は、プレハブと、Unity の番号を除いた名前で、コピーの元を探します。探す順序は、コピーの直前 (Duplicate が置く場所)、最後の選択、コピーの兄弟オブジェクトの順です。どれも見つからなければ、コピーは番号なしの名前になります。
- クリーンアップは、変更したプレハブとシーンをそれぞれ丸ごと保存し直すため、バージョン管理の差分に Unity の再シリアライズによる無関係な変更が含まれることがあります。

## コントリビュート

不具合の報告やプルリクエストは [Issues](https://github.com/sobaklab/prefab-override-guard/issues) で歓迎します。

## ライセンス

[MIT](../../LICENSE)。Copyright (c) 2026 Sobak Lab.
