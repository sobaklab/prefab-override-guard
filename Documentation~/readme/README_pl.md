<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · **Polski** · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Ikona Prefab Override Guard">

# Prefab Override Guard

### Nie pozwól, by Unity nadpisywało instancje prefabów w chwili ich umieszczenia.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Szybki start](#quick-start) · [Funkcje](#features) · [Ustawienia](#settings) · [Czyszczenie](#cleanup) · [FAQ](#faq)

</div>

---

Gdy wrzucasz prefab na scenę lub do innego prefaba, Unity po cichu zapisuje pozycję, rotację i nazwę korzenia instancji jako **nadpisania (overrides)**. Od tej chwili edycja prefaba nie przesuwa ani nie zmienia nazwy takiej instancji: musisz ją odszukać i ręcznie nacisnąć **Revert**, a każda pominięta instancja staje się błędem.

Prefab Override Guard usuwa te automatyczne nadpisania zaraz po umieszczeniu instancji, dzięki czemu instancje nadal podążają za swoim prefabem. Jeśli naprawdę chcesz, aby instancja się różniła, zmień ją samodzielnie, a to nadpisanie zostanie zachowane. Narzędzie ma też czyszczenie jednym kliknięciem dla zbędnych nadpisań, które już leżą w Twoim projekcie.

## Przed / Po

<table>
  <tr>
    <th>Przed: domyślne zachowanie Unity</th>
    <th>Po: z Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Przed: umieszczona instancja dostaje nadpisania Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Po: umieszczona instancja zachowuje wartości prefaba"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Szybki start

1. W Unity otwórz **Window > Package Manager**, kliknij **+** i wybierz **Add package from git URL...**.
2. Wklej adres URL i kliknij **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. To wszystko: ochrona jest domyślnie włączona. Przeciągnij prefab na scenę lub do prefaba, a jego korzeń Transform nie będzie miał nadpisań.
4. Opcjonalnie: otwórz **Tools > Prefab Override Guard > Settings**, aby zmienić zakres obsługi, i raz uruchom **Clean Up Redundant Overrides**, aby uporządkować istniejący projekt.

Wymaga Unity 2022.3 lub nowszego. Tylko edytor; nic nie trafia do Twoich buildów.

<a id="features"></a>
## Funkcje

- **Ochrona przy umieszczaniu.** Gdy instancja prefaba zostaje umieszczona, Unity zapisuje jej korzeń Transform/RectTransform oraz nazwę korzenia. Ochrona natychmiast je cofa, razem z każdym innym nadpisaniem na umieszczonej instancji, którego wartość jest równa wartości w prefabie. Obsługiwane akcje:
  - **Drag from Project window** (przeciąganie z okna Project; domyślnie włączone): cofane są wszystkie nadpisania korzenia Transform, także przy upuszczeniu w widoku Scene. Instancja trafia na pozycję prefaba, a nie na pozycję kursora.
  - **Instantiated by script** (utworzone przez skrypt; domyślnie włączone): cofane są tylko nadpisania równe wartościom prefaba, więc wartości ustawione przez skrypt celowo zostają.
  - **Duplicate / Paste** (duplikowanie / wklejanie; domyślnie wyłączone): cofane są tylko nadpisania równe wartościom prefaba; celowe nadpisania na kopii zostają.
  - **Reparent** (zmiana rodzica; domyślnie wyłączone): wszystkie nadpisania korzenia Transform są cofane, gdy instancja zostaje przeniesiona pod nowego rodzica. Zmiana kolejności pod tym samym rodzicem nie jest zmianą rodzica.
- **Don't number names** (bez numerowania nazw; domyślnie wyłączone). Unity dodaje numer, np. "(1)", gdy upuszczasz prefab obok obiektu o tej samej nazwie oraz przy duplikowaniu lub wklejaniu. Przy tej opcji upuszczona instancja zachowuje nazwę prefaba, a kopia nazwę oryginalnego obiektu, bez nadpisania nazwy, gdy jest ona równa nazwie prefaba.
- **Jeden krok Undo.** Cofnięcie nadpisań jest częścią kroku Undo umieszczenia, więc jedno Ctrl+Z cofa oba. Same Undo i Redo nigdy nie uruchamiają ochrony.
- **Sceny i Prefab Mode.** Działa w obu, na dowolnej głębokości zagnieżdżenia.
- **Czyszczenie.** Jedno polecenie usuwa zbędne nadpisania (wartości równe prefabowi) ze wszystkich scen i prefabów w `Assets/`, najpierw podając liczbę z próbnego przebiegu i prosząc o potwierdzenie.
- **Przyjazne dla zespołu.** Ustawienia są w jednym pliku JSON w `ProjectSettings/`, który możesz zatwierdzić w repozytorium.
- **Zlokalizowany interfejs.** Okno ustawień jest dostępne po angielsku, japońsku, koreańsku oraz w chińskim uproszczonym i tradycyjnym, a domyślnie podąża za językiem edytora.

<a id="how-it-works"></a>
## Jak to działa

- Ochrona nasłuchuje `ObjectChangeEvents` w Unity dla utworzonych i przeniesionych do nowego rodzica obiektów oraz operacji przeciągnij i upuść w Hierarchy i widoku Scene, aby rozpoznać, jak instancja została umieszczona.
- Następnie edytuje listę modyfikacji właściwości instancji za pomocą `PrefabUtility.SetPropertyModifications`, usuwając wpisy dodane przez Unity. Nic, co widzisz, się nie zmienia poza wartościami, które dana akcja miała cofnąć.
- Duplicate / Paste jest rozpoznawane po nazwie grupy Undo w Unity. Zlokalizowane edytory są obsługiwane przez odczyt przetłumaczonych nazw z własnych plików `.po` edytora.
- Właściwości korzenia Transform cofane niezależnie od wartości (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, a w RectTransform dodatkowo `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` i `m_Pivot`. Każda inna właściwość jest cofana tylko wtedy, gdy jej wartość jest równa wartości w prefabie.
- Zagnieżdżone instancje prefabów wewnątrz umieszczanego prefaba nie są ruszane; ich nadpisania należą do tego assetu prefaba.

<a id="settings"></a>
## Ustawienia

Otwórz **Tools > Prefab Override Guard > Settings**. Zmiany są zapisywane natychmiast.

| Ustawienie | Domyślnie | Opis |
|------------|-----------|------|
| **Enabled** | Włączone | Włącza lub wyłącza ochronę przy umieszczaniu. Gdy wyłączona, nic nie jest obsługiwane. |
| **Drag from Project window** | Włączone | Cofa wszystkie nadpisania korzenia Transform na instancjach przeciągniętych z okna Project do Hierarchy lub widoku Scene. |
| **Instantiated by script** | Włączone | Cofa nadpisania równe wartościom prefaba na instancjach tworzonych przez skrypty. Wykrywane są tylko obiekty zarejestrowane przez `Undo.RegisterCreatedObjectUndo` (aby Ctrl+Z mógł je usunąć). |
| **Duplicate / Paste** | Wyłączone | Cofa nadpisania równe wartościom prefaba na instancjach utworzonych przez Duplicate (Ctrl+D) lub Copy i Paste. |
| **Don't number names** | Wyłączone | Przeciągnięte instancje zachowują nazwę prefaba, a kopie z Duplicate / Paste nazwę oryginalnego obiektu, bez numeru typu "(1)". Obiekty o tej samej nazwie pod jednym rodzicem trudniej odróżnić, a `Transform.Find` zwraca tylko pierwszy z nich. |
| **Reparent** | Wyłączone | Cofa wszystkie nadpisania korzenia Transform, gdy instancja zostaje przeniesiona pod nowego rodzica. Instancja przeskakuje do lokalnych wartości prefaba, więc zmienia się jej pozycja w świecie, a celowe nadpisania przepadają. |
| **Treat tiny float differences as equal** | Włączone | Przy porównaniu z prefabem wartości różniące się nie więcej niż o tolerancję uznawane są za równe. |
| **Tolerance** | 0.0001 | Największa różnica uznawana za równość, od 0 do 0.01. |

Ustawienia są zapisane w `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Zatwierdź ten plik** w repozytorium, aby dzielić ustawienia z zespołem. Działa to w obie strony: jeśli ktoś wyłączy ochronę i zatwierdzi plik, będzie wyłączona dla wszystkich. Zmiany pliku na dysku (na przykład po pull) są wykrywane automatycznie. Jeśli plik jest tylko do odczytu lub zablokowany, Unity próbuje go wyewidencjonować; w przeciwnym razie w Console pojawia się ostrzeżenie, a zmiana nie zostaje zapisana.

Menu **Language** u góry okna to osobista preferencja zapisana w `EditorPrefs`, niewspółdzielona z zespołem. **Auto (Editor)** podąża za językiem edytora Unity, a gdy go nie obsługuje, używa angielskiego. Komunikaty w Console są zawsze po angielsku.

<a id="cleanup"></a>
## Czyszczenie

Kliknij **Clean Up Redundant Overrides** w oknie ustawień.

1. Nie działa w Play Mode. Niezapisane sceny i prefaby trzeba najpierw zapisać; jeśli cokolwiek jest wciąż niezapisane, czyszczenie zatrzymuje się i informuje o tym.
2. Każdy prefab i każda scena w `Assets/` są skanowane bez żadnych zmian, a zbędne nadpisania są liczone. Skanowanie można anulować.
3. Okno potwierdzenia pokazuje, ile nadpisań i plików zostanie zmienionych, jakiej tolerancji użyto i ile plików nie da się edytować. Zamkniętych scen nie można cofnąć, więc najpierw zatwierdź swoją pracę w repozytorium.
4. Po potwierdzeniu pliki, których nie można edytować, są w miarę możliwości wyewidencjonowywane; pliki, które pozostają tylko do odczytu, są pomijane i nigdy nie są zapisywane. Pozostałe pliki są czyszczone i zapisywane, z paskiem postępu, który można anulować.
5. Otwarte wcześniej sceny są przywracane, a podsumowanie trafia do Console.

**Cofane:** nadpisania na dowolnym obiekcie i komponencie instancji prefaba (w scenach i assetach prefabów, na dowolnej głębokości zagnieżdżenia, w tym korzenie Prefab Variant), których wartość jest równa wartości w prefabie źródłowym lub różni się nie więcej niż o tolerancję. Wskazówka rotacji `m_LocalEulerAnglesHint` jest cofana razem z rotacją tego samego obiektu.

**Niecofane:** nadpisania, których wartość różni się od prefaba; wpisy dla właściwości, których prefab już nie ma; dane `[SerializeReference]`; dodane lub usunięte komponenty i GameObjecty; assety w `Packages/`; pliki, których nie udało się wyewidencjonować.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Dlaczego Unity w ogóle tworzy te nadpisania?</b></summary>

Unity traktuje pozycję, rotację i nazwę korzenia każdej instancji prefaba jako "domyślne nadpisania": są zawsze zapisane na instancji, nawet gdy są równe prefabowi, i są ukryte w menu Overrides. Dlatego późniejsza zmiana prefaba nie przesuwa ani nie zmienia nazw instancji umieszczonych wcześniej.
</details>

<details>
<summary><b>Czy usunie nadpisania, które zrobiłem celowo?</b></summary>

Nie przy umieszczaniu, z wyjątkiem opcjonalnego źródła **Reparent**, które cofa wszystkie nadpisania korzenia Transform. Nadpisania wykonane po umieszczeniu instancji są zachowywane. Czyszczenie usuwa tylko nadpisania, których wartość jest równa prefabowi; nadpisania celowo ustawionego na wartość prefaba nie da się odróżnić od przypadkowego, więc jest usuwane również.
</details>

<details>
<summary><b>Dlaczego na instancjach wewnątrz prefaba nadal zostaje jeden wpis?</b></summary>

Wewnątrz assetu prefaba Unity przepisuje wszystkie domyślne nadpisania zagnieżdżonej instancji (lub korzenia wariantu), która jest zapisana bez żadnych nadpisań. Aby temu zapobiec, zachowywany jest jeden wpis: składowa x wskazówki rotacji korzenia (`m_LocalEulerAnglesHint.x`), ustawiona na własną wartość prefaba. To wartość wyświetlana tylko w edytorze, ukryta w menu Overrides, a nic nie jest pogrubione. Rotacja nadal podąża za prefabem. W scenach żaden wpis nie jest zachowywany.
</details>

<details>
<summary><b>Czy działa z instancjami tworzonymi przez moje narzędzia edytora?</b></summary>

Tak, jeśli narzędzie rejestruje nowy obiekt przez `Undo.RegisterCreatedObjectUndo`, co robi większość narzędzi, aby Ctrl+Z działało. Obiekty utworzone bez rejestracji Undo nie są zgłaszane przez Unity, więc ochrona ich nie widzi.
</details>

<details>
<summary><b>Czy wpływa na moje buildy lub Play Mode?</b></summary>

Nie. Wszystko jest w assembly przeznaczonym tylko dla edytora. Nic nie trafia do buildów, a czyszczenie odmawia uruchomienia w Play Mode.
</details>

<details>
<summary><b>Jak udostępnić lub wyłączyć ochronę dla mojego zespołu?</b></summary>

Zatwierdź `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Każdy, kto go pobierze, dostaje te same ustawienia, w tym **Enabled**.
</details>

## Ograniczenia

- Instancje tworzone przez skrypty są wykrywane tylko wtedy, gdy zostały zarejestrowane przez `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste jest wykrywane po nazwach grup Undo w Unity. Jeśli jakaś wersja Unity je zmieni, kopie są traktowane jak instancje utworzone przez skrypt; narzędzie, którego grupa Undo ma nazwę w stylu "Paste ...", jest traktowane jak Duplicate / Paste.
- Jeśli skrypt wywoła `Undo.IncrementCurrentGroup` między `Undo.RegisterCreatedObjectUndo` a końcem klatki, umieszczenie i cofnięcie nadpisań staną się osobnymi krokami Undo.
- Instancje prefabów umieszczone pod nowo utworzonym rodzicem, który sam nie jest instancją prefaba (na przykład skrypt, który tworzy pusty GameObject i wypełnia go w jednym kroku), nie są przetwarzane.
- Wewnątrz assetu prefaba instancja, która inaczej nie miałaby żadnych nadpisań, zachowuje jeden wpis wskazówki rotacji (zobacz FAQ). Jeśli rotacja prefaba zmieni się później, Inspector może pokazywać tę samą rotację w innych, lecz równoważnych kątach.
- Don't number names znajduje oryginał kopii według prefaba i nazwy bez numeru Unity: najpierw tuż przed kopią (tam, gdzie umieszcza ją Duplicate), potem w ostatnim zaznaczeniu, a potem wśród rodzeństwa kopii. Jeśli nic nie zostanie znalezione, kopia dostaje nazwę bez numeru.
- Czyszczenie ponownie zapisuje każdy zmieniony prefab i każdą scenę w całości, więc różnice w systemie kontroli wersji mogą zawierać niezwiązaną reserializację wykonaną przez Unity.

## Współtworzenie

Zgłoszenia błędów i pull requesty są mile widziane w [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Licencja

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
