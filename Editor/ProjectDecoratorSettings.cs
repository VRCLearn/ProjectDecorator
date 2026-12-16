using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    [FilePath("UserSettings/UnityDecorator/ProjectDecorator.Settings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class ProjectDecoratorSettings : ScriptableSingleton<ProjectDecoratorSettings>
    {
        [SerializeField] internal bool decorationsEnabled = true;
        [SerializeField] internal bool navigationEnabled = true;
        [SerializeField] internal bool showBookmarkNames = true;
        [SerializeField] internal bool alternateRows;
        [SerializeField] internal bool automaticIcons;
        [SerializeField] internal bool contentHints;
        [SerializeField] internal bool treeLines;
        [SerializeField] internal Color treeLineColor = Color.grey;
        [SerializeField] internal bool dashedAncestors = true;
        [SerializeField] internal bool horizontalLines = true;
        [SerializeField] internal bool twoLineNames;
        [SerializeField] internal bool folderShortcuts;

        [NonSerialized] private string persistedState;

        internal static event Action Changed;

        private void OnEnable() => persistedState = EditorJsonUtility.ToJson(this);

        internal void RestoreDefaults()
        {
            Undo.IncrementCurrentGroup();
            Undo.RecordObject(this, SettingsLocalization.Text("Restore Default Settings"));
            decorationsEnabled = true;
            navigationEnabled = true;
            showBookmarkNames = true;
            alternateRows = false;
            automaticIcons = false;
            contentHints = false;
            treeLines = false;
            treeLineColor = Color.grey;
            dashedAncestors = true;
            horizontalLines = true;
            twoLineNames = false;
            folderShortcuts = false;
            Persist();
        }
        internal void RefreshAfterUndo()
        {
            if (persistedState == EditorJsonUtility.ToJson(this))
                return;
            Persist();
        }

        internal void Persist()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(GetFilePath()));
            Save(true);
            persistedState = EditorJsonUtility.ToJson(this);
            Changed?.Invoke();
        }
    }
}
