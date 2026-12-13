# ProjectDecorator validation

Use a disposable Unity project with ProjectDecorator installed. The probes create temporary assets, simulate user input and can close the test Editor. Keep them outside production projects.

## Running the checks

Copy the required files from `Tests~/Editor` into `Assets/Editor`. Create an empty `ProjectSettings/StyleParity.enabled` marker for the graphical tests. Launch the Editor with the test project path and one `-executeMethod` entry per run.

| Entry point | Mode | Output |
| --- | --- | --- |
| `ProjectDecoratorValidation.SmokeProbe.Run` | Batch with `-quit` | `Logs/ProjectDecoratorSmokeProbe.json` |
| `ProjectNavigationProbe.Run` | Graphical | `Logs/ProjectNavigation/results.txt` |
| `ProjectInputProbe.Run` | Graphical | `Logs/ProjectInput/final.json` |
| `ProjectRegionProbe.Run` | Graphical | `Logs/ProjectRegions/project-regions.json` |
| `ProjectSelectionProbe.Run` | Graphical, both VRCLearn packages | `Logs/ProjectSelection/selection.json` |

The first four checks can run with ProjectDecorator alone. The optional selection check uses [VRCLearn's HierarchyDecorator](https://github.com/VRCLearn/HierarchyDecorator) 2.x as a companion in the same test project. Neither package needs the other to compile. To follow the selection check with the selected-row and rename cases, copy both probes and pass `-verifyRegionContract -selectionOnly`.

## What to verify

- **Bookmarks.** Drop a folder on the toolbar, move it in the project and confirm that the bookmark follows its GUID. Reject files, subassets, scene objects and duplicate bookmarks. Check reordering, removal, narrow layouts and the overflow menu.
- **Navigation.** Exercise back and forward navigation, Unity search and Escape. Verify that navigation in one Project window leaves another window's history intact.
- **Input.** Alt-click a folder in the tree, list and grid. Test the same folder visible in both panes, canceled gestures, double-click navigation and palette placement near desktop edges. A batch run reporting `inputChecksRun=false` needs the graphical input check for this coverage.
- **Colors and icons.** Reset either property independently. Exercise Undo and Redo, nested regions, ordinary row overrides and the Packages tree. Descendant indentation should retain ancestor bands. List and thumbnail decoration should stay inside the icon slot.
- **Selection.** Compare focused and unfocused rows with alternating backgrounds on and off. Check the row body, icon background and ancestor bands. Inspect the native rename field and verify that labels are drawn once.

Use the JSON results and captured windows together. Preserve Console errors and assertions when diagnosing failures. Compare the saved settings before and after each test that restores personal data.
