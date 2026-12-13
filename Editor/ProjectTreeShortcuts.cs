using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using static VRCLearn.ProjectDecorator.Editor.ProjectDecorator;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal static class ProjectTreeShortcuts
    {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        internal static void Handle(EditorWindow browser)
        {
            Event evt = Event.current;
            if (evt.type != EventType.KeyDown || evt.keyCode != KeyCode.E || evt.alt ||
                EditorWindow.focusedWindow != browser || EditorGUIUtility.editingTextField ||
                !ProjectDecoratorSettings.instance.folderShortcuts)
                return;
            bool action = Application.platform == RuntimePlatform.OSXEditor ? evt.command : evt.control;
            if ((evt.control || evt.command) && !(action && evt.shift))
                return;
            if ((bool)Call(Read(browser, "m_SearchFilter"), "IsSearching"))
                return;

            string field = (bool)Call(browser, "IsTwoColumns") ? "m_FolderTree" : "m_AssetTree";
            object tree = Read(browser, field);
            int[] selection = (int[])Call(tree, "GetSelection");
            int id = selection.Length == 1 ? selection[0] : 0;
            bool isolate = evt.shift && !action;
            if (!action && (id == 0 || !AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(id))))
                return;

            evt.Use();
            // Change expansion outside the native row traversal.
            FolderDecorationPopup.RunOnNextUpdate(() =>
            {
                if (browser == null || tree != Read(browser, field))
                    return;
                object data = Read(tree, "data");
                if (!isolate && !action)
                {
                    bool expanded = (bool)data.GetType().GetMethod("IsExpanded", Flags, null, new[] { typeof(int) }, null)
                        .Invoke(data, new object[] { id });
                    SetExpanded(data, id, !expanded);
                }
                else
                {
                    var keep = new List<int>();
                    foreach (int expanded in (int[])Call(data, "GetExpandedIDs"))
                    {
                        string path = AssetDatabase.GetAssetPath(expanded);
                        if (string.IsNullOrEmpty(path) || path == "Assets")
                            keep.Add(expanded);
                    }
                    if (isolate)
                    {
                        string path = AssetDatabase.GetAssetPath(id);
                        while (!string.IsNullOrEmpty(path) && path != "Assets" && path != "Packages")
                        {
                            UnityEngine.Object folder = AssetDatabase.LoadMainAssetAtPath(path);
                            if (folder != null)
                                keep.Add(folder.GetInstanceID());
                            int slash = path.LastIndexOf('/');
                            path = slash > 0 ? path.Substring(0, slash) : null;
                        }
                    }
                    Call(data, "SetExpandedIDs", keep.ToArray());
                }
                browser.Repaint();
            });
        }

        internal static void SetExpanded(object data, int id, bool expanded)
        {
            data.GetType().GetMethod("SetExpanded", Flags, null, new[] { typeof(int), typeof(bool) }, null)
                .Invoke(data, new object[] { id, expanded });
        }
    }
}
