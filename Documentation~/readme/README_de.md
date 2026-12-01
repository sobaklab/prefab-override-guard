<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · **Deutsch** · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Symbol von Prefab Override Guard">

# Prefab Override Guard

### Verhindert, dass Unity Ihre Prefab-Instanzen im Moment des Platzierens überschreibt.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Schnellstart](#quick-start) · [Funktionen](#features) · [Einstellungen](#settings) · [Bereinigung](#cleanup) · [FAQ](#faq)

</div>

---

Wenn Sie ein Prefab in eine Szene oder in ein anderes Prefab ziehen, speichert Unity Position, Rotation und Namen der Wurzel der Instanz stillschweigend als **Overrides**. Ab diesem Moment verschiebt oder benennt eine Änderung am Prefab die Instanz nicht mehr um: Sie müssen sie von Hand suchen und **Revert** drücken, und jede übersehene Instanz wird zum Bug.

Prefab Override Guard entfernt diese automatischen Overrides, sobald eine Instanz platziert wird, damit Instanzen ihrem Prefab weiter folgen. Wenn eine Instanz wirklich abweichen soll, ändern Sie sie selbst, und dieser Override bleibt erhalten. Außerdem gibt es eine Bereinigung per Klick für die überflüssigen Overrides, die bereits in Ihrem Projekt liegen.

## Vorher / Nachher

<table>
  <tr>
    <th>Vorher: Unitys Standardverhalten</th>
    <th>Nachher: mit Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Vorher: Die platzierte Instanz erhält Position-Overrides"></td>
    <td><img src="../assets/after.gif" width="288" alt="Nachher: Die platzierte Instanz behält die Werte des Prefabs"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Schnellstart

1. Öffnen Sie in Unity **Window > Package Manager**, klicken Sie auf **+** und wählen Sie **Add package from git URL...**.
2. Fügen Sie die URL ein und klicken Sie auf **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Das war's schon: Der Guard ist standardmäßig aktiv. Ziehen Sie ein Prefab in eine Szene oder in ein Prefab, und sein Wurzel-Transform hat keine Overrides.
4. Optional: Öffnen Sie **Tools > Prefab Override Guard > Settings**, um festzulegen, was behandelt wird, und führen Sie einmal **Clean Up Redundant Overrides** aus, um ein bestehendes Projekt aufzuräumen.

Erfordert Unity 2022.3 oder neuer. Nur im Editor; Ihren Builds wird nichts hinzugefügt.

<a id="features"></a>
## Funktionen

- **Platzierungs-Guard.** Wenn eine Prefab-Instanz platziert wird, speichert Unity ihr Wurzel-Transform/RectTransform und ihren Wurzelnamen. Der Guard setzt diese sofort zurück, ebenso jeden weiteren Override der platzierten Instanz, dessen Wert dem des Prefabs entspricht. Behandelte Aktionen:
  - **Drag from Project window** (standardmäßig an): Alle Overrides des Wurzel-Transforms werden zurückgesetzt, auch beim Ablegen in der Scene-Ansicht. Die Instanz wird an der Position des Prefabs platziert, nicht an der Mausposition.
  - **Instantiated by script** (standardmäßig an): Es werden nur Overrides zurückgesetzt, die dem Prefab entsprechen, sodass Werte, die das Skript absichtlich gesetzt hat, erhalten bleiben.
  - **Duplicate / Paste** (standardmäßig aus): Es werden nur Overrides zurückgesetzt, die dem Prefab entsprechen; absichtliche Overrides an der Kopie bleiben erhalten.
  - **Reparent** (standardmäßig aus): Alle Overrides des Wurzel-Transforms werden zurückgesetzt, wenn eine Instanz unter ein neues Parent-Objekt verschoben wird. Das Umsortieren unter demselben Parent ist kein Reparent.
- **Don't number names** (standardmäßig aus). Unity hängt eine Zahl wie „(1)“ an, wenn Sie ein Prefab neben ein Objekt mit gleichem Namen ziehen sowie beim Duplizieren oder Einfügen. Mit dieser Option behält eine abgelegte Instanz den Namen des Prefabs und eine Kopie den Namen des Originalobjekts, ohne Namens-Override, wenn dieser Name dem des Prefabs entspricht.
- **Ein einziger Undo-Schritt.** Das Zurücksetzen ist Teil des Undo-Schritts der Platzierung, sodass ein Strg+Z beides rückgängig macht. Undo und Redo selbst lösen den Guard nie aus.
- **Szenen und Prefab Mode.** Funktioniert in beiden, bei beliebiger Verschachtelungstiefe.
- **Bereinigung.** Ein Befehl entfernt überflüssige Overrides (Werte, die dem Prefab entsprechen) aus jeder Szene und jedem Prefab unter `Assets/`, zuvor mit einer Probezählung (Dry Run) und einer Bestätigung.
- **Teamfreundlich.** Die Einstellungen liegen in einer einzigen JSON-Datei unter `ProjectSettings/`, die Sie committen können.
- **Lokalisierte Oberfläche.** Das Einstellungsfenster ist auf Englisch, Japanisch, Koreanisch, Vereinfachtem Chinesisch und Traditionellem Chinesisch verfügbar und folgt standardmäßig der Sprache des Editors.

<a id="how-it-works"></a>
## Funktionsweise

- Der Guard hört auf die `ObjectChangeEvents` von Unity für erstellte und umgehängte Objekte sowie auf Drag-and-drop in der Hierarchy und in der Scene-Ansicht, um zu erkennen, wie eine Instanz platziert wurde.
- Anschließend bearbeitet er die Liste der Property-Modifikationen der Instanz mit `PrefabUtility.SetPropertyModifications` und entfernt die von Unity hinzugefügten Einträge. Sichtbar ändert sich nichts außer den Werten, die die jeweilige Aktion zurücksetzen sollte.
- Duplicate / Paste wird am Namen der Undo-Gruppe von Unity erkannt. Lokalisierte Editoren werden unterstützt, indem die übersetzten Namen aus den eigenen `.po`-Dateien des Editors gelesen werden.
- Wurzel-Transform-Properties, die unabhängig von ihrem Wert zurückgesetzt werden (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, dazu `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` und `m_Pivot` bei einem RectTransform. Jede andere Property wird nur zurückgesetzt, wenn ihr Wert dem des Prefabs entspricht.
- Verschachtelte Prefab-Instanzen innerhalb des platzierten Prefabs werden nicht angetastet; ihre Overrides gehören zu diesem Prefab-Asset.

<a id="settings"></a>
## Einstellungen

Öffnen Sie **Tools > Prefab Override Guard > Settings**. Änderungen werden sofort gespeichert.

| Einstellung | Standard | Beschreibung |
|-------------|----------|--------------|
| Enabled | On | Schaltet den Platzierungs-Guard ein oder aus. Ist er aus, wird nichts behandelt. |
| Drag from Project window | On | Setzt alle Overrides des Wurzel-Transforms bei Instanzen zurück, die aus dem Project-Fenster in die Hierarchy oder die Scene-Ansicht gezogen werden. |
| Instantiated by script | On | Setzt Overrides, die dem Prefab entsprechen, bei Instanzen zurück, die von Skripten erstellt wurden. Erkannt werden nur Erstellungen, die mit `Undo.RegisterCreatedObjectUndo` registriert sind (damit Strg+Z sie entfernen kann). |
| Duplicate / Paste | Off | Setzt Overrides, die dem Prefab entsprechen, bei Instanzen zurück, die mit Duplicate (Strg+D) oder Copy und Paste erstellt wurden. |
| Don't number names | Off | Gezogene Instanzen behalten den Namen des Prefabs, und Kopien aus Duplicate / Paste behalten den Namen des Originalobjekts, ohne eine Zahl wie „(1)“. Objekte mit gleichem Namen unter einem Parent sind schwerer zu unterscheiden, und `Transform.Find` liefert nur das erste. |
| Reparent | Off | Setzt alle Overrides des Wurzel-Transforms zurück, wenn eine Instanz unter ein neues Parent-Objekt verschoben wird. Die Instanz springt auf die lokalen Werte des Prefabs, sodass sich ihre Weltposition ändert und absichtliche Overrides verloren gehen. |
| Treat tiny float differences as equal | On | Beim Vergleich mit dem Prefab gelten Werte, die höchstens um die Toleranz abweichen, als gleich. |
| Tolerance | 0.0001 | Die größte Abweichung, die als gleich gilt, von 0 bis 0.01. |

Die Einstellungen werden in `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` gespeichert. **Committen Sie diese Datei**, um die Einstellungen mit Ihrem Team zu teilen. Das gilt in beide Richtungen: Schaltet jemand den Guard aus und committet die Datei, ist er für alle aus. Änderungen an der Datei auf der Festplatte (zum Beispiel nach einem Pull) werden automatisch übernommen. Ist die Datei schreibgeschützt oder gesperrt, versucht Unity, sie auszuchecken; andernfalls wird eine Warnung in die Console geschrieben und die Änderung nicht gespeichert.

Das Menü **Language** oben im Fenster ist eine persönliche Einstellung, die in `EditorPrefs` gespeichert und nicht mit dem Team geteilt wird. **Auto (Editor)** folgt der Sprache des Unity-Editors und fällt auf Englisch zurück. Meldungen in der Console sind immer auf Englisch.

<a id="cleanup"></a>
## Bereinigung

Klicken Sie im Einstellungsfenster auf **Clean Up Redundant Overrides**.

1. Sie läuft nicht im Play Mode. Ungespeicherte Szenen und Prefabs müssen vorher gespeichert werden; ist noch etwas ungespeichert, bricht die Bereinigung ab und weist Sie darauf hin.
2. Jedes Prefab und jede Szene unter `Assets/` wird ohne Änderungen durchsucht und die überflüssigen Overrides werden gezählt. Sie können den Scan abbrechen.
3. Ein Bestätigungsdialog zeigt, wie viele Overrides und Dateien sich ändern, die verwendete Toleranz und wie viele Dateien nicht bearbeitbar sind. Bei geschlossenen Szenen kann nichts rückgängig gemacht werden, daher sollten Sie zuerst Ihre Arbeit committen.
4. Nach Ihrer Bestätigung werden nicht bearbeitbare Dateien nach Möglichkeit ausgecheckt; Dateien, die schreibgeschützt bleiben, werden übersprungen und nie geschrieben. Die übrigen Dateien werden bereinigt und gespeichert, mit einem Fortschrittsbalken, den Sie abbrechen können.
5. Die Szenen, die Sie geöffnet hatten, werden wiederhergestellt und eine Zusammenfassung wird in die Console geschrieben.

**Zurückgesetzt:** Overrides an jedem Objekt und jeder Komponente einer Prefab-Instanz (in Szenen und Prefab-Assets, bei beliebiger Verschachtelungstiefe, einschließlich der Wurzeln von Prefab Variants), deren Wert dem des Quell-Prefabs entspricht oder höchstens um die Toleranz abweicht. Der Rotationshinweis `m_LocalEulerAnglesHint` wird zusammen mit der Rotation desselben Objekts zurückgesetzt.

**Nicht zurückgesetzt:** Overrides, deren Wert vom Prefab abweicht; Einträge für Properties, die das Prefab nicht mehr besitzt; `[SerializeReference]`-Daten; hinzugefügte oder entfernte Komponenten und GameObjects; Assets unter `Packages/`; Dateien, die nicht ausgecheckt werden konnten.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Warum erzeugt Unity diese Overrides überhaupt?</b></summary>

Unity behandelt Position, Rotation und Namen der Wurzel jeder Prefab-Instanz als „Default Overrides“: Sie werden immer an der Instanz gespeichert, auch wenn sie dem Prefab entsprechen, und sind im Overrides-Menü ausgeblendet. Deshalb verschiebt oder benennt eine spätere Änderung am Prefab früher platzierte Instanzen nicht um.
</details>

<details>
<summary><b>Entfernt es Overrides, die ich absichtlich gesetzt habe?</b></summary>

Nicht bei der Platzierung, außer bei der optionalen Quelle **Reparent**, die alle Overrides des Wurzel-Transforms zurücksetzt. Overrides, die Sie nach dem Platzieren einer Instanz vornehmen, bleiben erhalten. Die Bereinigung entfernt nur Overrides, deren Wert dem des Prefabs entspricht; ein Override, den Sie bewusst auf denselben Wert wie das Prefab gesetzt haben, lässt sich nicht von einem versehentlichen unterscheiden und wird daher ebenfalls entfernt.
</details>

<details>
<summary><b>Warum bleibt bei Instanzen innerhalb eines Prefabs trotzdem ein Eintrag?</b></summary>

Innerhalb eines Prefab-Assets schreibt Unity jeden Default Override einer verschachtelten Instanz (oder Variant-Wurzel) neu, die ganz ohne Overrides gespeichert wird. Um das zu verhindern, bleibt ein Eintrag erhalten: die x-Komponente des Rotationshinweises der Wurzel (`m_LocalEulerAnglesHint.x`), gesetzt auf den eigenen Wert des Prefabs. Es ist ein reiner Editor-Anzeigewert, er ist im Overrides-Menü ausgeblendet, und nichts wird fett dargestellt. Die Rotation folgt weiterhin dem Prefab. In Szenen bleibt kein Eintrag erhalten.
</details>

<details>
<summary><b>Funktioniert es mit Instanzen, die meine Editor-Tools erstellen?</b></summary>

Ja, wenn das Tool das neue Objekt mit `Undo.RegisterCreatedObjectUndo` registriert, was die meisten Tools tun, damit Strg+Z funktioniert. Objekte, die ohne Undo-Registrierung erstellt werden, meldet Unity nicht, daher kann der Guard sie nicht sehen.
</details>

<details>
<summary><b>Beeinflusst es meine Builds oder den Play Mode?</b></summary>

Nein. Alles liegt in einer Editor-only-Assembly. Builds wird nichts hinzugefügt, und die Bereinigung verweigert die Ausführung im Play Mode.
</details>

<details>
<summary><b>Wie teile ich den Guard mit meinem Team oder schalte ihn für alle aus?</b></summary>

Committen Sie `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Jeder, der sie pullt, erhält dieselben Einstellungen, einschließlich **Enabled**.
</details>

## Einschränkungen

- Von Skripten erstellte Instanzen werden nur erkannt, wenn sie mit `Undo.RegisterCreatedObjectUndo` registriert sind.
- Duplicate / Paste wird anhand der Undo-Gruppennamen von Unity erkannt. Benennt eine Unity-Version diese um, werden Kopien wie von Skripten erstellte Instanzen behandelt; ein Tool, dessen Undo-Gruppe wie „Paste ...“ heißt, wird als Duplicate / Paste behandelt.
- Ruft ein Skript zwischen `Undo.RegisterCreatedObjectUndo` und dem Ende des Frames `Undo.IncrementCurrentGroup` auf, werden Platzierung und Zurücksetzen zu getrennten Undo-Schritten.
- Prefab-Instanzen, die unter einem neu erstellten Parent platziert werden, der selbst keine Prefab-Instanz ist (zum Beispiel ein Skript, das ein leeres GameObject erstellt und es in einem Schritt befüllt), werden nicht verarbeitet.
- Innerhalb eines Prefab-Assets behält eine Instanz, die sonst keine Overrides hätte, einen Rotationshinweis-Eintrag (siehe FAQ). Ändert sich die Rotation des Prefabs später, zeigt der Inspector dieselbe Rotation unter Umständen mit anderen, aber gleichwertigen Winkeln.
- Don't number names findet das Original einer Kopie anhand des Prefabs und des Namens ohne Unitys Zahl: zuerst direkt vor der Kopie (wo Duplicate sie einfügt), dann in der letzten Auswahl, dann unter den Geschwistern der Kopie. Wird nichts gefunden, erhält die Kopie ihren Namen ohne die Zahl.
- Die Bereinigung speichert jedes geänderte Prefab und jede geänderte Szene als Ganzes neu, daher können Diffs in der Versionsverwaltung unzusammenhängende Neuserialisierungen durch Unity enthalten.

## Mitwirken

Fehlerberichte und Pull Requests sind in den [Issues](https://github.com/sobaklab/prefab-override-guard/issues) willkommen.

## Lizenz

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
