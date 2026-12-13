using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal enum TreeLineStyle { Solid, Dash, Dotted }

    [Serializable]
    internal sealed class FolderDecoration
    {
        public string guid;
        public bool hasColor;
        public bool colorRegion;
        public Color color = new Color(0.52f, 0.68f, 0.94f);
        public string icon = string.Empty;
    }

    [FilePath("UserSettings/ProjectDecorator.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class ProjectDecoratorSettings : ScriptableSingleton<ProjectDecoratorSettings>
    {
        [SerializeField] internal bool decorationsEnabled = true;
        [SerializeField] internal bool navigationEnabled = true;
        [SerializeField] internal bool alternateRows;
        [SerializeField] internal bool automaticIcons;
        [SerializeField] internal bool contentHints;
        [SerializeField] internal bool treeLines;
        [SerializeField] internal Color treeLineColor = Color.grey;
        [SerializeField] internal TreeLineStyle branchStyle = TreeLineStyle.Solid;
        [SerializeField] internal TreeLineStyle ancestorStyle = TreeLineStyle.Dash;
        [SerializeField] internal bool horizontalLines = true;
        [SerializeField] internal bool twoLineNames;
        [SerializeField] internal bool folderShortcuts;
        [SerializeField] private List<FolderDecoration> decorations = new List<FolderDecoration>();
        [SerializeField] private List<string> folderBookmarks = new List<string>();
        [SerializeField] private List<Color> paletteColors = new List<Color>();
        [SerializeField] private Color paletteColor = new Color32(137, 149, 166, 255);

        internal List<Color> PaletteColors => paletteColors;
        internal Color PaletteColor { get => paletteColor; set => paletteColor = value; }

        private void OnEnable()
        {
            // Retain the early version's personal colors, exposing them as custom swatches.
            foreach (FolderDecoration decoration in decorations)
            {
                if (decoration != null && decoration.hasColor && !paletteColors.Contains(decoration.color) &&
                    !FolderDecorationPopup.IsPresetColor(decoration.color))
                    paletteColors.Add(decoration.color);
            }
            persistedState = EditorJsonUtility.ToJson(this);
        }

        internal void RemovePaletteColor(Color color)
        {
            if (!paletteColors.Remove(color))
                return;
            for (int index = decorations.Count - 1; index >= 0; index--)
            {
                FolderDecoration decoration = decorations[index];
                if (decoration.hasColor && decoration.color.Equals(color))
                {
                    decoration.hasColor = false;
                    decoration.colorRegion = false;
                    if (string.IsNullOrEmpty(decoration.icon))
                        decorations.RemoveAt(index);
                }
            }
            lookup = null;
            Persist();
        }

        internal void RestoreDefaults()
        {
            decorationsEnabled = true;
            navigationEnabled = true;
            alternateRows = false;
            automaticIcons = false;
            contentHints = false;
            treeLines = false;
            treeLineColor = Color.grey;
            branchStyle = TreeLineStyle.Solid;
            ancestorStyle = TreeLineStyle.Dash;
            horizontalLines = true;
            twoLineNames = false;
            folderShortcuts = false;
            Persist();
        }
        [NonSerialized] private Dictionary<string, FolderDecoration> lookup;
        [NonSerialized] private string persistedState;

        internal static event Action Changed;
        internal IReadOnlyList<string> FolderBookmarks => folderBookmarks;

        internal FolderDecoration GetDecoration(string guid)
        {
            if (lookup == null)
            {
                lookup = new Dictionary<string, FolderDecoration>(StringComparer.Ordinal);
                foreach (FolderDecoration decoration in decorations)
                {
                    if (decoration != null && !string.IsNullOrEmpty(decoration.guid))
                        lookup[decoration.guid] = decoration;
                }
            }
            return lookup.TryGetValue(guid, out FolderDecoration value) ? value : null;
        }

        internal void SetColor(string guid, Color? color)
        {
            SetColorRegion(guid, color, false);
        }

        internal void SetColorRegion(string guid, Color? color, bool region)
        {
            FolderDecoration decoration = GetOrCreate(guid);
            decoration.hasColor = color.HasValue;
            decoration.colorRegion = color.HasValue && region;
            if (color.HasValue)
                decoration.color = color.Value;
            PruneDecoration(decoration);
            Persist();
        }

        internal void SetIcon(string guid, string icon)
        {
            FolderDecoration decoration = GetOrCreate(guid);
            decoration.icon = icon ?? string.Empty;
            PruneDecoration(decoration);
            Persist();
        }

        private FolderDecoration GetOrCreate(string guid)
        {
            FolderDecoration decoration = GetDecoration(guid);
            if (decoration != null)
                return decoration;
            decoration = new FolderDecoration { guid = guid };
            decorations.Add(decoration);
            lookup[guid] = decoration;
            return decoration;
        }

        private void PruneDecoration(FolderDecoration decoration)
        {
            if (decoration.hasColor || !string.IsNullOrEmpty(decoration.icon))
                return;
            decorations.Remove(decoration);
            lookup.Remove(decoration.guid);
        }

        internal static bool TryGetFolderGuid(Object asset, out string guid)
        {
            guid = string.Empty;
            if (asset == null || !EditorUtility.IsPersistent(asset))
                return false;
            string path = AssetDatabase.GetAssetPath(asset);
            if (!AssetDatabase.IsValidFolder(path))
                return false;
            guid = AssetDatabase.AssetPathToGUID(path);
            return !string.IsNullOrEmpty(guid);
        }

        internal bool InsertBookmarks(IEnumerable<string> guids, int index)
        {
            var added = new List<string>();
            foreach (string guid in guids)
            {
                if (!string.IsNullOrEmpty(guid) && !folderBookmarks.Contains(guid) && !added.Contains(guid) &&
                    AssetDatabase.IsValidFolder(AssetDatabase.GUIDToAssetPath(guid)))
                    added.Add(guid);
            }
            if (added.Count == 0)
                return false;
            folderBookmarks.InsertRange(Mathf.Clamp(index, 0, folderBookmarks.Count), added);
            Persist();
            return true;
        }

        internal void RemoveBookmark(string guid)
        {
            if (folderBookmarks.Remove(guid))
                Persist();
        }

        // The drop position is a gap in the list before removing the dragged item.
        internal void MoveBookmark(string guid, int gap)
        {
            int current = folderBookmarks.IndexOf(guid);
            if (current < 0 || gap < 0 || gap > folderBookmarks.Count)
                return;
            int next = gap > current ? gap - 1 : gap;
            if (next == current)
                return;
            folderBookmarks.RemoveAt(current);
            folderBookmarks.Insert(next, guid);
            Persist();
        }

        internal void RefreshAfterUndo()
        {
            if (persistedState == EditorJsonUtility.ToJson(this))
                return;
            lookup = null;
            Persist();
        }

        internal void Persist()
        {
            Directory.CreateDirectory("UserSettings");
            Save(true);
            persistedState = EditorJsonUtility.ToJson(this);
            Changed?.Invoke();
        }

        internal static bool TryGetAssetGuid(Object asset, out string guid)
        {
            guid = string.Empty;
            if (asset == null || !EditorUtility.IsPersistent(asset) || !AssetDatabase.IsMainAsset(asset))
                return false;
            string path = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(path))
                return false;
            guid = AssetDatabase.AssetPathToGUID(path);
            return !string.IsNullOrEmpty(guid);
        }
    }
}
