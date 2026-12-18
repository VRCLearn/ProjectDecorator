using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    // Only visible folders are queued. Resolve asset types in batches outside OnGUI.
    internal static class FolderContents
    {
        private const double UpdateBudget = 0.0015;
        private static readonly Dictionary<string, GUIContent[]> Cache = new Dictionary<string, GUIContent[]>();
        private static readonly Queue<string> Pending = new Queue<string>();
        private static readonly Dictionary<Type, int> Counts = new Dictionary<Type, int>();
        private static readonly Queue<string> Remaining = new Queue<string>();

        internal static void Invalidate()
        {
            EditorApplication.update -= Process;
            Cache.Clear();
            Pending.Clear();
            Counts.Clear();
            Remaining.Clear();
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
                if (Remaining.Count == 0)
                {
                    string path = AssetDatabase.GUIDToAssetPath(Pending.Peek());
                    if (!AssetDatabase.IsValidFolder(path))
                    {
                        Pending.Dequeue();
                        continue;
                    }
                    // A refresh invalidates HierarchyProperty even when projectChanged
                    // has not fired. Only GUIDs may survive into the next update.
                    var iterator = new HierarchyProperty(path, false);
                    while (iterator.Next(Array.Empty<int>()))
                    {
                        if (!iterator.isFolder && iterator.isMainRepresentation)
                            Remaining.Enqueue(iterator.guid);
                    }
                }

                if (Remaining.Count > 0)
                {
                    string assetPath = AssetDatabase.GUIDToAssetPath(Remaining.Dequeue());
                    Type type = string.IsNullOrEmpty(assetPath) ? null : AssetDatabase.GetMainAssetTypeAtPath(assetPath);
                    if (type != null)
                    {
                        Counts.TryGetValue(type, out int count);
                        Counts[type] = count + 1;
                    }
                    if (Remaining.Count > 0)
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
            }

            if (Pending.Count == 0)
                EditorApplication.update -= Process;
            if (repaint)
                EditorApplication.RepaintProjectWindow();
        }
    }
}
