<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · **Türkçe** · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard simgesi">

# Prefab Override Guard

### Unity'nin prefab örneklerinizi yerleştirdiğiniz anda override etmesini durdurun.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Hızlı başlangıç](#quick-start) · [Özellikler](#features) · [Ayarlar](#settings) · [Temizlik](#cleanup) · [SSS](#faq)

</div>

---

Bir prefab'ı sahneye ya da başka bir prefab'ın içine bıraktığınızda Unity, örneğin kök konumunu, rotasyonunu ve adını sessizce **override** olarak kaydeder. Bundan sonra o prefab'ı düzenlemek örneği artık taşımaz ya da yeniden adlandırmaz: örneği bulup **Revert**'e elle basmanız gerekir ve gözünüzden kaçan her örnek bir hataya dönüşür.

Prefab Override Guard, bir örnek yerleştirilir yerleştirilmez bu otomatik override'ları kaldırır; böylece örnekler prefab'larını izlemeye devam eder. Bir örneğin gerçekten farklı olmasını istiyorsanız kendiniz değiştirin, o override kalır. Ayrıca projenizde zaten duran gereksiz override'lar için tek tıklamalık bir temizlik de sunar.

## Öncesi / Sonrası

<table>
  <tr>
    <th>Öncesi: Unity'nin varsayılanı</th>
    <th>Sonrası: Prefab Override Guard ile</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Öncesi: yerleştirilen örnek Position override'ları alır"></td>
    <td><img src="../assets/after.gif" width="288" alt="Sonrası: yerleştirilen örnek prefab'ın değerlerini korur"></td>
  </tr>
</table>

<a id="quick-start"></a>

## Hızlı başlangıç

1. Unity'de **Window > Package Manager**'ı açın, **+** simgesine tıklayın ve **Add package from git URL...** seçeneğini seçin.
2. URL'yi yapıştırın ve **Add**'e tıklayın:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Hepsi bu: koruma varsayılan olarak açıktır. Bir prefab'ı sahneye ya da bir prefab'ın içine sürükleyin; kök Transform'unda hiç override olmayacaktır.
4. İsteğe bağlı: neyin işleneceğini değiştirmek için **Tools > Prefab Override Guard > Settings**'ı açın ve mevcut bir projeyi düzene sokmak için **Clean Up Redundant Overrides**'ı bir kez çalıştırın.

Unity 2022.3 veya üstü gerekir. Yalnızca Editor'de çalışır; build'lerinize hiçbir şey eklenmez.

<a id="features"></a>

## Özellikler

- **Yerleştirme koruması.** Bir prefab örneği yerleştirildiğinde Unity, kök Transform/RectTransform'unu ve kök adını kaydeder. Koruma bunları, yerleştirilen örnekteki değeri prefab'a eşit olan diğer tüm override'larla birlikte hemen geri alır. İşlenen eylemler:
  - **Drag from Project window** (varsayılan olarak açık): tüm kök Transform override'ları geri alınır; Scene görünümüne bırakmalar da dahildir. Örnek, fare konumuna değil prefab'ın konumuna yerleştirilir.
  - **Instantiated by script** (varsayılan olarak açık): yalnızca prefab'a eşit olan override'lar geri alınır; bu yüzden script'in bilerek ayarladığı değerler korunur.
  - **Duplicate / Paste** (varsayılan olarak kapalı): yalnızca prefab'a eşit olan override'lar geri alınır; kopyadaki bilinçli override'lar korunur.
  - **Reparent** (varsayılan olarak kapalı): bir örnek yeni bir parent'ın altına taşındığında tüm kök Transform override'ları geri alınır. Aynı parent altında yeniden sıralamak reparent sayılmaz.
- **Don't number names** (varsayılan olarak kapalı). Unity, bir prefab'ı aynı ada sahip bir nesnenin yanına bıraktığınızda, ayrıca çoğalttığınızda veya yapıştırdığınızda "(1)" gibi bir numara ekler. Bu seçenekle bırakılan örnek prefab'ın adını, kopya ise orijinal nesnenin adını korur; ad prefab'ınkine eşitse ad override'ı da oluşmaz.
- **Tek Undo adımı.** Geri alma işlemi, yerleştirmenin Undo adımının parçasıdır; yani tek bir Ctrl+Z ikisini birden geri alır. Undo ve Redo'nun kendisi korumayı asla tetiklemez.
- **Sahneler ve Prefab Mode.** Her ikisinde de, her iç içe geçme derinliğinde çalışır.
- **Temizlik.** Tek bir komut, `Assets/` altındaki tüm sahnelerden ve prefab'lardan gereksiz override'ları (prefab'a eşit değerleri) kaldırır; önce deneme çalıştırması sayımı ve onay adımı vardır.
- **Ekip dostu.** Ayarlar, `ProjectSettings/` altında commit edebileceğiniz tek bir JSON dosyasında tutulur.
- **Yerelleştirilmiş arayüz.** Ayarlar penceresi İngilizce, Japonca, Korece, Basitleştirilmiş Çince ve Geleneksel Çince olarak sunulur ve varsayılan olarak Editor'ün diline uyar.

<a id="how-it-works"></a>

## Nasıl çalışır

- Koruma, bir örneğin nasıl yerleştirildiğini anlamak için oluşturulan ve yeniden parent'lanan nesneler için Unity'nin `ObjectChangeEvents` olaylarını, ayrıca Hierarchy ve Scene görünümündeki sürükle-bırak işlemlerini dinler.
- Ardından, Unity'nin eklediği kayıtları silerek örneğin özellik değişiklik listesini `PrefabUtility.SetPropertyModifications` ile düzenler. Eylemin geri almak üzere tasarlandığı değerler dışında gördüğünüz hiçbir şey değişmez.
- Duplicate / Paste, Unity'nin Undo grup adından tanınır. Yerelleştirilmiş Editor'ler, çevrilmiş adların Editor'ün kendi `.po` dosyalarından okunmasıyla desteklenir.
- Değerinden bağımsız olarak geri alınan kök Transform özellikleri (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`; ayrıca bir RectTransform üzerinde `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` ve `m_Pivot`. Diğer tüm özellikler yalnızca değeri prefab'a eşit olduğunda geri alınır.
- Yerleştirilen prefab'ın içindeki iç içe prefab örneklerine dokunulmaz; onların override'ları o prefab asset'ine aittir.

<a id="settings"></a>

## Ayarlar

**Tools > Prefab Override Guard > Settings**'ı açın. Değişiklikler anında kaydedilir.

| Ayar | Varsayılan | Açıklama |
|---------|---------|-------------|
| Enabled | On | Yerleştirme korumasını açar ya da kapatır. Kapalıyken hiçbir şey işlenmez. |
| Drag from Project window | On | Project penceresinden Hierarchy'ye veya Scene görünümüne sürüklenen örneklerdeki tüm kök Transform override'larını geri alır. |
| Instantiated by script | On | Script'lerle oluşturulan örneklerde prefab'a eşit olan override'ları geri alır. Yalnızca `Undo.RegisterCreatedObjectUndo` ile kaydedilen oluşturmalar (böylece Ctrl+Z bunları kaldırabilir) algılanır. |
| Duplicate / Paste | Off | Duplicate (Ctrl+D) ya da Copy ve Paste ile oluşturulan örneklerde prefab'a eşit olan override'ları geri alır. |
| Don't number names | Off | Sürüklenen örnekler prefab'ın adını, Duplicate / Paste kopyaları ise orijinal nesnenin adını "(1)" gibi bir numara olmadan korur. Aynı parent altındaki aynı adlı nesneleri ayırt etmek zorlaşır ve `Transform.Find` yalnızca ilkini döndürür. |
| Reparent | Off | Bir örnek yeni bir parent'ın altına taşındığında tüm kök Transform override'larını geri alır. Örnek prefab'ın yerel değerlerine oturur; dolayısıyla dünya konumu değişir ve bilinçli override'lar kaybolur. |
| Treat tiny float differences as equal | On | Prefab ile karşılaştırırken, farkı tolerans değerini aşmayan değerler eşit sayılır. |
| Tolerance | 0.0001 | Eşit sayılan en büyük fark; 0 ile 0.01 arasındadır. |

Ayarlar `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` dosyasında saklanır. Ayarları ekibinizle paylaşmak için **bu dosyayı commit edin**. Bu iki yönlü çalışır: biri korumayı kapatıp dosyayı commit ederse herkes için kapanır. Diskteki dosyada yapılan değişiklikler (örneğin bir pull'dan sonra) otomatik olarak alınır. Dosya salt okunur ya da kilitliyse Unity onu check out etmeyi dener; olmazsa Console'a bir uyarı yazılır ve değişiklik kaydedilmez.

Pencerenin üstündeki **Language** menüsü, `EditorPrefs` içinde saklanan kişisel bir tercihtir ve ekiple paylaşılmaz. **Auto (Editor)**, Unity Editor'ün dilini izler ve bulunamazsa İngilizceye döner. Console mesajları her zaman İngilizcedir.

<a id="cleanup"></a>

## Temizlik

Ayarlar penceresinde **Clean Up Redundant Overrides**'a tıklayın.

1. Play Mode'da çalışmaz. Kaydedilmemiş sahneler ve prefab'lar önce kaydedilmelidir; hâlâ kaydedilmemiş bir şey varsa temizlik durur ve sizi uyarır.
2. `Assets/` altındaki her prefab ve sahne hiçbir şeyi değiştirmeden taranır ve gereksiz override'lar sayılır. Taramayı iptal edebilirsiniz.
3. Bir onay penceresi kaç override'ın ve kaç dosyanın değişeceğini, kullanılan toleransı ve kaç dosyanın düzenlenemez olduğunu gösterir. Kapalı sahnelerdeki değişiklikler geri alınamaz, bu yüzden önce çalışmanızı commit edin.
4. Onayladıktan sonra düzenlenemeyen dosyalar mümkünse check out edilir; salt okunur kalan dosyalar atlanır, asla yazılmaz. Diğer dosyalar temizlenip kaydedilir; iptal edebileceğiniz bir ilerleme çubuğu gösterilir.
5. Açık olan sahneleriniz geri yüklenir ve Console'a bir özet yazılır.

**Geri alınanlar:** bir prefab örneğinin herhangi bir nesnesi ve bileşeni üzerindeki (sahnelerde ve prefab asset'lerinde, her iç içe geçme derinliğinde, Prefab Variant kökleri dahil) değeri kaynak prefab'a eşit olan ya da tolerans değerini aşmayacak kadar farklı olan override'lar. `m_LocalEulerAnglesHint` rotasyon ipucu, aynı nesnenin rotasyonuyla birlikte geri alınır.

**Geri alınmayanlar:** değeri prefab'dan farklı olan override'lar; prefab'ın artık sahip olmadığı özelliklere ait kayıtlar; `[SerializeReference]` verisi; eklenmiş ya da kaldırılmış bileşenler ve GameObject'ler; `Packages/` altındaki asset'ler; check out edilemeyen dosyalar.

<a id="faq"></a>

## SSS

<details>
<summary><b>Unity bu override'ları neden oluşturuyor?</b></summary>

Unity, her prefab örneğinin kök konumunu, rotasyonunu ve adını "varsayılan override" olarak ele alır: prefab'a eşit olsalar bile örnekte her zaman saklanırlar ve Overrides menüsünden gizlenirler. Bu yüzden prefab'ı sonradan değiştirmek, daha önce yerleştirilmiş örnekleri taşımaz ya da yeniden adlandırmaz.
</details>

<details>
<summary><b>Bilerek yaptığım override'ları da kaldırır mı?</b></summary>

Yerleştirme sırasında hayır; yalnızca tüm kök Transform override'larını geri alan, isteğe bağlı **Reparent** kaynağı bunun dışındadır. Bir örneği yerleştirdikten sonra yaptığınız override'lar korunur. Temizlik yalnızca değeri prefab'a eşit olan override'ları kaldırır; bilerek prefab ile aynı değere ayarladığınız bir override, yanlışlıkla oluşmuş olandan ayırt edilemez, bu yüzden o da kaldırılır.
</details>

<details>
<summary><b>Prefab'ın içindeki örneklerde neden hâlâ bir kayıt var?</b></summary>

Bir prefab asset'inin içinde Unity, hiç override'ı olmadan kaydedilen iç içe bir örneğin (ya da variant kökünün) tüm varsayılan override'larını yeniden yazar. Bunu önlemek için tek bir kayıt tutulur: kökün rotasyon ipucunun x bileşeni (`m_LocalEulerAnglesHint.x`), prefab'ın kendi değerine ayarlanır. Bu yalnızca Editor'de görüntülenen bir değerdir, Overrides menüsünden gizlidir ve hiçbir şey kalın yazılmaz. Rotasyon yine prefab'ı izler. Sahnelerde hiçbir kayıt tutulmaz.
</details>

<details>
<summary><b>Editor araçlarımın oluşturduğu örneklerle çalışır mı?</b></summary>

Evet, araç yeni nesneyi `Undo.RegisterCreatedObjectUndo` ile kaydediyorsa; Ctrl+Z'nin çalışması için çoğu araç bunu yapar. Undo kaydı olmadan oluşturulan nesneleri Unity bildirmez, dolayısıyla koruma onları göremez.
</details>

<details>
<summary><b>Build'lerimi veya Play Mode'u etkiler mi?</b></summary>

Hayır. Her şey yalnızca Editor'e ait bir assembly içindedir. Build'lere hiçbir şey eklenmez ve temizlik Play Mode'da çalışmayı reddeder.
</details>

<details>
<summary><b>Korumayı ekibim için nasıl paylaşır ya da kapatırım?</b></summary>

`ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` dosyasını commit edin. Onu çeken herkes, **Enabled** dahil aynı ayarları alır.
</details>

## Sınırlamalar

- Script ile oluşturulan örnekler yalnızca `Undo.RegisterCreatedObjectUndo` ile kaydedildiklerinde algılanır.
- Duplicate / Paste, Unity'nin Undo grup adlarından algılanır. Bir Unity sürümü bu adları değiştirirse kopyalar script ile oluşturulmuş örnekler gibi işlenir; Undo grubunun adı "Paste ..." gibi olan bir araç da Duplicate / Paste olarak işlenir.
- Bir script, `Undo.RegisterCreatedObjectUndo` ile karenin sonu arasında `Undo.IncrementCurrentGroup` çağırırsa, yerleştirme ve geri alma ayrı Undo adımları olur.
- Kendisi bir prefab örneği olmayan, yeni oluşturulmuş bir parent'ın altına yerleştirilen prefab örnekleri (örneğin boş bir GameObject oluşturup tek adımda dolduran bir script) işlenmez.
- Bir prefab asset'inin içinde, aksi halde hiç override'ı olmayacak bir örnek, bir rotasyon ipucu kaydını korur (bkz. SSS). Prefab'ın rotasyonu sonradan değişirse Inspector aynı rotasyonu farklı ama eşdeğer açılarla gösterebilir.
- Don't number names, bir kopyanın orijinalini prefab'a ve Unity'nin numarası olmadan ada göre bulur: önce kopyanın hemen öncesinde (Duplicate'in yerleştirdiği yer), sonra son seçimde, sonra kopyanın kardeşleri arasında. Hiçbiri bulunamazsa kopya numarasız adını alır.
- Temizlik, değişen her prefab'ı ve sahneyi bütün olarak yeniden kaydeder; bu yüzden sürüm kontrolü diff'leri Unity'nin ilgisiz yeniden serileştirmelerini içerebilir.

## Katkıda bulunma

Hata raporları ve pull request'ler [Issues](https://github.com/sobaklab/prefab-override-guard/issues) üzerinde memnuniyetle karşılanır.

## Lisans

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
