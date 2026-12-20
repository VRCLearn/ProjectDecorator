<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.projectdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <strong>한국어</strong> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ko-KR/overview.svg" width="100%" alt="ProjectDecorator · 폴더 색상과 아이콘, 계층 안내선. 북마크와 탐색 기록."></h1>

<p align="center">
  <a href="https://vrclearn.github.io/ProjectDecorator/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/ProjectDecorator/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="#installation">설치</a> &nbsp; · &nbsp; <a href="#usage">사용 안내</a></p>

## 주요 기능

### 폴더 색상과 아이콘

트리, 목록, 그리드에서 **Alt 키를 누른 채 폴더를 클릭**해 색상이나 아이콘 배지를 선택하세요. 각 그룹의 첫 번째 칸으로 따로 초기화할 수 있습니다.

<p align="center"><img src="assets/demos/ko-KR/folders.svg" alt="폴더 색상과 아이콘"></p>

### 폴더 북마크와 기록

폴더를 도구 모음에 드래그하세요. 북마크를 클릭해 폴더를 열고 **뒤로 및 앞으로** 버튼으로 해당 프로젝트 창의 탐색 기록을 이동합니다.

<p align="center"><img src="assets/demos/ko-KR/navigation.svg" alt="폴더 북마크와 기록"></p>

### 하위 폴더 색상과 안내선

**Alt 키를 누른 채 색상을 선택**하면 트리의 하위 행에도 색상이 적용됩니다. 중첩된 영역은 바깥쪽 색 띠를 유지합니다. Alt 없이 선택하면 해당 폴더만 바뀝니다.

<p align="center"><img src="assets/demos/ko-KR/regions.svg" alt="하위 폴더 색상과 안내선"></p>

<a id="installation" name="installation"></a>

## 설치

**Unity 2022.3 이상**이 필요합니다. 프로젝트마다 한 번만 설치하세요. 에디터에서만 실행됩니다.

<a id="install-via-git" name="install-via-git"></a>

### Git으로 설치

Package Manager에서 **Add package from git URL**을 선택하고 아래 URL을 입력하세요. 특정 버전을 고정하려면 끝에 `#`과 [릴리스 태그](https://github.com/VRCLearn/ProjectDecorator/releases)를 붙이세요.

```text
https://github.com/VRCLearn/ProjectDecorator.git?path=/Packages/com.vrclearn.projectdecorator
```

로컬에 소스가 있다면 **Add package from disk**를 선택한 다음 `Packages/com.vrclearn.projectdecorator/package.json`을 지정하세요.

### VPM & UnityPackage

**VCC 또는 ALCOMD3를 사용하시나요?** [VPM 저장소를 추가](https://vrclearn.github.io/ProjectDecorator/)한 다음 프로젝트에 **ProjectDecorator**를 설치하세요. VPM이 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 이상도 함께 설치합니다.

<details>
<summary><strong>VPM 저장소 직접 추가</strong></summary>

다음 URL을 패키지 관리자에 붙여 넣으세요.

```text
https://vrclearn.github.io/ProjectDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage 직접 다운로드</strong></summary>

[최신 릴리스](https://github.com/VRCLearn/ProjectDecorator/releases/latest)에서 `.unitypackage`를 내려받아 Unity로 임포트하세요. 파일은 `Assets/VRCLearn/ProjectDecorator`에 설치됩니다.

또는 `Editor` 폴더와 해당 `.meta` 파일을 다음 경로에 복사하세요. `Assets/VRCLearn/ProjectDecorator`

</details>

**UPM과 UnityPackage**는 VPM 종속 패키지를 설치하지 않습니다. 다른 Decorator 패키지나 VRCIcons 없이도 사용할 수 있습니다.

<a id="usage" name="usage"></a>

## 사용 안내

**Tools → UnityDecorator → ProjectDecorator → Settings**를 열거나 Preferences에서 **UnityDecorator → ProjectDecorator**를 선택하세요.

<details>
<summary><strong>폴더 색상과 아이콘</strong></summary>

행이나 썸네일을 Alt 키와 함께 클릭하면 선택을 유지하면서 창이나 타일 오른쪽에 팔레트가 열립니다. 화면 경계 안으로 위치가 조정됩니다. 일반 클릭, 더블클릭, 드래그는 Unity 기본 동작을 유지합니다.

기본 색상은 8개입니다. 마우스를 올려 미리 보고 클릭해 적용하면 닫힙니다. 트리에는 행 배경색이, 목록·그리드·북마크에는 폴더 아이콘 색상이 적용됩니다. 배지는 모든 보기에서 폴더 오른쪽 아래에 표시됩니다. 각 그룹의 첫 칸으로 색과 아이콘을 개별 초기화합니다. 실행 취소와 다시 실행을 지원합니다.

색상 옆 **+** 버튼으로 Unity 색상 선택기를 열고 닫으면 견본이 추가됩니다. 견본을 클릭해 적용하세요. 아이콘 옆 **+** 버튼으로 프로젝트 텍스처를 선택하면 공유 팔레트에 추가하고 적용한 뒤 닫습니다. 취소하면 팔레트로 돌아갑니다. Esc나 바깥 클릭으로 닫습니다.

Alt를 누른 채 색상을 고르면 하위 행에 옅은 배경이 생깁니다. 가장 가까운 영역이 우선하고 직접 지정한 색상은 해당 행에서 우선합니다. 바깥 영역의 색 띠는 들여쓰기 부분에 유지됩니다. 목록이나 북마크에는 상속되지 않습니다. 일반 클릭으로 폴더 단독 색상으로 돌아갑니다.

선택 상태에서도 행 색상과 상위 띠가 남고 포커스를 구분할 수 있습니다. 교차 배경은 트리에만 적용됩니다. 이름 편집은 기본 표시를 유지합니다. 개인 설정은 이름, 임포터, `.meta` 파일을 변경하지 않습니다. 영역은 시작 폴더에 저장되며 하위 폴더에 복사하지 않고 현재 구조를 따릅니다.

</details>

<details>
<summary><strong>폴더 북마크와 탐색</strong></summary>

왼쪽 화살표는 현재 프로젝트 창의 세션 기록을 이동하고 오른쪽 북마크는 폴더를 엽니다. 기본 즐겨찾기도 사용할 수 있습니다. ‘일반’에서 탐색 바를 켜거나 끕니다.

폴더 여러 개를 드래그하거나 **Assets → ProjectDecorator → Bookmark Folder** 를 선택하세요. 파일, 씬 오브젝트, 중복은 무시됩니다. 한 열 보기에서 클릭하면 해당 폴더가 표시되고 펼쳐집니다. 바 안에서 드래그해 순서를 바꾸거나 밖에서 놓아 취소하세요.

우클릭하면 열기, 꾸미기, 맨 앞으로 이동, 삭제가 가능합니다. 가운데 버튼은 북마크만 삭제합니다. 추가·순서 변경·삭제는 실행 취소와 다시 실행을 지원합니다. GUID로 이동과 이름 변경을 추적하며 사라진 항목도 목록에서 삭제할 수 있습니다.

**»** 메뉴로 경로나 이름을 검색하고 **+** 버튼으로 생성 메뉴를 엽니다. 돋보기나 **Ctrl/Cmd+F** 로 기본 검색과 필터를 표시합니다. 검색어를 지우고 입력란을 벗어나면 탐색 바로 돌아갑니다.

</details>

<details>
<summary><strong>선택 기능과 단축키</strong></summary>

다음 설정은 기본적으로 꺼져 있습니다. ‘모양 → 자동 폴더 아이콘’은 바로 아래에서 가장 많은 메인 에셋 유형을 사용합니다. 모든 보기에서 직접 지정한 아이콘이 우선합니다. ‘콘텐츠 유형 표시’는 여백에 최대 세 유형을 표시합니다. 마우스를 올리면 유형과 개수가 보입니다. 조금씩 스캔해 프로젝트가 변경될 때까지 캐시합니다.

‘그리드 이름 두 줄 표시’는 긴 이름을 두 줄로 나누고 넘치면 말줄임표를 붙입니다. 이름 변경 필드는 그대로입니다. 계층 안내선은 부모와 자식을 실선으로 잇고 아래에 형제가 더 있는 상위 경로를 파선으로 표시합니다. 모두 실선으로 바꾸거나 색상, 불투명도, 가로선 표시를 조절할 수 있습니다.

‘일반 → 폴더 단축키 사용’을 켜면 **E** 로 선택 폴더를 열고 닫고 **Shift+E** 로 해당 가지만 펼치며 **Ctrl/Cmd+Shift+E** 로 모두 접습니다. 프로젝트 창에 포커스가 있고 검색이나 텍스트 입력 중이 아닐 때만 동작합니다.

</details>

<details>
<summary><strong>환경 설정과 데이터</strong></summary>

‘일반’에서 북마크와 단축키, ‘모양’에서 아이콘, 이름, 안내선을 설정합니다. 헤더에서 저장소를 열 수 있습니다. Preferences의 UnityDecorator에서 설치 버전, 각 도구 설정, GitHub 링크, 공통 언어를 확인하세요. 자동 감지는 OS 언어를 따르며 지원하지 않으면 영어를 사용합니다. 영어, 일본어, 한국어, 중국어 간체 및 번체를 선택할 수 있습니다.

표시 설정은 `UserSettings/UnityDecorator/ProjectDecorator.Settings.asset`, 북마크와 색상, 아이콘은 `UserSettings/UnityDecorator/ProjectDecorator.Data.asset` 파일에 저장됩니다. 초기화해도 개인 데이터는 유지되고 제거 후에도 파일이 남습니다. 일반적으로 Git에서 제외되는 UserSettings에 저장되며 씬, 프리팹, 런타임 컴포넌트를 추가하지 않습니다. 영역을 지정하지 않은 색상은 해당 폴더에만 적용됩니다.

HierarchyDecorator, ProjectDecorator, AnimationDecorator는 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 에서 사용자 지정 색상 견본과 마지막으로 선택한 색상을 공유합니다. HierarchyDecorator와 ProjectDecorator는 사용자 지정 텍스처 GUID도 공유합니다. 각 패키지는 독립적으로 사용할 수 있습니다. 사용자 지정 견본이나 아이콘을 우클릭하면 팔레트에서 삭제됩니다. 이미 적용된 색상과 아이콘은 유지됩니다. 팔레트 변경 사항과 마지막으로 선택한 색상은 즉시 저장되며 Unity 실행 취소 기록에 포함되지 않습니다. 실행 취소와 다시 실행은 폴더에 지정한 색상 또는 아이콘에 적용됩니다.

> **여러 버전을 함께 사용하는 경우**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0, AnimationDecorator 1.0.0은 팔레트 전체를 실행 취소 기록에 저장합니다. 이전 작업을 취소하면 업데이트 후 추가한 견본이나 아이콘도 삭제될 수 있습니다. 편집 전에 팔레트를 공유하는 모든 도구를 업데이트하세요.

</details>

<details>
<summary><strong>일회용 프로젝트에서 검증</strong></summary>

테스트 전용 프로젝트에서만 실행하세요. 아래 파일을 `Tests~/Editor` 에서 `Assets/Editor` 로 복사하고 Unity의 `-executeMethod` 로 각 메서드를 호출하세요.

- `ProjectDecoratorSmokeProbe.cs` → `ProjectDecoratorValidation.SmokeProbe.Run` · 폴더만 등록되는지, 중복 제거, 순서 변경, 색상과 아이콘 개별 초기화, 저장, 이동, 하위 에셋 제외를 검사합니다. 설정을 복원하고 생성한 에셋만 제거한 뒤 반환합니다.

다음 검사는 빈 `ProjectSettings/StyleParity.enabled` 파일을 만들고 GUI 에디터에서 실행하세요. 테스트 에셋은 남고 검사 후 에디터가 종료됩니다.

- `ProjectNavigationProbe.cs` → `ProjectNavigationProbe.Run` · 스모크 검사도 필요합니다. 드롭, 정렬, 기록, 검색, 두 레이아웃, 창 분리, 자동 아이콘, 줄바꿈, 단축키를 확인합니다. `Logs/ProjectNavigation`
- `ProjectDecoratorInputProbe.cs` → `ProjectInputProbe.Run` · 트리, 목록, 썸네일의 Alt 클릭을 검사합니다. `Logs/ProjectInput/final.json`
- `ProjectDecoratorRegionProbe.cs` → `ProjectRegionProbe.Run` · 패키지로 설치한 뒤 중첩 영역, 개별 색상, 선택, 이름 변경, Packages와 좁은 트리를 확인합니다. `Logs/ProjectRegions`
- `ProjectDecoratorSelectionProbe.cs` → `ProjectSelectionProbe.Run` · HierarchyDecorator 2.x도 설치하고 포커스와 배경별로 선택 행을 비교합니다. 런타임 종속성은 추가되지 않습니다. `Logs/ProjectSelection`

</details>

## UnityDecorator 도구 모음

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 라이선스

[MIT](../LICENSE-MIT.md) 또는 [Apache-2.0](../LICENSE-APACHE.md) 중 선택하세요(`MIT OR Apache-2.0`). 허용 범위는 [NOTICE.md](../NOTICE.md)를 참조하세요.
