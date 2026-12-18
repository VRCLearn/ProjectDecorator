# ProjectDecorator

<a href="https://github.com/VRCLearn/UnityDecorator"><img src="https://raw.githubusercontent.com/VRCLearn/ProjectDecorator/main/Packages/com.vrclearn.projectdecorator/Documentation~/UnityDecorator.svg" align="right" width="84" height="60" alt="UnityDecorator"></a>

[![Latest release](https://img.shields.io/github/v/release/VRCLearn/ProjectDecorator?color=6bbae3)](https://github.com/VRCLearn/ProjectDecorator/releases/latest)
![Unity 2022.3 or newer](https://img.shields.io/badge/Unity-2022.3%2B-555555)
[![MIT or Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-555555)](LICENSE.md)
[![Install via VPM](https://img.shields.io/badge/VPM-Install-6bbae3)](https://vrclearn.github.io/ProjectDecorator/)

Enhance the Unity Project window with folder colors, icons, bookmarks, navigation history and tree guides.

## Features

- Assign folder colors and icons in tree, list and grid views.
- Bookmark folders and retrace your navigation with Back and Forward.
- Show folder contents, tree lines and longer names in compact views.

## Requirements

Unity **2022.3 or newer**. ProjectDecorator runs only in the Unity Editor. Install one copy per project.

## Installation

### VPM

Open the [VPM repository](https://vrclearn.github.io/ProjectDecorator/), add it to VCC or ALCOMD3, then install **ProjectDecorator**. To add the repository manually, use `https://vrclearn.github.io/ProjectDecorator/index.json`.

VPM also installs [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 or later.

### Unity Package Manager

In Package Manager, choose **Add package from git URL** and enter the URL below. Append `#` and a [release tag](https://github.com/VRCLearn/ProjectDecorator/releases) to pin a version.

```text
https://github.com/VRCLearn/ProjectDecorator.git?path=/Packages/com.vrclearn.projectdecorator
```

For a local checkout, choose **Add package from disk** and select `Packages/com.vrclearn.projectdecorator/package.json`.

### UnityPackage

Download the `.unitypackage` from the [latest release](https://github.com/VRCLearn/ProjectDecorator/releases/latest) and import it into Unity. The files appear under `Assets/VRCLearn/ProjectDecorator`.

Alternatively copy the `Editor` folder and its `.meta` file into `Assets/VRCLearn/ProjectDecorator`.

**UPM and UnityPackage** do not install VPM dependencies. This tool works independently of the other Decorator packages and VRCIcons.

## Getting Started

Open **Tools → UnityDecorator → ProjectDecorator → Settings** or select **UnityDecorator → ProjectDecorator** in Preferences.

Alt-click a folder to choose a color or icon. Drag it onto the Project toolbar to bookmark it.

## Usage

### Folder decorations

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

### Folder bookmarks and navigation

The Project toolbar shows back and forward arrows on the left and folder bookmarks on the right. Each Project window has its own browsing history. Unity's built-in Favorites tree stays available.

- Drag one or more folders onto the toolbar or choose **Assets → ProjectDecorator → Bookmark Folder**. Files, scene objects and duplicates are ignored.
- Click a bookmark to browse a folder. In the one-column tree this reveals and expands the folder. Drag a bookmark along the toolbar to reorder it. Release outside the strip to cancel.
- Right-click a bookmark to open or decorate the folder, move the bookmark to the front or remove it. Undo and Redo cover adding, reordering and removing bookmarks. Middle-click removes the bookmark without changing the folder. Missing folders remain removable. Bookmarks follow folder moves and renames by GUID.
- Use **»** in narrow windows to search bookmarks by path or name. The **+** opens Unity's Create menu. The magnifier and **Ctrl/Cmd+F** reveal Unity's full search and filter controls. Clear the search and leave the field to return to navigation.
- Use **General → Show Navigation Bar** in the plugin settings to toggle the toolbar. Navigation history lasts for the current window session.

### Optional Project view tools

The following settings start disabled.

- **Visual → Automatic Folder Icons** uses the most common main asset type directly inside each folder. A manually chosen icon takes priority in the tree, content area and bookmarks.
- **Visual → Show Content Types** places up to three common type icons at the right of a tree row when space permits. Hover for the type and count. Folder contents are scanned in small batches and cached until the project changes.
- **Visual → Two-Line Grid Names** wraps long main asset names in the thumbnail grid. Names that exceed both lines end with an ellipsis. Rename fields keep Unity's own presentation.
- **Visual → Hierarchy Lines** connects children to their parent with solid lines. Dashed guides show which ancestors have more siblings below. Turn off **Dashed Ancestor Lines** to make all guides solid. Adjust color and opacity or hide horizontal lines independently.
- **General → Enable Folder Shortcuts** enables **E** to expand or collapse the selected tree folder, **Shift+E** to isolate that branch and **Ctrl/Cmd+Shift+E** to collapse folder branches. These shortcuts only act in the focused Project window outside text editing and search.

## Preferences and Data

The General tab controls bookmarks and shortcuts. The Visual tab controls folder artwork, grid labels and tree lines. Use the header to open the repository. Restoring defaults keeps saved decorations, custom colors and bookmarks.

Select the **UnityDecorator** parent in Preferences to set the shared language, see installed versions, open a tool’s settings or visit VRCLearn on GitHub. The language selector has **Auto**, **English**, **日本語**, **한국어**, **繁體中文** and **简体中文**. Auto follows the operating system, using English when its language is not supported. The selection applies to all installed UnityDecorator tools that share the preference.

HierarchyDecorator, ProjectDecorator and AnimationDecorator share custom swatches and the last selected color in `UserSettings/UnityDecorator/UnityDecorator.Palette.json`. HierarchyDecorator and ProjectDecorator also share custom texture GUIDs. Each package works independently. Right-click a custom swatch or icon to remove it from the palette. Applied colors and icons stay in place. Palette edits and the last selected color are saved immediately, outside Unity's Undo history. Undo and Redo affect the color or icon assigned to the folder.

> **Mixed versions**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0 and AnimationDecorator 1.0.0 record the entire palette in Undo. Undoing one of those older steps can also remove swatches or icons added afterward by an updated tool. For predictable Undo behavior, update all installed tools that share the palette before editing it.

Display preferences are saved in `UserSettings/UnityDecorator/ProjectDecorator.Settings.asset`. Folder bookmarks, colors and icons are saved separately in `UserSettings/UnityDecorator/ProjectDecorator.Data.asset`. Restoring preferences leaves personal data intact. No scene, prefab or runtime component is added. Unity's usual `UserSettings` Git exclusion keeps this data personal. Uninstalling the package does not delete these files.

Saved colors tint the native folder icon in content views and the background in the tree; saved icons appear as corner badges. Existing colors default to own-folder mode.

<details>
<summary>Developer validation in a disposable project</summary>

`Tests~/Editor/ProjectDecoratorSmokeProbe.cs` is a disposable-project validation entrypoint. Copy it into the disposable project's `Assets/Editor` and run `ProjectDecoratorValidation.SmokeProbe.Run` with `-executeMethod`. It checks folder-only GUID bookmarks, file rejection, duplicate prevention, reordering, independent color/icon reset, persistence, move tracking and subasset exclusion. It restores existing settings and removes only its own generated assets. It returns normally. A combined validation driver can call it without terminating Unity.

`Tests~/Editor/ProjectNavigationProbe.cs` drives native Project windows in a disposable project. Copy it and the smoke probe into `Assets/Editor`, add an empty `ProjectSettings/StyleParity.enabled` marker, and run a graphical Editor with `-executeMethod ProjectNavigationProbe.Run`. It checks drops, sorting, history, search, both layouts, window isolation, automatic badges, label wrapping and keyboard shortcuts. Results and screenshots go to `Logs/ProjectNavigation`. The probe leaves its fixture assets in the disposable project and exits the Editor.

`Tests~/Editor/ProjectDecoratorInputProbe.cs` provides the native Alt-click regression. In a disposable project only, copy it into `Assets/Editor`, create an empty `ProjectSettings/StyleParity.enabled` marker, and launch with `-executeMethod ProjectInputProbe.Run`. It sends real window events across the tree, content list and thumbnails, records `Logs/ProjectInput/final.json`, and exits the test Editor. Fixture assets remain in that disposable project.

`Tests~/Editor/ProjectDecoratorRegionProbe.cs` verifies native region rendering in a marked disposable project with ProjectDecorator installed as a package. Use the same marker, then launch with `-executeMethod ProjectRegionProbe.Run`. It covers nested indentation bands, ordinary row overrides, selected-row color blending, native rename protection, Packages ancestry and narrow-tree clipping. Output is written under `Logs/ProjectRegions` before the test Editor exits.

`Tests~/Editor/ProjectDecoratorSelectionProbe.cs` compares the actual HierarchyDecorator and ProjectDecorator selected-row rendering. Install ProjectDecorator and the redesigned HierarchyDecorator (2.x) in the marked disposable project and run `-executeMethod ProjectSelectionProbe.Run`. Comparisons cover focus and background modes. This optional verification does not add a runtime dependency on HierarchyDecorator.

</details>

## UnityDecorator Suite

| Package | Purpose |
| --- | --- |
| [UnityDecorator](https://github.com/VRCLearn/UnityDecorator) | Suite installation, shared preferences and Scene view MSAA |
| [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) | Animator layers, state labels and node colors |
| [HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) | Hierarchy controls, bookmarks and tree guides |
| [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) | Component tools, bookmarks and Play Mode edits |
| **[ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator)** | Folder colors, icons and navigation |

[VRCIcons](https://github.com/VRCLearn/VRCIcons) is a companion icon library for VRChat and Modular Avatar.

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md). See [LICENSE.md](LICENSE.md) for the license declaration and [NOTICE.md](NOTICE.md) for the scope of the grant.
