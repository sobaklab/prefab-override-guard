<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · **Français** · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Icône de Prefab Override Guard">

# Prefab Override Guard

### Empêchez Unity de surcharger vos instances de prefab dès que vous les placez.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Démarrage rapide](#quick-start) · [Fonctionnalités](#features) · [Paramètres](#settings) · [Nettoyage](#cleanup) · [FAQ](#faq)

</div>

---

Lorsque vous déposez un prefab dans une scène ou dans un autre prefab, Unity enregistre silencieusement la position, la rotation et le nom de la racine de l'instance sous forme d'**overrides**. À partir de là, modifier le prefab ne déplace plus et ne renomme plus l'instance : il faut la retrouver et cliquer sur **Revert** à la main, et toute instance oubliée devient un bug.

Prefab Override Guard supprime ces overrides automatiques dès qu'une instance est placée, afin que les instances continuent de suivre leur prefab. Si vous voulez vraiment qu'une instance diffère, modifiez-la vous-même et cet override est conservé. Il propose aussi un nettoyage en un clic des overrides redondants déjà présents dans votre projet.

## Avant / Après

<table>
  <tr>
    <th>Avant : le comportement par défaut d'Unity</th>
    <th>Après : avec Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Avant : l'instance placée reçoit des overrides de Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Après : l'instance placée conserve les valeurs du prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Démarrage rapide

1. Dans Unity, ouvrez **Window > Package Manager**, cliquez sur **+** et choisissez **Add package from git URL...**.
2. Collez l'URL et cliquez sur **Add** :

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. C'est tout : le guard est activé par défaut. Faites glisser un prefab dans une scène ou dans un prefab, et son Transform racine n'a aucun override.
4. Facultatif : ouvrez **Tools > Prefab Override Guard > Settings** pour choisir les actions prises en charge, et lancez **Clean Up Redundant Overrides** une fois pour nettoyer un projet existant.

Nécessite Unity 2022.3 ou plus récent. Uniquement dans l'éditeur ; rien n'est ajouté à vos builds.

<a id="features"></a>
## Fonctionnalités

- **Guard de placement.** Lorsqu'une instance de prefab est placée, Unity enregistre son Transform/RectTransform racine et son nom racine. Le guard les annule immédiatement, ainsi que tout autre override de l'instance placée dont la valeur est égale à celle du prefab. Actions prises en charge :
  - **Drag from Project window** (activée par défaut) : tous les overrides du Transform racine sont annulés, y compris pour les dépôts dans la vue Scene. L'instance est placée à la position du prefab, pas à celle de la souris.
  - **Instantiated by script** (activée par défaut) : seuls les overrides égaux à ceux du prefab sont annulés, donc les valeurs définies volontairement par le script sont conservées.
  - **Duplicate / Paste** (désactivée par défaut) : seuls les overrides égaux à ceux du prefab sont annulés ; les overrides intentionnels sur la copie sont conservés.
  - **Reparent** (désactivée par défaut) : tous les overrides du Transform racine sont annulés lorsqu'une instance est déplacée sous un nouveau parent. La réordonner sous le même parent n'est pas un reparent.
- **Don't number names** (désactivée par défaut). Unity ajoute un numéro tel que « (1) » lorsque vous déposez un prefab à côté d'un objet portant le même nom, ainsi qu'à la duplication ou au collage. Avec cette option, une instance déposée garde le nom du prefab et une copie garde le nom de l'objet d'origine, sans override de nom lorsque ce nom est égal à celui du prefab.
- **Une seule étape d'Undo.** L'annulation fait partie de l'étape d'Undo du placement, donc un seul Ctrl+Z défait les deux. Undo et Redo ne déclenchent jamais le guard.
- **Scènes et Prefab Mode.** Fonctionne dans les deux, quelle que soit la profondeur d'imbrication.
- **Nettoyage.** Une seule commande supprime les overrides redondants (valeurs égales à celles du prefab) de chaque scène et prefab sous `Assets/`, avec d'abord un décompte à blanc (dry run) et une confirmation.
- **Adapté aux équipes.** Les paramètres tiennent dans un seul fichier JSON sous `ProjectSettings/` que vous pouvez committer.
- **Interface localisée.** La fenêtre de paramètres est disponible en anglais, japonais, coréen, chinois simplifié et chinois traditionnel, et suit par défaut la langue de l'éditeur.

<a id="how-it-works"></a>
## Fonctionnement

- Le guard écoute les `ObjectChangeEvents` d'Unity pour les objets créés et re-parentés, ainsi que le glisser-déposer dans la Hierarchy et la vue Scene, afin de savoir comment une instance a été placée.
- Il modifie ensuite la liste des modifications de propriétés de l'instance avec `PrefabUtility.SetPropertyModifications`, en supprimant les enregistrements ajoutés par Unity. Rien de ce que vous voyez ne change, hormis les valeurs que l'action concernée devait annuler.
- Duplicate / Paste est reconnu grâce au nom du groupe d'Undo d'Unity. Les éditeurs localisés sont pris en charge en lisant les noms traduits dans les propres fichiers `.po` de l'éditeur.
- Propriétés du Transform racine annulées quelle que soit leur valeur (Drag, Reparent) : `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, ainsi que `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` et `m_Pivot` sur un RectTransform. Toute autre propriété n'est annulée que si sa valeur est égale à celle du prefab.
- Les instances de prefab imbriquées dans le prefab placé ne sont pas touchées ; leurs overrides appartiennent à cet asset de prefab.

<a id="settings"></a>
## Paramètres

Ouvrez **Tools > Prefab Override Guard > Settings**. Les modifications sont enregistrées immédiatement.

| Paramètre | Par défaut | Description |
|-----------|------------|-------------|
| Enabled | On | Active ou désactive le guard de placement. Désactivé, rien n'est traité. |
| Drag from Project window | On | Annule tous les overrides du Transform racine sur les instances glissées depuis la fenêtre Project vers la Hierarchy ou la vue Scene. |
| Instantiated by script | On | Annule les overrides égaux à ceux du prefab sur les instances créées par des scripts. Seules les créations enregistrées avec `Undo.RegisterCreatedObjectUndo` (pour que Ctrl+Z puisse les supprimer) sont détectées. |
| Duplicate / Paste | Off | Annule les overrides égaux à ceux du prefab sur les instances créées avec Duplicate (Ctrl+D) ou par Copy et Paste. |
| Don't number names | Off | Les instances glissées gardent le nom du prefab et les copies de Duplicate / Paste gardent le nom de l'objet d'origine, sans numéro tel que « (1) ». Les objets portant le même nom sous un même parent sont plus difficiles à distinguer, et `Transform.Find` ne renvoie que le premier. |
| Reparent | Off | Annule tous les overrides du Transform racine lorsqu'une instance est déplacée sous un nouveau parent. L'instance prend les valeurs locales du prefab, donc sa position dans le monde change et les overrides intentionnels sont perdus. |
| Treat tiny float differences as equal | On | Lors de la comparaison avec le prefab, les valeurs qui diffèrent d'au plus la tolérance sont considérées comme égales. |
| Tolerance | 0.0001 | La plus grande différence traitée comme une égalité, de 0 à 0.01. |

Les paramètres sont enregistrés dans `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Committez ce fichier** pour partager les paramètres avec votre équipe. Cela fonctionne dans les deux sens : si une personne désactive le guard et commit le fichier, il est désactivé pour tout le monde. Les modifications du fichier sur le disque (par exemple après un pull) sont prises en compte automatiquement. Si le fichier est en lecture seule ou verrouillé, Unity tente de le check out ; sinon, un avertissement est écrit dans la Console et la modification n'est pas enregistrée.

Le menu **Language** en haut de la fenêtre est une préférence personnelle stockée dans `EditorPrefs`, non partagée avec l'équipe. **Auto (Editor)** suit la langue de l'éditeur Unity et revient à l'anglais à défaut. Les messages de la Console sont toujours en anglais.

<a id="cleanup"></a>
## Nettoyage

Cliquez sur **Clean Up Redundant Overrides** dans la fenêtre de paramètres.

1. Il ne s'exécute pas en Play Mode. Les scènes et prefabs non enregistrés doivent d'abord l'être ; s'il reste quoi que ce soit de non enregistré, le nettoyage s'arrête et vous le signale.
2. Chaque prefab et chaque scène sous `Assets/` est analysé sans rien modifier, et les overrides redondants sont comptés. Vous pouvez annuler l'analyse.
3. Une boîte de dialogue de confirmation indique le nombre d'overrides et de fichiers qui vont changer, la tolérance utilisée et le nombre de fichiers non modifiables. Les modifications sur des scènes fermées ne peuvent pas être annulées, committez donc votre travail avant.
4. Après votre confirmation, les fichiers non modifiables sont check out si possible ; les fichiers qui restent en lecture seule sont ignorés et jamais écrits. Les autres fichiers sont nettoyés et enregistrés, avec une barre de progression que vous pouvez annuler.
5. Les scènes que vous aviez ouvertes sont restaurées et un résumé est écrit dans la Console.

**Annulés :** les overrides de tout objet et composant d'une instance de prefab (dans les scènes et les assets de prefab, à toute profondeur d'imbrication, y compris les racines de Prefab Variant) dont la valeur est égale à celle du prefab source, ou en diffère d'au plus la tolérance. L'indice de rotation `m_LocalEulerAnglesHint` est annulé en même temps que la rotation du même objet.

**Non annulés :** les overrides dont la valeur diffère de celle du prefab ; les enregistrements de propriétés que le prefab n'a plus ; les données `[SerializeReference]` ; les composants et GameObjects ajoutés ou supprimés ; les assets sous `Packages/` ; les fichiers qui n'ont pas pu être check out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Pourquoi Unity crée-t-il ces overrides ?</b></summary>

Unity traite la position, la rotation et le nom de la racine de chaque instance de prefab comme des « default overrides » : ils sont toujours stockés sur l'instance, même lorsqu'ils sont égaux à ceux du prefab, et sont masqués dans le menu Overrides. C'est pourquoi modifier le prefab plus tard ne déplace ni ne renomme les instances placées auparavant.
</details>

<details>
<summary><b>Supprimera-t-il les overrides que j'ai faits exprès ?</b></summary>

Pas au placement, sauf avec la source facultative **Reparent**, qui annule tous les overrides du Transform racine. Les overrides que vous faites après avoir placé une instance sont conservés. Le nettoyage ne supprime que les overrides dont la valeur est égale à celle du prefab ; un override que vous avez délibérément réglé sur la même valeur que le prefab ne se distingue pas d'un override accidentel, il est donc supprimé aussi.
</details>

<details>
<summary><b>Pourquoi reste-t-il un enregistrement sur les instances à l'intérieur d'un prefab ?</b></summary>

À l'intérieur d'un asset de prefab, Unity réécrit tous les default overrides d'une instance imbriquée (ou d'une racine de variante) enregistrée sans aucun override. Pour l'éviter, un enregistrement est conservé : la composante x de l'indice de rotation de la racine (`m_LocalEulerAnglesHint.x`), réglée sur la valeur du prefab lui-même. C'est une valeur d'affichage propre à l'éditeur, masquée dans le menu Overrides, et rien n'apparaît en gras. La rotation suit toujours le prefab. Dans les scènes, aucun enregistrement n'est conservé.
</details>

<details>
<summary><b>Fonctionne-t-il avec les instances créées par mes outils d'éditeur ?</b></summary>

Oui, si l'outil enregistre le nouvel objet avec `Undo.RegisterCreatedObjectUndo`, ce que font la plupart des outils pour que Ctrl+Z fonctionne. Les objets créés sans enregistrement Undo ne sont pas signalés par Unity, le guard ne peut donc pas les voir.
</details>

<details>
<summary><b>Affecte-t-il mes builds ou le Play Mode ?</b></summary>

Non. Tout se trouve dans un assembly réservé à l'éditeur. Rien n'est ajouté aux builds, et le nettoyage refuse de s'exécuter en Play Mode.
</details>

<details>
<summary><b>Comment partager le guard avec mon équipe ou le désactiver pour elle ?</b></summary>

Committez `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Toute personne qui le récupère obtient les mêmes paramètres, y compris **Enabled**.
</details>

## Limitations

- Les instances créées par script ne sont détectées que si elles sont enregistrées avec `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste est détecté à partir des noms des groupes d'Undo d'Unity. Si une version d'Unity les renomme, les copies sont traitées comme des instances créées par script ; un outil dont le groupe d'Undo porte un nom du type « Paste ... » est traité comme Duplicate / Paste.
- Si un script appelle `Undo.IncrementCurrentGroup` entre `Undo.RegisterCreatedObjectUndo` et la fin de la frame, le placement et l'annulation deviennent des étapes d'Undo distinctes.
- Les instances de prefab placées sous un parent nouvellement créé qui n'est pas lui-même une instance de prefab (par exemple un script qui crée un GameObject vide et le remplit en une seule étape) ne sont pas traitées.
- À l'intérieur d'un asset de prefab, une instance qui n'aurait sinon aucun override conserve un enregistrement d'indice de rotation (voir la FAQ). Si la rotation du prefab change plus tard, l'Inspector peut afficher la même rotation avec des angles différents mais équivalents.
- Don't number names retrouve l'original d'une copie par prefab et par nom sans le numéro d'Unity : d'abord juste avant la copie (où Duplicate la place), puis dans la dernière sélection, puis parmi les frères de la copie. Si aucun n'est trouvé, la copie reçoit son nom sans le numéro.
- Le nettoyage réenregistre en entier chaque prefab et chaque scène modifiés, de sorte que les diffs du contrôle de version peuvent inclure des resérialisations sans rapport effectuées par Unity.

## Contribuer

Les rapports de bugs et les pull requests sont les bienvenus dans les [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Licence

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
