<div align="center">

[English](../../README.md) · [简体中文](README_zh.md) · [繁體中文](README_zh-TW.md) · [日本語](README_ja.md) · **한국어** · [Türkçe](README_tr.md) · [Русский](README_ru.md) · [Tiếng Việt](README_vi.md) · [ไทย](README_th.md) · [Deutsch](README_de.md) · [Español](README_es.md) · [Français](README_fr.md) · [Українська](README_uk.md) · [Polski](README_pl.md) · [Português (Brasil)](README_pt-BR.md) · [العربية](README_ar.md) · [فارسی](README_fa.md) · [Bahasa Indonesia](README_id.md) · [Italiano](README_it.md) · [Ελληνικά](README_el.md) · [മലയാളം](README_ml.md) · [Urdu (Roman)](README_ur-Latn.md) · [Română](README_ro.md) · [Български](README_bg.md)

<img src="../../Editor/Icons/PrefabOverrideGuard.png" width="96" alt="Prefab Override Guard 아이콘">

# Prefab Override Guard

### 프리팹 인스턴스를 배치하는 순간 Unity가 오버라이드를 만들어 버리지 않게 하세요.

[![License: MIT](https://img.shields.io/badge/license-MIT-4493F8?style=flat-square)](../../LICENSE)
[![Unity 2022.3+](https://img.shields.io/badge/Unity-2022.3%2B-000000?style=flat-square&logo=unity&logoColor=white)](#quick-start)
[![Editor only](https://img.shields.io/badge/editor%20only-no%20runtime%20cost-2EA043?style=flat-square)](#how-it-works)

[빠른 시작](#quick-start) · [기능](#features) · [설정](#settings) · [정리](#cleanup) · [FAQ](#faq)

</div>

---

프리팹을 씬이나 다른 프리팹에 놓으면 Unity는 인스턴스 루트의 위치, 회전, 이름을 **오버라이드**로 조용히 기록합니다. 그 뒤로는 프리팹을 수정해도 인스턴스가 움직이거나 이름이 바뀌지 않아서, 직접 찾아 **Revert**를 눌러야 합니다. 놓친 인스턴스는 곧 버그가 됩니다.

Prefab Override Guard는 인스턴스가 배치되는 즉시 이런 자동 오버라이드를 제거해서, 인스턴스가 계속 프리팹을 따라가게 합니다. 인스턴스를 일부러 프리팹과 다르게 만들고 싶다면 직접 값을 바꾸세요. 그 오버라이드는 그대로 남습니다. 프로젝트에 이미 쌓여 있는 불필요한 오버라이드를 한 번에 정리하는 기능도 있습니다.

## Before / After

<table>
  <tr>
    <th>Before: Unity 기본 동작</th>
    <th>After: Prefab Override Guard 사용</th>
  </tr>
  <tr>
    <td><img src="../assets/before.gif" width="288" alt="Before: 배치한 인스턴스에 Position 오버라이드가 생김"></td>
    <td><img src="../assets/after.gif" width="288" alt="After: 배치한 인스턴스가 프리팹의 값을 유지함"></td>
  </tr>
</table>

<a id="quick-start"></a>
## 빠른 시작

1. Unity에서 **Window > Package Manager**를 열고 **+**를 클릭한 다음 **Add package from git URL...**을 선택합니다.
2. 아래 URL을 붙여넣고 **Add**를 클릭합니다.

   ```text
   https://github.com/sobaklab/prefab-override-guard.git
   ```

3. 이게 전부입니다. 가드는 기본으로 켜져 있습니다. 프리팹을 씬이나 프리팹에 드래그하면 루트 Transform에 오버라이드가 생기지 않습니다.
4. 선택 사항: **Tools > Prefab Override Guard > Settings**를 열어 처리 대상을 바꾸고, 기존 프로젝트를 정리하려면 **불필요한 오버라이드 정리 (Clean Up Redundant Overrides)**를 한 번 실행하세요.

Unity 2022.3 이상이 필요합니다. 에디터 전용이며 빌드에는 아무것도 추가되지 않습니다.

### AI 에이전트로 설치하기

Claude Code, Codex, Cursor 같은 코딩 에이전트를 사용한다면 아래 내용을 그대로 붙여넣으세요.

```text
이 프로젝트에 Unity 패키지 Prefab Override Guard를 추가해 줘.
Packages/manifest.json의 "dependencies"에 다음 항목을 추가하면 돼:
"com.sobaklab.prefab-override-guard": "https://github.com/sobaklab/prefab-override-guard.git"
설정은 ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json에 있어
(키: Enabled, Drag, Script, DuplicatePaste, Reparent, NoNameNumbers, UseTolerance, Tolerance).
열려 있는 에디터는 이 파일이 바뀌면 자동으로 다시 불러와.
다이얼로그 없이 자동화하려면 Tools > Prefab Override Guard 아래의 메뉴 항목
(Enable Guard, Disable Guard, Count Redundant Overrides, Clean Up Redundant Overrides (No Dialog))을 실행하거나,
에디터 코드에서 SobakLab.PrefabOverrideGuard.PrefabOverrideGuardCommands.SetEnabled(bool)과
CleanUpRedundantOverrides(bool apply)를 호출하면 돼.
```

<a id="features"></a>
## 기능

- **배치 가드.** 프리팹 인스턴스를 배치하면 Unity는 루트 Transform/RectTransform과 루트 이름을 기록합니다. 가드는 이를 즉시 되돌리고, 배치된 인스턴스에서 값이 프리팹과 같은 다른 오버라이드도 함께 되돌립니다. 처리하는 동작은 다음과 같습니다.
  - **Project 창에서 드래그 (Drag from Project window)** (기본값 켜짐): 루트 Transform 오버라이드를 모두 되돌립니다. Scene 뷰에 놓는 경우도 포함합니다. 인스턴스는 마우스 위치가 아니라 프리팹의 위치에 놓입니다.
  - **스크립트로 생성 (Instantiated by script)** (기본값 켜짐): 프리팹과 같은 값의 오버라이드만 되돌리므로, 스크립트가 일부러 설정한 값은 유지됩니다.
  - **복제 / 붙여넣기 (Duplicate / Paste)** (기본값 꺼짐): 프리팹과 같은 값의 오버라이드만 되돌리며, 복사본에 의도적으로 만든 오버라이드는 유지됩니다.
  - **부모 변경 (Reparent)** (기본값 꺼짐): 인스턴스를 새 부모 아래로 옮길 때 루트 Transform 오버라이드를 모두 되돌립니다. 같은 부모 아래에서 순서만 바꾸는 것은 부모 변경이 아닙니다.
- **이름에 번호 붙이지 않기 (Don't number names)** (기본값 꺼짐). 이름이 같은 오브젝트 옆에 프리팹을 놓거나 복제하거나 붙여넣으면 Unity는 "(1)" 같은 번호를 붙입니다. 이 옵션을 켜면 놓은 인스턴스는 프리팹 이름을, 복사본은 원래 오브젝트 이름을 그대로 유지하며, 그 이름이 프리팹의 이름과 같으면 이름 오버라이드도 생기지 않습니다.
- **Undo 한 번으로 끝.** 되돌리기는 배치의 Undo 단계에 포함되므로 Ctrl+Z 한 번으로 둘 다 취소됩니다. Undo와 Redo 자체는 가드를 동작시키지 않습니다.
- **씬과 Prefab Mode.** 둘 다 지원하며, 중첩 깊이에 관계없이 동작합니다.
- **정리.** 명령 하나로 `Assets/` 아래의 모든 씬과 프리팹에서 불필요한 오버라이드(값이 프리팹과 같은 것)를 제거합니다. 먼저 드라이 런으로 개수를 보여 주고 확인을 받습니다.
- **팀 친화적.** 설정은 `ProjectSettings/` 아래의 JSON 파일 하나에 저장되며, 커밋할 수 있습니다.
- **현지화된 UI.** 설정 창은 영어, 일본어, 한국어, 중국어 간체, 중국어 번체를 지원하며, 기본적으로 에디터의 언어를 따릅니다.

<a id="how-it-works"></a>
## 동작 방식

- 가드는 생성되거나 부모가 바뀐 오브젝트에 대한 Unity의 `ObjectChangeEvents`와, Hierarchy 및 Scene 뷰의 드래그 앤 드롭을 감시해서 인스턴스가 어떻게 배치되었는지 판단합니다.
- 그런 다음 `PrefabUtility.SetPropertyModifications`로 인스턴스의 프로퍼티 수정 목록을 편집해 Unity가 추가한 레코드를 제거합니다. 해당 동작이 원래 되돌리려던 값을 제외하면, 눈에 보이는 것은 아무것도 바뀌지 않습니다.
- 복제 / 붙여넣기는 Unity의 Undo 그룹 이름으로 인식합니다. 현지화된 에디터는 에디터 자체의 `.po` 파일에서 번역된 이름을 읽어 지원합니다.
- 값과 관계없이 되돌리는 루트 Transform 프로퍼티(드래그, 부모 변경)는 `m_LocalPosition`, `m_LocalRotation`, `m_LocalEulerAnglesHint`, `m_LocalScale`, 그리고 RectTransform의 `m_AnchoredPosition`, `m_SizeDelta`, `m_AnchorMin`, `m_AnchorMax`, `m_Pivot`입니다. 그 밖의 프로퍼티는 값이 프리팹과 같을 때만 되돌립니다.
- 배치된 프리팹 안에 중첩된 프리팹 인스턴스는 건드리지 않습니다. 그 오버라이드는 해당 프리팹 에셋의 것이기 때문입니다.

<a id="settings"></a>
## 설정

**Tools > Prefab Override Guard > Settings**를 엽니다. 변경 사항은 즉시 저장됩니다.

| 설정 | 기본값 | 설명 |
|------|--------|------|
| 기능 사용 (Enabled) | 켜짐 | 배치 가드를 켜거나 끕니다. 꺼져 있으면 아무것도 처리하지 않습니다. |
| Project 창에서 드래그 (Drag from Project window) | 켜짐 | Project 창에서 Hierarchy나 Scene 뷰로 드래그한 인스턴스의 루트 Transform 오버라이드를 모두 되돌립니다. |
| 스크립트로 생성 (Instantiated by script) | 켜짐 | 스크립트로 만든 인스턴스에서 프리팹과 같은 값의 오버라이드를 되돌립니다. `Undo.RegisterCreatedObjectUndo`에 등록된 생성(Ctrl+Z로 제거할 수 있는 것)만 감지합니다. |
| 복제 / 붙여넣기 (Duplicate / Paste) | 꺼짐 | Duplicate(Ctrl+D) 또는 Copy와 Paste로 만든 인스턴스에서 프리팹과 같은 값의 오버라이드를 되돌립니다. |
| 이름에 번호 붙이지 않기 (Don't number names) | 꺼짐 | 드래그한 인스턴스는 프리팹 이름을, 복제 / 붙여넣기한 복사본은 원래 오브젝트 이름을 그대로 쓰고 "(1)" 같은 번호를 붙이지 않습니다. 같은 부모 아래에 이름이 같은 오브젝트가 있으면 구분하기 어렵고, `Transform.Find`는 첫 번째 것만 찾습니다. |
| 부모 변경 (Reparent) | 꺼짐 | 인스턴스를 새 부모 아래로 옮길 때 루트 Transform 오버라이드를 모두 되돌립니다. 인스턴스가 프리팹의 로컬 값으로 돌아가므로 월드 위치가 바뀌고, 의도한 오버라이드도 사라집니다. |
| 아주 작은 실수 차이는 같은 값으로 보기 (Treat tiny float differences as equal) | 켜짐 | 프리팹과 비교할 때, 차이가 허용 오차 이하인 값은 같은 값으로 봅니다. |
| 허용 오차 (Tolerance) | 0.0001 | 같은 값으로 보는 최대 차이이며, 0에서 0.01까지입니다. |

설정은 `ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`에 저장됩니다. 팀과 설정을 공유하려면 **이 파일을 커밋하세요**. 공유는 양방향입니다. 누군가 가드를 끄고 이 파일을 커밋하면 모두에게 꺼집니다. 디스크의 파일이 바뀌면(예: pull 후) 자동으로 반영됩니다. 파일이 읽기 전용이거나 잠겨 있으면 Unity가 체크아웃을 시도하고, 그래도 안 되면 Console에 경고를 출력하며 변경 사항은 저장되지 않습니다.

창 맨 위의 **언어 (Language)** 메뉴는 `EditorPrefs`에 저장되는 개인 설정이며 팀과 공유되지 않습니다. **자동 (에디터 설정) (Auto (Editor))**은 Unity 에디터의 언어를 따르고, 지원하지 않는 언어이면 영어를 사용합니다. Console 메시지는 항상 영어입니다.

<a id="cleanup"></a>
## 정리

설정 창에서 **불필요한 오버라이드 정리 (Clean Up Redundant Overrides)**를 클릭합니다.

1. 플레이 모드에서는 실행되지 않습니다. 저장하지 않은 씬과 프리팹은 먼저 저장해야 하며, 저장되지 않은 것이 남아 있으면 정리가 중단되고 알려 줍니다.
2. `Assets/` 아래의 모든 프리팹과 씬을 아무것도 변경하지 않고 스캔하여 불필요한 오버라이드의 개수를 셉니다. 스캔은 취소할 수 있습니다.
3. 확인 대화상자에 변경될 오버라이드와 파일의 수, 사용 중인 허용 오차, 수정할 수 없는 파일의 수가 표시됩니다. 열려 있지 않은 씬은 Undo로 되돌릴 수 없으니 먼저 작업을 커밋하세요.
4. 확인하면 수정할 수 없는 파일은 가능한 경우 체크아웃하고, 계속 읽기 전용인 파일은 건너뛰며 절대 쓰지 않습니다. 나머지 파일은 정리해서 저장하며, 취소할 수 있는 진행률 표시줄이 나타납니다.
5. 열어 두었던 씬이 복원되고 요약이 Console에 출력됩니다.

**되돌리는 것:** 프리팹 인스턴스의 모든 오브젝트와 컴포넌트에 있는 오버라이드 중(씬과 프리팹 에셋 모두, 중첩 깊이와 관계없이, Prefab Variant 루트 포함) 값이 원본 프리팹과 같거나 차이가 허용 오차 이하인 것. 회전 힌트 `m_LocalEulerAnglesHint`는 같은 오브젝트의 회전과 함께 되돌립니다.

**되돌리지 않는 것:** 값이 프리팹과 다른 오버라이드, 프리팹에 더 이상 없는 프로퍼티의 레코드, `[SerializeReference]` 데이터, 추가되거나 제거된 컴포넌트와 GameObject, `Packages/` 아래의 에셋, 체크아웃하지 못한 파일.

<a id="faq"></a>
## FAQ

<details>
<summary><b>Unity는 애초에 왜 이런 오버라이드를 만드나요?</b></summary>

Unity는 모든 프리팹 인스턴스의 루트 위치, 회전, 이름을 "기본 오버라이드"로 취급합니다. 프리팹과 같은 값이어도 항상 인스턴스에 저장되고, Overrides 메뉴에는 표시되지 않습니다. 그래서 나중에 프리팹을 바꿔도 먼저 배치한 인스턴스는 움직이거나 이름이 바뀌지 않습니다.
</details>

<details>
<summary><b>일부러 만든 오버라이드도 지워지나요?</b></summary>

배치할 때는 지워지지 않습니다. 단, 직접 켜야 하는 **부모 변경 (Reparent)** 옵션은 예외로, 루트 Transform 오버라이드를 모두 되돌립니다. 인스턴스를 배치한 뒤에 만든 오버라이드는 유지됩니다. 정리는 값이 프리팹과 같은 오버라이드만 지웁니다. 일부러 프리팹과 같은 값으로 설정한 오버라이드는 실수로 생긴 것과 구분할 수 없으므로 마찬가지로 지워집니다.
</details>

<details>
<summary><b>프리팹 안의 인스턴스에는 왜 레코드가 하나 남아 있나요?</b></summary>

프리팹 에셋 안에서는 오버라이드가 전혀 없는 상태로 저장된 중첩 인스턴스(또는 베리언트 루트)의 기본 오버라이드를 Unity가 모두 다시 씁니다. 이를 막기 위해 레코드를 하나 남깁니다. 루트 회전 힌트의 x 성분(`m_LocalEulerAnglesHint.x`)이며, 값은 프리팹 자신의 값으로 설정됩니다. 에디터 전용 표시 값이고 Overrides 메뉴에는 나타나지 않으며 굵게 표시되지도 않습니다. 회전은 계속 프리팹을 따라갑니다. 씬에서는 레코드를 남기지 않습니다.
</details>

<details>
<summary><b>직접 만든 에디터 도구로 생성한 인스턴스에도 동작하나요?</b></summary>

네. 도구가 새 오브젝트를 `Undo.RegisterCreatedObjectUndo`로 등록하면 됩니다. 대부분의 도구는 Ctrl+Z가 동작하도록 그렇게 합니다. Undo 등록 없이 생성된 오브젝트는 Unity가 알려 주지 않으므로 가드가 볼 수 없습니다.
</details>

<details>
<summary><b>빌드나 플레이 모드에 영향을 주나요?</b></summary>

아니요. 모든 코드는 에디터 전용 어셈블리에 있습니다. 빌드에는 아무것도 추가되지 않으며, 정리는 플레이 모드에서 실행을 거부합니다.
</details>

<details>
<summary><b>팀과 가드를 공유하거나 끄려면 어떻게 하나요?</b></summary>

`ProjectSettings/Packages/com.sobaklab.prefab-override-guard/Settings.json`을 커밋하세요. 이를 pull한 모든 사람이 **기능 사용 (Enabled)**을 포함해 같은 설정을 받습니다.
</details>

## 제한 사항

- 스크립트로 만든 인스턴스는 `Undo.RegisterCreatedObjectUndo`에 등록된 경우에만 감지됩니다.
- 복제 / 붙여넣기 (Duplicate / Paste)는 Unity의 Undo 그룹 이름으로 감지합니다. Unity 버전이 이름을 바꾸면 복사본은 스크립트로 만든 인스턴스로 처리되며, Undo 그룹 이름이 "Paste ..."처럼 붙은 도구는 복제 / 붙여넣기로 처리됩니다.
- 스크립트가 `Undo.RegisterCreatedObjectUndo`부터 프레임이 끝날 때까지 사이에 `Undo.IncrementCurrentGroup`을 호출하면, 배치와 되돌리기가 별개의 Undo 단계가 됩니다.
- 새로 만든, 그 자체로는 프리팹 인스턴스가 아닌 부모 아래에 놓인 프리팹 인스턴스(예: 스크립트가 빈 GameObject를 만들고 한 번에 채우는 경우)는 처리되지 않습니다.
- 프리팹 에셋 안에서 오버라이드가 하나도 없어야 할 인스턴스에는 회전 힌트 레코드가 하나 남습니다(FAQ 참고). 나중에 프리팹의 회전이 바뀌면 Inspector가 같은 회전을 다르지만 동등한 각도로 보여 줄 수 있습니다.
- 이름에 번호 붙이지 않기 (Don't number names)는 프리팹과 Unity의 번호를 뗀 이름으로 복사본의 원본을 찾습니다. 찾는 순서는 복사본 바로 앞(Duplicate가 놓는 위치), 마지막 선택, 복사본의 형제 오브젝트 순입니다. 어느 것에서도 찾지 못하면 복사본은 번호 없는 이름을 갖습니다.
- 정리는 변경된 프리팹과 씬을 각각 통째로 다시 저장하므로, 버전 관리 diff에 Unity의 재직렬화로 인한 관련 없는 변경이 포함될 수 있습니다.

## 기여하기

버그 신고와 풀 리퀘스트는 [Issues](https://github.com/sobaklab/prefab-override-guard/issues)에서 환영합니다.

## 라이선스

[MIT](../../LICENSE). Copyright (c) 2026 Sobak Lab.
