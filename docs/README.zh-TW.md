<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.projectdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <strong>繁體中文</strong>
</p>

<h1 align="center"><img src="assets/demos/zh-TW/overview.svg" width="100%" alt="ProjectDecorator · 資料夾顏色、圖示與樹狀引導線。 資料夾收藏與瀏覽記錄。"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/ProjectDecorator/"><img src="assets/buttons/zh-TW/vpm.svg" alt="透過 VPM 安裝"></a>
  <a href="https://github.com/VRCLearn/ProjectDecorator/releases/latest"><img src="assets/buttons/zh-TW/download.svg" alt="下載 .unitypackage"></a>
  <a href="#install-via-git"><img src="assets/buttons/zh-TW/upm.svg" alt="透過 Git 安裝"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 僅限編輯器 &nbsp; · &nbsp; <a href="#installation">安裝</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

## 主要功能

### 資料夾顏色與圖示

在樹狀檢視、清單或網格中**按住 Alt 點選資料夾**，選擇顏色或角標。每組的第一格可單獨清除顏色或圖示。

<p align="center"><img src="assets/demos/zh-TW/folders.svg" alt="資料夾顏色與圖示"></p>

### 資料夾收藏與瀏覽記錄

將資料夾拖曳到工具列即可加入收藏。點選收藏開啟資料夾，再用**上一頁與下一頁**按鈕瀏覽目前專案視窗的記錄。

<p align="center"><img src="assets/demos/zh-TW/navigation.svg" alt="資料夾收藏與瀏覽記錄"></p>

### 分支配色與引導線

**按住 Alt 選色**可一併為樹狀檢視中的下層資料夾加上背景色。巢狀區域會保留外層色帶。放開 Alt 再選色即可恢復為僅為目前資料夾上色。

<p align="center"><img src="assets/demos/zh-TW/regions.svg" alt="分支配色與引導線"></p>

<a id="installation" name="installation"></a>

## 安裝

需要 **Unity 2022.3 或更高版本**。每個專案只安裝一份，外掛程式僅在編輯器中執行。

<a id="install-via-git" name="install-via-git"></a>

### 透過 Git 安裝

在 Package Manager 中選擇 **Add package from git URL**，輸入下方網址。要固定版本，請在網址末尾加上 `#` 和[發行標籤](https://github.com/VRCLearn/ProjectDecorator/releases)。

```text
https://github.com/VRCLearn/ProjectDecorator.git?path=/Packages/com.vrclearn.projectdecorator
```

如果已有本機原始碼，請選擇 **Add package from disk**，然後選擇 `Packages/com.vrclearn.projectdecorator/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [新增 VPM 套件庫](https://vrclearn.github.io/ProjectDecorator/)，然後在專案中安裝 **ProjectDecorator**。VPM 會同時安裝 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 或更高版本。

<details>
<summary><strong>手動新增 VPM 套件庫</strong></summary>

將以下網址貼到套件管理員中。

```text
https://vrclearn.github.io/ProjectDecorator/index.json
```

</details>

<details>
<summary><strong>直接下載 UnityPackage</strong></summary>

從[最新發行版](https://github.com/VRCLearn/ProjectDecorator/releases/latest)下載 `.unitypackage` 並匯入 Unity。檔案位於 `Assets/VRCLearn/ProjectDecorator`。

也可以將 `Editor` 資料夾及其 `.meta` 檔案複製到 `Assets/VRCLearn/ProjectDecorator`。

</details>

**UPM 和 UnityPackage** 均不會安裝 VPM 相依套件。不必安裝其他 Decorator 外掛程式或 VRCIcons 也能使用本工具。

<a id="usage" name="usage"></a>

## 使用指南

開啟 **Tools → UnityDecorator → ProjectDecorator → Settings**，或在 Preferences 中選擇 **UnityDecorator → ProjectDecorator**。

<details>
<summary><strong>資料夾顏色與圖示</strong></summary>

按住 Alt 點選列或縮圖，調色盤會在面板或網格項目右側開啟，位置限制在螢幕內。目前選擇維持不變，普通按一下、按兩下和拖曳沿用 Unity 原生行為。

內建八種顏色。停留預覽，點選套用並關閉。樹狀檢視顯示列背景色，清單、縮圖和收藏顯示著色的資料夾圖示。角標位於原生圖示右下角，保留資料夾輪廓。每組第一格可分別清除顏色或圖示，支援復原和重做。

點選顏色旁的 **+** 開啟 Unity 選色器，關閉後會新增自訂色票，再點選色票即可套用。點選圖示旁的 **+** 選擇專案貼圖，會將其加入共用調色盤並立即套用、關閉。取消則返回調色盤。按 Esc 或點選外部關閉。

按住 Alt 選色時，下層列顯示較淺的背景。最近的上層區域優先，子資料夾自己的顏色覆寫目前列，縮排處保留外層色帶。清單、縮圖和收藏不繼承區域色。普通點選色票可切回單資料夾模式。

選取列保留顏色和上層色帶，有無焦點時都可分辨選取範圍。交替背景只作用於樹狀檢視中的列，重新命名使用原生輸入欄位。顏色和圖示屬於個人設定，不修改資料夾名稱、匯入器或資產的 `.meta` 檔案。區域設定儲存在根資料夾上，隨目錄結構更新，不複製到子資料夾。

</details>

<details>
<summary><strong>資料夾收藏與導航</strong></summary>

左側箭頭瀏覽記錄，右側收藏開啟資料夾。每個專案視窗的記錄只保留在本次工作階段中。Unity 原生收藏夾仍然可用。在「一般」中可開關導覽列。

拖入一個或多個資料夾，或選擇 **Assets → ProjectDecorator → Bookmark Folder**。忽略檔案、場景物件和重複項。單欄檢視會定位並展開目標。沿工具列拖曳可排序，拖到外部放開則取消。

右鍵可開啟資料夾、設定裝飾、移至最前或移除收藏。中鍵只移除收藏。新增、排序和移除支援復原與重做。收藏透過 GUID 跟隨資料夾移動和重新命名，失效項仍可移除。

用 **»** 按路徑或名稱查找收藏。點選 **+** 開啟建立選單。放大鏡或 **Ctrl/Cmd+F** 顯示原生搜尋和篩選控制項。清除搜尋並移出輸入框後返回導覽列。

</details>

<details>
<summary><strong>可選功能與快速鍵</strong></summary>

以下選項預設關閉。「外觀 → 自動資料夾圖示」根據直接包含的主要資產中數量最多的類型選擇圖示，手動指定的圖示在所有檢視中優先。「顯示內容類型」在列右側空間允許時顯示最多三種常見類型，停留查看類型和數量。內容分批掃描並快取，專案變化後更新。

「網格名稱顯示兩行」會將長名稱折成兩行，仍超出時顯示省略號。重新命名輸入框不受影響。階層引導線用實線連接父子項，虛線表示上層仍有後續同級項。可切換為全實線，調整顏色與不透明度，或單獨隱藏水平線。

在「一般 → 啟用資料夾快捷鍵」開啟後，**E** 展開或收合選取資料夾，**Shift+E** 只展開該分支，**Ctrl/Cmd+Shift+E** 收合所有分支。僅當專案視窗有焦點且未在編輯文字或搜尋時生效。

</details>

<details>
<summary><strong>偏好設定與資料</strong></summary>

「一般」管理收藏和快速鍵，「外觀」管理圖示、網格名稱與引導線。點選頁眉可開啟套件庫。在 Preferences 的 UnityDecorator 主頁可查看版本、開啟各外掛程式設定、訪問 GitHub 和選擇共用語言。自動模式跟隨系統，不支援時使用英文。可選英文、日文、韓文、簡體中文和繁體中文。

顯示設定儲存在 `UserSettings/UnityDecorator/ProjectDecorator.Settings.asset`，收藏、顏色和圖示儲存在 `UserSettings/UnityDecorator/ProjectDecorator.Data.asset`。復原設定保留個人資料，卸載也不會刪除這些檔案。Unity 專案通常從 Git 排除 UserSettings，外掛程式不會新增場景、Prefab 或執行階段元件。未啟用區域時顏色只套用於目前資料夾。

HierarchyDecorator、ProjectDecorator 和 AnimationDecorator 透過 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 共用自訂色票和上次選擇的顏色。HierarchyDecorator 與 ProjectDecorator 還共用自訂貼圖的 GUID。各外掛程式均可獨立使用。右鍵點選自訂色票或圖示可將其從調色盤移除，已套用的顏色和圖示保持不變。調色盤修改和上次選擇的顏色立即儲存，不計入 Unity 復原紀錄。復原與重做作用於資料夾上設定的顏色或圖示。

> **混用不同版本**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0 和 AnimationDecorator 1.0.0 會把整個調色盤記入復原紀錄。復原舊版本的操作可能連同新版工具後來新增的色票或圖示一起移除。建議先更新所有共用調色盤的工具，再編輯調色盤。

</details>

<details>
<summary><strong>在暫存專案中驗證</strong></summary>

僅在測試專用的暫存專案中執行。將下列檔案從 `Tests~/Editor` 複製到 `Assets/Editor`，透過 Unity 的 `-executeMethod` 呼叫對應方法。

- `ProjectDecoratorSmokeProbe.cs` → `ProjectDecoratorValidation.SmokeProbe.Run` · 檢查僅接受資料夾、排除重複與子資產、排序、顏色和圖示獨立重設、儲存與移動追蹤。還原設定並僅移除自行建立的資產，正常返回呼叫端。

以下測試另需建立空白檔案 `ProjectSettings/StyleParity.enabled`，以圖形介面執行 Unity。結束後保留測試資產並退出編輯器。

- `ProjectNavigationProbe.cs` → `ProjectNavigationProbe.Run` · 另需複製冒煙測試。檢查拖放、排序、記錄、搜尋、兩種版面配置、視窗隔離、自動圖示、換行和快速鍵。 `Logs/ProjectNavigation`
- `ProjectDecoratorInputProbe.cs` → `ProjectInputProbe.Run` · 檢查樹狀檢視、清單與縮圖中的 Alt 點選。 `Logs/ProjectInput/final.json`
- `ProjectDecoratorRegionProbe.cs` → `ProjectRegionProbe.Run` · 以套件形式安裝外掛程式，檢查巢狀區域、單列覆寫、選取混色、重新命名、Packages 階層與窄視窗裁切。 `Logs/ProjectRegions`
- `ProjectDecoratorSelectionProbe.cs` → `ProjectSelectionProbe.Run` · 同時安裝 HierarchyDecorator 2.x，比較不同焦點與背景的選取列。不會增加執行階段相依性。 `Logs/ProjectSelection`

</details>

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 授權條款

可選 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授權範圍見 [NOTICE.md](../NOTICE.md)。
