<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · **Italiano** · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Icona di Prefab Override Guard">

# Prefab Override Guard

### Impedisci a Unity di creare override sulle istanze dei tuoi prefab nel momento in cui le posizioni.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Avvio rapido](#quick-start) · [Funzionalità](#features) · [Impostazioni](#settings) · [Pulizia](#cleanup) · [FAQ](#faq)

</div>

---

Quando trascini un prefab in una scena o in un altro prefab, Unity registra silenziosamente posizione, rotazione e nome della radice dell'istanza come **override**. Da quel momento, modificare il prefab non sposta né rinomina più l'istanza: devi trovarla e premere **Revert** a mano, e ogni istanza che ti sfugge diventa un bug.

Prefab Override Guard rimuove questi override automatici non appena l'istanza viene posizionata, così le istanze continuano a seguire il loro prefab. Se vuoi davvero che un'istanza sia diversa, modificala tu stesso e quell'override resterà. Include anche una pulizia con un solo clic per gli override ridondanti già presenti nel tuo progetto.

## Before / After

<table>
  <tr>
    <th>Prima: il comportamento predefinito di Unity</th>
    <th>Dopo: con Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Prima: l'istanza posizionata riceve override di Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Dopo: l'istanza posizionata mantiene i valori del prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Avvio rapido

1. In Unity, apri **Window > Package Manager**, fai clic su **+** e scegli **Add package from git URL...**.
2. Incolla l'URL e fai clic su **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Fatto: la protezione è attiva per impostazione predefinita. Trascina un prefab in una scena o in un prefab e il Transform della sua radice non avrà override.
4. Facoltativo: apri **Tools > Prefab Override Guard > Settings** per cambiare cosa viene gestito ed esegui una volta **Clean Up Redundant Overrides** per mettere in ordine un progetto esistente.

Richiede Unity 2022.3 o successivo. Solo Editor; nulla viene aggiunto alle tue build.

<a id="features"></a>
## Funzionalità

- **Protezione al posizionamento.** Quando un'istanza di prefab viene posizionata, Unity registra il Transform/RectTransform della radice e il suo nome. La protezione li ripristina subito, insieme a qualsiasi altro override dell'istanza appena posizionata il cui valore è uguale a quello del prefab. Azioni gestite:
  - **Drag from Project window** (attiva per impostazione predefinita): tutti gli override del Transform della radice vengono ripristinati, compresi i rilasci nella Scene view. L'istanza viene posizionata nella posizione del prefab, non in quella del mouse.
  - **Instantiated by script** (attiva per impostazione predefinita): vengono ripristinati solo gli override uguali al prefab, quindi i valori impostati di proposito dallo script vengono mantenuti.
  - **Duplicate / Paste** (disattivata per impostazione predefinita): vengono ripristinati solo gli override uguali al prefab; gli override intenzionali sulla copia vengono mantenuti.
  - **Reparent** (disattivata per impostazione predefinita): tutti gli override del Transform della radice vengono ripristinati quando un'istanza viene spostata sotto un nuovo genitore. Riordinarla sotto lo stesso genitore non è un reparent.
- **Don't number names** (disattivata per impostazione predefinita). Unity aggiunge un numero come "(1)" quando rilasci un prefab accanto a un oggetto con lo stesso nome, e quando duplichi o incolli. Con questa opzione un'istanza rilasciata mantiene il nome del prefab e una copia mantiene il nome dell'oggetto originale, senza override del nome quando quel nome è uguale a quello del prefab.
- **Un solo passaggio di Undo.** Il ripristino fa parte del passaggio di Undo del posizionamento, quindi un solo Ctrl+Z annulla entrambi. Undo e Redo non attivano mai la protezione.
- **Scene e Prefab Mode.** Funziona in entrambi, a qualsiasi livello di annidamento.
- **Pulizia.** Un solo comando rimuove gli override ridondanti (valori uguali al prefab) da ogni scena e prefab sotto `Assets/`, con un conteggio di prova (dry-run) e una conferma preliminari.
- **Pensato per i team.** Le impostazioni risiedono in un unico file JSON in `ProjectSettings/` che puoi sottoporre a commit.
- **Interfaccia localizzata.** La finestra delle impostazioni è disponibile in inglese, giapponese, coreano, cinese semplificato e cinese tradizionale, e segue per impostazione predefinita la lingua dell'editor.

<a id="how-it-works"></a>
## Come funziona

- La protezione ascolta gli `ObjectChangeEvents` di Unity per gli oggetti creati e riassegnati a un nuovo genitore, e il drag-and-drop nella Hierarchy e nella Scene view, per capire come è stata posizionata un'istanza.
- Poi modifica la lista delle modifiche alle proprietà dell'istanza con `PrefabUtility.SetPropertyModifications`, rimuovendo i record aggiunti da Unity. Non cambia nulla di ciò che vedi, tranne i valori che l'azione doveva ripristinare.
- Duplicate / Paste viene riconosciuto dal nome del gruppo di Undo di Unity. Gli editor localizzati sono supportati leggendo i nomi tradotti dai file `.po` dell'editor stesso.
- Proprietà del Transform della radice ripristinate qualunque sia il loro valore (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, più `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` e `m_Pivot` su un RectTransform. Ogni altra proprietà viene ripristinata solo quando il suo valore è uguale a quello del prefab.
- Le istanze di prefab annidate dentro il prefab posizionato non vengono toccate; i loro override appartengono a quell'asset prefab.

<a id="settings"></a>
## Impostazioni

Apri **Tools > Prefab Override Guard > Settings**. Le modifiche vengono salvate immediatamente.

| Impostazione | Predefinito | Descrizione |
|---------|---------|-------------|
| Enabled | On | Attiva o disattiva la protezione al posizionamento. Se disattivata, nulla viene gestito. |
| Drag from Project window | On | Ripristina tutti gli override del Transform della radice sulle istanze trascinate dalla finestra Project nella Hierarchy o nella Scene view. |
| Instantiated by script | On | Ripristina gli override uguali al prefab sulle istanze create da script. Vengono rilevate solo le creazioni registrate con `Undo.RegisterCreatedObjectUndo` (così Ctrl+Z può rimuoverle). |
| Duplicate / Paste | Off | Ripristina gli override uguali al prefab sulle istanze create con Duplicate (Ctrl+D) o con Copia e Incolla. |
| Don't number names | Off | Le istanze trascinate mantengono il nome del prefab e le copie di Duplicate / Paste mantengono il nome dell'oggetto originale, senza un numero come "(1)". Gli oggetti con lo stesso nome sotto un unico genitore sono più difficili da distinguere, e `Transform.Find` restituisce solo il primo. |
| Reparent | Off | Ripristina tutti gli override del Transform della radice quando un'istanza viene spostata sotto un nuovo genitore. L'istanza si adatta ai valori locali del prefab, quindi la sua posizione nel mondo cambia e gli override intenzionali vengono persi. |
| Treat tiny float differences as equal | On | Nel confronto con il prefab, i valori che differiscono al massimo della tolleranza contano come uguali. |
| Tolerance | 0.0001 | La differenza massima considerata uguale, da 0 a 0.01. |

Le impostazioni sono salvate in `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Fai il commit di questo file** per condividere le impostazioni con il tuo team. Funziona in entrambe le direzioni: se una persona disattiva la protezione e fa il commit del file, la protezione è disattivata per tutti. Le modifiche al file su disco (per esempio dopo un pull) vengono rilevate automaticamente. Se il file è di sola lettura o bloccato, Unity prova a eseguirne il check out; altrimenti viene scritto un avviso nella Console e la modifica non viene salvata.

Il menu **Language** nella parte superiore della finestra è una preferenza personale salvata in `EditorPrefs`, non condivisa con il team. **Auto (Editor)** segue la lingua di Unity Editor e ripiega sull'inglese. I messaggi della Console sono sempre in inglese.

<a id="cleanup"></a>
## Pulizia

Fai clic su **Clean Up Redundant Overrides** nella finestra delle impostazioni.

1. Non viene eseguita in Play Mode. Le scene e i prefab non salvati devono essere salvati prima; se qualcosa non è ancora salvato, la pulizia si ferma e te lo segnala.
2. Ogni prefab e scena sotto `Assets/` viene analizzato senza modificare nulla, e gli override ridondanti vengono contati. Puoi annullare l'analisi.
3. Una finestra di conferma mostra quanti override e quanti file verranno modificati, la tolleranza in uso e quanti file non sono modificabili. Le scene chiuse non possono essere annullate, quindi fai prima il commit del tuo lavoro.
4. Dopo la conferma, i file non modificabili vengono sottoposti a check out se possibile; i file che restano di sola lettura vengono saltati e mai scritti. Gli altri file vengono puliti e salvati, con una barra di avanzamento che puoi annullare.
5. Le scene che avevi aperto vengono ripristinate e un riepilogo viene scritto nella Console.

**Ripristinati:** gli override su qualsiasi oggetto e componente di un'istanza di prefab (in scene e asset prefab, a qualsiasi livello di annidamento, comprese le radici di Prefab Variant) il cui valore è uguale al prefab di origine o differisce al massimo della tolleranza. L'hint di rotazione `m_LocalEulerAnglesHint` viene ripristinato insieme alla rotazione dello stesso oggetto.

**Non ripristinati:** gli override il cui valore differisce dal prefab; i record di proprietà che il prefab non ha più; i dati `[SerializeReference]`; i componenti e i GameObject aggiunti o rimossi; gli asset sotto `Packages/`; i file di cui non è stato possibile fare il check out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Perché Unity crea questi override?</b></summary>

Unity tratta posizione, rotazione e nome della radice di ogni istanza di prefab come "default override": vengono sempre memorizzati sull'istanza, anche quando sono uguali al prefab, e sono nascosti dal menu Overrides. Per questo motivo modificare il prefab in seguito non sposta né rinomina le istanze posizionate in precedenza.
</details>

<details>
<summary><b>Rimuoverà gli override che ho creato di proposito?</b></summary>

Non al posizionamento, tranne con la sorgente facoltativa **Reparent**, che ripristina tutti gli override del Transform della radice. Gli override che crei dopo aver posizionato un'istanza vengono mantenuti. La pulizia rimuove solo gli override il cui valore è uguale al prefab; un override che hai impostato deliberatamente allo stesso valore del prefab non si distingue da uno accidentale, quindi viene rimosso anch'esso.
</details>

<details>
<summary><b>Perché resta comunque un record sulle istanze all'interno di un prefab?</b></summary>

All'interno di un asset prefab, Unity riscrive ogni default override di un'istanza annidata (o di una radice di variante) salvata senza alcun override. Per evitarlo viene mantenuto un record: la componente x dell'hint di rotazione della radice (`m_LocalEulerAnglesHint.x`), impostata sul valore del prefab stesso. È un valore di visualizzazione solo per l'editor, è nascosto dal menu Overrides e nulla viene mostrato in grassetto. La rotazione continua a seguire il prefab. Nelle scene non viene mantenuto alcun record.
</details>

<details>
<summary><b>Funziona con le istanze create dai miei strumenti per l'editor?</b></summary>

Sì, se lo strumento registra il nuovo oggetto con `Undo.RegisterCreatedObjectUndo`, cosa che la maggior parte degli strumenti fa perché Ctrl+Z funzioni. Gli oggetti creati senza registrazione in Undo non vengono segnalati da Unity, quindi la protezione non può vederli.
</details>

<details>
<summary><b>Influisce sulle mie build o sul Play Mode?</b></summary>

No. Tutto si trova in un assembly solo per l'editor. Nulla viene aggiunto alle build e la pulizia si rifiuta di essere eseguita in Play Mode.
</details>

<details>
<summary><b>Come condivido o disattivo la protezione per il mio team?</b></summary>

Fai il commit di `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Chiunque lo scarichi ottiene le stesse impostazioni, compreso **Enabled**.
</details>

## Limitazioni

- Le istanze create da script vengono rilevate solo se registrate con `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste viene rilevato dai nomi dei gruppi di Undo di Unity. Se una versione di Unity li rinomina, le copie vengono gestite come istanze create da script; uno strumento il cui gruppo di Undo si chiama come "Paste ..." viene gestito come Duplicate / Paste.
- Se uno script chiama `Undo.IncrementCurrentGroup` tra `Undo.RegisterCreatedObjectUndo` e la fine del frame, il posizionamento e il ripristino diventano passaggi di Undo separati.
- Le istanze di prefab posizionate sotto un genitore appena creato che a sua volta non è un'istanza di prefab (per esempio uno script che crea un GameObject vuoto e lo popola in un solo passaggio) non vengono elaborate.
- All'interno di un asset prefab, un'istanza che altrimenti non avrebbe override mantiene un record dell'hint di rotazione (vedi la FAQ). Se la rotazione del prefab cambia in seguito, l'Inspector può mostrare la stessa rotazione con angoli diversi ma equivalenti.
- Don't number names trova l'originale di una copia in base al prefab e al nome senza il numero di Unity: prima subito prima della copia (dove la mette Duplicate), poi nell'ultima selezione, poi tra i fratelli della copia. Se non ne trova nessuno, la copia riceve il proprio nome senza il numero.
- La pulizia salva di nuovo per intero ogni prefab e scena modificati, quindi i diff del controllo di versione possono includere riserializzazioni di Unity non correlate.

## Contribuire

Segnalazioni di bug e pull request sono benvenute in [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Licenza

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
