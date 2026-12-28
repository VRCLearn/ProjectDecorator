# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.3.1] - 2026-12-28

### Changed

- Include EditorIcons 1.0.0 and require VRCIcons 1.3.0 or later for VPM installs.

## [1.3.0] - 2026-12-17

### Added

- Move a folder bookmark to the front of the toolbar from its context menu.

### Changed

- Save shared swatches, custom icons and the last selected color outside Unity’s Undo history. Undo and Redo still apply to colors and icons assigned to folders. When mixing versions, undoing a palette edit recorded by a previous release can still restore the entire palette.
- Match HierarchyDecorator tree guides with solid branches and one **Dashed Ancestor Lines** toggle. Previous line style choices are replaced by the new default.
- Clarify personal folder decorations and bookmark controls in preferences.

### Fixed

- Cancel Alt-drag gestures without opening the palette when the pointer returns to the original folder.
- Refresh titles, versions, tabs and shortcut labels when switching editor themes.
- Cancel a bookmark press with Escape even before dragging. Middle-click a bookmark in the overflow list to remove it without affecting its target.
- Undo folder colors and icons independently after an additive scene closes, keeping later decorations intact.
- Undo only the affected bookmarks after closing an additive scene, preserving unrelated entries added later.
- Protect the shared palette against corrupt files, external changes and interrupted writes. Keep editing in memory and warn once if it cannot be saved.
- Undo and redo preference changes and resets independently of other edits. Restored preferences are saved to disk.
- Adding, moving, or removing folder bookmarks now has its own Undo step. Undo and Redo keep unrelated colors and icons intact.

## [1.2.0] - 2026-12-16

### Added

- Show localized keyboard shortcut badges in ProjectDecorator preferences.

### Changed

- Use UnityDecorator to host the shared preferences page when installed.
- Keep the ProjectDecorator commands in a consistent order near the end of the Tools menu.

## [1.1.0] - 2026-12-16

### Added

- Choose whether to display folder names alongside bookmark icons.

### Changed

- Use the same folder icon rendering for bookmarks and the Project window.

### Fixed

- Align tree colors and ancestor bands with the foldout controls.
- Apply folder colors using Unity's native alpha masks and preserve corner badges.

## [1.0.0] - 2026-12-15

### Changed

- Declare VRCIcons 1.0.0 or later as a VPM dependency. UPM installation remains independent.
- Keep folder decorations visible during renaming and reserve space for content icons using the original folder name. The icons stay clear of the vertical scrollbar.
- Open the color and icon palette beside the active pane or grid tile.
- Add localized VPM descriptions in Simplified Chinese, Traditional Chinese, Japanese and Korean.
- Share custom colors, the last picker color and project icons between HierarchyDecorator and ProjectDecorator. Removing a palette entry keeps existing decorations.
- Add a shared UnityDecorator home page in Preferences for language selection, installed versions, per-package update checks, settings shortcuts and the VRCLearn GitHub link.
- Store preferences separately from folder bookmarks, icons and colors under `UserSettings/UnityDecorator/`.
- Share the language preference with other UnityDecorator tools. The initial selection is Auto.
- Find settings, language selection and the restore command under **Tools → UnityDecorator → ProjectDecorator**. The menu keeps a consistent position alongside the other decorators.
- Use the new General and Visual tabs to control navigation, folder decorations and tree guides. The page adapts to narrow Preferences windows.
- Follow deep folder trees with solid branches, dashed ancestor lines and pixel-aligned strokes. Set independent line styles, adjust opacity or hide horizontal connectors. Branches stop at their last child and leave the foldout clear.
- Keep Unity's active and inactive selections visible under alternating backgrounds.
- The new settings panel and styles are available under the package's **MIT OR Apache-2.0** license choice.

## [0.2.0] - 2026-12-13

### Upgrade notes

The Project toolbar replaces the separate ProjectDecorator Favorites window and row stars. Bookmarks now accept folders only. Previous favorites are not imported. Drag your folders onto the toolbar to add them again. Personal folder decorations and Unity's built-in Favorites are unaffected.

### Added

- Browse back and forward independently in each Project window.
- Drag folders to add or reorder bookmarks, middle-click to remove them and search by name or path in the overflow menu.
- Enable automatic folder icons, content type indicators, two-line thumbnail names, hierarchy lines and folder shortcuts in the ProjectDecorator settings.

## [0.1.1] - 2026-12-04

### Fixed

- Refresh the favorite star when the pointer moves between items, over empty space or out of the Project window in tree, list and thumbnail views.

## [0.1.0] - 2026-11-27

### Added

- Alt-click folder palettes in the Project tree, content list and thumbnails.
- Native folder icon colors, corner badges, tree row colors and inherited tree regions.
- Selection highlighting and optional alternating tree row backgrounds.
- Personal asset and folder favorites with search, drag and drop, ordering and scene-opening save prompts.
- General and Visual preferences with automatic language selection and five supported languages.
- Independent Editor-only installation through UPM, VPM or UnityPackage, with personal UserSettings storage.
- Official-template VPM installation website, verified package index and automated release workflows.

[Unreleased]: https://github.com/VRCLearn/ProjectDecorator/compare/1.3.0...HEAD
[1.3.0]: https://github.com/VRCLearn/ProjectDecorator/compare/1.2.0...1.3.0
[1.2.0]: https://github.com/VRCLearn/ProjectDecorator/compare/1.1.0...1.2.0
[1.1.0]: https://github.com/VRCLearn/ProjectDecorator/compare/1.0.0...1.1.0
[1.0.0]: https://github.com/VRCLearn/ProjectDecorator/compare/0.2.0...1.0.0
[0.2.0]: https://github.com/VRCLearn/ProjectDecorator/compare/0.1.1...0.2.0
[0.1.1]: https://github.com/VRCLearn/ProjectDecorator/compare/0.1.0...0.1.1
[0.1.0]: https://github.com/VRCLearn/ProjectDecorator/releases/tag/0.1.0
