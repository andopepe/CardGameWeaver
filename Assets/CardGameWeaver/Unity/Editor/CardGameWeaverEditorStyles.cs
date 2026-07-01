using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Shared editor UI helpers for CardGameWeaver.
    ///
    /// These helpers keep custom inspectors and property drawers visually consistent.
    /// </summary>
    public static class CardGameWeaverEditorStyles
    {
        private static GUIStyle sectionHeaderStyle;
        private static GUIStyle smallHeaderStyle;
        private static GUIStyle boxStyle;
        private static GUIStyle mutedLabelStyle;

        public const float MaxInspectorContentWidth = 540f;
        public const float MaxDrawerContentWidth = 460f;

        public static GUIStyle SectionHeader
        {
            get
            {
                if (sectionHeaderStyle == null)
                {
                    sectionHeaderStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize = 13,
                        fixedHeight = 22f
                    };
                }

                return sectionHeaderStyle;
            }
        }

        public static GUIStyle SmallHeader
        {
            get
            {
                if (smallHeaderStyle == null)
                {
                    smallHeaderStyle = new GUIStyle(EditorStyles.boldLabel)
                    {
                        fontSize = 11
                    };
                }

                return smallHeaderStyle;
            }
        }

        public static GUIStyle Box
        {
            get
            {
                if (boxStyle == null)
                {
                    boxStyle = new GUIStyle(EditorStyles.helpBox)
                    {
                        padding = new RectOffset(8, 8, 6, 6),
                        margin = new RectOffset(0, 0, 4, 4)
                    };
                }

                return boxStyle;
            }
        }

        public static GUIStyle MutedLabel
        {
            get
            {
                if (mutedLabelStyle == null)
                {
                    mutedLabelStyle = new GUIStyle(EditorStyles.label)
                    {
                        wordWrap = true
                    };

                    mutedLabelStyle.normal.textColor = EditorGUIUtility.isProSkin
                        ? new Color(0.68f, 0.68f, 0.68f)
                        : new Color(0.34f, 0.34f, 0.34f);
                }

                return mutedLabelStyle;
            }
        }

        public static Rect LimitWidth(Rect rect, float maxWidth)
        {
            if (rect.width <= maxWidth)
                return rect;

            rect.width = maxWidth;
            return rect;
        }

        public static void DrawSectionHeader(string text)
        {
            EditorGUILayout.Space(6f);
            EditorGUILayout.LabelField(text, SectionHeader);
        }

        public static void DrawSmallHeader(string text)
        {
            EditorGUILayout.LabelField(text, SmallHeader);
        }

        public static void DrawMutedHelp(string text)
        {
            EditorGUILayout.LabelField(text, MutedLabel);
        }

        public static void DrawSeparator()
        {
            Rect rect = EditorGUILayout.GetControlRect(false, 1f);
            rect.height = 1f;

            Color color = EditorGUIUtility.isProSkin
                ? new Color(0.26f, 0.26f, 0.26f)
                : new Color(0.7f, 0.7f, 0.7f);

            EditorGUI.DrawRect(rect, color);
            EditorGUILayout.Space(4f);
        }
    }
}
