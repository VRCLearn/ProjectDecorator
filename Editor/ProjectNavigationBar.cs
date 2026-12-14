using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using static VRCLearn.ProjectDecorator.Editor.ProjectDecorator;

namespace VRCLearn.ProjectDecorator.Editor
{
    [InitializeOnLoad]
    internal sealed class ProjectNavigationBar
    {
        private const BindingFlags Any = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const float ButtonWidth = 22f;
        private const float CreateWidth = 34f;
        private const int HistoryLimit = 100;
        private static readonly MethodInfo GetBrowsers = BrowserType.GetMethod("GetAllProjectBrowsers", Any);
        private static readonly PropertyInfo ToolbarHeight = BrowserType.GetProperty("k_ToolbarHeight", Any);
        private static readonly FieldInfo FocusSearch = BrowserType.GetField("m_FocusSearchField", Any);
        private static readonly Dictionary<EditorWindow, ProjectNavigationBar> Bars = new Dictionary<EditorWindow, ProjectNavigationBar>();
        private static double nextScan;

        private static GUIStyle buttonStyle;
        private readonly EditorWindow browser;
        private readonly Action createDropdown;
        private readonly IMGUIContainer bar;
        private readonly FolderBookmarks bookmarks;
        private readonly List<string> history = new List<string>();
        private int cursor = -1;
        private string observedPath;
        private int treeSelection;

        static ProjectNavigationBar()
        {
            if (Application.isBatchMode)
                return;
            EditorApplication.update += Scan;
            ProjectDecoratorSettings.Changed += Invalidate;
            ProjectDecoratorData.Changed += Invalidate;
            EditorApplication.projectChanged += Invalidate;
            SettingsLocalization.LanguageChanged += Invalidate;
            AssemblyReloadEvents.beforeAssemblyReload += RemoveAll;
        }

        private static void Scan()
        {
            if (EditorApplication.timeSinceStartup < nextScan)
                return;
            nextScan = EditorApplication.timeSinceStartup + 0.25;
            if (!ProjectDecoratorSettings.instance.navigationEnabled)
            {
                RemoveAll();
                return;
            }

            var windows = (System.Collections.IList)GetBrowsers.Invoke(null, null);
            foreach (var pair in Bars)
            {
                if (pair.Key != null && windows.Contains(pair.Key))
                    continue;
                pair.Value.bar.RemoveFromHierarchy();
                Bars.Remove(pair.Key);
                break;
            }
            for (int i = 0; i < windows.Count; i++)
            {
                EditorWindow window = (EditorWindow)windows[i];
                if (window != null && !Bars.ContainsKey(window))
                    Bars.Add(window, new ProjectNavigationBar(window));
            }
        }

        private static void RemoveAll()
        {
            foreach (var pair in Bars)
                pair.Value.bar.RemoveFromHierarchy();
            Bars.Clear();
        }

        private static void Invalidate()
        {
            nextScan = 0;
            foreach (var pair in Bars)
            {
                pair.Value.bookmarks.Invalidate();
                pair.Value.observedPath = null;
                pair.Value.bar.MarkDirtyRepaint();
            }
        }

        private ProjectNavigationBar(EditorWindow window)
        {
            browser = window;
            createDropdown = (Action)BrowserType.GetMethod("CreateDropdown", Any).CreateDelegate(typeof(Action), browser);
            bookmarks = new FolderBookmarks(Open);
            bar = new IMGUIContainer(Draw) { name = "ProjectDecorator.Navigation", focusable = false };
            bar.style.position = Position.Absolute;
            bar.style.top = bar.style.left = bar.style.right = 0;
            bar.style.height = (float)ToolbarHeight.GetValue(null);
            bar.RegisterCallback<AttachToPanelEvent>(Attach);
            bar.RegisterCallback<DetachFromPanelEvent>(Detach);
            bar.RegisterCallback<MouseLeaveEvent>(_ => bar.MarkDirtyRepaint());
            bar.RegisterCallback<DragLeaveEvent>(_ =>
            {
                bookmarks.ClearDrop();
                bar.MarkDirtyRepaint();
            });
            bar.RegisterCallback<MouseMoveEvent>(_ => bar.MarkDirtyRepaint());
            browser.rootVisualElement.Add(bar);
            bar.schedule.Execute(Observe).Every(80);
        }

        // The native IMGUI view and the window root are siblings. Observe mouse buttons
        // on their common panel only while this Project tab is visible.
        private void Attach(AttachToPanelEvent evt)
        {
            // Finish attaching after the window creates its other toolbar layers.
            // An empty picking surface over the toolbar would otherwise swallow drops.
            bar.schedule.Execute(bar.BringToFront);
            VisualElement root = evt.destinationPanel.visualTree;
            root.RegisterCallback<MouseDownEvent>(OnMouse, TrickleDown.TrickleDown);
        }

        private void Detach(DetachFromPanelEvent evt)
        {
            VisualElement root = evt.originPanel.visualTree;
            root.UnregisterCallback<MouseDownEvent>(OnMouse, TrickleDown.TrickleDown);
        }

        private void OnMouse(MouseDownEvent evt)
        {
            Rect bounds = browser.rootVisualElement.worldBound;
            if (!bounds.Contains(evt.mousePosition) || bar.resolvedStyle.display == DisplayStyle.None)
                return;
            if (evt.button == 3 || evt.button == 4)
            {
                Step(evt.button == 3 ? -1 : 1);
                evt.StopPropagation();
            }
        }

        private void Observe()
        {
            if (browser == null || Read(browser, "m_ListArea") == null)
                return;
            bool twoColumns = (bool)Call(browser, "IsTwoColumns");
            object tree = Read(browser, twoColumns ? "m_FolderTree" : "m_AssetTree");
            if (tree == null)
                return;
            // ProjectBrowser processes Find/Escape inside its native IMGUI container.
            // Observe the resulting state so shortcuts, queries and filter chips agree.
            bool editingSearch = EditorWindow.focusedWindow == browser && EditorGUIUtility.editingTextField &&
                !(bool)Call(Call(Read(browser, "m_ListArea"), "GetRenameOverlay"), "IsRenaming") &&
                !(bool)Call(Read(Read(tree, "state"), "renameOverlay"), "IsRenaming");
            bool searching = editingSearch || (bool)Call(Read(browser, "m_SearchFilter"), "IsSearching") ||
                !string.IsNullOrEmpty((string)Read(browser, "m_SearchFieldText"));
            DisplayStyle display = searching ? DisplayStyle.None : DisplayStyle.Flex;
            if (bar.style.display.value != display)
                bar.style.display = display;
            if (display == DisplayStyle.None)
                return;

            string path;
            if (twoColumns)
            {
                treeSelection = 0;
                path = (string)Call(browser, "GetActiveFolderPath");
            }
            else
            {
                var selection = (int[])Call(tree, "GetSelection");
                int selected = selection.Length == 1 ? selection[0] : 0;
                if (selected == treeSelection)
                    return;
                treeSelection = selected;
                if (selected == 0 || EditorWindow.focusedWindow != browser)
                    return;
                path = AssetDatabase.GetAssetPath(selected);
            }
            if (observedPath == path)
                return;
            observedPath = path;
            if (!string.IsNullOrEmpty(path) && AssetDatabase.IsValidFolder(path))
                Record(AssetDatabase.AssetPathToGUID(path));
        }

        private void Record(string guid)
        {
            if (string.IsNullOrEmpty(guid) || (cursor >= 0 && history[cursor] == guid))
                return;
            history.RemoveRange(cursor + 1, history.Count - cursor - 1);
            if (history.Count == HistoryLimit)
                history.RemoveAt(0);
            history.Add(guid);
            cursor = history.Count - 1;
            bar.MarkDirtyRepaint();
        }

        private void Step(int direction)
        {
            int next = cursor + direction;
            while (next >= 0 && next < history.Count)
            {
                if (Navigate(history[next]))
                {
                    cursor = next;
                    return;
                }
                history.RemoveAt(next);
                if (direction < 0)
                {
                    cursor--;
                    next = cursor - 1;
                }
            }
            bar.MarkDirtyRepaint();
        }

        private void Open(string guid)
        {
            if (Navigate(guid))
                Record(guid);
        }

        private bool Navigate(string guid)
        {
            if (browser == null)
                return false;
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!AssetDatabase.IsValidFolder(path))
                return false;
            UnityEngine.Object folder = AssetDatabase.LoadMainAssetAtPath(path);
            if (folder == null)
                return false;
            int id = folder.GetInstanceID();
            browser.Focus();
            Call(browser, "SetAsLastInteractedProjectBrowser");
            if ((bool)Call(browser, "IsTwoColumns"))
            {
                Call(browser, "ShowFolderContents", id, true);
                if ((string)Call(browser, "GetActiveFolderPath") != path)
                    return false;
            }
            else
            {
                object tree = Read(browser, "m_AssetTree");
                // Match Unity's single-column folder navigation without changing
                // the global asset selection in other Project windows.
                Call(tree, "Frame", id, true, true);
                object data = Read(tree, "data");
                ProjectTreeShortcuts.SetExpanded(data, id, true);
            }
            observedPath = path;
            browser.Repaint();
            return true;
        }

        private void Draw()
        {
            float height = bar.contentRect.height;
            float width = bar.contentRect.width;
            if (width <= 0 || height <= 0)
                return;
            var rect = new Rect(0, 0, width, height);
            if (Event.current.type == EventType.Repaint)
                EditorStyles.toolbar.Draw(rect, false, false, false, false);

            if (Event.current.type == EventType.MouseDown)
                Call(browser, "SetAsLastInteractedProjectBrowser");
            float right = width - ButtonWidth - CreateWidth - 3f;
            float left = 3f;
            if (right - left >= ButtonWidth * 3)
            {
                using (new EditorGUI.DisabledScope(cursor <= 0))
                    if (Button(new Rect(left, 0, ButtonWidth, height), SettingsLocalization.Icon("tab_prev", "Back")))
                        Step(-1);
                left += ButtonWidth;
                using (new EditorGUI.DisabledScope(cursor + 1 >= history.Count))
                    if (Button(new Rect(left, 0, ButtonWidth, height), SettingsLocalization.Icon("tab_next", "Forward")))
                        Step(1);
                left += ButtonWidth;
            }
            bookmarks.Draw(new Rect(left, 0, Mathf.Max(0, right - left), height), cursor < 0 ? null : history[cursor]);

            // Use Unity's own menu, including its selection and read-only checks.
            GUILayout.BeginArea(new Rect(right, 0, CreateWidth, height));
            createDropdown();
            GUILayout.EndArea();
            if (Button(new Rect(right + CreateWidth, 0, ButtonWidth, height), SettingsLocalization.Icon("Search Icon", "Search Project")))
            {
                browser.Focus();
                FocusSearch.SetValue(browser, true);
                browser.Repaint();
            }
        }

        internal static bool Button(Rect rect, GUIContent content)
        {
            if (Event.current.type == EventType.Repaint && GUI.enabled && rect.Contains(Event.current.mousePosition))
                Highlight(rect, false);
            if (buttonStyle == null)
                buttonStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, padding = new RectOffset() };
            return GUI.Button(rect, content, buttonStyle);
        }

        internal static void Highlight(Rect rect, bool active)
        {
            Color color = EditorGUIUtility.isProSkin ? Color.white : Color.black;
            color.a = active ? 0.15f : 0.08f;
            GUI.DrawTexture(new Rect(rect.x + 1, rect.y + 2, rect.width - 2, rect.height - 4),
                EditorGUIUtility.whiteTexture, ScaleMode.StretchToFill, true, 0, color, 0, 4);
        }
    }
}
