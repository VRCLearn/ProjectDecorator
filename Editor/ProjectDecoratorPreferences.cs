// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using UnityEditor;
using UnityEngine;
using static VRCLearn.ProjectDecorator.Editor.SettingsLocalization;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal static class ProjectDecoratorPreferences
    {
        private const string Name = "ProjectDecorator";
        private const string Root = "Tools/UnityDecorator/" + Name + "/";
        private const string Path = "UnityDecorator/" + Name;
        // Unity may derive the parent priority from any child. Reserve 10–29 for
        // Hierarchy, 30–49 for Inspector, 50–69 for Project and 70–89 for Animation.
        private const int Order = 23;
        private static readonly DecoratorPanel Panel = new DecoratorPanel(Name,
            UnityDecoratorHome.Project, "General", "Visual");

        [MenuItem(Root + "Settings", false, Order)]
        private static void Open() => SettingsService.OpenUserPreferences(Path);

        [SettingsProvider]
        internal static SettingsProvider Provider() => new SettingsProvider(Path, SettingsScope.User)
        {
            guiHandler = _ => Render(),
            keywords = new System.Collections.Generic.HashSet<string> { Name, "Bookmarks", "Project Tree", "Folder", "Navigation" }
        };

        internal static void Render()
        {
            var s = ProjectDecoratorSettings.instance;
            int page = Panel.Begin(Restore);
            EditorGUI.BeginChangeCheck();
            if (page == 0)
            {
                Panel.Section("Folder Bookmarks");
                Panel.Toggle("Show Navigation Bar", ref s.navigationEnabled);
                using (new EditorGUI.DisabledScope(!s.navigationEnabled))
                    Panel.Toggle("Show Bookmark Names", ref s.showBookmarkNames);
                Panel.Tip("Drag folders to the Project toolbar to bookmark them. Drag bookmarks to reorder.");
                Panel.Section("Folder Shortcuts");
                Panel.Toggle("Enable Folder Shortcuts", ref s.folderShortcuts);
                Panel.Tip("E expands or collapses the selected folder. Shift+E isolates it. Ctrl/Cmd+Shift+E collapses all folders.");
            }
            else
            {
                Panel.Section("Folder Decorations");
                Panel.Toggle("Enable Folder Decorations", ref s.decorationsEnabled);
                using (new EditorGUI.DisabledScope(!s.decorationsEnabled))
                    Panel.Toggle("Automatic Folder Icons", ref s.automaticIcons);
                Panel.Toggle("Show Content Types", ref s.contentHints);
                Panel.Toggle("Two-Line Grid Names", ref s.twoLineNames);
                Panel.Section("Project Tree");
                Panel.Guides(ref s.treeLines, ref s.treeLineColor, ref s.branchStyle, ref s.ancestorStyle, ref s.horizontalLines);
                Panel.Toggle("Alternating Tree Row Backgrounds", ref s.alternateRows);
            }
            if (EditorGUI.EndChangeCheck())
                s.Persist();
        }

        [MenuItem(Root + "Restore Default Settings…", false, Order + 7)]
        private static void Restore()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"), Text("Restore the default Project settings?"),
                Text("Restore"), Text("Cancel")))
                ProjectDecoratorSettings.instance.RestoreDefaults();
        }

        private const string Locale = Root + "Language/";
        [MenuItem(Locale + "Auto", false, Order + 1)]
        private static void Auto() => Language = SettingsLanguage.Auto;
        [MenuItem(Locale + "English", false, Order + 2)]
        private static void English() => Language = SettingsLanguage.English;
        [MenuItem(Locale + "日本語", false, Order + 3)]
        private static void Japanese() => Language = SettingsLanguage.Japanese;
        [MenuItem(Locale + "한국어", false, Order + 4)]
        private static void Korean() => Language = SettingsLanguage.Korean;
        [MenuItem(Locale + "繁體中文", false, Order + 5)]
        private static void Traditional() => Language = SettingsLanguage.TraditionalChinese;
        [MenuItem(Locale + "简体中文", false, Order + 6)]
        private static void Simplified() => Language = SettingsLanguage.SimplifiedChinese;
    }
}
