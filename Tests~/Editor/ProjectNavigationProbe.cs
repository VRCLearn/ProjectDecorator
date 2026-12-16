using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

// Runs only in a marked disposable project, using real ProjectBrowser windows.
public static class ProjectNavigationProbe
{
    private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    private const string Root = "Assets/Avatar";
    private static readonly string[] Names = { "Animations", "Materials", "Prefabs", "Textures" };
    private static readonly Type Browser = typeof(EditorWindow).Assembly.GetType("UnityEditor.ProjectBrowser", true);
    private static readonly Type Settings = Type.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecoratorSettings, VRCLearn.ProjectDecorator.Editor", true);
    private static readonly List<string> Checks = new List<string>();
    private static readonly List<string> Errors = new List<string>();
    private static readonly string Output = "Logs/ProjectNavigation/";
    private static EditorWindow window, other;
    private static Object settings, personal;
    private static string originalData;
    private static readonly Type Data = Type.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecoratorData, VRCLearn.ProjectDecorator.Editor", true);
    private static string original;
    private static IEnumerator test;
    private static double next;

    public static void Run()
    {
        if (!File.Exists("ProjectSettings/StyleParity.enabled"))
            throw new InvalidOperationException("Disposable marker required.");
        Directory.CreateDirectory(Output);
        Application.logMessageReceived += OnLog;
        test = Steps();
        next = EditorApplication.timeSinceStartup + 2;
        EditorApplication.update += Tick;
    }

    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next || EditorApplication.isCompiling || EditorApplication.isUpdating)
            return;
        try
        {
            if (test.MoveNext())
            {
                next = EditorApplication.timeSinceStartup + (float)test.Current;
                return;
            }
        }
        catch (Exception e) { Errors.Add(e.ToString()); }
        EditorApplication.update -= Tick;
        if (window != null) window.Close();
        if (other != null) other.Close();
        if (original != null)
        {
            EditorJsonUtility.FromJsonOverwrite(original, settings);
            EditorJsonUtility.FromJsonOverwrite(originalData, personal);
            Data.GetField("lookup", Any).SetValue(personal, null);
            Change("Persist");
            Settings.GetMethod("Persist", Any).Invoke(settings, null);
        }
        Application.logMessageReceived -= OnLog;
        File.WriteAllLines(Output + "results.txt", Checks.Concat(Errors));
        EditorApplication.Exit(Errors.Count == 0 ? 0 : 1);
    }

    private static void OnLog(string message, string stack, LogType type)
    {
        if ((type == LogType.Error || type == LogType.Assert || type == LogType.Exception) && Errors.Count < 5)
            Errors.Add(message + "\n" + stack);
    }

    private static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
        Checks.Add("PASS " + message);
    }

    private static string Folder(EditorWindow w) => (string)Browser.GetMethod("GetActiveFolderPath", Any).Invoke(w, null);
    private static void Change(string method, params object[] args) => Data.GetMethod(method, Any).Invoke(personal, args);
    private static List<string> Bookmarks => (List<string>)Data.GetField("folderBookmarks", Any).GetValue(personal);
    private static IMGUIContainer Bar => window.rootVisualElement.Q<IMGUIContainer>("ProjectDecorator.Navigation");
    private static Object Asset(string name) => AssetDatabase.LoadMainAssetAtPath(Root + "/" + name);
    private static void Send(EventType type, float x, int button = 0)
    {
        window.SendEvent(new Event { type = type, button = button, mousePosition = new Vector2(x, 9), clickCount = 1 });
    }

    private static void Click(float x, int button = 0)
    {
        Send(EventType.MouseDown, x, button);
        Send(EventType.MouseUp, x, button);
    }

    private static EditorWindow Create(float x)
    {
        var w = (EditorWindow)ScriptableObject.CreateInstance(Browser);
        w.ShowUtility();
        w.position = new Rect(x, 80, 810, 338);
        w.Focus();
        w.Repaint();
        return w;
    }

    private static void Configure(EditorWindow w)
    {
        Browser.GetMethod("SetTwoColumns", Any).Invoke(w, null);
        Browser.GetField("m_DirectoriesAreaWidth", Any).SetValue(w, 180f);
        Browser.GetMethod("ShowFolderContents", Any).Invoke(w, new object[] { AssetDatabase.LoadMainAssetAtPath(Root).GetInstanceID(), true });
        w.Repaint();
    }

    private static IEnumerator Steps()
    {
        ProjectDecoratorValidation.SmokeProbe.Run();
        settings = (Object)Settings.GetProperty("instance", Any).GetValue(null);
        original = EditorJsonUtility.ToJson(settings);
        personal = (Object)Data.GetProperty("instance", Any).GetValue(null);
        originalData = EditorJsonUtility.ToJson(personal);
        Bookmarks.Clear();
        Settings.GetField("navigationEnabled", Any).SetValue(settings, true);
        if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets", "Avatar");
        var guids = new List<string>();
        Color32[] colors = { new Color32(236,157,86,255), new Color32(149,198,109,255), new Color32(111,187,228,255), new Color32(190,146,238,255) };
        string[] icons = { "AnimationClip Icon", "Material Icon", "Prefab Icon", "Texture Icon" };
        for (int i = 0; i < Names.Length; i++)
        {
            string name = Names[i];
            if (!AssetDatabase.IsValidFolder(Root + "/" + name)) AssetDatabase.CreateFolder(Root, name);
            string guid = AssetDatabase.AssetPathToGUID(Root + "/" + name);
            guids.Add(guid);
            Change("SetColor", guid, (Color?)colors[i]);
            Change("SetIcon", guid, "builtin:" + icons[i]);
        }
        foreach (string name in new[] {"Body", "Hair", "Eyes", "Outfit"})
            if (!AssetDatabase.IsValidFolder(Root + "/Materials/" + name)) AssetDatabase.CreateFolder(Root + "/Materials", name);
        if (!AssetDatabase.IsValidFolder(Root + "/Prefabs/Outfits")) AssetDatabase.CreateFolder(Root + "/Prefabs", "Outfits");
        File.WriteAllText(Root + "/Notes.txt", "Navigation test");
        AssetDatabase.ImportAsset(Root + "/Notes.txt");
        other = Create(300);
        window = Create(80);
        yield return 1f;
        Configure(other);
        Configure(window);
        window.Focus();
        yield return 0.6f;
        Check(Bar != null && Bar.worldBound.width == window.position.width, "Toolbar attached at native width " + Bar?.worldBound);
        Vector2 origin = window.rootVisualElement.worldBound.position;
        foreach (float x in new[] { 14f, 36f, 200f, 500f, 705f })
            Check(Bar.panel.Pick(origin + new Vector2(x, 9)) == Bar, "Toolbar receives input at " + x);
        Capture("empty");
        DragAndDrop.PrepareStartDrag();
        DragAndDrop.objectReferences = new[] { Asset("Notes.txt") };
        Send(EventType.DragUpdated, 200);
        Send(EventType.DragPerform, 200);
        Check(Bookmarks.Count == 0, "File-only drop rejected");
        DragAndDrop.PrepareStartDrag();
        DragAndDrop.objectReferences = Names.Select(Asset).Concat(new[] { Asset("Notes.txt"), Asset(Names[0]) }).ToArray();
        Send(EventType.DragUpdated, 200);
        Send(EventType.DragPerform, 200);
        yield return 0.5f;
        Capture("bookmarks");
        Check(Bookmarks.SequenceEqual(guids), "Mixed drop adds folders once and in order");
        Click(705);
        yield return 0.4f;
        Check(Folder(window) == Root + "/Textures", "Single click opens folder: " + Folder(window));
        Check(Folder(other) == Root, "Other Project window unchanged");
        Click(14);
        yield return 0.4f;
        Check(Folder(window) == Root, "Back");
        Click(36);
        yield return 0.4f;
        Check(Folder(window) == Root + "/Textures", "Forward");
        Click(140, 3);
        yield return 0.3f;
        Check(Folder(window) == Root, "Mouse back");
        Click(140, 4);
        yield return 0.3f;
        Check(Folder(window) == Root + "/Textures", "Mouse forward");
        Click(14);
        yield return 0.3f;
        Click(545);
        yield return 0.5f;
        Capture("active");
        Check(Folder(window) == Root + "/Materials", "Second bookmark: " + Folder(window));
        Click(36);
        yield return 0.4f;
        Check(Folder(window) == Root + "/Materials", "Branch discards forward history");
        Click(window.position.width - 13);
        yield return 0.5f;
        Capture("search");
        Check(Bar.resolvedStyle.display == DisplayStyle.None, "Search reveals native toolbar");
        window.SendEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Escape });
        yield return 0.5f;
        Check(Bar.resolvedStyle.display == DisplayStyle.Flex, "Escape restores bookmarks");
        window.SendEvent(EditorGUIUtility.CommandEvent("Find"));
        yield return 0.5f;
        Check(Bar.resolvedStyle.display == DisplayStyle.None, "Find shortcut reveals native toolbar");
        window.SendEvent(new Event {type = EventType.KeyDown, keyCode = KeyCode.Escape});
        yield return 0.5f;
        Check(Bar.resolvedStyle.display == DisplayStyle.Flex, "Escape restores toolbar after Find");
        Send(EventType.MouseDown, 705);
        window.SendEvent(new Event { type = EventType.KeyDown, keyCode = KeyCode.Escape });
        Send(EventType.MouseDrag, 240);
        Send(EventType.MouseUp, 240);
        yield return 0.2f;
        Check(Bookmarks.SequenceEqual(guids), "Escape cancels the press before a drag starts");
        Send(EventType.MouseDown, 705);
        Send(EventType.MouseDrag, 600);
        Send(EventType.MouseDrag, 240);
        Send(EventType.MouseUp, 240);
        yield return 0.4f;
        Check(Bookmarks[0] == guids[3] && Asset("Textures") != null, "Drag to first without moving folder");
        Send(EventType.MouseDown, 450);
        Send(EventType.MouseDrag, 490);
        Send(EventType.MouseDrag, 748);
        Send(EventType.MouseUp, 748);
        yield return 0.4f;
        Check(Bookmarks.SequenceEqual(guids), "Drag to last");
        Click(705, 2);
        yield return 0.4f;
        Check(Bookmarks.Count == 3 && !Bookmarks.Contains(guids[3]), "Middle click removes only bookmark");
        Browser.GetMethod("SetOneColumn", Any).Invoke(window, null);
        yield return 0.5f;
        Click(705);
        yield return 0.4f;
        Capture("tree");
        var tree = Browser.GetField("m_AssetTree", Any).GetValue(window);
        int id = Asset("Prefabs").GetInstanceID();
        var data = tree.GetType().GetProperty("data", Any).GetValue(tree);
        Check((bool)data.GetType().GetMethod("IsExpanded", Any, null, new[] {typeof(int)}, null).Invoke(data, new object[] {id}), "One-column expands bookmarked folder");
        window.position = new Rect(80, 80, 265, 320);
        yield return 0.5f;
        Capture("narrow");
        Click(window.position.width - 70);
        yield return 0.5f;
        var popup = Resources.FindObjectsOfTypeAll<EditorWindow>().FirstOrDefault(w => w.GetType().FullName == "VRCLearn.ProjectDecorator.Editor.FolderBookmarks+Overflow");
        Check(popup != null, "Overflow opens in a narrow window");
        Capture("overflow", popup);
        popup.SendEvent(new Event { type = EventType.MouseDown, button = 2, mousePosition = new Vector2(80, 38) });
        yield return 0.2f;
        Check(popup != null && Bookmarks.Count == 2 && !Bookmarks.Contains(guids[0]) && Asset(Names[0]),
            "Middle click removes only the folder bookmark in overflow");
        Undo.PerformUndo();
        yield return 0.2f;
        Check(Bookmarks.Count == 3 && Bookmarks[0] == guids[0], "Undo restores the overflow bookmark");
        popup.SendEvent(new Event { type = EventType.MouseDown, button = 0, mousePosition = new Vector2(80, 60), clickCount = 1 });
        popup.SendEvent(new Event { type = EventType.MouseUp, button = 0, mousePosition = new Vector2(80, 60), clickCount = 1 });
        yield return 0.6f;
        Check(popup == null && (bool)data.GetType().GetMethod("IsExpanded", Any, null, new[] {typeof(int)}, null).Invoke(data, new object[] {Asset("Materials").GetInstanceID()}), "Overflow opens a hidden bookmark");
        Check(Bar.resolvedStyle.display == DisplayStyle.Flex && !EditorGUIUtility.editingTextField, "Closing bookmark filter releases text focus");
        Settings.GetField("navigationEnabled", Any).SetValue(settings, false);
        Settings.GetMethod("Persist", Any).Invoke(settings, null);
        yield return 0.6f;
        Check(Bar == null, "Disabling restores native window");
        Settings.GetField("navigationEnabled", Any).SetValue(settings, true);
        Settings.GetMethod("Persist", Any).Invoke(settings, null);
        yield return 0.6f;
        Check(Bar != null, "Re-enabling attaches once");

        foreach (string field in new[] {"automaticIcons", "contentHints", "twoLineNames", "treeLines", "folderShortcuts"})
            Settings.GetField(field, Any).SetValue(settings, true);
        foreach (string folder in new[] {"Avatar.Materials", "淤青.AvatarDescription", "Textures_Detail", "Avatar.表情控制器"})
            if (!AssetDatabase.IsValidFolder(Root + "/" + folder)) AssetDatabase.CreateFolder(Root, folder);
        File.WriteAllText(Root + "/Avatar.Materials/Readme.txt", "Project test");
        AssetDatabase.ImportAsset(Root + "/Avatar.Materials/Readme.txt");
        if (Asset("Avatar.Materials/Body.mat") == null)
        {
            AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), Root + "/Avatar.Materials/Body.mat");
            AssetDatabase.CreateAsset(new Material(Shader.Find("Standard")), Root + "/Avatar.Materials/Eyes.mat");
        }
        window.position = new Rect(80, 80, 980, 415);
        yield return 0.4f;
        Configure(window);
        Browser.GetField("m_DirectoriesAreaWidth", Any).SetValue(window, 225f);
        var list = Browser.GetField("m_ListArea", Any).GetValue(window);
        var grid = list.GetType().GetProperty("gridSize", Any);
        grid.SetValue(list, Convert.ChangeType(72, grid.PropertyType));
        var folderTree = Browser.GetField("m_FolderTree", Any).GetValue(window);
        data = folderTree.GetType().GetProperty("data", Any).GetValue(folderTree);
        var expand = data.GetType().GetMethod("SetExpanded", Any, null, new[] {typeof(int), typeof(bool)}, null);
        var isExpanded = data.GetType().GetMethod("IsExpanded", Any, null, new[] {typeof(int)}, null);
        int rootId = AssetDatabase.LoadMainAssetAtPath(Root).GetInstanceID();
        expand.Invoke(data, new object[] {rootId, true});
        expand.Invoke(data, new object[] {Asset("Materials").GetInstanceID(), true});
        expand.Invoke(data, new object[] {id, true});
        window.Focus();
        window.Repaint();
        yield return 1f;
        Capture("visual");
        var dashed = Settings.GetField("dashedAncestors", Any);
        var horizontal = Settings.GetField("horizontalLines", Any);
        var lineColor = Settings.GetField("treeLineColor", Any);
        Check((bool)dashed.GetValue(settings)
            && (bool)horizontal.GetValue(settings) && (Color)lineColor.GetValue(settings) == Color.grey, "Hierarchy line defaults");
        dashed.SetValue(settings, false);
        lineColor.SetValue(settings, new Color(0.36f, 0.8f, 1f));
        window.Repaint();
        yield return 0.4f;
        Capture("line-solid");
        horizontal.SetValue(settings, false);
        window.Repaint();
        yield return 0.4f;
        Capture("line-vertical");
        Settings.GetField("treeLines", Any).SetValue(settings, false);
        window.Repaint();
        yield return 0.4f;
        Capture("line-off");
        Settings.GetField("treeLines", Any).SetValue(settings, true);
        dashed.SetValue(settings, true);
        horizontal.SetValue(settings, true);
        lineColor.SetValue(settings, Color.grey);
        window.Repaint();
        yield return 0.4f;
        var decorator = Type.GetType("VRCLearn.ProjectDecorator.Editor.ProjectDecorator, VRCLearn.ProjectDecorator.Editor", true);
        var assets = (IDictionary)decorator.GetField("Assets", Any).GetValue(null);
        var asset = assets[AssetDatabase.AssetPathToGUID(Root + "/淤青.AvatarDescription")];
        var gridLabel = asset.GetType().GetField("gridLabel", Any).GetValue(asset);
        var wrapped = (GUIContent)gridLabel.GetType().GetField("content", Any).GetValue(gridLabel);
        Check(wrapped.text == "淤青.Avatar\nDescription", "Grid splits long names on word boundaries");
        string sampleGuid = AssetDatabase.AssetPathToGUID(Root + "/Avatar.Materials");
        var contents = Type.GetType("VRCLearn.ProjectDecorator.Editor.FolderContents, VRCLearn.ProjectDecorator.Editor", true);
        var types = (GUIContent[])contents.GetMethod("Get", Any).Invoke(null, new object[] {sampleGuid});
        Check(types.Length == 2 && types[0].tooltip == "Material × 2", "Direct types ranked by count");
        contents.GetMethod("Invalidate", Any).Invoke(null, null);
        contents.GetMethod("Get", Any).Invoke(null, new object[] {sampleGuid});
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        yield return 1f;
        types = (GUIContent[])contents.GetMethod("Get", Any).Invoke(null, new object[] {sampleGuid});
        Check(types.Length == 2 && types[0].tooltip == "Material × 2", "Type hints survive an asset refresh");
        var folderIcon = decorator.GetMethod("FolderIcon", Any);
        Check((Texture)folderIcon.Invoke(null, new object[] {sampleGuid, null, null}) == types[0].image, "Most common type supplies automatic icon");
        Change("SetIcon", sampleGuid, "builtin:AnimationClip Icon");
        var manual = Data.GetMethod("GetDecoration", Any).Invoke(personal, new object[] {sampleGuid});
        Check((Texture)folderIcon.Invoke(null, new object[] {sampleGuid, manual, null}) == EditorGUIUtility.IconContent("AnimationClip Icon").image, "Manual badge takes precedence");
        window.SendEvent(EditorGUIUtility.CommandEvent("Find"));
        yield return 0.3f;
        window.SendEvent(new Event {type=EventType.KeyDown, keyCode=KeyCode.E});
        yield return 0.3f;
        Check((bool)isExpanded.Invoke(data, new object[] {rootId}), "E does not intercept search input");
        window.SendEvent(new Event {type=EventType.KeyDown, keyCode=KeyCode.Escape});
        yield return 0.4f;
        window.SendEvent(new Event {type=EventType.KeyDown, keyCode=KeyCode.E});
        yield return 0.4f;
        Check(!(bool)isExpanded.Invoke(data, new object[] {rootId}), "E collapses selected folder");
        window.SendEvent(new Event {type=EventType.KeyDown, keyCode=KeyCode.E});
        yield return 0.4f;
        Check((bool)isExpanded.Invoke(data, new object[] {rootId}), "E expands selected folder");
        expand.Invoke(data, new object[] {id, true});
        window.SendEvent(new Event {type=EventType.KeyDown, keyCode=KeyCode.E, modifiers=EventModifiers.Shift});
        yield return 0.4f;
        Check((bool)isExpanded.Invoke(data, new object[] {rootId}) && !(bool)isExpanded.Invoke(data, new object[] {id}), "Shift+E isolates selected folder");
        window.SendEvent(new Event {type=EventType.KeyDown, keyCode=KeyCode.E, modifiers=EventModifiers.Shift | (Application.platform == RuntimePlatform.OSXEditor ? EventModifiers.Command : EventModifiers.Control)});
        yield return 0.4f;
        Check(!(bool)isExpanded.Invoke(data, new object[] {rootId}), "Action+Shift+E collapses folders");
    }

    private static void Capture(string name, EditorWindow targetWindow = null)
    {
        if (targetWindow == null) targetWindow = window;
        float scale = EditorGUIUtility.pixelsPerPoint;
        int width = Mathf.RoundToInt(targetWindow.position.width * scale), height = Mathf.RoundToInt(targetWindow.position.height * scale);
        object view = typeof(EditorWindow).GetField("m_Parent", Any).GetValue(targetWindow);
        var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
        var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
        RenderTexture previous = RenderTexture.active;
        try
        {
            typeof(EditorWindow).Assembly.GetType("UnityEditor.GUIView", true).GetMethod("GrabPixels", Any).Invoke(view, new object[] {target, new Rect(0, 0, width, height)});
            RenderTexture.active = target;
            texture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            Color32[] pixels = texture.GetPixels32(), flipped = new Color32[pixels.Length];
            for (int row = 0; row < height; row++)
                Array.Copy(pixels, row * width, flipped, (height - row - 1) * width, width);
            texture.SetPixels32(flipped);
            texture.Apply();
            File.WriteAllBytes(Output + name + ".png", texture.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            Object.DestroyImmediate(texture);
        }
    }
}
