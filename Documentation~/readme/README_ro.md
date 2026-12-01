<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · **Română** · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Pictograma Prefab Override Guard">

# Prefab Override Guard

### Oprește Unity să suprascrie instanțele de prefab în momentul în care le plasezi.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Start rapid](#quick-start) · [Funcționalități](#features) · [Setări](#settings) · [Curățare](#cleanup) · [FAQ](#faq)

</div>

---

Când tragi un prefab într-o scenă sau în alt prefab, Unity înregistrează în tăcere poziția, rotația și numele rădăcinii instanței ca **overrides** (suprascrieri). De atunci, modificarea prefabului nu mai mută și nu mai redenumește instanța: trebuie să o cauți și să apeși **Revert** manual, iar orice instanță omisă devine un bug.

Prefab Override Guard elimină aceste suprascrieri automate imediat ce o instanță este plasată, astfel încât instanțele continuă să urmeze prefabul. Dacă vrei cu adevărat ca o instanță să difere, modific-o tu însuți și suprascrierea respectivă rămâne. Include și o curățare dintr-un singur clic pentru suprascrierile redundante care există deja în proiectul tău.

## Before / After

<table>
  <tr>
    <th>Înainte: setarea implicită din Unity</th>
    <th>După: cu Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Înainte: instanța plasată primește suprascrieri de Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="După: instanța plasată păstrează valorile prefabului"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Start rapid

1. În Unity, deschide **Window > Package Manager**, apasă **+** și alege **Add package from git URL...**.
2. Lipește URL-ul și apasă **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Atât: protecția este activată implicit. Trage un prefab într-o scenă sau într-un prefab, iar Transform-ul rădăcinii nu are suprascrieri.
4. Opțional: deschide **Tools > Prefab Override Guard > Settings** pentru a schimba ce este tratat și rulează o dată **Clean Up Redundant Overrides** pentru a pune ordine într-un proiect existent.

Necesită Unity 2022.3 sau mai nou. Doar pentru Editor; nu se adaugă nimic în build-urile tale.

<a id="features"></a>
## Funcționalități

- **Protecție la plasare.** Când o instanță de prefab este plasată, Unity înregistrează Transform-ul/RectTransform-ul rădăcinii și numele rădăcinii. Protecția le revine imediat la valorile prefabului, împreună cu orice altă suprascriere de pe instanța plasată a cărei valoare este egală cu cea din prefab. Acțiuni tratate:
  - **Drag from Project window** (activat implicit): toate suprascrierile Transform-ului rădăcinii sunt anulate, inclusiv la plasarea în Scene view. Instanța este plasată la poziția prefabului, nu la poziția mouse-ului.
  - **Instantiated by script** (activat implicit): sunt anulate doar suprascrierile egale cu cele din prefab, deci valorile setate intenționat de script sunt păstrate.
  - **Duplicate / Paste** (dezactivat implicit): sunt anulate doar suprascrierile egale cu cele din prefab; suprascrierile intenționate de pe copie sunt păstrate.
  - **Reparent** (dezactivat implicit): toate suprascrierile Transform-ului rădăcinii sunt anulate când o instanță este mutată sub un părinte nou. Reordonarea sub același părinte nu este reparent.
- **Don't number names** (dezactivat implicit). Unity adaugă un număr precum „(1)" când plasezi un prefab lângă un obiect cu același nume, precum și la duplicare sau lipire. Cu această opțiune, o instanță trasă păstrează numele prefabului, iar o copie păstrează numele obiectului original, fără suprascriere de nume atunci când acel nume este egal cu al prefabului.
- **Un singur pas de Undo.** Anularea face parte din pasul de Undo al plasării, deci un singur Ctrl+Z le desface pe amândouă. Undo și Redo în sine nu declanșează niciodată protecția.
- **Scene și Prefab Mode.** Funcționează în ambele, la orice nivel de imbricare.
- **Curățare.** O singură comandă elimină suprascrierile redundante (valori egale cu prefabul) din fiecare scenă și prefab aflat sub `Assets/`, cu un număr obținut printr-o rulare de probă și o confirmare înainte.
- **Prietenos cu echipa.** Setările se află într-un singur fișier JSON din `ProjectSettings/`, pe care îl poți comite.
- **Interfață localizată.** Fereastra de setări este disponibilă în engleză, japoneză, coreeană, chineză simplificată și chineză tradițională și urmează implicit limba editorului.

<a id="how-it-works"></a>
## Cum funcționează

- Protecția ascultă `ObjectChangeEvents` din Unity pentru obiectele create și mutate sub alt părinte, precum și drag-and-drop pe Hierarchy și Scene view, pentru a afla cum a fost plasată o instanță.
- Apoi editează lista de modificări de proprietăți a instanței cu `PrefabUtility.SetPropertyModifications`, eliminând înregistrările adăugate de Unity. Nu se schimbă nimic din ce vezi, în afară de valorile pe care acțiunea respectivă trebuia să le anuleze.
- Duplicate / Paste este recunoscut după numele grupului de Undo din Unity. Editoarele localizate sunt acceptate prin citirea numelor traduse din fișierele `.po` ale editorului.
- Proprietățile Transform ale rădăcinii care sunt anulate indiferent de valoare (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, plus `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` și `m_Pivot` pe un RectTransform. Orice altă proprietate este anulată doar când valoarea ei este egală cu cea din prefab.
- Instanțele de prefab imbricate în prefabul plasat nu sunt atinse; suprascrierile lor aparțin acelui asset de prefab.

<a id="settings"></a>
## Setări

Deschide **Tools > Prefab Override Guard > Settings**. Modificările se salvează imediat.

| Setare | Implicit | Descriere |
|--------|----------|-----------|
| Enabled | On | Pornește sau oprește protecția la plasare. Când este oprită, nu se tratează nimic. |
| Drag from Project window | On | Anulează toate suprascrierile Transform-ului rădăcinii pentru instanțele trase din fereastra Project în Hierarchy sau Scene view. |
| Instantiated by script | On | Anulează suprascrierile egale cu cele din prefab pentru instanțele create prin scripturi. Sunt detectate doar creările înregistrate cu `Undo.RegisterCreatedObjectUndo` (astfel încât Ctrl+Z să le poată elimina). |
| Duplicate / Paste | Off | Anulează suprascrierile egale cu cele din prefab pentru instanțele create cu Duplicate (Ctrl+D) sau Copy și Paste. |
| Don't number names | Off | Instanțele trase păstrează numele prefabului, iar copiile din Duplicate / Paste păstrează numele obiectului original, fără un număr precum „(1)". Obiectele cu același nume sub un singur părinte sunt mai greu de deosebit, iar `Transform.Find` returnează doar primul. |
| Reparent | Off | Anulează toate suprascrierile Transform-ului rădăcinii când o instanță este mutată sub un părinte nou. Instanța revine la valorile locale ale prefabului, deci poziția ei din lume se schimbă, iar suprascrierile intenționate se pierd. |
| Treat tiny float differences as equal | On | La compararea cu prefabul, valorile care diferă cu cel mult toleranța sunt considerate egale. |
| Tolerance | 0.0001 | Cea mai mare diferență tratată ca egalitate, de la 0 la 0.01. |

Setările sunt stocate în `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Comite acest fișier** pentru a partaja setările cu echipa. Funcționează în ambele sensuri: dacă o persoană oprește protecția și comite fișierul, ea este oprită pentru toți. Modificările fișierului de pe disc (de exemplu după un pull) sunt preluate automat. Dacă fișierul este doar în citire sau blocat, Unity încearcă să îl facă check out; altfel se scrie un avertisment în Console, iar modificarea nu se salvează.

Meniul **Language** din partea de sus a ferestrei este o preferință personală stocată în `EditorPrefs`, care nu se partajează cu echipa. **Auto (Editor)** urmează limba Unity Editor și revine la engleză dacă aceasta lipsește. Mesajele din Console sunt întotdeauna în engleză.

<a id="cleanup"></a>
## Curățare

Apasă **Clean Up Redundant Overrides** în fereastra de setări.

1. Nu rulează în Play Mode. Scenele și prefaburile nesalvate trebuie salvate mai întâi; dacă rămâne ceva nesalvat, curățarea se oprește și te anunță.
2. Fiecare prefab și fiecare scenă de sub `Assets/` este scanată fără a modifica nimic, iar suprascrierile redundante sunt numărate. Poți anula scanarea.
3. O fereastră de confirmare arată câte suprascrieri și câte fișiere se vor modifica, toleranța folosită și câte fișiere nu sunt editabile. Scenele închise nu pot fi anulate prin Undo, așa că comite-ți mai întâi munca.
4. După ce confirmi, fișierele needitabile sunt făcute check out dacă este posibil; fișierele care rămân doar în citire sunt sărite, niciodată scrise. Celelalte fișiere sunt curățate și salvate, cu o bară de progres pe care o poți anula.
5. Scenele pe care le aveai deschise sunt restaurate, iar un rezumat este scris în Console.

**Anulate:** suprascrierile de pe orice obiect și componentă a unei instanțe de prefab (în scene și în asset-uri de prefab, la orice nivel de imbricare, inclusiv rădăcinile de Prefab Variant) a căror valoare este egală cu cea din prefabul sursă sau diferă cu cel mult toleranța. Indiciul de rotație `m_LocalEulerAnglesHint` este anulat împreună cu rotația aceluiași obiect.

**Neanulate:** suprascrierile a căror valoare diferă de cea din prefab; înregistrările pentru proprietăți pe care prefabul nu le mai are; datele `[SerializeReference]`; componentele și GameObject-urile adăugate sau eliminate; asset-urile din `Packages/`; fișierele care nu au putut fi făcute check out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>De ce creează Unity aceste suprascrieri?</b></summary>

Unity tratează poziția, rotația și numele rădăcinii fiecărei instanțe de prefab drept „default overrides": sunt stocate mereu pe instanță, chiar și când sunt egale cu cele din prefab, și sunt ascunse din meniul Overrides. De aceea, modificarea ulterioară a prefabului nu mută și nu redenumește instanțele plasate mai devreme.
</details>

<details>
<summary><b>Va elimina suprascrierile pe care le-am făcut intenționat?</b></summary>

Nu la plasare, cu excepția sursei opționale **Reparent**, care anulează toate suprascrierile Transform-ului rădăcinii. Suprascrierile pe care le faci după plasarea unei instanțe sunt păstrate. Curățarea elimină doar suprascrierile a căror valoare este egală cu cea din prefab; o suprascriere setată deliberat la aceeași valoare ca prefabul nu poate fi deosebită de una accidentală, așa că este eliminată și ea.
</details>

<details>
<summary><b>De ce mai rămâne o înregistrare pe instanțele din interiorul unui prefab?</b></summary>

În interiorul unui asset de prefab, Unity rescrie fiecare default override al unei instanțe imbricate (sau al unei rădăcini de variantă) care este salvată fără nicio suprascriere. Pentru a preveni asta, se păstrează o singură înregistrare: componenta x a indiciului de rotație al rădăcinii (`m_LocalEulerAnglesHint.x`), setată la valoarea proprie a prefabului. Este o valoare de afișare doar pentru editor, este ascunsă din meniul Overrides și nimic nu apare cu aldin. Rotația urmează în continuare prefabul. În scene nu se păstrează nicio înregistrare.
</details>

<details>
<summary><b>Funcționează cu instanțele create de instrumentele mele de editor?</b></summary>

Da, dacă instrumentul înregistrează noul obiect cu `Undo.RegisterCreatedObjectUndo`, ceea ce fac majoritatea instrumentelor pentru ca Ctrl+Z să funcționeze. Obiectele create fără înregistrare Undo nu sunt raportate de Unity, deci protecția nu le poate vedea.
</details>

<details>
<summary><b>Afectează build-urile sau Play Mode?</b></summary>

Nu. Totul se află într-un assembly doar pentru editor. Nu se adaugă nimic în build-uri, iar curățarea refuză să ruleze în Play Mode.
</details>

<details>
<summary><b>Cum partajez sau dezactivez protecția pentru echipa mea?</b></summary>

Comite `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Toți cei care îl preiau primesc aceleași setări, inclusiv **Enabled**.
</details>

## Limitări

- Instanțele create prin script sunt detectate doar când sunt înregistrate cu `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste este detectat după numele grupurilor de Undo din Unity. Dacă o versiune de Unity le redenumește, copiile sunt tratate ca instanțe create prin script; un instrument al cărui grup de Undo are un nume de tipul „Paste ..." este tratat ca Duplicate / Paste.
- Dacă un script apelează `Undo.IncrementCurrentGroup` între `Undo.RegisterCreatedObjectUndo` și sfârșitul cadrului, plasarea și anularea devin pași de Undo separați.
- Instanțele de prefab plasate sub un părinte nou creat care nu este el însuși o instanță de prefab (de exemplu un script care creează un GameObject gol și îl completează dintr-un singur pas) nu sunt procesate.
- În interiorul unui asset de prefab, o instanță care altfel nu ar avea suprascrieri păstrează o înregistrare de indiciu de rotație (vezi FAQ). Dacă rotația prefabului se schimbă ulterior, Inspector-ul poate afișa aceeași rotație cu unghiuri diferite, dar echivalente.
- Don't number names găsește originalul unei copii după prefab și după nume, fără numărul Unity: mai întâi imediat înaintea copiei (unde o pune Duplicate), apoi în ultima selecție, apoi printre frații copiei. Dacă nu se găsește niciunul, copia primește numele fără număr.
- Curățarea resalvează integral fiecare prefab și scenă modificată, deci diferențele din controlul versiunilor pot include reserializări fără legătură făcute de Unity.

## Contribuții

Rapoartele de bug-uri și pull request-urile sunt binevenite în [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Licență

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
