using CardGameWeaver.Core;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Drawer for CardFunctionStep managed references.
    ///
    /// The foldout arrow is given its own left side clearance so it does not
    /// collide with the step box when drawn inside a ReorderableList.
    /// </summary>
    [CustomPropertyDrawer(typeof(CardFunctionStep), true)]
    public class CardFunctionStepDrawer : PropertyDrawer
    {
        private const float Spacing = 4f;
        private const float BoxPadding = 8f;
        private const float FoldoutArrowClearance = -1f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            CardFunctionStep step = property.managedReferenceValue as CardFunctionStep;

            string stepName = GetStepDisplayName(step, label);
            string categoryName = GetStepCategoryName(step);

            SerializedProperty enabledProperty = property.FindPropertyRelative("Enabled");
            SerializedProperty storeResultAsProperty = property.FindPropertyRelative("StoreResultAs");

            EditorGUI.BeginProperty(position, label, property);

            Rect boxRect = new Rect(
                position.x + FoldoutArrowClearance,
                position.y,
                Mathf.Max(0f, position.width - FoldoutArrowClearance),
                position.height);

            GUI.Box(boxRect, GUIContent.none, CardGameWeaverEditorStyles.Box);

            Rect foldoutRect = new Rect(
                position.x,
                position.y + BoxPadding,
                position.width,
                EditorGUIUtility.singleLineHeight);

            property.isExpanded = EditorGUI.Foldout(
                foldoutRect,
                property.isExpanded,
                stepName,
                true);

            Rect currentRect = new Rect(
                boxRect.x + BoxPadding,
                boxRect.y + BoxPadding,
                boxRect.width - BoxPadding * 2f,
                EditorGUIUtility.singleLineHeight);

            currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;

            DrawHeaderSecondRow(
                currentRect,
                categoryName,
                enabledProperty);

            if (property.isExpanded)
            {
                float oldLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = GetResponsiveLabelWidth(currentRect.width);

                EditorGUI.indentLevel++;

                DrawStepChildProperties(
                    ref currentRect,
                    property,
                    storeResultAsProperty);

                if (storeResultAsProperty != null)
                {
                    DrawProperty(
                        ref currentRect,
                        storeResultAsProperty,
                        "Store Result As");
                }

                EditorGUI.indentLevel--;

                EditorGUIUtility.labelWidth = oldLabelWidth;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = BoxPadding;

            height += EditorGUIUtility.singleLineHeight;
            height += Spacing + EditorGUIUtility.singleLineHeight;

            if (property.isExpanded)
            {
                SerializedProperty storeResultAsProperty = property.FindPropertyRelative("StoreResultAs");

                height += GetStepChildPropertiesHeight(property, storeResultAsProperty);

                if (storeResultAsProperty != null)
                    height += GetPropertyHeight(storeResultAsProperty);
            }

            height += BoxPadding;

            return height;
        }

        private static void DrawHeaderSecondRow(
            Rect rect,
            string categoryName,
            SerializedProperty enabledProperty)
        {
            Rect categoryRect = new Rect(
                rect.x,
                rect.y,
                rect.width * 0.5f,
                EditorGUIUtility.singleLineHeight);

            EditorGUI.LabelField(
                categoryRect,
                categoryName,
                CardGameWeaverEditorStyles.MutedLabel);

            if (enabledProperty == null)
                return;

            Rect enabledRect = new Rect(
                rect.x + rect.width * 0.5f,
                rect.y,
                rect.width * 0.5f,
                EditorGUIUtility.singleLineHeight);

            EditorGUI.PropertyField(
                enabledRect,
                enabledProperty,
                new GUIContent("Enabled"));
        }

        private static void DrawStepChildProperties(
            ref Rect currentRect,
            SerializedProperty stepProperty,
            SerializedProperty storeResultAsProperty)
        {
            SerializedProperty iterator = stepProperty.Copy();
            SerializedProperty endProperty = iterator.GetEndProperty();

            int directChildDepth = stepProperty.depth + 1;
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren) &&
                   !SerializedProperty.EqualContents(iterator, endProperty))
            {
                enterChildren = false;

                if (iterator.depth != directChildDepth)
                    continue;

                if (ShouldSkipChildProperty(iterator, storeResultAsProperty))
                    continue;

                DrawProperty(
                    ref currentRect,
                    iterator,
                    ObjectNames.NicifyVariableName(iterator.name));
            }
        }

        private static float GetStepChildPropertiesHeight(
            SerializedProperty stepProperty,
            SerializedProperty storeResultAsProperty)
        {
            float height = 0f;

            SerializedProperty iterator = stepProperty.Copy();
            SerializedProperty endProperty = iterator.GetEndProperty();

            int directChildDepth = stepProperty.depth + 1;
            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren) &&
                   !SerializedProperty.EqualContents(iterator, endProperty))
            {
                enterChildren = false;

                if (iterator.depth != directChildDepth)
                    continue;

                if (ShouldSkipChildProperty(iterator, storeResultAsProperty))
                    continue;

                height += GetPropertyHeight(iterator);
            }

            return height;
        }

        private static bool ShouldSkipChildProperty(
            SerializedProperty property,
            SerializedProperty storeResultAsProperty)
        {
            if (property.name == "StepName")
                return true;

            if (property.name == "Enabled")
                return true;

            if (storeResultAsProperty != null &&
                SerializedProperty.EqualContents(property, storeResultAsProperty))
            {
                return true;
            }

            return false;
        }

        private static void DrawProperty(
            ref Rect currentRect,
            SerializedProperty property,
            string label)
        {
            currentRect.y += currentRect.height + Spacing;
            currentRect.height = EditorGUI.GetPropertyHeight(property, true);

            EditorGUI.PropertyField(
                currentRect,
                property,
                new GUIContent(label),
                true);
        }

        private static float GetPropertyHeight(SerializedProperty property)
        {
            return Spacing + EditorGUI.GetPropertyHeight(property, true);
        }

        private static string GetStepDisplayName(CardFunctionStep step, GUIContent fallbackLabel)
        {
            if (step == null)
                return fallbackLabel.text;

            CardFunctionMetadata metadata = FindMetadata(step);

            if (metadata != null && !string.IsNullOrWhiteSpace(metadata.DisplayName))
                return metadata.DisplayName;

            if (!string.IsNullOrWhiteSpace(step.StepName))
                return step.StepName;

            return ObjectNames.NicifyVariableName(step.GetType().Name);
        }

        private static string GetStepCategoryName(CardFunctionStep step)
        {
            if (step == null)
                return "Missing";

            CardFunctionMetadata metadata = FindMetadata(step);

            if (metadata != null)
                return metadata.Category.ToString();

            return "Function Step";
        }

        private static CardFunctionMetadata FindMetadata(CardFunctionStep step)
        {
            if (step == null)
                return null;

            System.Type stepType = step.GetType();

            foreach (CardFunctionMetadata metadata in CardFunctionRegistry.GetAllFunctions())
            {
                if (metadata.StepType == stepType)
                    return metadata;
            }

            return null;
        }

        private static float GetResponsiveLabelWidth(float availableWidth)
        {
            if (availableWidth < 260f)
                return 84f;

            if (availableWidth < 360f)
                return 110f;

            return 145f;
        }
    }
}