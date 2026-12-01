<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · **Urdu (Roman)** · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard ka icon">

# Prefab Override Guard

### Prefab instances ko place karte hi Unity ko unhein override karne se roken.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Fori shuruaat](#quick-start) · [Khasusiyat](#features) · [Settings](#settings) · [Safai](#cleanup) · [FAQ](#faq)

</div>

---

Jab aap kisi prefab ko scene mein ya kisi doosre prefab mein drop karte hain, to Unity khamoshi se instance ki root position, rotation aur naam ko **overrides** ke taur par record kar leta hai. Us ke baad prefab mein tabdeeli karne se instance na hilta hai na uska naam badalta hai: aapko use dhoondh kar haath se **Revert** dabana parta hai, aur jo instance chhoot jaye wo bug ban jata hai.

Prefab Override Guard instance place hote hi in khud-kaar overrides ko hata deta hai, taake instances apne prefab ke mutabiq chalte rahein. Agar aap waqai chahte hain ke koi instance mukhtalif ho, to use khud badal dein aur wo override barqarar rahega. Is mein ek click ki safai ka option bhi hai jo aapke project mein pehle se maujood faltu overrides hata deta hai.

## Before / After

<table>
  <tr>
    <th>Pehle: Unity ka default</th>
    <th>Baad mein: Prefab Override Guard ke saath</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Pehle: place kiye gaye instance par Position overrides lag jate hain"></td>
    <td><img src="../assets/after.gif" width="288" alt="Baad mein: place kiya gaya instance prefab ki values barqarar rakhta hai"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Fori shuruaat

1. Unity mein **Window > Package Manager** kholein, **+** par click karein aur **Add package from git URL...** chunein.
2. URL paste karein aur **Add** par click karein:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Bas: guard pehle se on hota hai. Kisi prefab ko scene ya prefab mein drag karein aur uske root Transform par koi override nahi hoga.
4. Ikhtiyari: kya handle hoga ye badalne ke liye **Tools > Prefab Override Guard > Settings** kholein, aur maujooda project ko saaf karne ke liye ek baar **Clean Up Redundant Overrides** chalayein.

Unity 2022.3 ya naya version darkar hai. Sirf Editor ke liye; aapki builds mein kuch shamil nahi hota.

<a id="features"></a>
## Khasusiyat

- **Placement guard.** Jab prefab instance place hota hai, Unity uska root Transform/RectTransform aur root ka naam record karta hai. Guard unhein foran revert kar deta hai, saath hi place kiye gaye instance ke wo tamam doosre overrides bhi jinki value prefab ke barabar ho. Handle hone wale actions:
  - **Drag from Project window** (default mein on): root Transform ke tamam overrides revert hote hain, Scene view mein drop karne par bhi. Instance prefab ki position par place hota hai, mouse ki position par nahi.
  - **Instantiated by script** (default mein on): sirf wo overrides revert hote hain jo prefab ke barabar hon, taake script ne jaan-boojh kar jo values set ki hain wo bachi rahein.
  - **Duplicate / Paste** (default mein off): sirf wo overrides revert hote hain jo prefab ke barabar hon; copy par jaan-boojh kar kiye gaye overrides barqarar rehte hain.
  - **Reparent** (default mein off): jab instance ko naye parent ke neeche le jaya jaye to root Transform ke tamam overrides revert hote hain. Usi parent ke neeche tarteeb badalna reparent nahi hai.
- **Don't number names** (default mein off). Jab aap prefab ko usi naam wale object ke paas drop karte hain, ya duplicate ya paste karte hain, to Unity naam mein "(1)" jaisa number jorh deta hai. Is option ke saath drop kiya gaya instance prefab ka naam rakhta hai aur copy asal object ka naam rakhti hai, aur jab wo naam prefab ke naam ke barabar ho to naam ka override nahi banta.
- **Ek Undo step.** Revert placement ke Undo step ka hissa hota hai, is liye ek Ctrl+Z dono ko undo kar deta hai. Undo aur Redo khud kabhi guard ko trigger nahi karte.
- **Scenes aur Prefab Mode.** Dono mein kaam karta hai, nesting ki kisi bhi gehrai par.
- **Cleanup.** Ek command `Assets/` ke neeche har scene aur prefab se faltu overrides (jinki value prefab ke barabar ho) hata deti hai, pehle dry-run ki ginti aur tasdeeq ke saath.
- **Team ke liye aasaan.** Settings `ProjectSettings/` ke neeche ek JSON file mein rehti hain jise aap commit kar sakte hain.
- **Maqami zabaan ki UI.** Settings window English, Japanese, Korean, Simplified Chinese aur Traditional Chinese mein maujood hai, aur default mein editor ki zabaan ke mutabiq chalti hai.

<a id="how-it-works"></a>
## Ye kaise kaam karta hai

- Guard ye jaanne ke liye ke instance kaise place hua, Unity ke `ObjectChangeEvents` ko (bane hue aur dobara parent kiye gaye objects ke liye), aur Hierarchy aur Scene view par drag-and-drop ko sunta hai.
- Phir wo `PrefabUtility.SetPropertyModifications` ke zariye instance ki property modification list ko edit karta hai aur Unity ke shamil kiye hue records hata deta hai. Un values ke siwa jinhein action ko revert karna tha, aapko nazar aane wali koi cheez nahi badalti.
- Duplicate / Paste ko Unity ke Undo group ke naam se pehchana jata hai. Maqami zabaan wale editors ke liye tarjuma shuda naam editor ki apni `.po` files se parh liye jate hain.
- Root Transform ki wo properties jo value ki parwah kiye baghair revert hoti hain (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, aur RectTransform par `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` aur `m_Pivot`. Baqi har property sirf tab revert hoti hai jab uski value prefab ke barabar ho.
- Place kiye gaye prefab ke andar maujood nested prefab instances ko chheda nahi jata; unke overrides us prefab asset ke hain.

<a id="settings"></a>
## Settings

**Tools > Prefab Override Guard > Settings** kholein. Tabdeeliyan foran save ho jati hain.

| Setting | Default | Tafseel |
|---------|---------|---------|
| Enabled | On | Placement guard ko on ya off karta hai. Off hone par kuch bhi handle nahi hota. |
| Drag from Project window | On | Project window se Hierarchy ya Scene view mein drag kiye gaye instances ke root Transform ke tamam overrides revert karta hai. |
| Instantiated by script | On | Scripts se bane instances par prefab ke barabar overrides revert karta hai. Sirf wo creations pakdi jati hain jo `Undo.RegisterCreatedObjectUndo` se register hon (taake Ctrl+Z unhein hata sake). |
| Duplicate / Paste | Off | Duplicate (Ctrl+D) ya Copy aur Paste se bane instances par prefab ke barabar overrides revert karta hai. |
| Don't number names | Off | Drag kiye gaye instances prefab ka naam rakhte hain aur Duplicate / Paste ki copies asal object ka naam rakhti hain, "(1)" jaisa number lagaye baghair. Ek parent ke neeche ek hi naam ke objects mein farq karna mushkil hota hai, aur `Transform.Find` sirf pehla object lautata hai. |
| Reparent | Off | Instance ko naye parent ke neeche le jane par root Transform ke tamam overrides revert karta hai. Instance prefab ki local values par chala jata hai, is liye uski world position badal jati hai aur jaan-boojh kar kiye gaye overrides zaya ho jate hain. |
| Treat tiny float differences as equal | On | Prefab se mawazna karte waqt, jin values mein farq tolerance se zyada na ho unhein barabar mana jata hai. |
| Tolerance | 0.0001 | Wo sab se bara farq jise barabar mana jaye, 0 se 0.01 tak. |

Settings `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` mein store hoti hain. Settings ko apni team ke saath share karne ke liye is file ko **commit karein**. Ye dono taraf kaam karta hai: agar ek shakhs guard off karke file commit kar de, to wo sab ke liye off ho jata hai. Disk par file mein hone wali tabdeeliyan (maslan pull ke baad) khud ba khud utha li jati hain. Agar file read-only ya locked ho, to Unity use check out karne ki koshish karta hai; warna Console mein warning likhi jati hai aur tabdeeli save nahi hoti.

Window ke upar maujood **Language** menu zaati pasand hai jo `EditorPrefs` mein store hoti hai, team ke saath share nahi hoti. **Auto (Editor)** Unity Editor ki zabaan ke mutabiq chalta hai aur na milne par English par aa jata hai. Console ke paigham hamesha English mein hote hain.

<a id="cleanup"></a>
## Safai (Cleanup)

Settings window mein **Clean Up Redundant Overrides** par click karein.

1. Ye Play Mode mein nahi chalta. Unsaved scenes aur prefabs pehle save karne hon ge; agar kuch ab bhi unsaved ho, to cleanup ruk jata hai aur aapko bata deta hai.
2. `Assets/` ke neeche har prefab aur scene ko kuch badle baghair scan kiya jata hai, aur faltu overrides ginay jate hain. Aap scan cancel kar sakte hain.
3. Tasdeeq ka dialog dikhata hai ke kitne overrides aur kitni files badlengi, kaunsa tolerance istemal ho raha hai, aur kitni files editable nahi hain. Band scenes ki tabdeeli undo nahi ho sakti, is liye pehle apna kaam commit kar lein.
4. Aapke tasdeeq karne ke baad, jo files editable nahi hain unhein mumkin ho to check out kiya jata hai; jo files read-only rahein unhein chhor diya jata hai, un par kabhi likha nahi jata. Baqi files saaf karke save ki jati hain, progress bar ke saath jise aap cancel kar sakte hain.
5. Jo scenes aapne khol rakhe thay wo bahal kar diye jate hain aur Console mein khulasa likh diya jata hai.

**Revert hota hai:** prefab instance ke kisi bhi object aur component par wo overrides (scenes aur prefab assets mein, nesting ki kisi bhi gehrai par, Prefab Variant roots samet) jinki value source prefab ke barabar ho, ya tolerance se zyada farq na rakhti ho. Rotation hint `m_LocalEulerAnglesHint` usi object ki rotation ke saath revert hota hai.

**Revert nahi hota:** wo overrides jinki value prefab se mukhtalif ho; un properties ke records jo ab prefab mein maujood nahi; `[SerializeReference]` data; shamil ya hataye gaye components aur GameObjects; `Packages/` ke neeche ke assets; wo files jinhein check out na kiya ja saka.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Unity ye overrides banata hi kyun hai?</b></summary>

Unity har prefab instance ki root position, rotation aur naam ko "default overrides" samajhta hai: wo hamesha instance par store hote hain, chahe prefab ke barabar hi hon, aur Overrides menu mein chhupe rehte hain. Isi liye baad mein prefab badalne se pehle place kiye gaye instances na hilte hain na unka naam badalta hai.
</details>

<details>
<summary><b>Kya ye mere jaan-boojh kar kiye gaye overrides bhi hata dega?</b></summary>

Placement par nahi, siwaye ikhtiyari **Reparent** source ke, jo root Transform ke tamam overrides revert karta hai. Instance place karne ke baad aap jo overrides karte hain wo barqarar rehte hain. Cleanup sirf wo overrides hatata hai jinki value prefab ke barabar ho; jis override ko aapne jaan-boojh kar prefab ki value ke barabar set kiya ho use ittefaqi override se alag nahi pehchana ja sakta, is liye wo bhi hata diya jata hai.
</details>

<details>
<summary><b>Prefab ke andar maujood instances par ab bhi ek record kyun rehta hai?</b></summary>

Prefab asset ke andar, Unity nested instance (ya variant root) ke har default override ko dobara likh deta hai agar wo bilkul bina overrides ke save ho. Isse bachne ke liye ek record rakha jata hai: root ke rotation hint ka x component (`m_LocalEulerAnglesHint.x`), jo prefab ki apni value par set hota hai. Ye sirf editor mein dikhne wali value hai, Overrides menu mein chhupi rehti hai, aur kuch bhi bold nahi dikhta. Rotation phir bhi prefab ke mutabiq rehti hai. Scenes mein koi record nahi rakha jata.
</details>

<details>
<summary><b>Kya ye mere editor tools se bane instances ke saath kaam karta hai?</b></summary>

Haan, agar tool naye object ko `Undo.RegisterCreatedObjectUndo` se register kare, jo zyada tar tools karte hain taake Ctrl+Z kaam kare. Jo objects Undo registration ke baghair bante hain unki Unity khabar nahi deta, is liye guard unhein dekh nahi sakta.
</details>

<details>
<summary><b>Kya ye meri builds ya Play Mode par asar daalta hai?</b></summary>

Nahi. Sab kuch sirf-editor assembly mein hai. Builds mein kuch shamil nahi hota, aur cleanup Play Mode mein chalne se inkar kar deta hai.
</details>

<details>
<summary><b>Apni team ke liye guard ko share ya off kaise karun?</b></summary>

`ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` ko commit karein. Jo bhi use pull karta hai use wahi settings milti hain, **Enabled** samet.
</details>

## Hudood (Limitations)

- Script se bane instances sirf tab pakde jate hain jab wo `Undo.RegisterCreatedObjectUndo` se register hon.
- Duplicate / Paste ka pata Unity ke Undo group ke naamon se chalta hai. Agar Unity ka koi version unke naam badal de, to copies ko script se bane instances ki tarah handle kiya jata hai; jis tool ka Undo group "Paste ..." jaisa naam rakhta ho use Duplicate / Paste ki tarah handle kiya jata hai.
- Agar koi script `Undo.RegisterCreatedObjectUndo` aur frame ke ikhtitam ke darmiyan `Undo.IncrementCurrentGroup` call kare, to placement aur revert alag alag Undo steps ban jate hain.
- Wo prefab instances jo kisi naye bane parent ke neeche place hon jo khud prefab instance nahi hai (maslan ek script jo khali GameObject banata hai aur use ek hi step mein bhar deta hai), process nahi kiye jate.
- Prefab asset ke andar, jis instance par warna koi override na hota, uspar rotation hint ka ek record rehta hai (FAQ dekhein). Agar baad mein prefab ki rotation badle, to Inspector wahi rotation mukhtalif magar barabar angles ke saath dikha sakta hai.
- Don't number names kisi copy ka asal prefab aur Unity ke number ke baghair naam se dhoondta hai: pehle copy se theek pehle (jahan Duplicate use rakhta hai), phir aakhri selection mein, phir copy ke siblings mein. Agar kuch na mile, to copy ko number ke baghair uska naam mil jata hai.
- Cleanup har badli hui prefab aur scene ko poora dobara save karta hai, is liye version control diffs mein Unity ki taraf se be-taalluq reserialization bhi shamil ho sakti hai.

## Hissa daalna (Contributing)

Bug reports aur pull requests [Issues](https://github.com/sobaklab/prefab-override-guard/issues) mein khush-amdeed hain.

## License

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
