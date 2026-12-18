using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    [InitializeOnLoad]
    internal static class ProjectDecorator
    {
        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
        internal static readonly Type BrowserType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ProjectBrowser");
        private static readonly Type TreeGUIType = typeof(EditorWindow).Assembly.GetType("UnityEditor.AssetsTreeViewGUI");
        private static readonly Type ListAreaType = typeof(EditorWindow).Assembly.GetType("UnityEditor.ObjectListArea");
        private static readonly PropertyInfo EditField = typeof(EditorWindow).Assembly.GetType("UnityEditor.RenameOverlay")?.GetProperty("editFieldRect", Any);
        private static readonly PropertyInfo CurrentView = typeof(EditorWindow).Assembly.GetType("UnityEditor.GUIView")?.GetProperty("current", Any);
        private static readonly PropertyInfo ActualView = typeof(EditorWindow).Assembly.GetType("UnityEditor.HostView")?.GetProperty("actualView", Any);
        private static readonly Dictionary<(Type, string), MemberInfo> Members = new Dictionary<(Type, string), MemberInfo>();
        private static readonly Dictionary<(Type, string, int), MethodInfo> Methods = new Dictionary<(Type, string, int), MethodInfo>();
        private static readonly Dictionary<string, AssetInfo> Assets = new Dictionary<string, AssetInfo>();
        private static readonly Dictionary<string, (string guid, string parent)> TreePaths =
            new Dictionary<string, (string, string)>();
        private static readonly GUIContent FolderLabel = new GUIContent();
        private static readonly Dictionary<string, Texture> Icons = new Dictionary<string, Texture>();
        private static readonly Dictionary<Texture, Texture2D> FolderMasks = new Dictionary<Texture, Texture2D>();
        private static Delegate treeHook;
        private static Delegate contentHook;
        private static Texture2D treeLinePattern;

        private sealed class AssetInfo
        {
            internal string path;
            internal bool folder;
            internal int instanceId;
            internal ProjectGridLabel gridLabel;
        }

        private sealed class BrowserContext
        {
            internal EditorWindow browser;
            internal object tree;
            internal object list;
        }

        static ProjectDecorator()
        {
            EditorApplication.projectWindowItemInstanceOnGUI += DrawItem;
            EditorApplication.projectChanged += Invalidate;
            Selection.selectionChanged += Repaint;
            ProjectDecoratorSettings.Changed += Repaint;
            ProjectDecoratorData.Changed += Repaint;
            Undo.undoRedoPerformed += () => ProjectDecoratorSettings.instance.RefreshAfterUndo();
            SettingsLocalization.LanguageChanged += Repaint;
            InstallNativeHooks();
            AssemblyReloadEvents.beforeAssemblyReload += RemoveNativeHooks;
            EditorApplication.quitting += ClearFolderMasks;
        }

        private static void InstallNativeHooks()
        {
            if (treeHook != null || contentHook != null)
                return;
            // These distinct native hooks identify tree vs content directly. In both
            // supported Editors, the tree hook runs before its label and foldout.
            treeHook = AddNativeHook(TreeGUIType, nameof(DrawNativeTreeIcon));
            contentHook = AddNativeHook(ListAreaType, nameof(DrawNativeContentIcon));
            Repaint();
        }

        private static Delegate AddNativeHook(Type owner, string method)
        {
            EventInfo hook = owner?.GetEvent("postAssetIconDrawCallback", Any);
            if (hook == null)
                throw new MissingMemberException(owner?.FullName, "postAssetIconDrawCallback");
            Delegate callback = Delegate.CreateDelegate(hook.EventHandlerType, typeof(ProjectDecorator).GetMethod(method, Any));
            hook.GetAddMethod(true).Invoke(null, new object[] { callback });
            return callback;
        }

        private static void RemoveNativeHooks()
        {
            ClearFolderMasks();
            if (treeLinePattern != null)
                UnityEngine.Object.DestroyImmediate(treeLinePattern);
            if (treeHook != null)
                TreeGUIType.GetEvent("postAssetIconDrawCallback", Any).GetRemoveMethod(true).Invoke(null, new object[] { treeHook });
            if (contentHook != null)
                ListAreaType.GetEvent("postAssetIconDrawCallback", Any).GetRemoveMethod(true).Invoke(null, new object[] { contentHook });
            treeHook = contentHook = null;
        }

        private static void Invalidate()
        {
            FolderContents.Invalidate();
            Assets.Clear();
            TreePaths.Clear();
            Icons.Clear();
            Repaint();
        }

        private static void Repaint() => EditorApplication.RepaintProjectWindow();

        internal static Texture ResolveIcon(string icon)
        {
            if (string.IsNullOrEmpty(icon))
                return null;
            if (!Icons.TryGetValue(icon, out Texture texture))
            {
                texture = icon.StartsWith("builtin:") ? EditorGUIUtility.IconContent(icon.Substring(8)).image
                    : AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(icon));
                Icons[icon] = texture;
            }
            return texture;
        }

        private static AssetInfo GetAsset(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                return null;
            if (!Assets.TryGetValue(guid, out AssetInfo asset))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                UnityEngine.Object main = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadMainAssetAtPath(path);
                asset = new AssetInfo { path = path, folder = AssetDatabase.IsValidFolder(path), instanceId = main != null ? main.GetInstanceID() : 0 };
                Assets[guid] = asset;
                if (asset.folder && !string.IsNullOrEmpty(path))
                    TreePaths[path] = (guid, ParentPath(path));
            }
            return asset;
        }

        internal static bool TryGetItemGuid(int instanceId, out string guid) =>
            ProjectDecoratorData.TryGetAssetGuid(EditorUtility.InstanceIDToObject(instanceId), out guid);

        internal static Color RowTint(Color color)
        {
            color.a = EditorGUIUtility.isProSkin ? 0.56f : 0.40f;
            return color;
        }

        private static string ParentPath(string path)
        {
            int separator = path.LastIndexOf('/');
            return separator >= 0 ? path.Substring(0, separator) : null;
        }

        private static bool TryGetExplicitTreeColor(string path, out Color color, out bool region, out string parent)
        {
            color = default;
            region = false;
            parent = null;
            if (string.IsNullOrEmpty(path))
                return false;
            // Cache only the path relationship. Previews and Undo can change the tint on any repaint.
            if (!TreePaths.TryGetValue(path, out var entry))
                TreePaths[path] = entry = (AssetDatabase.AssetPathToGUID(path), ParentPath(path));
            string guid = entry.guid;
            parent = entry.parent;
            FolderDecorationPopup.RowPreview preview = FolderDecorationPopup.GetRowPreview(guid);
            if (preview.HasColor)
            {
                color = preview.Color.GetValueOrDefault();
                region = preview.ColorRegion;
                return preview.Color.HasValue;
            }
            FolderDecoration decoration = ProjectDecoratorData.instance.GetDecoration(guid);
            if (decoration == null || !decoration.hasColor)
                return false;
            color = decoration.color;
            region = decoration.colorRegion;
            return true;
        }

        internal static Color? ResolveTreeColor(string path, out bool inherited)
        {
            inherited = false;
            string current = path;
            bool self = true;
            while (!string.IsNullOrEmpty(current))
            {
                if (TryGetExplicitTreeColor(current, out Color color, out bool region, out string parent) && (self || region))
                {
                    inherited = !self;
                    return color;
                }
                self = false;
                current = parent;
            }
            return null;
        }

        private static EditorWindow CurrentBrowser()
        {
            object host = CurrentView?.GetValue(null);
            if (host == null || ActualView == null || !ActualView.DeclaringType.IsInstanceOfType(host))
                return null;
            var window = ActualView.GetValue(host) as EditorWindow;
            return window != null && BrowserType.IsInstanceOfType(window) ? window : null;
        }

        private static BrowserContext Context()
        {
            EditorWindow browser = CurrentBrowser();
            if (browser == null)
                return null;
            bool twoColumns = Convert.ToInt32(Read(browser, "m_ViewMode")) == 1;
            return new BrowserContext
            {
                browser = browser,
                tree = Read(browser, twoColumns ? "m_FolderTree" : "m_AssetTree"),
                list = Read(browser, "m_ListArea")
            };
        }

        internal static void DrawItem(int instanceId, Rect rect)
        {
            Event evt = Event.current;
            if (evt == null)
                return;
            EditorWindow browser = CurrentBrowser();
            if (browser == null)
                return;
            if (evt.type == EventType.MouseDown || evt.rawType == EventType.MouseDrag ||
                evt.rawType == EventType.MouseLeaveWindow || evt.rawType == EventType.Ignore ||
                (evt.type == EventType.KeyDown && evt.keyCode == KeyCode.Escape))
                FolderDecorationPopup.CancelRowPress();
            ProjectDecoratorSettings settings = ProjectDecoratorSettings.instance;
            if (evt.type == EventType.KeyDown)
                ProjectTreeShortcuts.Handle(browser);
            bool grid = settings.twoLineNames && evt.type == EventType.Repaint &&
                rect.height > EditorGUIUtility.singleLineHeight + 4;
            if ((!settings.decorationsEnabled && !grid) || !TryGetItemGuid(instanceId, out string guid))
                return;
            AssetInfo asset = GetAsset(guid);
            if ((grid || EditorGUIUtility.editingTextField) && IsRenameTarget(browser, instanceId, rect))
                return;
            if (grid)
            {
                object list = Read(browser, "m_ListArea");
                float width = rect.width + 8;
                if (asset.gridLabel == null || !asset.gridLabel.Matches(width))
                    asset.gridLabel = new ProjectGridLabel(asset.path, asset.folder, width);
                asset.gridLabel.Draw(rect, Selection.Contains(instanceId), (bool)Call(list, "HasFocus"));
            }
            if (settings.decorationsEnabled && asset.folder)
                FolderDecorationPopup.HandleRowInput(rect, guid, browser);
        }

        private static bool IsRenameTarget(EditorWindow browser, int id, Rect rect)
        {
            // The same folder can appear in both panes of a single Project window.
            if (rect.height <= EditorGUIUtility.singleLineHeight + 4f)
            {
                bool split = Convert.ToInt32(Read(browser, "m_ViewMode")) == 1;
                if (!split || GUIUtility.GUIToScreenPoint(rect.position).x < browser.position.x + ((Rect)Read(browser, "m_ListAreaRect")).xMin)
                {
                    object tree = Read(browser, split ? "m_FolderTree" : "m_AssetTree");
                    return (bool)Call(Read(tree, "gui"), "IsRenaming", id);
                }
            }
            return (bool)Call(Read(Read(browser, "m_ListArea"), "m_LocalAssets"), "IsRenaming", id);
        }

        internal static Texture FolderIcon(string guid, FolderDecoration decoration, FolderDecorationPopup.RowPreview preview)
        {
            if (preview.HasIcon)
                return preview.Icon;
            if (!string.IsNullOrEmpty(decoration?.icon))
                return ResolveIcon(decoration.icon);
            if (!ProjectDecoratorSettings.instance.automaticIcons)
                return null;
            GUIContent[] contents = FolderContents.Get(guid);
            return contents.Length == 0 ? null : contents[0].image;
        }

        private static void DrawNativeTreeIcon(Rect iconRect, string guid)
        {
            if (Event.current.type != EventType.Repaint)
                return;
            BrowserContext context = Context();
            ProjectDecoratorSettings settings = ProjectDecoratorSettings.instance;
            AssetInfo asset = GetAsset(guid);
            if (context == null || asset == null || context.tree == null ||
                (!settings.decorationsEnabled && !settings.alternateRows && !settings.treeLines && !settings.contentHints))
                return;
            object item = Call(context.tree, "FindItem", asset.instanceId);
            object gui = Read(context.tree, "gui");
            if (item == null)
                return;
            bool selected = (bool)Call(context.tree, "IsItemDragSelectedOrSelected", item);
            bool focused = (bool)Call(context.tree, "HasFocus");
            bool inherited = false;
            Color? color = settings.decorationsEnabled ? ResolveTreeColor(asset.path, out inherited) : null;
            bool paintBackground = settings.alternateRows || color.HasValue;
            if (paintBackground)
            {
                Rect viewport = TreeViewport(context);
                // Include the native foldout column, even on leaves at the same depth.
                float origin = iconRect.x - iconRect.width;
                float left = Mathf.Max(viewport.xMin, origin);
                Rect background = new Rect(left, iconRect.y, Mathf.Max(0f, viewport.xMax - left), iconRect.height);
                // Keep Unity's existing hover, focus and selection. Tint the same
                // native background in both panes before the folder region is applied.
                Color stripe = Color.clear;
                if (settings.alternateRows)
                {
                    bool even = (Mathf.RoundToInt(iconRect.y / iconRect.height) & 1) == 0;
                    stripe = EditorGUIUtility.isProSkin ? Color.white : Color.black;
                    stripe.a = even ? 0.045f : 0.009f;
                    EditorGUI.DrawRect(new Rect(viewport.xMin, iconRect.y, viewport.width, iconRect.height), stripe);
                }
                if (settings.decorationsEnabled)
                    DrawParentRegions(viewport, gui, item, iconRect, origin);
                Color tint = Color.clear;
                if (color.HasValue)
                {
                    tint = color.Value;
                    tint.a = inherited ? (EditorGUIUtility.isProSkin ? 0.24f : 0.16f) : (EditorGUIUtility.isProSkin ? 0.56f : 0.40f);
                    EditorGUI.DrawRect(background, tint);
                }
                // Repaint the icon once, above the native background and both tints.
                Color canvas = EditorGUIUtility.isProSkin ? new Color32(56, 56, 56, 255) : new Color32(204, 204, 204, 255);
                EditorGUI.DrawRect(iconRect, canvas);
                RestoreTreeBackground(context, gui, item, iconRect, selected, focused);
                if (settings.alternateRows)
                    EditorGUI.DrawRect(iconRect, stripe);
                if (tint.a > 0f)
                    EditorGUI.DrawRect(iconRect, tint);
                Texture nativeIcon = Call(gui, "GetEffectiveIcon", item, selected, focused) as Texture;
                DrawNativeIcon(iconRect, nativeIcon, asset.folder && !inherited ? color : null);
            }
            if (settings.treeLines)
                DrawTreeLines(iconRect, (TreeViewItem)item, gui, settings);
            if (settings.contentHints && asset.folder)
            {
                float right = TreeViewport(context).xMax;
                float start = DrawContents(iconRect, (TreeViewItem)item, right, guid);
                if (start < right && (bool)Call(gui, "IsRenaming", asset.instanceId))
                {
                    object overlay = Read(Read(context.tree, "state"), "renameOverlay");
                    if (EditField?.GetValue(overlay) is Rect field && start - 2 > field.xMin && start - 2 < field.xMax)
                    {
                        field.xMax = start - 2;
                        EditField.SetValue(overlay, field);
                    }
                }
            }
            if (settings.decorationsEnabled && asset.folder)
            {
                FolderDecoration decoration = ProjectDecoratorData.instance.GetDecoration(guid);
                FolderDecorationPopup.RowPreview preview = FolderDecorationPopup.GetRowPreview(guid);
                DrawFolderBadge(iconRect, FolderIcon(guid, decoration, preview));
            }
        }

        private static void DrawTreeLines(Rect icon, TreeViewItem item, object gui, ProjectDecoratorSettings settings)
        {
            if (item.depth <= 0)
                return;
            float pixel = 1f / EditorGUIUtility.pixelsPerPoint;
            float foldout = icon.x - icon.width * 0.5f;
            float indent = (float)Call(gui, "GetContentIndent", item);
            Color tint = settings.treeLineColor;
            tint.a *= 0.6f;
            Color previous = GUI.color;
            GUI.color *= tint;
            try
            {
                for (TreeViewItem child = item; child.parent != null && child.parent.depth >= 0; child = child.parent)
                {
                    TreeViewItem parent = child.parent;
                    var siblings = parent.children;
                    if (siblings == null || siblings.Count == 0)
                        break;
                    // FindItem can return a different wrapper than the one in the parent's list.
                    bool last = siblings[siblings.Count - 1]?.id == child.id;
                    if (child != item && last)
                        continue;
                    float x = foldout - indent + (float)Call(gui, "GetContentIndent", parent);
                    if (x < 0)
                        break;
                    if (child != item)
                    {
                        DrawTreeSegment(x, icon.y, icon.yMax, false, pixel, settings.dashedAncestors);
                        continue;
                    }

                    bool first = siblings[0]?.id == child.id;
                    float top = first ? icon.y - Mathf.Max(0f, icon.height * 0.5f - 4f) : icon.y;
                    DrawTreeSegment(x, top, last ? icon.center.y : icon.yMax, false, pixel);
                    if (settings.horizontalLines)
                    {
                        // The continuing stem already owns the junction pixel.
                        float end = item.hasChildren ? foldout - 6f : icon.x - 3f;
                        DrawTreeSegment(icon.center.y, last ? x : x + pixel, end, true, pixel);
                    }
                }
            }
            finally
            {
                GUI.color = previous;
            }
        }

        private static void DrawTreeSegment(float axis, float start, float end, bool horizontal, float pixel, bool dashed = false)
        {
            axis = Mathf.Round(axis / pixel) * pixel;
            start = Mathf.Round(start / pixel) * pixel;
            float length = Mathf.Round(end / pixel) * pixel - start;
            if (length <= 0f)
                return;
            Rect rect = horizontal ? new Rect(start, axis, length, pixel) : new Rect(axis, start, pixel, length);
            if (!dashed)
            {
                GUI.DrawTexture(rect, EditorGUIUtility.whiteTexture);
                return;
            }

            // Repeat one opaque texel and one gap along the ancestor column in a single draw.
            if (treeLinePattern == null)
            {
                treeLinePattern = new Texture2D(2, 2, TextureFormat.RGBA32, false)
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    filterMode = FilterMode.Point,
                    wrapMode = TextureWrapMode.Repeat
                };
                treeLinePattern.SetPixel(0, 1, Color.white);
                treeLinePattern.SetPixel(0, 0, Color.clear);
                treeLinePattern.SetPixel(1, 1, Color.clear);
                treeLinePattern.SetPixel(1, 0, Color.clear);
                treeLinePattern.Apply(false, true);
            }
            float repeats = length / 4f;
            Rect uv = new Rect(0f, 1f - repeats, 0.5f, repeats);
            GUI.DrawTextureWithTexCoords(rect, treeLinePattern, uv);
        }

        private static float DrawContents(Rect icon, TreeViewItem item, float right, string guid)
        {
            GUIContent[] icons = FolderContents.Get(guid);
            if (icons.Length == 0)
                return right;
            FolderLabel.text = item.displayName;
            float left = icon.xMax + EditorStyles.label.CalcSize(FolderLabel).x + 8;
            int count = Mathf.Min(icons.Length, Mathf.FloorToInt((right - left - 4) / 16));
            if (count <= 0)
                return right;
            float start = right - 4 - count * 16;
            for (int i = 0; i < count; i++)
            {
                Rect rect = new Rect(start + i * 16, icon.center.y - 7, 14, 14);
                GUI.Label(rect, icons[i], GUIStyle.none);
            }
            return start;
        }

        private static Rect TreeViewport(BrowserContext context)
        {
            // The pane includes the scrollbar. Unity's tree viewport excludes it.
            Rect viewport = (Rect)Read(context.tree, "visibleRect");
            Vector2 scroll = (Vector2)Read(Read(context.tree, "state"), "scrollPos");
            // Tree callbacks use scroll-content coordinates, not window coordinates.
            return new Rect(scroll.x, 0f, viewport.width, viewport.height);
        }

        private static void DrawParentRegions(Rect viewport, object gui, object item, Rect iconRect, float origin)
        {
            float selfIndent = (float)Call(gui, "GetContentIndent", item);
            float right = origin;
            for (object parent = Read(item, "parent"); parent != null && right > viewport.xMin; parent = Read(parent, "parent"))
            {
                int parentId = (int)Read(parent, "id");
                string path = parentId == 0 ? null : AssetDatabase.GetAssetPath(parentId);
                if (!TryGetExplicitTreeColor(path, out Color tint, out bool region, out _) || !region)
                    continue;
                float indent = (float)Call(gui, "GetContentIndent", parent);
                float left = Mathf.Max(viewport.xMin, origin + indent - selfIndent);
                float visibleRight = Mathf.Min(right, viewport.xMax);
                if (visibleRight > left)
                {
                    Rect band = Rect.MinMaxRect(left, iconRect.yMin, visibleRight, iconRect.yMax);
                    tint.a = EditorGUIUtility.isProSkin ? 0.24f : 0.16f;
                    EditorGUI.DrawRect(band, tint);
                }
                // Ordinary colored ancestors do not stop region inheritance. Each
                // actual region owns the gap up to the next inner region's origin.
                right = left;
            }
        }

        private static void RestoreTreeBackground(BrowserContext context, object gui, object item, Rect clip, bool selected, bool focused)
        {
            Rect viewport = TreeViewport(context);
            object data = Read(context.tree, "data");
            int row = (int)Call(data, "GetRow", (int)Read(item, "id"));
            GUI.BeginClip(clip, -clip.position, Vector2.zero, false);
            try
            {
                // Match the native row ordering: hover, then focused/unfocused
                // selection. Restore the base under cleared icon slots before
                // applying the stripe and any folder color.
                Rect nativeRow = new Rect(0f, clip.y, viewport.xMax, clip.height);
                Call(gui, "DrawItemBackground", nativeRow, row, item, selected, focused);
                if (selected && (bool)Read(gui, "drawSelection"))
                {
                    GUIStyle selection = Read(gui, "selectionStyle") as GUIStyle;
                    selection?.Draw(nativeRow, false, false, true, focused);
                }
            }
            finally { GUI.EndClip(); }
        }

        private static void DrawNativeContentIcon(Rect frame, string guid, bool isListMode)
        {
            if (Event.current.type != EventType.Repaint || !ProjectDecoratorSettings.instance.decorationsEnabled)
                return;
            BrowserContext context = Context();
            AssetInfo asset = GetAsset(guid);
            if (context == null || asset == null || !asset.folder)
                return;
            FolderDecoration decoration = ProjectDecoratorData.instance.GetDecoration(guid);
            FolderDecorationPopup.RowPreview preview = FolderDecorationPopup.GetRowPreview(guid);
            Color? color = preview.HasColor ? preview.Color : decoration != null && decoration.hasColor ? decoration.color : (Color?)null;
            Texture badge = FolderIcon(guid, decoration, preview);
            Rect icon = frame;
            if (isListMode)
            {
                icon.x += Mathf.Max(0f, frame.width - 16f) * 0.5f;
                icon.width = 16f;
            }
            if (color.HasValue)
            {
                bool selected = Contains(Call(context.list, "GetSelection") as IEnumerable, asset.instanceId);
                bool focused = (bool)Call(context.list, "HasFocus");
                object group = Read(context.list, "m_LocalAssets");
                Texture nativeIcon = isListMode ? null : (Read(group, "m_Content") as GUIContent)?.image;
                if (nativeIcon == null)
                    nativeIcon = AssetDatabase.GetCachedIcon(asset.path);
                // Clear exactly the icon frame, leaving native text, foldouts,
                // grid labels, and rename controls completely untouched.
                GUIStyle panel = GUI.skin.FindStyle("ProjectBrowserIconAreaBg");
                if (panel != null)
                    panel.Draw(icon, GUIContent.none, false, false, false, false);
                else
                    EditorGUI.DrawRect(icon, EditorGUIUtility.isProSkin ? new Color(0.219f, 0.219f, 0.219f) : new Color(0.8f, 0.8f, 0.8f));
                if (selected && isListMode)
                {
                    GUIStyle selection = GUI.skin.FindStyle("OL ResultLabel");
                    GUI.BeginClip(icon, -icon.position, Vector2.zero, false);
                    try { selection?.Draw(new Rect(0f, icon.y, (float)Call(context.list, "GetVisibleWidth"), icon.height), GUIContent.none, false, false, true, focused); }
                    finally { GUI.EndClip(); }
                }
                DrawNativeIcon(icon, nativeIcon, color);
            }
            DrawFolderBadge(icon, badge);
        }

        internal static void DrawNativeIcon(Rect rect, Texture texture, Color? color)
        {
            if (texture == null || Event.current.type != EventType.Repaint)
                return;
            if (!color.HasValue)
            {
                GUI.DrawTexture(rect, texture, ScaleMode.ScaleToFit);
                return;
            }
            GUI.DrawTexture(rect, FolderMask(texture), ScaleMode.ScaleToFit, true, 0f, color.Value, 0f, 0f);
        }

        // Native icons can be non-readable. Keep their alpha and replace the theme gray
        // with white once per source texture, independently of the number of palette colors.
        private static Texture2D FolderMask(Texture source)
        {
            if (FolderMasks.TryGetValue(source, out var cached) && cached != null)
                return cached;

            int width = source.width, height = source.height;
            var mask = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = source.filterMode,
                wrapMode = TextureWrapMode.Clamp
            };
            var previous = RenderTexture.active;
            var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                mask.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
                var pixels = mask.GetPixels32();
                for (int i = 0; i < pixels.Length; i++)
                    pixels[i] = new Color32(255, 255, 255, pixels[i].a);
                mask.SetPixels32(pixels);
                mask.Apply(false, true);
                FolderMasks[source] = mask;
                return mask;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(mask);
                throw;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        private static void ClearFolderMasks()
        {
            foreach (var mask in FolderMasks.Values)
                if (mask != null)
                    UnityEngine.Object.DestroyImmediate(mask);
            FolderMasks.Clear();
        }

        internal static void DrawFolderBadge(Rect icon, Texture badge)
        {
            if (badge == null || Event.current.type != EventType.Repaint)
                return;
            float size = icon.width <= 20f ? Mathf.Min(10f, icon.width) : Mathf.Min(24f, icon.width * 0.42f);
            Rect rect = new Rect(icon.xMax - size, icon.yMax - size, size, size);
            GUI.DrawTexture(rect, badge, ScaleMode.ScaleToFit);
        }

        private static bool Contains(IEnumerable values, int id)
        {
            if (values != null)
                foreach (object value in values)
                    if (Convert.ToInt32(value) == id)
                        return true;
            return false;
        }

        internal static object Read(object owner, string name)
        {
            if (owner == null)
                return null;
            Type type = owner.GetType();
            var key = (type, name);
            if (!Members.TryGetValue(key, out MemberInfo member))
            {
                for (Type current = type; current != null && member == null; current = current.BaseType)
                    member = (MemberInfo)current.GetProperty(name, Any) ?? current.GetField(name, Any);
                Members[key] = member;
            }
            if (member is PropertyInfo property)
                return property.GetValue(owner);
            return (member as FieldInfo)?.GetValue(owner);
        }

        internal static object Call(object owner, string name, params object[] args)
        {
            if (owner == null)
                throw new ArgumentNullException(nameof(owner));
            Type type = owner.GetType();
            var key = (type, name, args.Length);
            if (!Methods.TryGetValue(key, out MethodInfo method))
            {
                for (Type current = type; current != null && method == null; current = current.BaseType)
                    foreach (MethodInfo candidate in current.GetMethods(Any | BindingFlags.DeclaredOnly))
                        if (candidate.Name == name && candidate.GetParameters().Length == args.Length)
                        {
                            method = candidate;
                            break;
                        }
                Methods[key] = method ?? throw new MissingMethodException(type.FullName, name);
            }
            return method.Invoke(owner, args);
        }
    }
}
