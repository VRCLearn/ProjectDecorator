using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal sealed class FolderBookmarks
    {
        private const float OverflowWidth = 24f;
        private const float MaxWidth = 160f;
        private readonly Action<string> open;
        private readonly List<Entry> entries = new List<Entry>();
        private bool dirty = true;
        private GUIStyle label;
        private Vector2 pressedAt;
        private string pressed;
        private int pressedControl;
        private readonly GUIContent iconTooltip = new GUIContent();
        private bool reordering;
        private int dragGap = -1;

        private sealed class Entry
        {
            internal string guid;
            internal GUIContent name;
            internal Texture icon;
            internal float width;
            internal bool missing;
        }

        internal FolderBookmarks(Action<string> openFolder) => open = openFolder;
        internal void Invalidate() => dirty = true;
        internal void ClearDrop() => dragGap = -1;

        [MenuItem("Assets/ProjectDecorator/Bookmark Folder", priority = 2000)]
        private static void BookmarkSelection()
        {
            var settings = ProjectDecoratorData.instance;
            settings.InsertBookmarks(Folders(Selection.objects), settings.FolderBookmarks.Count);
        }

        [MenuItem("Assets/ProjectDecorator/Bookmark Folder", true)]
        private static bool CanBookmarkSelection()
        {
            if (!ProjectDecoratorSettings.instance.navigationEnabled)
                return false;
            foreach (string guid in Folders(Selection.objects))
                if (!ProjectDecoratorData.instance.FolderBookmarks.Contains(guid))
                    return true;
            return false;
        }

        private static IEnumerable<string> Folders(Object[] assets)
        {
            foreach (Object asset in assets)
                if (ProjectDecoratorData.TryGetFolderGuid(asset, out string guid))
                    yield return guid;
        }

        private void Refresh()
        {
            if (!dirty)
                return;
            dirty = false;
            label = new GUIStyle(EditorStyles.label)
            {
                alignment = TextAnchor.MiddleLeft,
                clipping = TextClipping.Clip,
                padding = new RectOffset()
            };
            entries.Clear();
            foreach (string guid in ProjectDecoratorData.instance.FolderBookmarks)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                bool missing = !AssetDatabase.IsValidFolder(path);
                var name = new GUIContent(missing ? SettingsLocalization.Text("Missing folder") : Path.GetFileName(path),
                    missing ? guid : path);
                entries.Add(new Entry
                {
                    guid = guid, name = name, missing = missing,
                    icon = missing ? EditorGUIUtility.IconContent("console.warnicon.sml").image : AssetDatabase.GetCachedIcon(path),
                    width = ProjectDecoratorSettings.instance.showBookmarkNames ? Mathf.Min(MaxWidth, Mathf.Ceil(label.CalcSize(name).x) + 32f) : 22f
                });
            }
        }

        internal void Draw(Rect area, string current)
        {
            Refresh();
            int count = 0;
            float width = 0;
            foreach (Entry entry in entries)
            {
                float reserved = count + 1 < entries.Count ? OverflowWidth : 0;
                if (width + entry.width + reserved > area.width)
                    break;
                width += entry.width;
                count++;
            }

            if (count < entries.Count && area.width >= OverflowWidth)
            {
                area.xMax -= OverflowWidth;
                var more = new Rect(area.xMax, area.y, OverflowWidth, area.height);
                if (ProjectNavigationBar.Button(more, SettingsLocalization.Content("»", "Folder Bookmarks")))
                {
                    Vector2 anchor = GUIUtility.GUIToScreenPoint(new Vector2(more.xMax, more.yMax));
                    FolderDecorationPopup.RunOnNextUpdate(() => Overflow.Open(this, current, anchor));
                }
            }

            Event evt = Event.current;
            float start = area.xMax - width;
            float x = start;
            int gap = 0;
            for (int i = 0; i < count; i++)
            {
                Entry entry = entries[i];
                var rect = new Rect(x, area.y, entry.width, area.height);
                if (evt.mousePosition.x > rect.center.x)
                    gap = i + 1;
                DrawEntry(entry, rect, current);
                HandleEntry(entry, rect);
                x += entry.width;
            }
            if (pressed != null)
            {
                // A pressed entry can move into overflow before the pointer is released.
                bool captured = GUIUtility.hotControl == pressedControl;
                dragGap = reordering && area.Contains(evt.mousePosition) ? gap : -1;
                if (!captured || evt.rawType == EventType.MouseUp || evt.type == EventType.Ignore ||
                    (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape))
                {
                    if (captured && evt.type == EventType.MouseUp && evt.button == 0 && dragGap >= 0)
                        ProjectDecoratorData.instance.MoveBookmark(pressed, gap);
                    if (captured) GUIUtility.hotControl = 0;
                    pressed = null;
                    reordering = false;
                    dragGap = -1;
                    if (captured && evt.type != EventType.Ignore && evt.type != EventType.Used)
                        evt.Use();
                }
                if (evt.rawType == EventType.MouseDrag)
                    HandleUtility.Repaint();
            }
            else
                HandleDrop(area, gap);
            if (evt.type == EventType.Repaint && dragGap >= 0)
            {
                float marker = start;
                for (int i = 0; i < Mathf.Min(count, dragGap); i++)
                    marker += entries[i].width;
                EditorGUI.DrawRect(new Rect(marker - 1, area.y + 2, 2, area.height - 4), new Color(0.3f, 0.65f, 1f));
            }
        }

        private void DrawEntry(Entry entry, Rect rect, string current)
        {
            if (Event.current.type != EventType.Repaint)
                return;
            bool active = entry.guid == current;

            if (active || rect.Contains(Event.current.mousePosition))
                ProjectNavigationBar.Highlight(rect, active);
            var icon = new Rect(rect.x + (rect.width == 22f ? 3 : 6), rect.center.y - 8, 16, 16);
            DrawIcon(icon, entry.icon, entry.missing ? null : entry.guid);
            if (rect.width == 22f)
            {
                iconTooltip.tooltip = entry.name.tooltip;
                GUI.Label(rect, iconTooltip, GUIStyle.none);
                return;
            }
            rect.xMin += 26;
            rect.xMax -= 5;
            GUI.Label(rect, entry.name, label);
        }

        internal static void DrawIcon(Rect icon, Texture texture, string guid)
        {
            bool decorate = guid != null && ProjectDecoratorSettings.instance.decorationsEnabled;
            var decoration = decorate ? ProjectDecoratorData.instance.GetDecoration(guid) : null;
            var preview = decorate ? FolderDecorationPopup.GetRowPreview(guid) : default;
            Color? color = preview.HasColor ? preview.Color :
                decoration != null && decoration.hasColor ? decoration.color : (Color?)null;
            ProjectDecorator.DrawNativeIcon(icon, texture, color);
            if (decorate)
                ProjectDecorator.DrawFolderBadge(icon, ProjectDecorator.FolderIcon(guid, decoration, preview));
        }

        private void ShowEntryMenu(Entry entry, Rect rect)
        {
            var menu = new GenericMenu();
            if (!entry.missing)
            {
                menu.AddItem(SettingsLocalization.Content("Open Folder"), false, () => open(entry.guid));
                if (ProjectDecoratorSettings.instance.decorationsEnabled)
                {
                    Vector2 anchor = GUIUtility.GUIToScreenPoint(new Vector2(rect.x, rect.yMax));
                    menu.AddItem(SettingsLocalization.Content("Decorate Folder"), false, () => FolderDecorationPopup.ShowPalette(entry.guid, anchor));
                }
                menu.AddSeparator(string.Empty);
            }
            menu.AddItem(SettingsLocalization.Content("Move to Front"), false, () => ProjectDecoratorData.instance.MoveBookmark(entry.guid, 0));
            menu.AddItem(SettingsLocalization.Content("Remove Bookmark"), false, () => ProjectDecoratorData.instance.RemoveBookmark(entry.guid));
            menu.ShowAsContext();
        }

        private void HandleEntry(Entry entry, Rect rect)
        {
            Event evt = Event.current;
            int id = GUIUtility.GetControlID(entry.guid.GetHashCode(), FocusType.Passive, rect);
            bool inside = rect.Contains(evt.mousePosition);
            if (evt.type == EventType.ContextClick && inside)
            {
                ShowEntryMenu(entry, rect);
                evt.Use();
            }
            else if (evt.type == EventType.MouseDown && inside && evt.button == 2)
            {
                ProjectDecoratorData.instance.RemoveBookmark(entry.guid);
                evt.Use();
            }
            else if (evt.type == EventType.MouseDown && inside && evt.button == 0)
            {
                pressedControl = id;
                GUIUtility.hotControl = id;
                pressed = entry.guid;
                pressedAt = evt.mousePosition;
                evt.Use();
            }
            else if (GUIUtility.hotControl == id && pressed == entry.guid)
            {
                if (evt.type == EventType.MouseDrag && (evt.mousePosition - pressedAt).sqrMagnitude > 16)
                {
                    reordering = true;
                    evt.Use();
                }
                else if (!reordering && evt.type == EventType.MouseUp && evt.button == 0)
                {
                    GUIUtility.hotControl = 0;
                    pressed = null;
                    if (inside && !entry.missing)
                        open(entry.guid);
                    evt.Use();
                }
            }
        }

        private void HandleDrop(Rect area, int gap)
        {
            Event evt = Event.current;
            if (evt.type == EventType.DragExited || evt.type == EventType.MouseLeaveWindow)
                dragGap = -1;
            if (evt.type != EventType.DragUpdated && evt.type != EventType.DragPerform)
                return;
            dragGap = -1;
            if (!area.Contains(evt.mousePosition))
                return;
            var settings = ProjectDecoratorData.instance;
            var guids = new List<string>();
            foreach (string guid in Folders(DragAndDrop.objectReferences))
                if (!settings.FolderBookmarks.Contains(guid))
                    guids.Add(guid);
            if (guids.Count == 0)
                DragAndDrop.visualMode = DragAndDropVisualMode.Rejected;
            else
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Link;
                if (evt.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();
                    settings.InsertBookmarks(guids, gap);
                }
                else
                {
                    dragGap = gap;
                    HandleUtility.Repaint();
                }
            }
            evt.Use();
        }

        private sealed class Overflow : EditorWindow
        {
            private FolderBookmarks owner;
            private string current;
            private SearchField search;
            private readonly List<Entry> visible = new List<Entry>();
            private string filter = string.Empty;
            private Vector2 scroll;

            internal static void Open(FolderBookmarks owner, string current, Vector2 anchor)
            {
                var popup = CreateInstance<Overflow>();
                popup.hideFlags = HideFlags.DontSave;
                popup.search = new SearchField();
                popup.owner = owner;
                popup.current = current;
                popup.wantsMouseMove = true;
                var size = new Vector2(280, Mathf.Min(320, 32 + owner.entries.Count * 22));
                popup.minSize = popup.maxSize = size;
                anchor.x -= size.x;
                popup.position = FolderDecorationPopup.FitPopupToDesktop(anchor, size);
                popup.ShowPopup();
                popup.Focus();
                popup.search.SetFocus();
            }

            private void OnLostFocus()
            {
                FolderDecorationPopup.RunOnNextUpdate(() =>
                {
                    if (this != null && focusedWindow != this)
                        Close();
                });
            }

            private void FinishSearch()
            {
                GUIUtility.keyboardControl = 0;
                EditorGUIUtility.editingTextField = false;
                Close();
            }

            private void OnGUI()
            {
                if (owner == null || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape))
                {
                    FinishSearch();
                    return;
                }
                if (Event.current.type == EventType.MouseMove)
                    Repaint();
                Rect rect = new Rect(Vector2.zero, position.size);
                owner.Refresh();
                string next = search.OnGUI(new Rect(6, 5, rect.width - 12, 18), filter);
                if (filter != next)
                {
                    filter = next;
                    scroll = Vector2.zero;
                }
                Rect viewport = new Rect(2, 27, rect.width - 4, rect.height - 29);
                visible.Clear();
                foreach (Entry entry in owner.entries)
                    if (entry.name.text.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        entry.name.tooltip.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                        visible.Add(entry);
                if (visible.Count == 0)
                {
                    GUI.Label(viewport, SettingsLocalization.Text("No matching folders"), EditorStyles.centeredGreyMiniLabel);
                    return;
                }
                var content = new Rect(0, 0, viewport.width - 16, visible.Count * 22);
                Event evt = Event.current;
                bool remove = evt.type == EventType.MouseDown && evt.button == 2 && viewport.Contains(evt.mousePosition);
                scroll = GUI.BeginScrollView(viewport, scroll, content);
                for (int i = 0; i < visible.Count; i++)
                {
                    Entry entry = visible[i];
                    Rect row = new Rect(0, i * 22, content.width - 22, 22);
                    owner.DrawEntry(entry, row, current);
                    bool middleClick = remove && row.Contains(evt.mousePosition);
                    if (middleClick) evt.Use();
                    if (GUI.Button(row, GUIContent.none, GUIStyle.none) && !entry.missing)
                    {
                        GUI.EndScrollView();
                        FinishSearch();
                        owner.open(entry.guid);
                        return;
                    }
                    if (middleClick || ProjectNavigationBar.Button(new Rect(row.xMax, row.y, 22, 22), SettingsLocalization.Content("×", "Remove Bookmark")))
                    {
                        ProjectDecoratorData.instance.RemoveBookmark(entry.guid);
                        Repaint();
                    }
                }
                GUI.EndScrollView();
            }
        }
    }
}
