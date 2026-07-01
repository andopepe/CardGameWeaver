using CardGameWeaver.Core;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Compact drawer for CardFilterMetadataComparison.
    /// </summary>
    [CustomPropertyDrawer(typeof(CardFilterMetadataComparison))]
    public class CardFilterMetadataComparisonDrawer : PropertyDrawer
    {
        private const float Spacing = 2f;
        private const float BoxPadding = 4f;

        private static float WarningBoxHeight =>
            EditorGUIUtility.singleLineHeight * 2f + 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty metadataKeyProperty = property.FindPropertyRelative("MetadataKey");
            SerializedProperty comparisonTypeProperty = property.FindPropertyRelative("ComparisonType");
            SerializedProperty compareValueProperty = property.FindPropertyRelative("CompareValue");

            EditorGUI.BeginProperty(position, label, property);

            Rect boxRect = new Rect(
                position.x,
                position.y,
                position.width,
                position.height);

            GUI.Box(boxRect, GUIContent.none, CardGameWeaverEditorStyles.Box);

            Rect currentRect = new Rect(
                boxRect.x + BoxPadding,
                boxRect.y + BoxPadding,
                boxRect.width - BoxPadding * 2f,
                EditorGUIUtility.singleLineHeight);

            string foldoutLabel = GetFoldoutLabel(
                label,
                metadataKeyProperty,
                comparisonTypeProperty);

            property.isExpanded = EditorGUI.Foldout(
                currentRect,
                property.isExpanded,
                foldoutLabel,
                true);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                EditorGUI.PropertyField(
                    currentRect,
                    metadataKeyProperty,
                    new GUIContent("Metadata Key"));

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                EditorGUI.PropertyField(
                    currentRect,
                    comparisonTypeProperty,
                    new GUIContent("Comparison"));

                CardMetadataComparisonType comparisonType =
                    (CardMetadataComparisonType)comparisonTypeProperty.enumValueIndex;

                if (comparisonType != CardMetadataComparisonType.Exists &&
                    comparisonType != CardMetadataComparisonType.DoesNotExist)
                {
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    currentRect.height = EditorGUI.GetPropertyHeight(compareValueProperty, true);

                    EditorGUI.PropertyField(
                        currentRect,
                        compareValueProperty,
                        new GUIContent("Compare Value"),
                        true);
                }

                if (string.IsNullOrWhiteSpace(metadataKeyProperty.stringValue))
                {
                    currentRect.y += currentRect.height + Spacing;
                    currentRect.height = WarningBoxHeight;

                    EditorGUI.HelpBox(
                        currentRect,
                        "Metadata comparisons need a metadata key.",
                        MessageType.Warning);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = BoxPadding;
            height += EditorGUIUtility.singleLineHeight;

            if (!property.isExpanded)
            {
                height += BoxPadding;
                return height;
            }

            SerializedProperty metadataKeyProperty = property.FindPropertyRelative("MetadataKey");
            SerializedProperty comparisonTypeProperty = property.FindPropertyRelative("ComparisonType");
            SerializedProperty compareValueProperty = property.FindPropertyRelative("CompareValue");

            CardMetadataComparisonType comparisonType =
                (CardMetadataComparisonType)comparisonTypeProperty.enumValueIndex;

            height += Spacing + EditorGUIUtility.singleLineHeight;
            height += Spacing + EditorGUIUtility.singleLineHeight;

            if (comparisonType != CardMetadataComparisonType.Exists &&
                comparisonType != CardMetadataComparisonType.DoesNotExist)
                height += Spacing + EditorGUI.GetPropertyHeight(compareValueProperty, true);

            if (string.IsNullOrWhiteSpace(metadataKeyProperty.stringValue))
                height += Spacing + WarningBoxHeight;

            height += BoxPadding;

            return height;
        }

        private static string GetFoldoutLabel(
            GUIContent fallbackLabel,
            SerializedProperty metadataKeyProperty,
            SerializedProperty comparisonTypeProperty)
        {
            if (string.IsNullOrWhiteSpace(metadataKeyProperty.stringValue))
                return fallbackLabel.text;

            CardMetadataComparisonType comparisonType =
                (CardMetadataComparisonType)comparisonTypeProperty.enumValueIndex;

            return $"{metadataKeyProperty.stringValue} {ObjectNames.NicifyVariableName(comparisonType.ToString())}";
        }
    }
}