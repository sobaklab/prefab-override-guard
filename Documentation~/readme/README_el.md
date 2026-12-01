<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · **Ελληνικά** · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Εικονίδιο του Prefab Override Guard">

# Prefab Override Guard

### Μην αφήνετε το Unity να κάνει override στα instances των prefab σας από τη στιγμή που τα τοποθετείτε.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Γρήγορη εκκίνηση](#quick-start) · [Λειτουργίες](#features) · [Ρυθμίσεις](#settings) · [Εκκαθάριση](#cleanup) · [FAQ](#faq)

</div>

---

Όταν σύρετε ένα prefab σε μια σκηνή ή σε άλλο prefab, το Unity καταγράφει αθόρυβα τη θέση, την περιστροφή και το όνομα της ρίζας του instance ως **overrides**. Από εκείνη τη στιγμή, η επεξεργασία του prefab δεν μετακινεί ούτε μετονομάζει πια το instance: πρέπει να το βρείτε και να πατήσετε **Revert** με το χέρι, και κάθε instance που θα ξεχάσετε γίνεται bug.

Το Prefab Override Guard αφαιρεί αυτά τα αυτόματα overrides μόλις τοποθετηθεί ένα instance, ώστε τα instances να συνεχίζουν να ακολουθούν το prefab τους. Αν θέλετε πραγματικά ένα instance να διαφέρει, αλλάξτε το εσείς και αυτό το override παραμένει. Διαθέτει επίσης εκκαθάριση με ένα κλικ για τα περιττά overrides που υπάρχουν ήδη στο project σας.

## Before / After

<table>
  <tr>
    <th>Πριν: η προεπιλογή του Unity</th>
    <th>Μετά: με το Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Πριν: το instance που τοποθετήθηκε παίρνει overrides στο Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Μετά: το instance που τοποθετήθηκε διατηρεί τις τιμές του prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Γρήγορη εκκίνηση

1. Στο Unity, ανοίξτε **Window > Package Manager**, πατήστε **+** και επιλέξτε **Add package from git URL...**.
2. Επικολλήστε το URL και πατήστε **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Αυτό ήταν: η προστασία είναι ενεργή από προεπιλογή. Σύρετε ένα prefab σε μια σκηνή ή σε ένα prefab και το root Transform του δεν έχει overrides.
4. Προαιρετικά: ανοίξτε **Tools > Prefab Override Guard > Settings** για να αλλάξετε τι διαχειρίζεται, και εκτελέστε μία φορά το **Clean Up Redundant Overrides** για να τακτοποιήσετε ένα υπάρχον project.

Απαιτεί Unity 2022.3 ή νεότερο. Μόνο για τον Editor· τίποτα δεν προστίθεται στα builds σας.

<a id="features"></a>
## Λειτουργίες

- **Προστασία τοποθέτησης.** Όταν τοποθετείται ένα instance prefab, το Unity καταγράφει το root Transform/RectTransform και το όνομα της ρίζας του. Η προστασία τα επαναφέρει αμέσως, μαζί με κάθε άλλο override στο instance που μόλις τοποθετήθηκε και του οποίου η τιμή ισούται με την τιμή του prefab. Ενέργειες που διαχειρίζεται:
  - **Drag from Project window** (ενεργό από προεπιλογή): επαναφέρονται όλα τα overrides του root Transform, συμπεριλαμβανομένων των drops στο Scene view. Το instance τοποθετείται στη θέση του prefab, όχι στη θέση του ποντικιού.
  - **Instantiated by script** (ενεργό από προεπιλογή): επαναφέρονται μόνο τα overrides που ισούνται με το prefab, οπότε οι τιμές που όρισε σκόπιμα το script διατηρούνται.
  - **Duplicate / Paste** (ανενεργό από προεπιλογή): επαναφέρονται μόνο τα overrides που ισούνται με το prefab· τα σκόπιμα overrides στο αντίγραφο διατηρούνται.
  - **Reparent** (ανενεργό από προεπιλογή): επαναφέρονται όλα τα overrides του root Transform όταν ένα instance μετακινείται κάτω από νέο γονέα. Η αναδιάταξή του κάτω από τον ίδιο γονέα δεν είναι reparent.
- **Don't number names** (ανενεργό από προεπιλογή). Το Unity προσθέτει έναν αριθμό όπως "(1)" όταν αφήνετε ένα prefab δίπλα σε αντικείμενο με το ίδιο όνομα, καθώς και όταν κάνετε duplicate ή paste. Με αυτή την επιλογή ένα instance που αφέθηκε κρατά το όνομα του prefab και ένα αντίγραφο κρατά το όνομα του αρχικού αντικειμένου, χωρίς override ονόματος όταν το όνομα αυτό ισούται με του prefab.
- **Ένα βήμα Undo.** Η επαναφορά αποτελεί μέρος του βήματος Undo της τοποθέτησης, οπότε ένα Ctrl+Z αναιρεί και τα δύο. Τα ίδια το Undo και το Redo δεν ενεργοποιούν ποτέ την προστασία.
- **Σκηνές και Prefab Mode.** Λειτουργεί και στα δύο, σε οποιοδήποτε βάθος εμφώλευσης.
- **Εκκαθάριση.** Μία εντολή αφαιρεί τα περιττά overrides (τιμές ίσες με το prefab) από κάθε σκηνή και prefab κάτω από το `Assets/`, με προηγούμενο μέτρημα dry-run και επιβεβαίωση.
- **Φιλικό προς τις ομάδες.** Οι ρυθμίσεις βρίσκονται σε ένα αρχείο JSON κάτω από το `ProjectSettings/`, το οποίο μπορείτε να κάνετε commit.
- **Τοπικοποιημένο UI.** Το παράθυρο ρυθμίσεων είναι διαθέσιμο στα αγγλικά, ιαπωνικά, κορεατικά, απλοποιημένα κινεζικά και παραδοσιακά κινεζικά, και ακολουθεί από προεπιλογή τη γλώσσα του editor.

<a id="how-it-works"></a>
## Πώς λειτουργεί

- Η προστασία παρακολουθεί τα `ObjectChangeEvents` του Unity για αντικείμενα που δημιουργούνται και αλλάζουν γονέα, καθώς και το drag-and-drop στο Hierarchy και στο Scene view, ώστε να καταλάβει πώς τοποθετήθηκε ένα instance.
- Στη συνέχεια επεξεργάζεται τη λίστα τροποποιήσεων ιδιοτήτων του instance με το `PrefabUtility.SetPropertyModifications`, αφαιρώντας τις εγγραφές που πρόσθεσε το Unity. Τίποτα από όσα βλέπετε δεν αλλάζει, εκτός από τις τιμές που η ίδια η ενέργεια προοριζόταν να επαναφέρει.
- Το Duplicate / Paste αναγνωρίζεται από το όνομα της ομάδας Undo του Unity. Οι τοπικοποιημένοι editors υποστηρίζονται διαβάζοντας τα μεταφρασμένα ονόματα από τα δικά τους αρχεία `.po`.
- Ιδιότητες του root Transform που επαναφέρονται όποια κι αν είναι η τιμή τους (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, καθώς και `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` και `m_Pivot` σε ένα RectTransform. Κάθε άλλη ιδιότητα επαναφέρεται μόνο όταν η τιμή της ισούται με του prefab.
- Τα εμφωλευμένα instances prefab μέσα στο prefab που τοποθετείται δεν επηρεάζονται· τα overrides τους ανήκουν σε εκείνο το prefab asset.

<a id="settings"></a>
## Ρυθμίσεις

Ανοίξτε **Tools > Prefab Override Guard > Settings**. Οι αλλαγές αποθηκεύονται αμέσως.

| Ρύθμιση | Προεπιλογή | Περιγραφή |
|---------|---------|-------------|
| Enabled | On | Ενεργοποιεί ή απενεργοποιεί την προστασία τοποθέτησης. Όταν είναι ανενεργή, τίποτα δεν διαχειρίζεται. |
| Drag from Project window | On | Επαναφέρει όλα τα overrides του root Transform σε instances που σύρονται από το παράθυρο Project στο Hierarchy ή στο Scene view. |
| Instantiated by script | On | Επαναφέρει τα overrides που ισούνται με το prefab σε instances που δημιουργούνται από scripts. Ανιχνεύονται μόνο δημιουργίες που έχουν καταχωρηθεί με `Undo.RegisterCreatedObjectUndo` (ώστε το Ctrl+Z να μπορεί να τις αφαιρέσει). |
| Duplicate / Paste | Off | Επαναφέρει τα overrides που ισούνται με το prefab σε instances που δημιουργούνται με Duplicate (Ctrl+D) ή με Copy και Paste. |
| Don't number names | Off | Τα instances που σύρονται κρατούν το όνομα του prefab και τα αντίγραφα του Duplicate / Paste κρατούν το όνομα του αρχικού αντικειμένου, χωρίς αριθμό όπως "(1)". Τα αντικείμενα με το ίδιο όνομα κάτω από έναν γονέα διακρίνονται πιο δύσκολα, και το `Transform.Find` επιστρέφει μόνο το πρώτο. |
| Reparent | Off | Επαναφέρει όλα τα overrides του root Transform όταν ένα instance μετακινείται κάτω από νέο γονέα. Το instance προσαρμόζεται στις τοπικές τιμές του prefab, οπότε η θέση του στον κόσμο αλλάζει και τα σκόπιμα overrides χάνονται. |
| Treat tiny float differences as equal | On | Κατά τη σύγκριση με το prefab, τιμές που διαφέρουν το πολύ κατά την ανοχή θεωρούνται ίσες. |
| Tolerance | 0.0001 | Η μεγαλύτερη διαφορά που θεωρείται ίση, από 0 έως 0.01. |

Οι ρυθμίσεις αποθηκεύονται στο `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Κάντε commit αυτό το αρχείο** για να μοιραστείτε τις ρυθμίσεις με την ομάδα σας. Ισχύει και προς τις δύο κατευθύνσεις: αν ένα άτομο απενεργοποιήσει την προστασία και κάνει commit το αρχείο, είναι απενεργοποιημένη για όλους. Οι αλλαγές στο αρχείο στον δίσκο (για παράδειγμα μετά από ένα pull) εντοπίζονται αυτόματα. Αν το αρχείο είναι μόνο για ανάγνωση ή κλειδωμένο, το Unity προσπαθεί να το κάνει check out· διαφορετικά γράφεται μια προειδοποίηση στην Console και η αλλαγή δεν αποθηκεύεται.

Το μενού **Language** στο πάνω μέρος του παραθύρου είναι προσωπική προτίμηση που αποθηκεύεται στο `EditorPrefs` και δεν μοιράζεται με την ομάδα. Το **Auto (Editor)** ακολουθεί τη γλώσσα του Unity Editor και επιστρέφει στα αγγλικά αν δεν υπάρχει. Τα μηνύματα της Console είναι πάντα στα αγγλικά.

<a id="cleanup"></a>
## Εκκαθάριση

Πατήστε **Clean Up Redundant Overrides** στο παράθυρο ρυθμίσεων.

1. Δεν εκτελείται σε Play Mode. Οι μη αποθηκευμένες σκηνές και τα prefabs πρέπει να αποθηκευτούν πρώτα· αν κάτι παραμένει μη αποθηκευμένο, η εκκαθάριση σταματά και σας ενημερώνει.
2. Κάθε prefab και σκηνή κάτω από το `Assets/` σαρώνεται χωρίς καμία αλλαγή και τα περιττά overrides μετριούνται. Μπορείτε να ακυρώσετε τη σάρωση.
3. Ένα παράθυρο επιβεβαίωσης εμφανίζει πόσα overrides και αρχεία θα αλλάξουν, την ανοχή που χρησιμοποιείται και πόσα αρχεία δεν είναι επεξεργάσιμα. Οι κλειστές σκηνές δεν μπορούν να αναιρεθούν, οπότε κάντε πρώτα commit στη δουλειά σας.
4. Αφού επιβεβαιώσετε, τα μη επεξεργάσιμα αρχεία γίνονται check out αν είναι δυνατό· τα αρχεία που μένουν μόνο για ανάγνωση παραλείπονται και δεν γράφονται ποτέ. Τα υπόλοιπα αρχεία καθαρίζονται και αποθηκεύονται, με μια γραμμή προόδου που μπορείτε να ακυρώσετε.
5. Οι σκηνές που είχατε ανοιχτές επαναφέρονται και μια σύνοψη γράφεται στην Console.

**Επαναφέρονται:** overrides σε οποιοδήποτε αντικείμενο και component ενός instance prefab (σε σκηνές και prefab assets, σε οποιοδήποτε βάθος εμφώλευσης, συμπεριλαμβανομένων των ριζών Prefab Variant) των οποίων η τιμή ισούται με το prefab προέλευσης ή διαφέρει το πολύ κατά την ανοχή. Το rotation hint `m_LocalEulerAnglesHint` επαναφέρεται μαζί με την περιστροφή του ίδιου αντικειμένου.

**Δεν επαναφέρονται:** overrides των οποίων η τιμή διαφέρει από το prefab· εγγραφές για ιδιότητες που το prefab δεν έχει πια· δεδομένα `[SerializeReference]`· components και GameObjects που προστέθηκαν ή αφαιρέθηκαν· assets κάτω από το `Packages/`· αρχεία που δεν ήταν δυνατό να γίνουν check out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Γιατί δημιουργεί το Unity αυτά τα overrides εξαρχής;</b></summary>

Το Unity θεωρεί τη θέση, την περιστροφή και το όνομα της ρίζας κάθε instance prefab ως "default overrides": αποθηκεύονται πάντα στο instance, ακόμη και όταν ισούνται με το prefab, και είναι κρυμμένα από το μενού Overrides. Γι' αυτό η μεταγενέστερη αλλαγή του prefab δεν μετακινεί ούτε μετονομάζει instances που τοποθετήθηκαν νωρίτερα.
</details>

<details>
<summary><b>Θα αφαιρέσει overrides που έκανα επίτηδες;</b></summary>

Όχι κατά την τοποθέτηση, εκτός από την προαιρετική πηγή **Reparent**, που επαναφέρει όλα τα overrides του root Transform. Τα overrides που κάνετε αφού τοποθετήσετε ένα instance διατηρούνται. Η εκκαθάριση αφαιρεί μόνο overrides των οποίων η τιμή ισούται με το prefab· ένα override που ορίσατε εσκεμμένα στην ίδια τιμή με το prefab δεν διακρίνεται από ένα τυχαίο, οπότε αφαιρείται κι αυτό.
</details>

<details>
<summary><b>Γιατί υπάρχει ακόμη μία εγγραφή στα instances μέσα σε ένα prefab;</b></summary>

Μέσα σε ένα prefab asset, το Unity ξαναγράφει κάθε default override ενός εμφωλευμένου instance (ή ρίζας variant) που αποθηκεύεται χωρίς καθόλου overrides. Για να αποφευχθεί αυτό, διατηρείται μία εγγραφή: η συνιστώσα x του rotation hint της ρίζας (`m_LocalEulerAnglesHint.x`), ορισμένη στη δική του τιμή του prefab. Είναι τιμή προβολής μόνο για τον editor, είναι κρυμμένη από το μενού Overrides και τίποτα δεν εμφανίζεται με έντονα γράμματα. Η περιστροφή εξακολουθεί να ακολουθεί το prefab. Στις σκηνές δεν διατηρείται καμία εγγραφή.
</details>

<details>
<summary><b>Λειτουργεί με instances που δημιουργούνται από τα εργαλεία του editor μου;</b></summary>

Ναι, αν το εργαλείο καταχωρεί το νέο αντικείμενο με `Undo.RegisterCreatedObjectUndo`, κάτι που κάνουν τα περισσότερα εργαλεία ώστε να δουλεύει το Ctrl+Z. Αντικείμενα που δημιουργούνται χωρίς καταχώρηση στο Undo δεν αναφέρονται από το Unity, οπότε η προστασία δεν μπορεί να τα δει.
</details>

<details>
<summary><b>Επηρεάζει τα builds ή το Play Mode μου;</b></summary>

Όχι. Όλα βρίσκονται σε assembly μόνο για τον editor. Τίποτα δεν προστίθεται στα builds και η εκκαθάριση αρνείται να εκτελεστεί σε Play Mode.
</details>

<details>
<summary><b>Πώς μοιράζομαι ή απενεργοποιώ την προστασία για την ομάδα μου;</b></summary>

Κάντε commit το `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Όποιος το κάνει pull παίρνει τις ίδιες ρυθμίσεις, συμπεριλαμβανομένου του **Enabled**.
</details>

## Περιορισμοί

- Τα instances που δημιουργούνται από script ανιχνεύονται μόνο όταν έχουν καταχωρηθεί με `Undo.RegisterCreatedObjectUndo`.
- Το Duplicate / Paste ανιχνεύεται από τα ονόματα των ομάδων Undo του Unity. Αν μια έκδοση του Unity τα μετονομάσει, τα αντίγραφα χειρίζονται ως instances που δημιουργήθηκαν από script· ένα εργαλείο του οποίου η ομάδα Undo ονομάζεται όπως "Paste ..." χειρίζεται ως Duplicate / Paste.
- Αν ένα script καλέσει `Undo.IncrementCurrentGroup` ανάμεσα στο `Undo.RegisterCreatedObjectUndo` και το τέλος του frame, η τοποθέτηση και η επαναφορά γίνονται ξεχωριστά βήματα Undo.
- Τα instances prefab που τοποθετούνται κάτω από έναν νεοδημιουργημένο γονέα που δεν είναι ο ίδιος instance prefab (για παράδειγμα ένα script που δημιουργεί ένα κενό GameObject και το γεμίζει σε ένα βήμα) δεν επεξεργάζονται.
- Μέσα σε ένα prefab asset, ένα instance που διαφορετικά δεν θα είχε overrides κρατά μία εγγραφή rotation hint (δείτε το FAQ). Αν η περιστροφή του prefab αλλάξει αργότερα, ο Inspector μπορεί να δείξει την ίδια περιστροφή με διαφορετικές αλλά ισοδύναμες γωνίες.
- Το Don't number names βρίσκει το πρωτότυπο ενός αντιγράφου με βάση το prefab και το όνομα χωρίς τον αριθμό του Unity: πρώτα ακριβώς πριν από το αντίγραφο (εκεί που το τοποθετεί το Duplicate), μετά στην τελευταία επιλογή και μετά ανάμεσα στα αδέλφια του αντιγράφου. Αν δεν βρεθεί κανένα, το αντίγραφο παίρνει το όνομά του χωρίς τον αριθμό.
- Η εκκαθάριση αποθηκεύει ξανά ολόκληρο κάθε prefab και σκηνή που άλλαξε, οπότε τα diffs του version control μπορεί να περιλαμβάνουν άσχετη επανασειριοποίηση από το Unity.

## Συνεισφορά

Αναφορές σφαλμάτων και pull requests είναι ευπρόσδεκτα στα [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Άδεια χρήσης

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
