<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · [한국어](README_ko.md) · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · **Português (Brasil)** · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Ícone do Prefab Override Guard">

# Prefab Override Guard

### Impeça o Unity de sobrescrever as instâncias dos seus prefabs no momento em que você as coloca.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[Início rápido](#quick-start) · [Recursos](#features) · [Configurações](#settings) · [Limpeza](#cleanup) · [FAQ](#faq)

</div>

---

Quando você solta um prefab em uma cena ou dentro de outro prefab, o Unity registra silenciosamente a posição, a rotação e o nome da raiz da instância como **overrides** (sobrescritas). Daí em diante, editar esse prefab não move nem renomeia mais a instância: você precisa encontrá-la e clicar em **Revert** manualmente, e qualquer instância que passar despercebida vira um bug.

O Prefab Override Guard remove essas sobrescritas automáticas assim que a instância é colocada, para que as instâncias continuem seguindo o prefab. Se você realmente quer que uma instância seja diferente, altere-a você mesmo e essa sobrescrita permanece. Ele também tem uma limpeza com um clique para as sobrescritas redundantes que já estão no seu projeto.

## Antes / Depois

<table>
  <tr>
    <th>Antes: o padrão do Unity</th>
    <th>Depois: com o Prefab Override Guard</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Antes: a instância colocada recebe sobrescritas de Position"></td>
    <td><img src="../assets/after.gif" width="288" alt="Depois: a instância colocada mantém os valores do prefab"></td>
  </tr>
</table>

<a id="quick-start"></a>
## Início rápido

1. No Unity, abra **Window > Package Manager**, clique em **+** e escolha **Add package from git URL...**.
2. Cole a URL e clique em **Add**:

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. Pronto: a proteção vem ativada por padrão. Arraste um prefab para uma cena ou para um prefab e o Transform da raiz dele não terá sobrescritas.
4. Opcional: abra **Tools > Prefab Override Guard > Settings** para mudar o que é tratado e execute **Clean Up Redundant Overrides** uma vez para arrumar um projeto existente.

Requer Unity 2022.3 ou superior. Somente no Editor; nada é adicionado às suas builds.

<a id="features"></a>
## Recursos

- **Proteção na colocação.** Quando uma instância de prefab é colocada, o Unity registra o Transform/RectTransform da raiz e o nome da raiz. A proteção os reverte imediatamente, junto com qualquer outra sobrescrita da instância colocada cujo valor seja igual ao do prefab. Ações tratadas:
  - **Drag from Project window** (arrastar da janela Project; ativado por padrão): todas as sobrescritas do Transform da raiz são revertidas, inclusive ao soltar na Scene view. A instância é colocada na posição do prefab, não na posição do mouse.
  - **Instantiated by script** (instanciado por script; ativado por padrão): só as sobrescritas iguais ao prefab são revertidas, então os valores que o script definiu de propósito são mantidos.
  - **Duplicate / Paste** (duplicar / colar; desativado por padrão): só as sobrescritas iguais ao prefab são revertidas; as sobrescritas intencionais na cópia são mantidas.
  - **Reparent** (trocar de pai; desativado por padrão): todas as sobrescritas do Transform da raiz são revertidas quando uma instância é movida para um novo pai. Reordenar sob o mesmo pai não é um reparent.
- **Don't number names** (não numerar nomes; desativado por padrão). O Unity adiciona um número como "(1)" quando você solta um prefab ao lado de um objeto com o mesmo nome e também ao duplicar ou colar. Com esta opção, uma instância solta mantém o nome do prefab e uma cópia mantém o nome do objeto original, sem sobrescrita de nome quando esse nome é igual ao do prefab.
- **Um único passo de Undo.** A reversão faz parte do passo de Undo da colocação, então um Ctrl+Z desfaz os dois. O próprio Undo e Redo nunca acionam a proteção.
- **Cenas e Prefab Mode.** Funciona em ambos, em qualquer nível de aninhamento.
- **Limpeza.** Um único comando remove as sobrescritas redundantes (valores iguais ao prefab) de todas as cenas e prefabs em `Assets/`, com uma contagem de simulação e uma confirmação antes.
- **Pensado para equipes.** As configurações ficam em um único arquivo JSON em `ProjectSettings/`, que você pode enviar ao controle de versão.
- **Interface localizada.** A janela de configurações está disponível em inglês, japonês, coreano, chinês simplificado e chinês tradicional, e por padrão segue o idioma do Editor.

<a id="how-it-works"></a>
## Como funciona

- A proteção escuta os `ObjectChangeEvents` do Unity para objetos criados e trocados de pai, e o arrastar e soltar na Hierarchy e na Scene view, para saber como uma instância foi colocada.
- Em seguida, ela edita a lista de modificações de propriedades da instância com `PrefabUtility.SetPropertyModifications`, removendo os registros que o Unity adicionou. Nada do que você vê muda, exceto os valores que a própria ação deveria reverter.
- Duplicate / Paste é reconhecido pelo nome do grupo de Undo do Unity. Editores localizados são suportados lendo os nomes traduzidos dos próprios arquivos `.po` do Editor.
- Propriedades do Transform da raiz que são revertidas qualquer que seja o valor (Drag, Reparent): `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, além de `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax` e `m_Pivot` em um RectTransform. Toda outra propriedade só é revertida quando o valor é igual ao do prefab.
- Instâncias de prefab aninhadas dentro do prefab colocado não são tocadas; as sobrescritas delas pertencem ao asset desse prefab.

<a id="settings"></a>
## Configurações

Abra **Tools > Prefab Override Guard > Settings**. As alterações são salvas imediatamente.

| Configuração | Padrão | Descrição |
|--------------|--------|-----------|
| **Enabled** | Ativado | Liga ou desliga a proteção na colocação. Desligada, nada é tratado. |
| **Drag from Project window** | Ativado | Reverte todas as sobrescritas do Transform da raiz em instâncias arrastadas da janela Project para a Hierarchy ou a Scene view. |
| **Instantiated by script** | Ativado | Reverte as sobrescritas iguais ao prefab em instâncias criadas por scripts. Só são detectadas as criações registradas com `Undo.RegisterCreatedObjectUndo` (para que Ctrl+Z possa removê-las). |
| **Duplicate / Paste** | Desativado | Reverte as sobrescritas iguais ao prefab em instâncias criadas com Duplicate (Ctrl+D) ou Copy e Paste. |
| **Don't number names** | Desativado | Instâncias arrastadas mantêm o nome do prefab e cópias de Duplicate / Paste mantêm o nome do objeto original, sem um número como "(1)". Objetos com o mesmo nome sob um mesmo pai são mais difíceis de distinguir, e `Transform.Find` retorna só o primeiro. |
| **Reparent** | Desativado | Reverte todas as sobrescritas do Transform da raiz quando uma instância é movida para um novo pai. A instância se ajusta aos valores locais do prefab, então sua posição no mundo muda e as sobrescritas intencionais são perdidas. |
| **Treat tiny float differences as equal** | Ativado | Na comparação com o prefab, valores que diferem em no máximo a tolerância contam como iguais. |
| **Tolerance** | 0.0001 | A maior diferença tratada como igual, de 0 a 0.01. |

As configurações são armazenadas em `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. **Faça commit desse arquivo** para compartilhar as configurações com a equipe. Funciona nos dois sentidos: se uma pessoa desligar a proteção e fizer commit do arquivo, ela fica desligada para todos. Mudanças no arquivo em disco (por exemplo, após um pull) são detectadas automaticamente. Se o arquivo for somente leitura ou estiver bloqueado, o Unity tenta fazer o check-out; caso contrário, um aviso é escrito no Console e a alteração não é salva.

O menu **Language** no topo da janela é uma preferência pessoal armazenada em `EditorPrefs`, não compartilhada com a equipe. **Auto (Editor)** segue o idioma do Unity Editor e recorre ao inglês quando ele não é suportado. As mensagens do Console estão sempre em inglês.

<a id="cleanup"></a>
## Limpeza

Clique em **Clean Up Redundant Overrides** na janela de configurações.

1. Ela não roda no Play Mode. Cenas e prefabs não salvos precisam ser salvos antes; se algo ainda estiver sem salvar, a limpeza para e avisa você.
2. Todo prefab e toda cena em `Assets/` é analisado sem alterar nada, e as sobrescritas redundantes são contadas. Você pode cancelar a análise.
3. Uma caixa de confirmação mostra quantas sobrescritas e arquivos serão alterados, a tolerância em uso e quantos arquivos não são editáveis. Cenas fechadas não podem ser desfeitas, então faça commit do seu trabalho antes.
4. Depois de você confirmar, os arquivos não editáveis passam por check-out, se possível; arquivos que continuam somente leitura são ignorados e nunca gravados. Os demais arquivos são limpos e salvos, com uma barra de progresso que você pode cancelar.
5. As cenas que você tinha abertas são restauradas e um resumo é escrito no Console.

**Revertidas:** sobrescritas em qualquer objeto e componente de uma instância de prefab (em cenas e assets de prefab, em qualquer nível de aninhamento, incluindo raízes de Prefab Variant) cujo valor seja igual ao do prefab de origem ou difira em no máximo a tolerância. A dica de rotação `m_LocalEulerAnglesHint` é revertida junto com a rotação do mesmo objeto.

**Não revertidas:** sobrescritas cujo valor difere do prefab; registros de propriedades que o prefab não tem mais; dados `[SerializeReference]`; componentes e GameObjects adicionados ou removidos; assets em `Packages/`; arquivos dos quais não foi possível fazer check-out.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Por que o Unity cria essas sobrescritas, afinal?</b></summary>

O Unity trata a posição, a rotação e o nome da raiz de toda instância de prefab como "sobrescritas padrão": elas são sempre armazenadas na instância, mesmo quando são iguais às do prefab, e ficam ocultas no menu Overrides. É por isso que alterar o prefab depois não move nem renomeia instâncias colocadas antes.
</details>

<details>
<summary><b>Ele vai remover sobrescritas que fiz de propósito?</b></summary>

Não na colocação, exceto com a fonte opcional **Reparent**, que reverte todas as sobrescritas do Transform da raiz. Sobrescritas que você faz depois de colocar uma instância são mantidas. A limpeza remove apenas sobrescritas cujo valor é igual ao do prefab; uma sobrescrita que você definiu de propósito com o mesmo valor do prefab não pode ser distinguida de uma acidental, então também é removida.
</details>

<details>
<summary><b>Por que ainda existe um registro em instâncias dentro de um prefab?</b></summary>

Dentro de um asset de prefab, o Unity reescreve todas as sobrescritas padrão de uma instância aninhada (ou raiz de variante) que é salva sem nenhuma sobrescrita. Para evitar isso, um registro é mantido: o componente x da dica de rotação da raiz (`m_LocalEulerAnglesHint.x`), definido com o valor do próprio prefab. É um valor de exibição apenas do Editor, fica oculto no menu Overrides e nada aparece em negrito. A rotação continua seguindo o prefab. Em cenas, nenhum registro é mantido.
</details>

<details>
<summary><b>Funciona com instâncias criadas pelas minhas ferramentas de editor?</b></summary>

Sim, se a ferramenta registrar o novo objeto com `Undo.RegisterCreatedObjectUndo`, o que a maioria das ferramentas faz para que o Ctrl+Z funcione. Objetos criados sem registro de Undo não são informados pelo Unity, então a proteção não consegue vê-los.
</details>

<details>
<summary><b>Isso afeta minhas builds ou o Play Mode?</b></summary>

Não. Tudo está em um assembly exclusivo do Editor. Nada é adicionado às builds, e a limpeza se recusa a rodar no Play Mode.
</details>

<details>
<summary><b>Como compartilho ou desligo a proteção para a minha equipe?</b></summary>

Faça commit de `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`. Todos que o baixarem recebem as mesmas configurações, incluindo **Enabled**.
</details>

## Limitações

- Instâncias criadas por script só são detectadas quando registradas com `Undo.RegisterCreatedObjectUndo`.
- Duplicate / Paste é detectado pelos nomes dos grupos de Undo do Unity. Se uma versão do Unity os renomear, as cópias são tratadas como instâncias criadas por script; uma ferramenta cujo grupo de Undo tenha nome como "Paste ..." é tratada como Duplicate / Paste.
- Se um script chamar `Undo.IncrementCurrentGroup` entre `Undo.RegisterCreatedObjectUndo` e o fim do frame, a colocação e a reversão viram passos de Undo separados.
- Instâncias de prefab colocadas sob um pai recém-criado que não seja, ele mesmo, uma instância de prefab (por exemplo, um script que cria um GameObject vazio e o preenche em um único passo) não são processadas.
- Dentro de um asset de prefab, uma instância que de outra forma ficaria sem sobrescritas mantém um registro de dica de rotação (veja o FAQ). Se a rotação do prefab mudar depois, o Inspector pode mostrar a mesma rotação com ângulos diferentes, porém equivalentes.
- Don't number names encontra o original de uma cópia pelo prefab e pelo nome sem o número do Unity: primeiro logo antes da cópia (onde o Duplicate a coloca), depois na última seleção, depois entre os irmãos da cópia. Se nenhum for encontrado, a cópia recebe seu nome sem o número.
- A limpeza salva novamente cada prefab e cena alterados por inteiro, então os diffs do controle de versão podem incluir reserialização não relacionada feita pelo Unity.

## Contribuindo

Relatos de bugs e pull requests são bem-vindos em [Issues](https://github.com/sobaklab/prefab-override-guard/issues).

## Licença

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
