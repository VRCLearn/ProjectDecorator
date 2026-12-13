# ProjectDecorator

Lightweight Unity Project window enhancements by VRCLearn. ProjectDecorator uses the same palette, artwork, settings layout and language choices as HierarchyDecorator, and installs independently alongside it and InspectorDecorator.

## Requirements and installation

Unity **2022.3 or newer**.

- **VPM (VCC / ALCOMD):** Open the [installation page](https://vrclearn.github.io/ProjectDecorator/), add the repository, and install **ProjectDecorator**. The repository URL is `https://vrclearn.github.io/ProjectDecorator/index.json`.
- **UPM:** In Package Manager, choose **Add package from git URL** and enter the following URL. Append `#0.2.0` to pin the published version.
- **UnityPackage:** Import the `.unitypackage` from [Releases](https://github.com/VRCLearn/ProjectDecorator/releases). It installs under `Assets/VRCLearn/ProjectDecorator`.

```
https://github.com/VRCLearn/ProjectDecorator.git
```

Alternatively copy the `Editor` folder and its `.meta` file into `Assets/VRCLearn/ProjectDecorator`. Install only one copy per project. This is an Editor-only tool with no external package or game-specific SDK dependency.

## Folder decorations

- **Alt-click a folder's row or thumbnail** to open the palette beside the clicked folder at the pointer position, constrained to the screen bounds. Selection stays unchanged; ordinary folder clicks, double-clicks and dragging retain Unity's native behavior.
- **Folder Color** uses HierarchyDecorator's eight swatches. In the content list, thumbnails and bookmarks, it tints the native folder icon. Only the Project tree paints row backgrounds. Hover over a swatch to preview; click to apply and close the palette.
- **Folder Icon** uses the same grouped icon tiles. In every view, including the Project tree, the chosen icon is a small badge at the bottom-right of the native folder icon. The folder silhouette stays visible.
- The first tile in each group resets its color or icon independently. Undo/Redo restores each change and its saved personal settings.
- The **+** beside Folder Color opens Unity's color picker. Closing it registers a custom swatch; then click the swatch to apply it. Right-click a custom swatch to remove it, with confirmation before clearing matching folder rows.
- The **+** beside Folder Icon opens Unity's texture picker. Choosing a project texture applies it and closes the palette. Cancelling returns to the palette. Escape and clicking outside dismiss it.
- **Hold Alt while choosing a color** to color the folder's tree region. The tree shows a softer background on descendants; the nearest colored region wins, and an explicit color on a child overrides its own row. Ancestor regions remain continuous through the indentation; nested regions retain the outer region bands. Region inheritance does not color other content tiles or bookmarks. A normal color choice switches that folder back to its own-color mode.
- **Selection** follows HierarchyDecorator: selected tree rows retain their own color and ancestor region bands. Normal mode blends these colors over the active/inactive native selection background; alternating-background mode uses its alternating base and adds the same final selection/hover highlight as HierarchyDecorator. Rename fields keep Unity's native drawing.
- Optional alternating backgrounds apply to tree rows only. Folder icon color and corner badges also appear in bookmarks.

Changes are personal. No folder names, importers or resource `.meta` files are modified. Folder regions are stored on their root folder and follow the current subtree without copying decorations into children.

## Folder bookmarks and navigation

The Project toolbar shows back and forward arrows on the left and folder bookmarks on the right. Each Project window has its own browsing history. Unity's built-in Favorites tree stays available.

- Drag one or more folders onto the toolbar or choose **Assets > ProjectDecorator > Bookmark Folder**. Files, scene objects and duplicates are ignored.
- Click a bookmark to browse a folder. In the one-column tree this reveals and expands the folder. Drag a bookmark along the toolbar to reorder it. Release outside the strip to cancel.
- Right-click a bookmark to open, decorate or remove it. Middle-click removes the bookmark without changing the folder. Missing folders remain removable. Bookmarks follow folder moves and renames by GUID.
- Use **»** in narrow windows to search bookmarks by path or name. The **+** opens Unity's Create menu. The magnifier and **Ctrl/Cmd+F** reveal Unity's full search and filter controls. Clear the search and leave the field to return to navigation.
- Use **General > Show Navigation Bar** in the plugin settings to toggle the toolbar. Navigation history lasts for the current window session.

## Optional Project view tools

The following settings start disabled.

- **Visual > Automatic Folder Icons** uses the most common main asset type directly inside each folder. A manually chosen icon takes priority in the tree, content area and bookmarks.
- **Visual > Show Content Types** places up to three common type icons at the right of a tree row when space permits. Hover for the type and count. Folder contents are scanned in small batches and cached until the project changes.
- **Visual > Two-Line Grid Names** wraps long main asset names in the thumbnail grid. Names that exceed both lines end with an ellipsis. Rename fields keep Unity's own presentation.
- **Visual > Hierarchy Lines** connects children to their parent with solid lines. Dashed guides show which ancestors have more siblings below. Choose solid, dashed or dotted styles independently for direct branches and ancestor lines, adjust the color and opacity, or hide horizontal lines.
- **General > Enable Folder Shortcuts** enables **E** to expand or collapse the selected tree folder, **Shift+E** to isolate that branch and **Ctrl/Cmd+Shift+E** to collapse folder branches. These shortcuts only act in the focused Project window outside text editing and search.

## Settings and data

Open **Tools > UnityDecorator > ProjectDecorator > Settings** or **Preferences > ProjectDecorator**. The page follows HierarchyDecorator's General/Visual tabs, section styling, GitHub link and Restore controls. Restoring defaults keeps saved decorations, custom colors and bookmarks.

The language selector has **Auto**, **English**, **日本語**, **한국어**, **繁體中文** and **简体中文**. Auto follows the operating system, using English when its language is not supported. The preference is independent from the other decorators.

Settings and bookmarks stay in **`UserSettings/ProjectDecorator.asset`**, separately for each Unity project and user checkout. No scene, prefab or runtime component is added. Unity's usual `UserSettings` Git exclusion keeps this data personal. Uninstalling the package does not delete this file.

Saved colors tint the native folder icon in content views and the background in the tree; saved icons appear as corner badges. Existing colors default to own-folder mode. Earlier saved colors remain available as custom palette swatches.

## Validation

`Tests~/Editor/ProjectDecoratorSmokeProbe.cs` is a disposable-project validation entrypoint. Copy it into the disposable project's `Assets/Editor` and run `ProjectDecoratorValidation.SmokeProbe.Run` with `-executeMethod`. It checks folder-only GUID bookmarks, file rejection, duplicate prevention, reordering, independent color/icon reset, persistence, move tracking and subasset exclusion. It restores existing settings and removes only its own generated assets. It returns normally; a combined validation driver can call it without terminating Unity.

`Tests~/Editor/ProjectNavigationProbe.cs` drives native Project windows in a disposable project. Copy it and the smoke probe into `Assets/Editor`, add an empty `ProjectSettings/StyleParity.enabled` marker, and run a graphical Editor with `-executeMethod ProjectNavigationProbe.Run`. It checks drops, sorting, history, search, both layouts, window isolation, automatic badges, label wrapping and keyboard shortcuts. Results and screenshots go to `Logs/ProjectNavigation`. The probe leaves its fixture assets in the disposable project and exits the Editor.

`Tests~/Editor/ProjectDecoratorInputProbe.cs` provides the native Alt-click regression. In a disposable project only, copy it into `Assets/Editor`, create an empty `ProjectSettings/StyleParity.enabled` marker, and launch with `-executeMethod ProjectInputProbe.Run`. It sends real window events across the tree, content list and thumbnails, records `Logs/ProjectInput/final.json`, and exits the test Editor. Fixture assets remain in that disposable project.

`Tests~/Editor/ProjectDecoratorRegionProbe.cs` verifies native region rendering in a marked disposable project with ProjectDecorator installed as a package. Use the same marker, then launch with `-executeMethod ProjectRegionProbe.Run`. It covers nested indentation bands, ordinary row overrides, selected-row color blending, native rename protection, Packages ancestry and narrow-tree clipping; output is written under `Logs/ProjectRegions` before the test Editor exits.

`Tests~/Editor/ProjectDecoratorSelectionProbe.cs` compares the actual HierarchyDecorator and ProjectDecorator selected-row rendering. Install both packages in the marked disposable project and run `-executeMethod ProjectSelectionProbe.Run`; comparisons cover focus and background modes. This optional verification does not add a runtime dependency on HierarchyDecorator.

## License and credits

ProjectDecorator is available under **MIT OR Apache-2.0**, at your option. See [LICENSE.md](LICENSE.md), [LICENSE-MIT.md](LICENSE-MIT.md) and [LICENSE-APACHE.md](LICENSE-APACHE.md). This choice covers VRCLearn's contributions. The settings style definitions in `Editor/ProjectDecoratorStyle.cs` and the settings header and tab layout in `Editor/ProjectDecoratorPreferences.cs` are adapted from [WooshiiDev/HierarchyDecorator](https://github.com/WooshiiDev/HierarchyDecorator), Copyright (c) 2020 - 2024 Damian Slocombe (Wooshii). Those portions retain their MIT terms and notices under either choice; see [NOTICE.md](NOTICE.md). Unity-provided icons remain Unity editor resources.
