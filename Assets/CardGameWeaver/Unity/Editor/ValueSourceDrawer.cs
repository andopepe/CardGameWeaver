using CardGameWeaver.Core;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Custom inspector drawer for ValueSource.
    /// 
    /// This drawer avoids a nested foldout so fields like Input and Amount feel
    /// like part of the current function step instead of separate folders.
    /// </summary>
    [CustomPropertyDrawer(typeof(ValueSource))]
    public class ValueSourceDrawer : PropertyDrawer
    {
        private const float Spacing = 2f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty sourceTypeProperty = property.FindPropertyRelative("SourceType");
            SerializedProperty constantTypeProperty = property.FindPropertyRelative("ConstantType");

            SerializedProperty constantIntValueProperty = property.FindPropertyRelative("ConstantIntValue");
            SerializedProperty constantFloatValueProperty = property.FindPropertyRelative("ConstantFloatValue");
            SerializedProperty constantStringValueProperty = property.FindPropertyRelative("ConstantStringValue");
            SerializedProperty constantBoolValueProperty = property.FindPropertyRelative("ConstantBoolValue");

            SerializedProperty variableNameProperty = property.FindPropertyRelative("VariableName");
            SerializedProperty metadataKeyProperty = property.FindPropertyRelative("MetadataKey");
            SerializedProperty playerVariableNameProperty = property.FindPropertyRelative("PlayerVariableName");
            SerializedProperty gameVariableNameProperty = property.FindPropertyRelative("GameVariableName");
            SerializedProperty playerIdProperty = property.FindPropertyRelative("PlayerId");

            EditorGUI.BeginProperty(position, label, property);

            Rect currentRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight);

            string labelPrefix = label.text;

            EditorGUI.PropertyField(
                currentRect,
                sourceTypeProperty,
                new GUIContent($"{labelPrefix} Source"));

            ValueSourceType sourceType = (ValueSourceType)sourceTypeProperty.enumValueIndex;

            switch (sourceType)
            {
                case ValueSourceType.Constant:
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(
                        currentRect,
                        constantTypeProperty,
                        new GUIContent($"{labelPrefix} Type"));

                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    DrawConstantValueField(
                        currentRect,
                        labelPrefix,
                        (ValueConstantType)constantTypeProperty.enumValueIndex,
                        constantIntValueProperty,
                        constantFloatValueProperty,
                        constantStringValueProperty,
                        constantBoolValueProperty);
                    break;

                case ValueSourceType.NamedVariable:
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(
                        currentRect,
                        variableNameProperty,
                        new GUIContent($"{labelPrefix} Variable"));
                    break;

                case ValueSourceType.PreviousResult:
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.LabelField(
                        currentRect,
                        $"{labelPrefix} uses the previous function result.",
                        CardGameWeaverEditorStyles.MutedLabel);
                    break;

                case ValueSourceType.CardMetadata:
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(
                        currentRect,
                        metadataKeyProperty,
                        new GUIContent($"{labelPrefix} Metadata Key"));
                    break;

                case ValueSourceType.PlayerVariable:
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(
                        currentRect,
                        playerIdProperty,
                        new GUIContent($"{labelPrefix} Player Id"));

                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(
                        currentRect,
                        playerVariableNameProperty,
                        new GUIContent($"{labelPrefix} Variable"));
                    break;

                case ValueSourceType.GameVariable:
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(
                        currentRect,
                        gameVariableNameProperty,
                        new GUIContent($"{labelPrefix} Variable"));
                    break;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            SerializedProperty sourceTypeProperty = property.FindPropertyRelative("SourceType");
            ValueSourceType sourceType = (ValueSourceType)sourceTypeProperty.enumValueIndex;

            int rowCount = sourceType switch
            {
                ValueSourceType.Constant => 3,
                ValueSourceType.NamedVariable => 2,
                ValueSourceType.PreviousResult => 2,
                ValueSourceType.CardMetadata => 2,
                ValueSourceType.PlayerVariable => 3,
                ValueSourceType.GameVariable => 2,
                _ => 1
            };

            return rowCount * EditorGUIUtility.singleLineHeight
                   + (rowCount - 1) * Spacing;
        }

        private static void DrawConstantValueField(
            Rect rect,
            string labelPrefix,
            ValueConstantType constantType,
            SerializedProperty intValueProperty,
            SerializedProperty floatValueProperty,
            SerializedProperty stringValueProperty,
            SerializedProperty boolValueProperty)
        {
            switch (constantType)
            {
                case ValueConstantType.Int:
                    EditorGUI.PropertyField(rect, intValueProperty, new GUIContent($"{labelPrefix} Value"));
                    break;

                case ValueConstantType.Float:
                    EditorGUI.PropertyField(rect, floatValueProperty, new GUIContent($"{labelPrefix} Value"));
                    break;

                case ValueConstantType.String:
                    EditorGUI.PropertyField(rect, stringValueProperty, new GUIContent($"{labelPrefix} Value"));
                    break;

                case ValueConstantType.Bool:
                    EditorGUI.PropertyField(rect, boolValueProperty, new GUIContent($"{labelPrefix} Value"));
                    break;
            }
        }
    }
}