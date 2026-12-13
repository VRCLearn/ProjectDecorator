// Copyright (c) 2026 VRCLearn.
// Settings header and tab layout adapted from WooshiiDev/HierarchyDecorator.
// Original portions: Copyright (c) 2020 - 2024 Damian Slocombe. MIT License.
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal static class ProjectDecoratorPreferences
    {
        // Unity can derive the parent priority from any child. Keep each plugin in its own range.
        // UnityDecorator: Hierarchy 10-29, Inspector 30-49, Project 50-69, Animation 70-89.
        private const int MenuPriority = 50;
        private const string MenuRoot = "Tools/UnityDecorator/ProjectDecorator/";
        private const string LanguageMenu = MenuRoot + "Language/";
        private static int selectedTabIndex;

        [MenuItem(MenuRoot + "Settings", false, MenuPriority)]
        private static void OpenSettings() => SettingsService.OpenUserPreferences("Preferences/ProjectDecorator");

        [SettingsProvider]
        private static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Preferences/ProjectDecorator", SettingsScope.User)
            {
                label = "ProjectDecorator",
                guiHandler = _ => DrawSettings()
            };
        }

        private static void DrawSettings()
        {
            ProjectDecoratorSettings settings = ProjectDecoratorSettings.instance;
            bool restore;
            using (new EditorGUILayout.VerticalScope(ProjectDecoratorStyle.InspectorPadding))
            {
                SettingsLocalization.DrawLanguageSelector();
                using (new EditorGUILayout.VerticalScope(ProjectDecoratorStyle.TabBackground, GUILayout.MinHeight(32f)))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.LabelField(SettingsLocalization.Text("Project Settings"), ProjectDecoratorStyle.Title);
                        GUILayout.FlexibleSpace();
                        if (GUILayout.Button(SettingsLocalization.Text("GitHub Repository"), EditorStyles.miniButtonLeft))
                            Application.OpenURL("https://github.com/VRCLearn/ProjectDecorator/");
                        restore = GUILayout.Button(SettingsLocalization.Text("Restore Default Settings"), EditorStyles.miniButtonRight);
                    }
                    EditorGUILayout.Space(9f);
                    GUIContent general = SettingsLocalization.Content("General");
                    general.image = EditorGUIUtility.IconContent("d_CustomTool").image;
                    GUIContent visual = SettingsLocalization.Content("Visual");
                    visual.image = EditorGUIUtility.IconContent("d_InputField Icon").image;
                    selectedTabIndex = GUILayout.SelectionGrid(selectedTabIndex, new[] { general, visual }, 2, ProjectDecoratorStyle.TabButton);
                }
                using (new EditorGUILayout.VerticalScope(ProjectDecoratorStyle.TabBackground, GUILayout.MinHeight(32f)))
                {
                    EditorGUI.BeginChangeCheck();
                    if (selectedTabIndex == 0)
                    {
                        EditorGUILayout.LabelField(SettingsLocalization.Text("Folder Bookmarks"), ProjectDecoratorStyle.BoxHeader);
                        settings.navigationEnabled = EditorGUILayout.Toggle(SettingsLocalization.Content("Show Navigation Bar"), settings.navigationEnabled);
                        EditorGUILayout.HelpBox(SettingsLocalization.Text("Drag folders to the Project toolbar to bookmark them. Drag bookmarks to reorder."), MessageType.None);
                        EditorGUILayout.Space(9f);
                        EditorGUILayout.LabelField(SettingsLocalization.Text("Folder Shortcuts"), ProjectDecoratorStyle.BoxHeader);
                        settings.folderShortcuts = EditorGUILayout.Toggle(SettingsLocalization.Content("Enable Folder Shortcuts"), settings.folderShortcuts);
                        EditorGUILayout.HelpBox(SettingsLocalization.Text("E expands or collapses the selected folder. Shift+E isolates it. Ctrl/Cmd+Shift+E collapses all folders."), MessageType.None);
                    }
                    else
                    {
                        EditorGUILayout.LabelField(SettingsLocalization.Text("Folder Decorations"), ProjectDecoratorStyle.BoxHeader);
                        settings.decorationsEnabled = EditorGUILayout.Toggle(SettingsLocalization.Content("Enable Folder Decorations"), settings.decorationsEnabled);
                        using (new EditorGUI.DisabledScope(!settings.decorationsEnabled))
                            settings.automaticIcons = EditorGUILayout.Toggle(SettingsLocalization.Content("Automatic Folder Icons"), settings.automaticIcons);
                        settings.contentHints = EditorGUILayout.Toggle(SettingsLocalization.Content("Show Content Types"), settings.contentHints);
                        settings.twoLineNames = EditorGUILayout.Toggle(SettingsLocalization.Content("Two-Line Grid Names"), settings.twoLineNames);
                        EditorGUILayout.Space(9f);
                        EditorGUILayout.LabelField(SettingsLocalization.Text("Project Tree"), ProjectDecoratorStyle.BoxHeader);
                        settings.treeLines = EditorGUILayout.Toggle(SettingsLocalization.Content("Hierarchy Lines"), settings.treeLines);
                        using (new EditorGUI.IndentLevelScope())
                        using (new EditorGUI.DisabledScope(!settings.treeLines))
                        {
                            settings.treeLineColor = EditorGUILayout.ColorField(SettingsLocalization.Content("Line Color"), settings.treeLineColor);
                            GUIContent[] styles = { SettingsLocalization.Content("Solid"), SettingsLocalization.Content("Dashed"), SettingsLocalization.Content("Dotted") };
                            settings.branchStyle = (TreeLineStyle)EditorGUILayout.Popup(SettingsLocalization.Content("Direct Branches"), (int)settings.branchStyle, styles);
                            settings.ancestorStyle = (TreeLineStyle)EditorGUILayout.Popup(SettingsLocalization.Content("Ancestor Lines"), (int)settings.ancestorStyle, styles);
                            settings.horizontalLines = EditorGUILayout.Toggle(SettingsLocalization.Content("Horizontal Lines"), settings.horizontalLines);
                        }
                        settings.alternateRows = EditorGUILayout.Toggle(SettingsLocalization.Content("Alternating Tree Row Backgrounds"), settings.alternateRows);
                    }
                    if (EditorGUI.EndChangeCheck())
                        settings.Persist();
                }
            }
            if (restore)
            {
                RestoreDefaults();
                GUIUtility.ExitGUI();
            }
        }

        [MenuItem(MenuRoot + "Restore Default Settings…", false, MenuPriority + 18)]
        private static void RestoreDefaults()
        {
            if (EditorUtility.DisplayDialog(SettingsLocalization.Text("Restore Default Settings"),
                SettingsLocalization.Text("Restore the default Project settings?"),
                SettingsLocalization.Text("Restore"), SettingsLocalization.Text("Cancel")))
                ProjectDecoratorSettings.instance.RestoreDefaults();
        }

        private static void SelectLanguage(SettingsLanguage language)
        {
            SettingsLocalization.Language = language;
            InternalEditorUtility.RepaintAllViews();
        }

        [MenuItem(LanguageMenu + "Auto", false, MenuPriority + 1)]
        private static void AutoLanguage() => SelectLanguage(SettingsLanguage.Auto);
        [MenuItem(LanguageMenu + "English", false, MenuPriority + 2)]
        private static void EnglishLanguage() => SelectLanguage(SettingsLanguage.English);
        [MenuItem(LanguageMenu + "日本語", false, MenuPriority + 3)]
        private static void JapaneseLanguage() => SelectLanguage(SettingsLanguage.Japanese);
        [MenuItem(LanguageMenu + "한국어", false, MenuPriority + 4)]
        private static void KoreanLanguage() => SelectLanguage(SettingsLanguage.Korean);
        [MenuItem(LanguageMenu + "繁體中文", false, MenuPriority + 5)]
        private static void TraditionalLanguage() => SelectLanguage(SettingsLanguage.TraditionalChinese);
        [MenuItem(LanguageMenu + "简体中文", false, MenuPriority + 6)]
        private static void SimplifiedLanguage() => SelectLanguage(SettingsLanguage.SimplifiedChinese);
    }
}
