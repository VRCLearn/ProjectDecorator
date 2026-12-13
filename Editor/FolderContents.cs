using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    // Only folders requested by visible items are queued. A single iterator can
    // span updates, so a large import folder never needs a full scan in OnGUI.
    internal static class FolderContents
    {
        private const double UpdateBudget = 0.0015;
        private static readonly Dictionary<string, GUIContent[]> Cache = new Dictionary<string, GUIContent[]>();
        private static readonly Queue<string> Pending = new Queue<string>();
        private static readonly Dictionary<Type, int> Counts = new Dictionary<Type, int>();
        private static HierarchyProperty iterator;

        internal static void Invalidate()
        {
            EditorApplication.update -= Process;
            Cache.Clear();
            Pending.Clear();
            Counts.Clear();
            iterator = null;
        }

        internal static GUIContent[] Get(string guid)
        {
            if (!Cache.TryGetValue(guid, out GUIContent[] icons))
            {
                icons = Array.Empty<GUIContent>();
                Cache.Add(guid, icons);
                if (Pending.Count == 0)
                    EditorApplication.update += Process;
                Pending.Enqueue(guid);
            }
            return icons;
        }

        private static void Process()
        {
            if (EditorApplication.isUpdating || EditorApplication.isCompiling)
                return;

            bool repaint = false;
            double stop = EditorApplication.timeSinceStartup + UpdateBudget;
            while (Pending.Count > 0 && EditorApplication.timeSinceStartup < stop)
            {
                if (iterator == null)
                {
                    string path = AssetDatabase.GUIDToAssetPath(Pending.Peek());
                    if (!AssetDatabase.IsValidFolder(path))
                    {
                        Pending.Dequeue();
                        continue;
                    }
                    iterator = new HierarchyProperty(path, false);
                }

                // No expanded children: skip nested folders and sub-assets.
                if (iterator.Next(Array.Empty<int>()))
                {
                    if (iterator.isFolder || !iterator.isMainRepresentation)
                        continue;
                    Type type = AssetDatabase.GetMainAssetTypeAtPath(AssetDatabase.GUIDToAssetPath(iterator.guid));
                    if (type == null)
                        continue;
                    Counts.TryGetValue(type, out int count);
                    Counts[type] = count + 1;
                    continue;
                }

                string guid = Pending.Dequeue();
                if (Counts.Count > 0)
                {
                    var types = new List<Type>(Counts.Keys);
                    types.Sort((a, b) => Counts[a] == Counts[b]
                        ? string.CompareOrdinal(a.FullName, b.FullName) : Counts[b].CompareTo(Counts[a]));
                    var icons = new List<GUIContent>();
                    foreach (Type type in types)
                    {
                        Texture icon = AssetPreview.GetMiniTypeThumbnail(type);
                        if (icon != null)
                            icons.Add(new GUIContent(icon, type.Name + " × " + Counts[type]));
                        if (icons.Count == 3)
                            break;
                    }
                    Cache[guid] = icons.ToArray();
                    repaint = true;
                }
                Counts.Clear();
                iterator = null;
            }

            if (Pending.Count == 0)
                EditorApplication.update -= Process;
            if (repaint)
                EditorApplication.RepaintProjectWindow();
        }
    }
}
