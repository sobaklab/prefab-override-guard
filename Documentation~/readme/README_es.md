<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · **Español** · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Icono de Prefab Override Guard">

# Prefab Override Guard

### Evita que Unity sobrescriba tus instancias de prefab en el momento de colocarlas.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Inicio rápido](#quick-start) · [Características](#features) · [Ajustes](#settings) · [Limpieza](#cleanup) · [FAQ](#faq)

</div>

---

Cuando sueltas un prefab en una escena o dentro de otro prefab, Unity registra en silencio la posición, la rotación y el nombre de la raíz de la instancia como **overrides**. A partir de ese momento, editar el prefab ya no mueve ni renombra la instancia: tienes que localizarla y pulsar **Revert** a mano, y cualquier instancia que se te escape se convierte en un bug.

Prefab Override Guard elimina esos overrides automáticos en cuanto se coloca una instancia, de modo que las instancias siguen a su prefab. Si de verdad quieres que una instancia sea distinta, cámbiala tú mismo y ese override se conserva. Además incluye una limpieza con un clic para los overrides redundantes que ya hay en tu proyecto.

## Antes / Después

<table>
  <tr>
    <th>Antes: el comportamiento por defecto de Unity</th>
    <th>Después: con Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Antes: la instancia colocada recibe overrides de Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Después: la instancia colocada conserva los valores del prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Inicio rápido

1. En Unity, abre **Window > Package Manager**, haz clic en **+** y elige **Add package from git URL...**.
2. Pega la URL y haz clic en **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Ya está: el guard viene activado por defecto. Arrastra un prefab a una escena o a un prefab y su Transform raíz no tendrá overrides.
4. Opcional: abre **Tools > Prefab Override Guard > Settings** para cambiar qué acciones se gestionan y ejecuta **Clean Up Redundant Overrides** una vez para ordenar un proyecto existente.

Requiere Unity 2022.3 o posterior. Solo para el Editor; no se añade nada a tus builds.

<a id="features"></a>
## Características

- **Guard de colocación.** Cuando se coloca una instancia de prefab, Unity registra su Transform/RectTransform raíz y su nombre raíz. El guard los revierte de inmediato, junto con cualquier otro override de la instancia colocada cuyo valor sea igual al del prefab. Acciones gestionadas:
  - **Drag from Project window** (activada por defecto): se revierten todos los overrides del Transform raíz, también al soltar en la vista Scene. La instancia se coloca en la posición del prefab, no en la del ratón.
  - **Instantiated by script** (activada por defecto): solo se revierten los overrides iguales a los del prefab, así que los valores que el script estableció a propósito se conservan.
  - **Duplicate / Paste** (desactivada por defecto): solo se revierten los overrides iguales a los del prefab; los overrides intencionados en la copia se conservan.
  - **Reparent** (desactivada por defecto): se revierten todos los overrides del Transform raíz cuando una instancia se mueve bajo un nuevo padre. Reordenarla bajo el mismo padre no cuenta como reparent.
- **Don't number names** (desactivada por defecto). Unity añade un número como "(1)" cuando sueltas un prefab junto a un objeto con el mismo nombre, y al duplicar o pegar. Con esta opción, una instancia soltada conserva el nombre del prefab y una copia conserva el nombre del objeto original, sin override de nombre cuando ese nombre coincide con el del prefab.
- **Un solo paso de Undo.** La reversión forma parte del paso de Undo de la colocación, así que un único Ctrl+Z deshace ambas cosas. Undo y Redo nunca activan el guard.
- **Escenas y Prefab Mode.** Funciona en ambos, con cualquier profundidad de anidamiento.
- **Limpieza.** Un solo comando elimina los overrides redundantes (valores iguales a los del prefab) de todas las escenas y prefabs bajo `Assets/`, con un recuento previo de prueba (dry run) y una confirmación.
- **Pensado para equipos.** Los ajustes viven en un único archivo JSON bajo `ProjectSettings/` que puedes subir al control de versiones.
- **Interfaz localizada.** La ventana de ajustes está disponible en inglés, japonés, coreano, chino simplificado y chino tradicional, y sigue por defecto el idioma del editor.

<a id="how-it-works"></a>
## Cómo funciona

- El guard escucha los `ObjectChangeEvents` de Unity para objetos creados y reasignados a otro padre, y el arrastrar y soltar en la Hierarchy y en la vista Scene, para saber cómo se colocó una instancia.
- Después edita la lista de modificaciones de propiedades de la instancia con `PrefabUtility.SetPropertyModifications`, eliminando los registros que Unity añadió. No cambia nada de lo que ves, salvo los valores que la acción en cuestión debía revertir.
- Duplicate / Paste se reconoce por el nombre del grupo de Undo de Unity. Los editores localizados son compatibles porque se leen los nombres traducidos de los propios archivos `.po` del editor.
- Propiedades del Transform raíz que se revierten sea cual sea su valor (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, además de `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` y `m_Pivot` en un RectTransform. Cualquier otra propiedad solo se revierte cuando su valor es igual al del prefab.
- Las instancias de prefab anidadas dentro del prefab colocado no se tocan; sus overrides pertenecen a ese asset de prefab.

<a id="settings"></a>
## Ajustes

Abre **Tools > Prefab Override Guard > Settings**. Los cambios se guardan al instante.

| Ajuste | Por defecto | Descripción |
|--------|-------------|-------------|
| Enabled | On | Activa o desactiva el guard de colocación. Si está desactivado, no se gestiona nada. |
| Drag from Project window | On | Revierte todos los overrides del Transform raíz en las instancias arrastradas desde la ventana Project hasta la Hierarchy o la vista Scene. |
| Instantiated by script | On | Revierte los overrides iguales a los del prefab en las instancias creadas por scripts. Solo se detectan las creaciones registradas con `Undo.RegisterCreatedObjectUndo` (para que Ctrl+Z pueda eliminarlas). |
| Duplicate / Paste | Off | Revierte los overrides iguales a los del prefab en las instancias creadas con Duplicate (Ctrl+D) o con Copy y Paste. |
| Don't number names | Off | Las instancias arrastradas conservan el nombre del prefab y las copias de Duplicate / Paste conservan el nombre del objeto original, sin un número como "(1)". Los objetos con el mismo nombre bajo un mismo padre son más difíciles de distinguir, y `Transform.Find` solo devuelve el primero. |
| Reparent | Off | Revierte todos los overrides del Transform raíz cuando una instancia se mueve bajo un nuevo padre. La instancia salta a los valores locales del prefab, por lo que su posición en el mundo cambia y se pierden los overrides intencionados. |
| Treat tiny float differences as equal | On | Al comparar con el prefab, los valores que difieren como máximo en la tolerancia se consideran iguales. |
| Tolerance | 0.0001 | La mayor diferencia que se trata como igualdad, de 0 a 0.01. |

Los ajustes se guardan en `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Sube este archivo al control de versiones** para compartir los ajustes con tu equipo. Funciona en ambos sentidos: si alguien desactiva el guard y sube el archivo, queda desactivado para todos. Los cambios en el archivo en disco (por ejemplo, tras un pull) se detectan automáticamente. Si el archivo es de solo lectura o está bloqueado, Unity intenta hacer check out; si no, se escribe una advertencia en la Console y el cambio no se guarda.

El menú **Language** de la parte superior de la ventana es una preferencia personal guardada en `EditorPrefs`, que no se comparte con el equipo. **Auto (Editor)** sigue el idioma del Editor de Unity y recurre al inglés si no está disponible. Los mensajes de la Console están siempre en inglés.

<a id="cleanup"></a>
## Limpieza

Haz clic en **Clean Up Redundant Overrides** en la ventana de ajustes.

1. No se ejecuta en Play Mode. Las escenas y los prefabs sin guardar deben guardarse antes; si queda algo sin guardar, la limpieza se detiene y te avisa.
2. Se analizan todos los prefabs y escenas bajo `Assets/` sin modificar nada, y se cuentan los overrides redundantes. Puedes cancelar el análisis.
3. Un cuadro de diálogo de confirmación muestra cuántos overrides y archivos cambiarán, la tolerancia en uso y cuántos archivos no son editables. Los cambios en escenas cerradas no se pueden deshacer, así que haz commit de tu trabajo antes.
4. Tras confirmar, los archivos no editables se someten a check out si es posible; los archivos que siguen siendo de solo lectura se omiten y nunca se escriben. El resto de los archivos se limpian y se guardan, con una barra de progreso que puedes cancelar.
5. Se restauran las escenas que tenías abiertas y se escribe un resumen en la Console.

**Se revierte:** los overrides de cualquier objeto y componente de una instancia de prefab (en escenas y assets de prefab, con cualquier profundidad de anidamiento, incluidas las raíces de Prefab Variant) cuyo valor sea igual al del prefab de origen, o difiera como máximo en la tolerancia. La pista de rotación `m_LocalEulerAnglesHint` se revierte junto con la rotación del mismo objeto.

**No se revierte:** los overrides cuyo valor difiere del prefab; los registros de propiedades que el prefab ya no tiene; los datos `[SerializeReference]`; los componentes y GameObjects añadidos o eliminados; los assets bajo `Packages/`; los archivos de los que no se pudo hacer check out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>¿Por qué crea Unity estos overrides?</b></summary>

Unity trata la posición, la rotación y el nombre de la raíz de cada instancia de prefab como "default overrides": siempre se almacenan en la instancia, incluso cuando son iguales a los del prefab, y están ocultos en el menú Overrides. Por eso, cambiar el prefab más tarde no mueve ni renombra las instancias colocadas antes.
</details>

<details>
<summary><b>¿Eliminará los overrides que hice a propósito?</b></summary>

No al colocar, salvo con la fuente opcional **Reparent**, que revierte todos los overrides del Transform raíz. Los overrides que hagas después de colocar una instancia se conservan. La limpieza elimina solo los overrides cuyo valor es igual al del prefab; un override que estableciste deliberadamente con el mismo valor que el prefab no se puede distinguir de uno accidental, así que también se elimina.
</details>

<details>
<summary><b>¿Por qué sigue quedando un registro en las instancias dentro de un prefab?</b></summary>

Dentro de un asset de prefab, Unity reescribe todos los default overrides de una instancia anidada (o raíz de variante) que se guarda sin ningún override. Para evitarlo se conserva un registro: el componente x de la pista de rotación de la raíz (`m_LocalEulerAnglesHint.x`), establecido al valor del propio prefab. Es un valor de visualización solo del editor, está oculto en el menú Overrides y no se muestra nada en negrita. La rotación sigue al prefab. En las escenas no se conserva ningún registro.
</details>

<details>
<summary><b>¿Funciona con las instancias creadas por mis herramientas de editor?</b></summary>

Sí, si la herramienta registra el nuevo objeto con `Undo.RegisterCreatedObjectUndo`, algo que hace la mayoría para que Ctrl+Z funcione. Unity no notifica los objetos creados sin registro de Undo, así que el guard no puede verlos.
</details>

<details>
<summary><b>¿Afecta a mis builds o al Play Mode?</b></summary>

No. Todo está en un assembly solo de editor. No se añade nada a las builds, y la limpieza se niega a ejecutarse en Play Mode.
</details>

<details>
<summary><b>¿Cómo comparto o desactivo el guard para mi equipo?</b></summary>

Sube `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json` al control de versiones. Todos los que lo descarguen obtienen los mismos ajustes, incluido **Enabled**.
</details>

## Limitaciones

- Las instancias creadas por script solo se detectan cuando están registradas con `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste se detecta a partir de los nombres de los grupos de Undo de Unity. Si una versión de Unity los renombra, las copias se tratan como instancias creadas por script; una herramienta cuyo grupo de Undo se llame algo como "Paste ..." se trata como Duplicate / Paste.
- Si un script llama a `Undo.IncrementCurrentGroup` entre `Undo.RegisterCreatedObjectUndo` y el final del frame, la colocación y la reversión pasan a ser pasos de Undo separados.
- Las instancias de prefab colocadas bajo un padre recién creado que no es en sí una instancia de prefab (por ejemplo, un script que crea un GameObject vacío y lo rellena en un solo paso) no se procesan.
- Dentro de un asset de prefab, una instancia que de otro modo no tendría overrides conserva un registro de pista de rotación (consulta la FAQ). Si la rotación del prefab cambia más tarde, el Inspector puede mostrar la misma rotación con ángulos distintos pero equivalentes.
- Don't number names encuentra el original de una copia por prefab y por nombre sin el número de Unity: primero justo antes de la copia (donde la coloca Duplicate), después en la última selección y después entre los hermanos de la copia. Si no se encuentra ninguno, la copia recibe su nombre sin el número.
- La limpieza vuelve a guardar completo cada prefab y escena modificados, por lo que los diffs del control de versiones pueden incluir reserializaciones no relacionadas hechas por Unity.

## Contribuir

Los informes de errores y los pull requests son bienvenidos en [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Licencia

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
