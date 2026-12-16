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
        // Unity can take the parent priority from any child. Keep three consecutive
        // slots per tool in a high range so independently installed tools stay ordered.
        private const int Order = 100009;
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
            switch (Event.current.type)
            {
                case EventType.MouseDown:
                case EventType.MouseDrag:
                case EventType.MouseUp:
                case EventType.KeyDown:
                case EventType.ExecuteCommand:
                case EventType.DragPerform:
                    Undo.RecordObject(s, Name);
                    break;
            }
            EditorGUI.BeginChangeCheck();
            if (page == 0)
            {
                Panel.Section("Folder Bookmarks");
                Panel.Toggle("Show Navigation Bar", ref s.navigationEnabled);
                using (new EditorGUI.DisabledScope(!s.navigationEnabled))
                    Panel.Toggle("Show Bookmark Names", ref s.showBookmarkNames);
                Panel.Tip("Drag folders to bookmark them. Drag to reorder, middle-click to remove.");
                Panel.Section("Folder Shortcuts");
                Panel.Toggle("Enable Folder Shortcuts", ref s.folderShortcuts);
                using (new EditorGUI.DisabledScope(!s.folderShortcuts))
                {
                    Panel.Shortcut("Expand or Collapse", "E");
                    Panel.Shortcut("Isolate Branch", "Shift + E");
                    Panel.Shortcut("Collapse All Branches", Application.platform == RuntimePlatform.OSXEditor ? "Cmd + Shift + E" : "Ctrl + Shift + E");
                }
            }
            else
            {
                Panel.Section("Folder Decorations");
                Panel.Toggle("Enable Folder Decorations", ref s.decorationsEnabled, Text("Alt + Click"));
                using (new EditorGUI.DisabledScope(!s.decorationsEnabled))
                    Panel.Toggle("Automatic Folder Icons", ref s.automaticIcons);
                Panel.Tip("Folder colors and icons are personal. Hold Alt when choosing a color to include subfolders.");
                Panel.Toggle("Show Content Types", ref s.contentHints);
                Panel.Toggle("Two-Line Grid Names", ref s.twoLineNames);
                Panel.Section("Project Tree");
                Panel.Guides(ref s.treeLines, ref s.treeLineColor, ref s.dashedAncestors, ref s.horizontalLines);
                Panel.Toggle("Alternating Tree Row Backgrounds", ref s.alternateRows);
            }
            if (EditorGUI.EndChangeCheck())
                s.Persist();
        }

        [MenuItem(Root + "Restore Default Settings…", false, Order + 2)]
        private static void Restore()
        {
            if (EditorUtility.DisplayDialog(Text("Restore Default Settings"),
                    string.Format(Text("Restore the default settings for {0}? Your data, language and other tools’ settings will be kept."), Name),
                    Text("Restore"), Text("Cancel")))
                ProjectDecoratorSettings.instance.RestoreDefaults();
        }

        private const string Locale = Root + "Language/";
        [MenuItem(Locale + "Auto", false, Order + 1)]
        private static void Auto() => Language = SettingsLanguage.Auto;
        [MenuItem(Locale + "English", false, Order + 1)]
        private static void English() => Language = SettingsLanguage.English;
        [MenuItem(Locale + "日本語", false, Order + 1)]
        private static void Japanese() => Language = SettingsLanguage.Japanese;
        [MenuItem(Locale + "한국어", false, Order + 1)]
        private static void Korean() => Language = SettingsLanguage.Korean;
        [MenuItem(Locale + "繁體中文", false, Order + 1)]
        private static void Traditional() => Language = SettingsLanguage.TraditionalChinese;
        [MenuItem(Locale + "简体中文", false, Order + 1)]
        private static void Simplified() => Language = SettingsLanguage.SimplifiedChinese;

        [MenuItem(Locale + "Auto", true)]
        [MenuItem(Locale + "English", true)]
        [MenuItem(Locale + "日本語", true)]
        [MenuItem(Locale + "한국어", true)]
        [MenuItem(Locale + "繁體中文", true)]
        [MenuItem(Locale + "简体中文", true)]
        private static bool CheckLanguage()
        {
            for (int i = 0; i < LanguageNames.Length; ++i)
                Menu.SetChecked(Locale + LanguageNames[i], i == (int)Language);
            return true;
        }
    }
}
