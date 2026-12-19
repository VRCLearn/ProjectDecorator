<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.projectdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <strong>简体中文</strong> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/zh-CN/overview.svg" width="100%" alt="ProjectDecorator · 文件夹颜色、图标与树形引导线。 文件夹书签与导航历史。"></h1>

<p align="center">
  <a href="#install-via-git"><img src="assets/buttons/zh-CN/upm.svg" alt="通过 Git 安装"></a>
  <a href="https://github.com/VRCLearn/ProjectDecorator/releases/latest"><img src="assets/buttons/zh-CN/download.svg" alt="下载 .unitypackage"></a>
  <a href="https://vrclearn.github.io/ProjectDecorator/"><img src="assets/buttons/zh-CN/vpm.svg" alt="通过 VPM 安装"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 仅限编辑器 &nbsp; · &nbsp; <a href="#installation">安装</a> &nbsp; · &nbsp; <a href="#usage">使用指南</a></p>

## 主要功能

### 文件夹颜色与图标

在树形视图、列表或网格中**按住 Alt 点击文件夹**，选择颜色或角标。每组的第一格可单独清除颜色或图标。

<p align="center"><img src="assets/demos/zh-CN/folders.svg" alt="文件夹颜色与图标"></p>

### 文件夹书签与历史

将文件夹拖到工具栏即可添加书签。点击书签打开文件夹，再用**后退和前进**按钮浏览当前项目窗口的历史记录。

<p align="center"><img src="assets/demos/zh-CN/navigation.svg" alt="文件夹书签与历史"></p>

### 分支配色与引导线

**按住 Alt 选色**可同时为树形视图中的下级文件夹添加背景色。嵌套区域会保留外层色带。不按 Alt 重新选色即可恢复为仅给当前文件夹上色。

<p align="center"><img src="assets/demos/zh-CN/regions.svg" alt="分支配色与引导线"></p>

<a id="installation" name="installation"></a>

## 安装

需要 **Unity 2022.3 或更高版本**。每个项目只安装一份，插件仅在编辑器中运行。

<a id="install-via-git" name="install-via-git"></a>

### 通过 Git 安装

在 Package Manager 中选择 **Add package from git URL**，输入下方地址。要固定版本，请在地址末尾加上 `#` 和[发行标签](https://github.com/VRCLearn/ProjectDecorator/releases)。

```text
https://github.com/VRCLearn/ProjectDecorator.git?path=/Packages/com.vrclearn.projectdecorator
```

如果已有本地源码，请选择 **Add package from disk**，然后选择 `Packages/com.vrclearn.projectdecorator/package.json`。

### VPM & UnityPackage

**使用 VCC 或 ALCOMD3？** [添加 VPM 仓库](https://vrclearn.github.io/ProjectDecorator/)，然后在项目中安装 **ProjectDecorator**。VPM 会同时安装 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 或更高版本。

<details>
<summary><strong>手动添加 VPM 仓库</strong></summary>

将以下地址复制到包管理器中。

```text
https://vrclearn.github.io/ProjectDecorator/index.json
```

</details>

<details>
<summary><strong>直接下载 UnityPackage</strong></summary>

从[最新发行版](https://github.com/VRCLearn/ProjectDecorator/releases/latest)下载 `.unitypackage` 并导入 Unity。文件位于 `Assets/VRCLearn/ProjectDecorator`。

也可以将 `Editor` 文件夹及其 `.meta` 文件复制到 `Assets/VRCLearn/ProjectDecorator`。

</details>

**UPM 和 UnityPackage** 均不会安装 VPM 依赖项。无需安装其他 Decorator 插件或 VRCIcons 也能使用本工具。

<a id="usage" name="usage"></a>

## 使用指南

打开 **Tools → UnityDecorator → ProjectDecorator → Settings**，或在 Preferences 中选择 **UnityDecorator → ProjectDecorator**。

<details>
<summary><strong>文件夹颜色与图标</strong></summary>

按住 Alt 点击行或缩略图，调色板会在面板或网格项右侧打开，位置限制在屏幕内。当前选择保持不变，普通单击、双击和拖动沿用 Unity 原生行为。

内置八种颜色。悬停预览，点击应用并关闭。树形视图显示行背景色，列表、缩略图和书签显示着色的文件夹图标。角标位于原生图标右下角，保留文件夹轮廓。每组第一格可分别清除颜色或图标，支持撤销和重做。

点击颜色旁的 **+** 打开 Unity 取色器，关闭后会添加自定义色块，再点击色块即可应用。点击图标旁的 **+** 选择项目纹理，会将其加入共享调色板并立即应用、关闭。取消则返回调色板。按 Esc 或点击外部关闭。

按住 Alt 选色时，下级行显示较浅的背景。最近的上级区域优先，子文件夹自己的颜色覆盖当前行，缩进处保留外层色带。列表、缩略图和书签不继承区域色。普通点击色块可切回单文件夹模式。

选中行保留颜色和上层色带，有无焦点时都可分辨选区。交替背景只作用于树形行，重命名使用原生输入框。颜色和图标属于个人设置，不修改文件夹名称、导入器或资源的 `.meta` 文件。区域设置保存在根文件夹上，随目录结构更新，不复制到子文件夹。

</details>

<details>
<summary><strong>文件夹书签与导航</strong></summary>

左侧箭头浏览历史，右侧书签打开文件夹。每个项目窗口的历史只保留在本次会话中。Unity 原生收藏夹仍然可用。在「常规」中可开关导航栏。

拖入一个或多个文件夹，或选择 **Assets → ProjectDecorator → Bookmark Folder**。忽略文件、场景对象和重复项。单栏视图会定位并展开目标。沿工具栏拖动可排序，拖到外部松开则取消。

右键可打开文件夹、设置装饰、移到最前或移除书签。中键只移除书签。添加、排序和移除支持撤销与重做。书签通过 GUID 跟随文件夹移动和重命名，失效项仍可移除。

用 **»** 按路径或名称查找书签。点击 **+** 打开创建菜单。放大镜或 **Ctrl/Cmd+F** 显示原生搜索和筛选控件。清空搜索并移出输入框后返回导航栏。

</details>

<details>
<summary><strong>可选功能与快捷键</strong></summary>

以下选项默认关闭。「外观 → 自动文件夹图标」根据直接包含的主要资源中数量最多的类型选择图标，手动指定的图标在所有视图中优先。「显示内容类型」在行右侧空间允许时显示最多三种常见类型，悬停查看类型和数量。内容分批扫描并缓存，项目变化后刷新。

「网格名称显示两行」会将长名称折成两行，仍超出时显示省略号。重命名输入框不受影响。层级引导线用实线连接父子项，虚线表示上层仍有后续同级项。可切换为全实线，调整颜色与不透明度，或单独隐藏水平线。

在「常规 → 启用文件夹快捷键」开启后，**E** 展开或折叠选中文件夹，**Shift+E** 只展开该分支，**Ctrl/Cmd+Shift+E** 折叠所有分支。仅当项目窗口有焦点且未在编辑文本或搜索时生效。

</details>

<details>
<summary><strong>偏好设置与数据</strong></summary>

「常规」管理书签和快捷键，「外观」管理图标、网格名称与引导线。点击页眉可打开仓库。在 Preferences 的 UnityDecorator 主页可查看版本、打开各插件设置、访问 GitHub 和选择共享语言。自动模式跟随系统，不支持时使用英语。可选英语、日语、韩语、简体中文和繁体中文。

显示设置保存在 `UserSettings/UnityDecorator/ProjectDecorator.Settings.asset`，书签、颜色和图标保存在 `UserSettings/UnityDecorator/ProjectDecorator.Data.asset`。还原设置保留个人数据，卸载也不会删除这些文件。Unity 项目通常从 Git 排除 UserSettings，插件不会添加场景、预制体或运行时组件。未启用区域时颜色只应用于当前文件夹。

HierarchyDecorator、ProjectDecorator 和 AnimationDecorator 通过 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 共享自定义色块和上次选择的颜色。HierarchyDecorator 与 ProjectDecorator 还共享自定义纹理的 GUID。各插件均可独立使用。右键点击自定义色块或图标可将其从调色板移除，已应用的颜色和图标保持不变。调色板修改和上次选择的颜色立即保存，不计入 Unity 撤销历史。撤销与重做作用于文件夹上设置的颜色或图标。

> **混用不同版本**
>
> HierarchyDecorator 2.2.0、ProjectDecorator 1.2.0 和 AnimationDecorator 1.0.0 会把整个调色板记入撤销历史。撤销旧版本的操作可能连同新版工具后来添加的色块或图标一起移除。建议先更新所有共享调色板的工具，再编辑调色板。

</details>

<details>
<summary><strong>在临时项目中验证</strong></summary>

仅在专用临时项目中运行。将下列文件从 `Tests~/Editor` 复制到 `Assets/Editor`，通过 Unity 的 `-executeMethod` 调用对应方法。

- `ProjectDecoratorSmokeProbe.cs` → `ProjectDecoratorValidation.SmokeProbe.Run` · 验证仅接受文件夹、排除重复及子资源、排序、颜色和图标独立重置、持久化与移动跟踪。恢复设置并仅移除自行创建的资源，正常返回调用方。

以下测试还需创建空文件 `ProjectSettings/StyleParity.enabled`，使用图形界面运行 Unity。结束后保留测试资源并退出编辑器。

- `ProjectNavigationProbe.cs` → `ProjectNavigationProbe.Run` · 还需复制冒烟测试。检查拖放、排序、历史、搜索、两种布局、窗口隔离、自动图标、换行和快捷键。 `Logs/ProjectNavigation`
- `ProjectDecoratorInputProbe.cs` → `ProjectInputProbe.Run` · 检查树形视图、列表和缩略图中的 Alt 点击。 `Logs/ProjectInput/final.json`
- `ProjectDecoratorRegionProbe.cs` → `ProjectRegionProbe.Run` · 以包形式安装插件，检查嵌套区域、单行覆盖、选择混色、重命名、Packages 层级及窄窗口裁切。 `Logs/ProjectRegions`
- `ProjectDecoratorSelectionProbe.cs` → `ProjectSelectionProbe.Run` · 同时安装 HierarchyDecorator 2.x，比较不同焦点和背景下的选中行。不增加运行时依赖。 `Logs/ProjectSelection`

</details>

## UnityDecorator 套件

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 许可证

可选 [MIT](../LICENSE-MIT.md) 或 [Apache-2.0](../LICENSE-APACHE.md)（`MIT OR Apache-2.0`）。授权范围见 [NOTICE.md](../NOTICE.md)。
