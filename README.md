<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="Packages/com.vrclearn.projectdecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <strong>English</strong> &nbsp; · &nbsp; <a href="docs/README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <a href="docs/README.ko-KR.md">한국어</a> &nbsp; · &nbsp; <a href="docs/README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="docs/README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="docs/assets/demos/en-US/overview.svg" width="100%" alt="ProjectDecorator · Folder colors, icons and tree guides. Bookmarks and navigation history."></h1>

<p align="center">
  <a href="https://vrclearn.github.io/ProjectDecorator/"><img src="docs/assets/buttons/en-US/vpm.svg" alt="Install with VPM"></a>
  <a href="https://github.com/VRCLearn/ProjectDecorator/releases/latest"><img src="docs/assets/buttons/en-US/download.svg" alt="Download .unitypackage"></a>
  <a href="#install-via-git"><img src="docs/assets/buttons/en-US/upm.svg" alt="Install via Git"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; Editor only &nbsp; · &nbsp; <a href="#installation">Installation</a> &nbsp; · &nbsp; <a href="#usage">User guide</a></p>

## Features

### Folder colors and icons

**Alt-click a folder** in the tree, list or grid. Choose a color or an icon badge. The first tile in each section clears just that setting.

<p align="center"><img src="docs/assets/demos/en-US/folders.svg" alt="Folder colors and icons"></p>

### Folder bookmarks and history

Drag folders to the toolbar. Click a bookmark to open its folder, then use **Back** and **Forward** to revisit locations in that Project window.

<p align="center"><img src="docs/assets/demos/en-US/navigation.svg" alt="Folder bookmarks and history"></p>

### Branch colors and tree guides

**Hold Alt while picking a color** to shade descendant rows in the tree. Nested colors retain the outer bands. Choose a color without Alt to color only the folder.

<p align="center"><img src="docs/assets/demos/en-US/regions.svg" alt="Branch colors and tree guides"></p>

## Installation

Requires **Unity 2022.3 or newer**. Install once per project. The tools run only in the Editor.

### Install via Git

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/ProjectDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/ProjectDecorator.git?path=/Packages/com.vrclearn.projectdecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.projectdecorator/package.json`.

### VPM & UnityPackage

**Using VCC or ALCOMD3?** [Add the VPM repository](https://vrclearn.github.io/ProjectDecorator/), then install **ProjectDecorator** in your project. VPM includes [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 or later.

<details>
<summary><strong>Manual VPM repository URL</strong></summary>

Copy this URL into your package manager.

```text
https://vrclearn.github.io/ProjectDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage · direct download</strong></summary>

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/ProjectDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/ProjectDecorator`.

Alternatively copy the `Editor` folder and its `.meta` file into `Assets/VRCLearn/ProjectDecorator`.

</details>

**UPM and UnityPackage** do not install VPM dependencies. This tool works independently of the other Decorator packages and VRCIcons.

## Usage

Open **Tools → UnityDecorator → ProjectDecorator → Settings** or select **UnityDecorator → ProjectDecorator** in Preferences.

<details>
<summary><strong>Folder decorations</strong></summary>

- **Alt-click a folder's row or thumbnail** to open the palette at the right edge of its pane or grid tile, constrained to the screen bounds. Selection stays unchanged; ordinary folder clicks, double-clicks and dragging retain Unity's native behavior.
- **Folder Color** offers eight built-in swatches. In the content list, thumbnails and bookmarks, it tints the native folder icon. Only the Project tree paints row backgrounds. Hover over a swatch to preview; click to apply and close the palette.
- **Folder Icon** uses the same grouped icon tiles. In every view, including the Project tree, the chosen icon is a small badge at the bottom-right of the native folder icon. The folder silhouette stays visible.
- The first tile in each group resets its color or icon independently. Undo/Redo restores each change and its saved personal settings.
- The **+** beside Folder Color opens Unity's color picker. Closing it registers a custom swatch; then click the swatch to apply it.
- The **+** beside Folder Icon opens Unity's texture picker. Choosing a project texture adds it to the shared palette, applies it and closes the palette. Cancelling returns to the palette. Escape and clicking outside dismiss it.
- **Hold Alt while choosing a color** to color the folder's tree region. The tree shows a softer background on descendants; the nearest colored region wins, and an explicit color on a child overrides its own row. Ancestor regions remain continuous through the indentation; nested regions retain the outer region bands. Region inheritance does not color other content tiles or bookmarks. A normal color choice switches that folder back to its own-color mode.
- **Selected tree rows** retain their own color and ancestor region bands. Both modes keep Unity's focused and unfocused selections visible. Alternating backgrounds add subtle stripes beneath the folder color. Rename fields keep Unity's native drawing.
- Optional alternating backgrounds apply to tree rows only. Folder icon color and corner badges also appear in bookmarks.

Changes are personal. No folder names, importers or resource `.meta` files are modified. Folder regions are stored on their root folder and follow the current subtree without copying decorations into children.

</details>

<details>
<summary><strong>Folder bookmarks and navigation</strong></summary>

The Project toolbar shows back and forward arrows on the left and folder bookmarks on the right. Each Project window has its own browsing history. Unity's built-in Favorites tree stays available.

- Drag one or more folders onto the toolbar or choose **Assets → ProjectDecorator → Bookmark Folder**. Files, scene objects and duplicates are ignored.
- Click a bookmark to browse a folder. In the one-column tree this reveals and expands the folder. Drag a bookmark along the toolbar to reorder it. Release outside the strip to cancel.
- Right-click a bookmark to open or decorate the folder, move the bookmark to the front or remove it. Undo and Redo cover adding, reordering and removing bookmarks. Middle-click removes the bookmark without changing the folder. Missing folders remain removable. Bookmarks follow folder moves and renames by GUID.
- Use **»** in narrow windows to search bookmarks by path or name. The **+** opens Unity's Create menu. The magnifier and **Ctrl/Cmd+F** reveal Unity's full search and filter controls. Clear the search and leave the field to return to navigation.
- Use **General → Show Navigation Bar** in the plugin settings to toggle the toolbar. Navigation history lasts for the current window session.

</details>

<details>
<summary><strong>Optional Project view tools</strong></summary>

The following settings start disabled.

- **Visual → Automatic Folder Icons** uses the most common main asset type directly inside each folder. A manually chosen icon takes priority in the tree, content area and bookmarks.
- **Visual → Show Content Types** places up to three common type icons at the right of a tree row when space permits. Hover for the type and count. Folder contents are scanned in small batches and cached until the project changes.
- **Visual → Two-Line Grid Names** wraps long main asset names in the thumbnail grid. Names that exceed both lines end with an ellipsis. Rename fields keep Unity's own presentation.
- **Visual → Hierarchy Lines** connects children to their parent with solid lines. Dashed guides show which ancestors have more siblings below. Turn off **Dashed Ancestor Lines** to make all guides solid. Adjust color and opacity or hide horizontal lines independently.
- **General → Enable Folder Shortcuts** enables **E** to expand or collapse the selected tree folder, **Shift+E** to isolate that branch and **Ctrl/Cmd+Shift+E** to collapse folder branches. These shortcuts only act in the focused Project window outside text editing and search.

</details>

<details>
<summary><strong>Preferences and Data</strong></summary>

The General tab controls bookmarks and shortcuts. The Visual tab controls folder artwork, grid labels and tree lines. Use the header to open the repository. Restoring defaults keeps saved decorations, custom colors and bookmarks.

Select the **UnityDecorator** parent in Preferences to set the shared language, see installed versions, open a tool’s settings or visit VRCLearn on GitHub. The language selector has **Auto**, **English**, **日本語**, **한국어**, **繁體中文** and **简体中文**. Auto follows the operating system, using English when its language is not supported. The selection applies to all installed UnityDecorator tools that share the preference.

HierarchyDecorator, ProjectDecorator and AnimationDecorator share custom swatches and the last selected color in `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. HierarchyDecorator and ProjectDecorator also share custom texture GUIDs. Each package works independently. Right-click a custom swatch or icon to remove it from the palette. Applied colors and icons stay in place. Palette edits and the last selected color are saved immediately, outside Unity's Undo history. Undo and Redo affect the color or icon assigned to the folder.

> **Mixed versions**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0 and AnimationDecorator 1.0.0 record the entire palette in Undo. Undoing one of those older steps can also remove swatches or icons added afterward by an updated tool. For predictable Undo behavior, update all installed tools that share the palette before editing it.

Display preferences are saved in `UserSettings/UnityDecorator/ProjectDecorator.Settings.asset`. Folder bookmarks, colors and icons are saved separately in `UserSettings/UnityDecorator/ProjectDecorator.Data.asset`. Restoring preferences leaves personal data intact. No scene, prefab or runtime component is added. Unity's usual `UserSettings` Git exclusion keeps this data personal. Uninstalling the package does not delete these files.

Saved colors tint the native folder icon in content views and the background in the tree; saved icons appear as corner badges. Existing colors default to own-folder mode.

</details>

<details><summary>Developer validation in a disposable project</summary>

`Tests~/Editor/ProjectDecoratorSmokeProbe.cs` is a disposable-project validation entrypoint. Copy it into the disposable project's `Assets/Editor` and run `ProjectDecoratorValidation.SmokeProbe.Run` with `-executeMethod`. It checks folder-only GUID bookmarks, file rejection, duplicate prevention, reordering, independent color/icon reset, persistence, move tracking and subasset exclusion. It restores existing settings and removes only its own generated assets. It returns normally. A combined validation driver can call it without terminating Unity.

`Tests~/Editor/ProjectNavigationProbe.cs` drives native Project windows in a disposable project. Copy it and the smoke probe into `Assets/Editor`, add an empty `ProjectSettings/StyleParity.enabled` marker, and run a graphical Editor with `-executeMethod ProjectNavigationProbe.Run`. It checks drops, sorting, history, search, both layouts, window isolation, automatic badges, label wrapping and keyboard shortcuts. Results and screenshots go to `Logs/ProjectNavigation`. The probe leaves its fixture assets in the disposable project and exits the Editor.

`Tests~/Editor/ProjectDecoratorInputProbe.cs` provides the native Alt-click regression. In a disposable project only, copy it into `Assets/Editor`, create an empty `ProjectSettings/StyleParity.enabled` marker, and launch with `-executeMethod ProjectInputProbe.Run`. It sends real window events across the tree, content list and thumbnails, records `Logs/ProjectInput/final.json`, and exits the test Editor. Fixture assets remain in that disposable project.

`Tests~/Editor/ProjectDecoratorRegionProbe.cs` verifies native region rendering in a marked disposable project with ProjectDecorator installed as a package. Use the same marker, then launch with `-executeMethod ProjectRegionProbe.Run`. It covers nested indentation bands, ordinary row overrides, selected-row color blending, native rename protection, Packages ancestry and narrow-tree clipping. Output is written under `Logs/ProjectRegions` before the test Editor exits.

`Tests~/Editor/ProjectDecoratorSelectionProbe.cs` compares the actual HierarchyDecorator and ProjectDecorator selected-row rendering. Install ProjectDecorator and the redesigned HierarchyDecorator (2.x) in the marked disposable project and run `-executeMethod ProjectSelectionProbe.Run`. Comparisons cover focus and background modes. This optional verification does not add a runtime dependency on HierarchyDecorator.

</details>

## UnityDecorator Suite

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md) (`MIT OR Apache-2.0`). See [NOTICE.md](NOTICE.md) for the scope of the grant.
