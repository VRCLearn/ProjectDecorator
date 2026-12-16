using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ProjectDecoratorValidation
{
    public static class SmokeProbe
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static Type settingsType;
        private static Object settings;
        private static int checks;
        private static bool inputChecksRun;

        private static void CheckPreferenceReset()
        {
            const string file = "UserSettings/UnityDecorator/ProjectDecorator.Settings.asset";
            var type = Type.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecoratorSettings, VRCLearn.ProjectDecorator.Editor", true);
            var prefs = (UnityEngine.Object)type.GetProperty("instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy).GetValue(null);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            string original = EditorJsonUtility.ToJson(prefs);
            try
            {
                using (var serialized = new SerializedObject(prefs))
                {
                    serialized.FindProperty("navigationEnabled").boolValue = false;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }
                type.GetMethod("Persist", flags).Invoke(prefs, null);
                string custom = File.ReadAllText(file);
                type.GetMethod("RestoreDefaults", flags).Invoke(prefs, null);
                Undo.FlushUndoRecordObjects();
                string reset = File.ReadAllText(file);
                Require(custom != reset, "Restore preferences changes navigation");
                Undo.PerformUndo();
                Require(File.ReadAllText(file) == custom, "Undo preferences reset persists to disk");
                Undo.PerformRedo();
                Require(File.ReadAllText(file) == reset, "Redo preferences reset persists to disk");
            }
            finally
            {
                Undo.ClearUndo(prefs);
                EditorJsonUtility.FromJsonOverwrite(original, prefs);
                type.GetMethod("Persist", flags).Invoke(prefs, null);
            }
        }

        public static void Run()
        {
            settingsType = Type.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecoratorData, VRCLearn.ProjectDecorator.Editor", true);
            settings = (Object)settingsType.GetProperty("instance", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy).GetValue(null);
            string originalJson = EditorJsonUtility.ToJson(settings);
            string folderName = "__ProjectDecoratorSmoke_" + Guid.NewGuid().ToString("N");
            string folderPath = "Assets/" + folderName;
            GameObject sceneObject = null;
            checks = 0;
            inputChecksRun = false;
            try
            {
                CheckPreferenceReset();
                settingsType.GetField("folderBookmarks", InstanceFlags).SetValue(settings, new List<string>());
                settingsType.GetField("decorations", InstanceFlags).SetValue(settings, Activator.CreateInstance(settingsType.GetField("decorations", InstanceFlags).FieldType));
                settingsType.GetField("lookup", InstanceFlags).SetValue(settings, null);
                string folderGuid = AssetDatabase.CreateFolder("Assets", folderName);
                var texture = new Texture2D(2, 2) { name = "Test Texture" };
                AssetDatabase.CreateAsset(texture, folderPath + "/Texture.asset");
                string assetGuid = AssetDatabase.AssetPathToGUID(folderPath + "/Texture.asset");
                string childGuid = AssetDatabase.CreateFolder(folderPath, "Child");
                Require((bool)Call("InsertBookmarks", new[] {folderGuid, childGuid, folderGuid}, 0), "Folders can be bookmarked");
                Require(Bookmarks().Count == 2 && Bookmarks()[0] == folderGuid, "Batch preserves order and rejects duplicates");
                Require(!(bool)Call("InsertBookmarks", new[] {assetGuid, string.Empty, Guid.NewGuid().ToString("N"), folderGuid}, 0), "Files, invalid GUIDs and duplicates rejected");
                Call("MoveBookmark", childGuid, 0);
                Require(Bookmarks()[0] == childGuid && Bookmarks()[1] == folderGuid, "Reorder to start");
                Call("MoveBookmark", childGuid, -1);
                Require(Bookmarks()[0] == childGuid, "Ordering boundary is safe");
                Call("MoveBookmark", childGuid, 2);
                Require(Bookmarks()[1] == childGuid, "Reorder to end");
                Call("SetColor", folderGuid, (Color?)Color.cyan);
                Call("SetIcon", folderGuid, "builtin:Favorite");
                Call("SetColor", folderGuid, null);
                object decoration = Call("GetDecoration", folderGuid);
                Require(!(bool)decoration.GetType().GetField("hasColor").GetValue(decoration), "Color reset independent");
                Require((string)decoration.GetType().GetField("icon").GetValue(decoration) == "builtin:Favorite", "Icon retained after color reset");
                Call("SetColor", folderGuid, (Color?)Color.green);
                Call("SetIcon", folderGuid, string.Empty);
                decoration = Call("GetDecoration", folderGuid);
                Require((bool)decoration.GetType().GetField("hasColor").GetValue(decoration), "Color retained after icon reset");
                Call("SetColor", folderGuid, null);
                Require(Call("GetDecoration", folderGuid) == null, "Empty decoration pruned");
                CheckBookmarkHistory(folderGuid, childGuid);
                CheckUserDecorationUndo(folderGuid, texture, assetGuid);
                CheckRegionUndo(folderGuid);
                CheckFolderInput(folderGuid);
                Require(File.Exists("UserSettings/UnityDecorator/ProjectDecorator.Data.asset"), "Settings file created");
                Require(File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset").Contains(childGuid), "Folder GUID serialized to personal settings");
                string movedPath = folderPath + "/Moved";
                Require(string.IsNullOrEmpty(AssetDatabase.MoveAsset(folderPath + "/Child", movedPath)), "Fixture rename succeeds");
                Require(AssetDatabase.GUIDToAssetPath(childGuid) == movedPath && Bookmarks()[1] == childGuid, "Bookmark follows folder rename");
                object[] arguments = { texture, null };
                var resolveFolder = settingsType.GetMethod("TryGetFolderGuid", BindingFlags.Static | BindingFlags.NonPublic);
                Require(!(bool)resolveFolder.Invoke(null, arguments), "Drag rejects individual files");
                arguments = new object[] { AssetDatabase.LoadMainAssetAtPath(movedPath), null };
                Require((bool)resolveFolder.Invoke(null, arguments) && (string)arguments[1] == childGuid, "Drag accepts folder");
                Type decoratorType = Type.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecorator, VRCLearn.ProjectDecorator.Editor", true);
                MethodInfo resolveItem = decoratorType.GetMethod("TryGetItemGuid", BindingFlags.Static | BindingFlags.NonPublic);
                arguments = new object[] { texture.GetInstanceID(), null };
                Require((bool)resolveItem.Invoke(null, arguments) && (string)arguments[1] == assetGuid, "Project callback accepts actual main asset instance");
                Object folder = AssetDatabase.LoadMainAssetAtPath(folderPath);
                arguments = new object[] { folder.GetInstanceID(), null };
                Require((bool)resolveItem.Invoke(null, arguments) && (string)arguments[1] == folderGuid, "Project callback accepts actual folder instance");
                sceneObject = new GameObject("Unsupported scene object");
                arguments = new object[] { sceneObject, null };
                Require(!(bool)settingsType.GetMethod("TryGetFolderGuid", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, arguments), "Drag rejects scene object");
                var embedded = new Texture2D(1, 1) { name = "Embedded" };
                AssetDatabase.AddObjectToAsset(embedded, texture);
                AssetDatabase.SaveAssets();
                arguments = new object[] { embedded, null };
                Require(!(bool)settingsType.GetMethod("TryGetFolderGuid", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, arguments), "Drag rejects embedded subasset");
                arguments = new object[] { embedded.GetInstanceID(), null };
                Require(!(bool)resolveItem.Invoke(null, arguments), "Project callback rejects subasset instance sharing parent GUID");
                int bookmarkCount = Bookmarks().Count;
                decoratorType.GetMethod("DrawItem", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null,
                    new object[] { embedded.GetInstanceID(), new Rect(0f, 0f, 200f, 16f) });
                Require(Bookmarks().Count == bookmarkCount, "Subasset row returns before GUI handling");
                AssetDatabase.DeleteAsset(movedPath);
                Require(Bookmarks()[1] == childGuid, "Missing folder remains removable");
                Call("RemoveBookmark", childGuid);
                Require(Bookmarks().Count == 1 && Bookmarks()[0] == folderGuid, "Missing bookmark removed");
                Directory.CreateDirectory("Logs");
                File.WriteAllText("Logs/ProjectDecoratorSmokeProbe.json", "{\"passed\":true,\"checks\":" + checks + ",\"inputChecksRun\":" + (inputChecksRun ? "true" : "false") + "}");
                Debug.Log("ProjectDecorator smoke probe passed: " + checks + " checks.");
            }
            finally
            {
                if (sceneObject != null)
                    Object.DestroyImmediate(sceneObject);
                if (AssetDatabase.IsValidFolder(folderPath))
                    AssetDatabase.DeleteAsset(folderPath);
                EditorJsonUtility.FromJsonOverwrite(originalJson, settings);
                settingsType.GetField("lookup", InstanceFlags).SetValue(settings, null);
                Call("Persist");
            }
        }

        private static void CheckBookmarkHistory(string folderGuid, string childGuid)
        {
            const string file = "UserSettings/UnityDecorator/ProjectDecorator.Data.asset";
            Type shared = Type.GetType("VRCLearn.ProjectDecorator.Editor.SharedPalette, VRCLearn.ProjectDecorator.Editor", true);
            Color Last() => (Color)shared.GetProperty("LastColor", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            string Snapshot() => EditorJsonUtility.ToJson(settings) + "\n" + File.ReadAllText(file) + Last();
            Call("RemoveBookmark", childGuid);
            string initial = Snapshot();
            Type palette = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup, VRCLearn.ProjectDecorator.Editor", true);
            Color tint = new Color32(103, 151, 233, 255);
            PaletteCall(palette, "ApplyColor", folderGuid, tint);
            string colored = Snapshot();
            Require(Last() == tint, "Remember tint before bookmarking");
            Call("InsertBookmarks", new[] { childGuid, childGuid }, 1);
            string added = Snapshot();
            Call("MoveBookmark", childGuid, 0);
            string moved = Snapshot();
            Call("RemoveBookmark", childGuid);
            string removed = Snapshot();
            Require(initial != colored && added != colored && moved != added && moved != removed, "Each bookmark edit changes the fixture");
            Call("RemoveBookmark", childGuid);
            Call("MoveBookmark", folderGuid, 1);
            Call("InsertBookmarks", new[] { folderGuid }, 0);
            foreach (var state in new[] { moved, added, colored, initial })
            {
                Undo.PerformUndo();
                Require(Snapshot() == state, "One undo restores just one edit in memory and on disk");
            }
            foreach (var state in new[] { colored, added, moved, removed })
            {
                Undo.PerformRedo();
                Require(Snapshot() == state && HasColor(folderGuid, tint), "Redo keeps unrelated tint and restores bookmark order");
            }
            for (int i = 0; i < 4; i++) Undo.PerformUndo();
            Undo.PerformUndo();
            Require(Bookmarks().Count == 2 && Bookmarks()[1] == childGuid, "Restore the fixture's original two bookmarks");
            if (Application.isBatchMode)
                CheckClosedSceneUndo(folderGuid, childGuid, file);
            ClearDataUndo();
        }

        private static void ClearDataUndo()
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy;
            foreach (string typeName in new[] { "BookmarkUndo", "DecorationUndo" })
            {
                var type = settingsType.GetNestedType(typeName, BindingFlags.NonPublic);
                Undo.ClearUndo((Object)type.GetProperty("instance", flags).GetValue(null));
            }
        }

        private static void CheckClosedSceneUndo(string folderGuid, string childGuid, string file)
        {
            // Unity requires a saved main scene before it will open an additive scene.
            string path = AssetDatabase.GUIDToAssetPath(folderGuid);
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            bool untitled = string.IsNullOrEmpty(active.path);
            if (untitled)
                Require(!active.isDirty && EditorSceneManager.SaveScene(active, path + "/Bookmarks.unity"),
                    "Save the clean batch scene inside the fixture");
            try
            {
                string later = AssetDatabase.CreateFolder(path, "Later");
                var palette = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup, VRCLearn.ProjectDecorator.Editor", true);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path + "/Texture.asset");
                string icon = AssetDatabase.AssetPathToGUID(path + "/Texture.asset");
                var shared = Type.GetType("VRCLearn.ProjectDecorator.Editor.SharedPalette, VRCLearn.ProjectDecorator.Editor", true);
                var icons = (List<string>)shared.GetProperty("Icons", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
                string laterPath = path + "/Later/Other.asset";
                Require(AssetDatabase.CopyAsset(path + "/Texture.asset", laterPath), "Create later palette texture");
                string laterIcon = AssetDatabase.AssetPathToGUID(laterPath);
                PaletteCall(shared, "AddIcon", icon, "Earlier icon");
                Color tint = new Color32(103, 151, 233, 255);
                PaletteCall(palette, "ApplyColor", folderGuid, tint);
                PaletteCall(palette, "ApplyIcon", childGuid, texture);
                Call("MoveBookmark", childGuid, 0);
                var extra = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                try
                {
                    Call("InsertBookmarks", new[] { later }, 0);
                    PaletteCall(palette, "ApplyIcon", folderGuid, texture);
                    PaletteCall(palette, "ApplyColorRegion", childGuid, tint, true);
                    PaletteCall(palette, "ApplyColor", later, tint);
                    PaletteCall(shared, "AddIcon", laterIcon, "Later icon");
                }
                finally
                {
                    EditorSceneManager.CloseScene(extra, true);
                }
                Undo.PerformUndo();
                Require(Bookmarks().Count == 3 && Bookmarks()[0] == later && Bookmarks()[1] == folderGuid &&
                    File.ReadAllText(file).Contains(later), "Undo an older move keeps a folder added in another scene");
                Undo.PerformUndo();
                Require(IconKey(childGuid) == "" && IsRegion(childGuid) && HasColor(childGuid, tint),
                    "Undo icon retains a later region on the same folder");
                Undo.PerformUndo();
                Require(!HasColor(folderGuid, tint) && IconKey(folderGuid) == icon && HasColor(later, tint) &&
                    File.ReadAllText(file).Contains(icon), "Undo color retains later icon and a separate folder tint");
                Undo.PerformUndo();
                Require(!icons.Contains(icon) && icons.Contains(laterIcon), "Undo palette addition keeps the later texture");
                Undo.PerformRedo();
                Require(icons.Contains(icon) && icons.Contains(laterIcon), "Redo earlier texture without replacing the later texture");
                Undo.PerformRedo();
                Undo.PerformRedo();
                Require(HasColor(folderGuid, tint) && IconKey(folderGuid) == icon && IsRegion(childGuid) &&
                    IconKey(childGuid) == icon && HasColor(later, tint), "Redo older decorations without losing later edits");
                Undo.PerformRedo();
                Require(Bookmarks().Count == 3 && Bookmarks()[0] == later && Bookmarks()[1] == childGuid,
                    "Redo an older move keeps the later folder in place");
                PaletteCall(shared, "RemoveIcon", icons.IndexOf(icon));
                PaletteCall(shared, "RemoveIcon", icons.IndexOf(laterIcon));
                foreach (string guid in new[] { folderGuid, childGuid, later })
                {
                    Call("SetColor", guid, null);
                    Call("SetIcon", guid, string.Empty);
                }
                Call("RemoveBookmark", later);
                Call("MoveBookmark", childGuid, 2);
            }
            finally
            {
                if (untitled)
                    EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        private static void CheckUserDecorationUndo(string folderGuid, Texture2D texture, string textureGuid)
        {
            Type palette = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup, VRCLearn.ProjectDecorator.Editor", true);
            Color color = new Color32(103, 151, 233, 255);
            Call("Persist");
            string beforeJson = EditorJsonUtility.ToJson(settings);
            string beforeFile = File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset");
            try
            {
                PaletteCall(palette, "ApplyColor", folderGuid, (Color?)color);
                Require(HasColor(folderGuid, color) && string.IsNullOrEmpty(IconKey(folderGuid)), "User color apply leaves icon unchanged");
                string colorJson = EditorJsonUtility.ToJson(settings);
                string colorFile = File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset");
                Type shared = Type.GetType("VRCLearn.ProjectDecorator.Editor.SharedPalette, VRCLearn.ProjectDecorator.Editor", true);
                bool InPalette() => ((List<string>)shared.GetProperty("Icons", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null)).Contains(textureGuid);
                PaletteCall(palette, "ApplyProjectIcon", folderGuid, texture);
                Require(InPalette(), "Texture pick adds the project icon");
                Require(HasColor(folderGuid, color) && IconKey(folderGuid) == textureGuid, "User icon apply retains row color");
                string bothJson = EditorJsonUtility.ToJson(settings);
                string bothFile = File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset");

                Undo.PerformUndo();
                Require(!InPalette(), "Undo reverses the texture pick and its application together");
                Require(EditorJsonUtility.ToJson(settings) == colorJson && HasColor(folderGuid, color), "Undo icon restores prior color-only state");
                Require(File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset") == colorFile, "Undo icon persists restored personal settings");
                Undo.PerformRedo();
                Require(EditorJsonUtility.ToJson(settings) == bothJson && IconKey(folderGuid) == textureGuid, "Redo icon restores full decoration");
                Require(File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset") == bothFile, "Redo icon persists restored personal settings");

                Undo.PerformUndo();
                Undo.PerformUndo();
                Require(EditorJsonUtility.ToJson(settings) == beforeJson && Call("GetDecoration", folderGuid) == null,
                    "Undo color independently restores original undecorated state");
                Require(File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset") == beforeFile,
                    "Undo color persists original settings without stale decoration cache");
                Undo.PerformRedo();
                Require(EditorJsonUtility.ToJson(settings) == colorJson && HasColor(folderGuid, color), "Redo color independently restores color-only state");
                Undo.PerformRedo();
                Require(EditorJsonUtility.ToJson(settings) == bothJson, "Redo both preserves bookmarks and other settings");

                PaletteCall(palette, "ApplyColor", folderGuid, null);
                Require(!HasColor(folderGuid, color) && IconKey(folderGuid) == textureGuid, "User color reset retains selected icon");
                PaletteCall(palette, "ApplyIcon", folderGuid, null);
                Require(Call("GetDecoration", folderGuid) == null, "User icon reset clears final decoration");
                Undo.PerformUndo();
                Require(!HasColor(folderGuid, color) && IconKey(folderGuid) == textureGuid, "Undo icon reset restores icon independently");
                Undo.PerformUndo();
                Require(EditorJsonUtility.ToJson(settings) == bothJson, "Undo color reset restores both selected values");
                Require(File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset") == bothFile, "Undo resets serialize the restored state");
            }
            finally
            {
                // Later checks must not restore this fixture through a pending Undo step.
                ClearDataUndo();
                EditorJsonUtility.FromJsonOverwrite(beforeJson, settings);
                settingsType.GetField("lookup", InstanceFlags).SetValue(settings, null);
                Call("Persist");
            }
        }

        private static void CheckRegionUndo(string folderGuid)
        {
            Type palette = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup, VRCLearn.ProjectDecorator.Editor", true);
            string beforeJson = EditorJsonUtility.ToJson(settings);
            Color color = new Color32(103, 151, 233, 255);
            try
            {
                Call("Persist");
                PaletteCall(palette, "ApplyColorRegion", folderGuid, (Color?)color, true);
                Require(HasColor(folderGuid, color) && IsRegion(folderGuid), "Alt color stores a region on its folder");
                string regionFile = File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset");
                Require(regionFile.Contains("colorRegion: 1"), "Region flag persists in personal settings");
                Undo.PerformUndo();
                Require(EditorJsonUtility.ToJson(settings) == beforeJson, "Undo region restores original settings");
                Undo.PerformRedo();
                Require(IsRegion(folderGuid) && File.ReadAllText("UserSettings/UnityDecorator/ProjectDecorator.Data.asset") == regionFile,
                    "Redo region restores both data and disk state");

                PaletteCall(palette, "ApplyColor", folderGuid, (Color?)color);
                Require(HasColor(folderGuid, color) && !IsRegion(folderGuid), "Choosing same color without Alt changes region to own-folder mode");
                Undo.PerformUndo();
                Require(IsRegion(folderGuid), "Undo same-color mode change restores the region flag");
                Call("SetIcon", folderGuid, "builtin:Favorite");
                Require(IsRegion(folderGuid), "Changing an icon retains the folder region");
                PaletteCall(palette, "ApplyColor", folderGuid, null);
                Require(!IsRegion(folderGuid) && IconKey(folderGuid) == "builtin:Favorite", "Color reset clears the region independently of its icon");
                Undo.PerformUndo();
                Require(IsRegion(folderGuid) && HasColor(folderGuid, color), "Undo color reset restores region inheritance data");
            }
            finally
            {
                ClearDataUndo();
                EditorJsonUtility.FromJsonOverwrite(beforeJson, settings);
                settingsType.GetField("lookup", InstanceFlags).SetValue(settings, null);
                Call("Persist");
            }
        }

        private static bool IsRegion(string guid)
        {
            object decoration = Call("GetDecoration", guid);
            return decoration != null && (bool)decoration.GetType().GetField("colorRegion").GetValue(decoration);
        }

        private static void CheckFolderInput(string folderGuid)
        {
            // -executeMethod has no native IMGUI context. Assigning Event.current
            // alone cannot create one. The graphical driver calls this same method
            // from a real EditorWindow.OnGUI; headless reports the check as unrun.
            if (Event.current == null)
                return;
            inputChecksRun = true;
            Type palette = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderDecorationPopup, VRCLearn.ProjectDecorator.Editor", true);
            MethodInfo handle = palette.GetMethod("HandleRowInput", BindingFlags.Static | BindingFlags.NonPublic);
            FieldInfo pressed = palette.GetField("pressedPaletteTarget", BindingFlags.Static | BindingFlags.NonPublic);
            FieldInfo pressedControl = palette.GetField("pressedPaletteControl", BindingFlags.Static | BindingFlags.NonPublic);
            object previousPressed = pressed.GetValue(null);
            object previousControl = pressedControl.GetValue(null);
            Event previousEvent = Event.current;
            try
            {
                pressed.SetValue(null, null);
                foreach (EventType type in new[] { EventType.MouseDown, EventType.MouseUp })
                {
                    foreach (int clickCount in new[] { 1, 2 })
                    {
                        var evt = new Event { type = type, button = 0, clickCount = clickCount, mousePosition = new Vector2(8f, 8f) };
                        Event.current = evt;
                        handle.Invoke(null, new object[] { new Rect(0f, 0f, 200f, 18f), folderGuid, null });
                        Require(evt.type == type, "Ordinary folder " + type + " with click count " + clickCount + " stays native");
                    }
                }
                var altDown = new Event { type = EventType.MouseDown, button = 0, alt = true, mousePosition = new Vector2(8f, 8f) };
                Event.current = altDown;
                handle.Invoke(null, new object[] { new Rect(0f, 0f, 200f, 18f), folderGuid, null });
                Require(altDown.type == EventType.Used && (string)pressed.GetValue(null) == folderGuid,
                    "Alt mouse down arms decoration and consumes only that gesture");
                // Deliberately do not send Alt mouse up: no popup is scheduled in headless validation.
            }
            finally
            {
                pressed.SetValue(null, previousPressed);
                pressedControl.SetValue(null, previousControl);
                Event.current = previousEvent;
            }
        }

        private static bool HasColor(string folderGuid, Color color)
        {
            object decoration = Call("GetDecoration", folderGuid);
            return decoration != null && (bool)decoration.GetType().GetField("hasColor").GetValue(decoration) &&
                ((Color)decoration.GetType().GetField("color").GetValue(decoration)).Equals(color);
        }

        private static string IconKey(string folderGuid)
        {
            object decoration = Call("GetDecoration", folderGuid);
            return decoration == null ? string.Empty : (string)decoration.GetType().GetField("icon").GetValue(decoration);
        }

        private static object PaletteCall(Type palette, string method, params object[] args) =>
            palette.GetMethod(method, BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, args);

        private static object Call(string method, params object[] args) => settingsType.GetMethod(method, InstanceFlags).Invoke(settings, args);
        private static IReadOnlyList<string> Bookmarks() => (IReadOnlyList<string>)settingsType.GetProperty("FolderBookmarks", InstanceFlags).GetValue(settings);
        private static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException("ProjectDecorator: " + message);
            checks++;
        }
    }
}
