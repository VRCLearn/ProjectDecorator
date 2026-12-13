using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.ProjectDecorator.Editor
{
    internal sealed class ProjectGridLabel
    {
        private readonly GUIContent content;
        private readonly float width;
        private static GUIStyle style;

        internal ProjectGridLabel(string path, bool folder, float width)
        {
            this.width = width;
            if (style == null)
                style = new GUIStyle(GUI.skin.FindStyle("ProjectBrowserGridLabel")) { fixedHeight = 0, alignment = TextAnchor.MiddleCenter, wordWrap = false };
            string name = folder ? Path.GetFileName(path) : Path.GetFileNameWithoutExtension(path);
            if (Fits(name) || string.IsNullOrEmpty(name))
                return;
            // Avoid breaking surrogate pairs and combining characters.
            int[] starts = StringInfo.ParseCombiningCharacters(name);
            int split = FitPrefix(name, starts, 0, string.Empty);
            if (split < 1)
                return;
            for (int i = split; i >= 1; i--)
            {
                char before = name[starts[i] - 1];
                bool boundary = " ._-".IndexOf(before) >= 0 || (char.IsLower(before) && char.IsUpper(name[starts[i]]));
                if (boundary && Fits(name.Substring(starts[i])))
                {
                    split = i;
                    break;
                }
            }
            string second = name.Substring(starts[split]);
            if (!Fits(second))
            {
                int end = FitPrefix(name, starts, split, "…");
                second = name.Substring(starts[split], starts[end] - starts[split]) + "…";
            }
            content = new GUIContent(name.Substring(0, starts[split]).TrimEnd() + "\n" + second.TrimStart(), path);
        }

        private int FitPrefix(string text, int[] starts, int from, string suffix)
        {
            int low = from, high = starts.Length;
            while (low + 1 < high)
            {
                int mid = (low + high) / 2;
                if (Fits(text.Substring(starts[from], starts[mid] - starts[from]) + suffix))
                    low = mid;
                else
                    high = mid;
            }
            return low;
        }

        private bool Fits(string text) => style.CalcSize(new GUIContent(text)).x <= width;

        internal bool Matches(float availableWidth) => width == availableWidth;

        internal void Draw(Rect tile, bool selected, bool focused)
        {
            if (content == null)
                return;
            float height = GUI.skin.FindStyle("ProjectBrowserGridLabel").fixedHeight;
            Rect label = new Rect(tile.center.x - width / 2, tile.yMax - height + 1, width, height * 2);
            GUI.skin.FindStyle("ProjectBrowserIconAreaBg").Draw(label, false, false, false, false);
            style.Draw(label, content, false, false, selected, focused);
        }
    }
}
