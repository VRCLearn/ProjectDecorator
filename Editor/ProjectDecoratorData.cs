using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VRCLearn.ProjectDecorator.Editor
{
    [Serializable]
    internal sealed class FolderDecoration
    {
        public string guid;
        public bool hasColor;
        public bool colorRegion;
        public Color color = new Color(0.52f, 0.68f, 0.94f);
        public string icon = string.Empty;
    }

    // Closing an additive scene can discard just its own Undo groups. Store the affected
    // entries in Unity's history so older edits never restore a whole personal data file.
    internal abstract class PersonalUndo<T> : ScriptableSingleton<T> where T : PersonalUndo<T>
    {
        [SerializeField] private string edit;
        [NonSerialized] private string applied;

        protected void OnEnable()
        {
            applied = edit;
            Undo.undoRedoPerformed += Replay;
        }

        protected void OnDisable() => Undo.undoRedoPerformed -= Replay;

        protected static void RecordChange(string label, object before, object after)
        {
            var step = instance;
            step.edit = JsonUtility.ToJson(before);
            Undo.RecordObject(step, label);
            step.edit = JsonUtility.ToJson(after);
            Undo.FlushUndoRecordObjects();
            step.applied = step.edit;
        }

        private void Replay()
        {
            if (edit == applied) return;
            applied = edit;
            Apply(edit);
        }

        protected abstract void Apply(string value);
    }

    [FilePath("UserSettings/UnityDecorator/ProjectDecorator.Data.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class ProjectDecoratorData : ScriptableSingleton<ProjectDecoratorData>
    {
        [SerializeField] private List<FolderDecoration> decorations = new List<FolderDecoration>();
        [SerializeField] private List<string> folderBookmarks = new List<string>();

        [NonSerialized] private Dictionary<string, FolderDecoration> lookup;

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

        private sealed class DecorationUndo : PersonalUndo<DecorationUndo>
        {
            [Serializable]
            private struct Edit
            {
                public string guid;
                public bool editIcon;
                public string icon;
                public bool hasColor, region;
                public Color color;
            }

            internal static void ColorChange(string label, string guid, FolderDecoration before, Color? after, bool region)
            {
                var old = new Edit
                {
                    guid = guid, hasColor = before?.hasColor ?? false, region = before?.colorRegion ?? false,
                    color = before?.color ?? default
                };
                var next = new Edit
                {
                    guid = guid, hasColor = after.HasValue, region = region, color = after.GetValueOrDefault()
                };
                RecordChange(label, old, next);
            }

            internal static void IconChange(string guid, string before, string after)
            {
                RecordChange(SettingsLocalization.Text("Folder Icon"),
                    new Edit { guid = guid, editIcon = true, icon = before },
                    new Edit { guid = guid, editIcon = true, icon = after });
            }

            protected override void Apply(string value)
            {
                var edit = JsonUtility.FromJson<Edit>(value);
                var data = ProjectDecoratorData.instance;
                if (edit.editIcon)
                    data.SetIcon(edit.guid, edit.icon);
                else
                    data.SetColorRegion(edit.guid, edit.hasColor ? edit.color : (Color?)null, edit.region);
            }
        }

        internal void ApplyColor(string guid, Color? color, bool region, string label)
        {
            FolderDecoration existing = GetDecoration(guid);
            bool hasColor = existing != null && existing.hasColor;
            bool colorRegion = color.HasValue && region;
            if (hasColor == color.HasValue && (!hasColor ||
                (existing.colorRegion == colorRegion && existing.color.Equals(color.Value))))
                return;
            Undo.IncrementCurrentGroup();
            DecorationUndo.ColorChange(label, guid, existing, color, colorRegion);
            SetColorRegion(guid, color, colorRegion);
        }

        internal void ApplyIcon(string guid, string key)
        {
            string existing = GetDecoration(guid)?.icon ?? string.Empty;
            if (existing == key) return;
            Undo.IncrementCurrentGroup();
            DecorationUndo.IconChange(guid, existing, key);
            SetIcon(guid, key);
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

        private sealed class BookmarkUndo : PersonalUndo<BookmarkUndo>
        {
            [Serializable]
            private sealed class Edit
            {
                public string[] items;
                public string left, right;
                public bool remove, move;
            }

            // A negative position denotes absence. The destination gap precedes removal of a moved item.
            internal static void Record(List<string> list, string[] items, int from, int gap)
            {
                Edit At(int position, int skip)
                {
                    int next = position + skip;
                    return new Edit
                    {
                        items = items, remove = position < 0, move = from >= 0 && gap >= 0,
                        left = position > 0 ? list[position - 1] : null,
                        right = position >= 0 && next < list.Count ? list[next] : null
                    };
                }

                string label = from < 0 ? "Add Bookmark" : gap < 0 ? "Remove Bookmark" : "Move Bookmark";
                Undo.IncrementCurrentGroup();
                RecordChange(SettingsLocalization.Text(label), At(from, items.Length), At(gap, 0));
            }

            protected override void Apply(string edit)
            {
                var change = JsonUtility.FromJson<Edit>(edit);
                if (change?.items == null) return;
                var store = ProjectDecoratorData.instance;
                var list = store.folderBookmarks;
                int Find(string entry) => entry == null ? -1 : list.FindIndex(item => item == entry);
                var insert = new List<string>();
                foreach (var entry in change.items)
                {
                    int index = Find(entry);
                    if (change.remove)
                    {
                        if (index >= 0) list.RemoveAt(index);
                    }
                    else if (change.move)
                    {
                        if (index < 0) continue;
                        insert.Add(list[index]);
                        list.RemoveAt(index);
                    }
                    else if (index < 0) insert.Add(entry);
                }
                if (insert.Count != 0)
                {
                    int next = Find(change.right);
                    int previous = Find(change.left);
                    list.InsertRange(next >= 0 ? next : previous >= 0 ? previous + 1 : list.Count, insert);
                }
                store.Persist();
            }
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
            index = Mathf.Clamp(index, 0, folderBookmarks.Count);
            BookmarkUndo.Record(folderBookmarks, added.ToArray(), -1, index);
            folderBookmarks.InsertRange(index, added);
            Persist();
            return true;
        }

        internal void RemoveBookmark(string guid)
        {
            int index = folderBookmarks.IndexOf(guid);
            if (index < 0)
                return;
            BookmarkUndo.Record(folderBookmarks, new[] { guid }, index, -1);
            folderBookmarks.RemoveAt(index);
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
            BookmarkUndo.Record(folderBookmarks, new[] { guid }, current, gap);
            folderBookmarks.RemoveAt(current);
            folderBookmarks.Insert(next, guid);
            Persist();
        }

        internal void Persist()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(GetFilePath()));
            Save(true);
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
