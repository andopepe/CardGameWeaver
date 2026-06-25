using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Custom inspector drawer for CardMetadataEntry.
    ///
    /// Only shows the value field that matches the selected metadata value type.
    /// This keeps card metadata cleaner when authoring cards in Unity.
    /// </summary>
    [CustomPropertyDrawer(typeof(CardMetadataEntry))]
    public class CardMetadataEntryDrawer : PropertyDrawer
    {
        private const float Spacing = 2f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty keyProperty = property.FindPropertyRelative("key");
            SerializedProperty valueTypeProperty = property.FindPropertyRelative("valueType");

            SerializedProperty intValueProperty = property.FindPropertyRelative("intValue");
            SerializedProperty floatValueProperty = property.FindPropertyRelative("floatValue");
            SerializedProperty stringValueProperty = property.FindPropertyRelative("stringValue");
            SerializedProperty boolValueProperty = property.FindPropertyRelative("boolValue");

            EditorGUI.BeginProperty(position, label, property);

            Rect currentRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight);

            string foldoutLabel = string.IsNullOrWhiteSpace(keyProperty.stringValue)
                ? label.text
                : keyProperty.stringValue;

            property.isExpanded = EditorGUI.Foldout(
                currentRect,
                property.isExpanded,
                foldoutLabel,
                true);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                EditorGUI.PropertyField(currentRect, keyProperty);

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                EditorGUI.PropertyField(currentRect, valueTypeProperty);

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;

                CardMetadataValueType valueType =
                    (CardMetadataValueType)valueTypeProperty.enumValueIndex;

                switch (valueType)
                {
                    case CardMetadataValueType.Int:
                        EditorGUI.PropertyField(currentRect, intValueProperty, new GUIContent("Value"));
                        break;

                    case CardMetadataValueType.Float:
                        EditorGUI.PropertyField(currentRect, floatValueProperty, new GUIContent("Value"));
                        break;

                    case CardMetadataValueType.String:
                        EditorGUI.PropertyField(currentRect, stringValueProperty, new GUIContent("Value"));
                        break;

                    case CardMetadataValueType.Bool:
                        EditorGUI.PropertyField(currentRect, boolValueProperty, new GUIContent("Value"));
                        break;
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded)
                return EditorGUIUtility.singleLineHeight;

            int rowCount = 4;

            return rowCount * EditorGUIUtility.singleLineHeight
                   + (rowCount - 1) * Spacing;
        }
    }
}