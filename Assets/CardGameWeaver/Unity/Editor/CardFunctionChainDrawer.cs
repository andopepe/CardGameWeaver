using System.Collections.Generic;
using CardGameWeaver.Core;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Custom drawer for UnityCardFunctionChain.
    ///
    /// Function steps use a ReorderableList so steps can be reordered by dragging.
    /// Step type replacement lives in the right click context menu to keep the
    /// normal chain view less cluttered.
    /// </summary>
    [CustomPropertyDrawer(typeof(UnityCardFunctionChain))]
    public class CardFunctionChainDrawer : PropertyDrawer
    {
        private const float Spacing = 4f;
        private const float BoxPadding = 8f;
        private const float HeaderBottomSpacing = 3f;

        private static readonly Dictionary<string, ReorderableList> StepLists = new();

        private static float ValidationWarningHeight =>
            EditorGUIUtility.singleLineHeight * 2f + 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty chainNameProperty = property.FindPropertyRelative("chainName");
            SerializedProperty triggerProperty = property.FindPropertyRelative("trigger");
            SerializedProperty stepsProperty = property.FindPropertyRelative("steps");

            EditorGUI.BeginProperty(position, label, property);

            Rect headerRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight);

            string foldoutLabel = string.IsNullOrWhiteSpace(chainNameProperty.stringValue)
                ? "Unnamed Function Chain"
                : chainNameProperty.stringValue;

            property.isExpanded = EditorGUI.Foldout(
                headerRect,
                property.isExpanded,
                foldoutLabel,
                true);

            if (property.isExpanded)
            {
                float boxWidth = Mathf.Min(
                    Mathf.Max(0f, position.width - 8f),
                    CardGameWeaverEditorStyles.MaxDrawerContentWidth);

                Rect boxRect = new Rect(
                    position.x + 4f,
                    headerRect.yMax + HeaderBottomSpacing,
                    boxWidth,
                    position.height - EditorGUIUtility.singleLineHeight - HeaderBottomSpacing);

                GUI.Box(boxRect, GUIContent.none, CardGameWeaverEditorStyles.Box);

                Rect currentRect = new Rect(
                    boxRect.x + BoxPadding,
                    boxRect.y + BoxPadding,
                    boxRect.width - BoxPadding * 2f,
                    EditorGUIUtility.singleLineHeight);

                float oldLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = GetResponsiveLabelWidth(currentRect.width);

                EditorGUI.indentLevel++;

                EditorGUI.PropertyField(
                    currentRect,
                    chainNameProperty,
                    new GUIContent("Chain Name"));

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                currentRect.height = EditorGUIUtility.singleLineHeight;

                EditorGUI.PropertyField(
                    currentRect,
                    triggerProperty,
                    new GUIContent("Trigger"));

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                currentRect.height = GetStepsListHeight(property, stepsProperty);

                ReorderableList stepsList = GetOrCreateStepsList(property, stepsProperty);
                stepsList.DoList(currentRect);

                float validationHeight = GetChainValidationHeight(stepsProperty);

                if (validationHeight > 0f)
                {
                    currentRect.y += currentRect.height + Spacing;
                    currentRect.height = validationHeight;

                    DrawChainValidationWarnings(currentRect, stepsProperty);
                }

                EditorGUI.indentLevel--;

                EditorGUIUtility.labelWidth = oldLabelWidth;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            float height = EditorGUIUtility.singleLineHeight;

            if (!property.isExpanded)
                return height;

            SerializedProperty stepsProperty = property.FindPropertyRelative("steps");

            height += HeaderBottomSpacing;
            height += BoxPadding;

            height += EditorGUIUtility.singleLineHeight;
            height += Spacing + EditorGUIUtility.singleLineHeight;
            height += Spacing + GetStepsListHeight(property, stepsProperty);

            float validationHeight = GetChainValidationHeight(stepsProperty);

            if (validationHeight > 0f)
                height += Spacing + validationHeight;

            height += BoxPadding;

            return height;
        }

        private static ReorderableList GetOrCreateStepsList(
            SerializedProperty chainProperty,
            SerializedProperty stepsProperty)
        {
            string key = GetListKey(chainProperty);

            if (StepLists.TryGetValue(key, out ReorderableList existingList))
            {
                existingList.serializedProperty = stepsProperty;
                return existingList;
            }

            ReorderableList list = new ReorderableList(
                stepsProperty.serializedObject,
                stepsProperty,
                true,
                true,
                true,
                true);

            list.drawHeaderCallback = rect =>
            {
                EditorGUI.LabelField(
                    rect,
                    $"Steps ({list.serializedProperty.arraySize})",
                    CardGameWeaverEditorStyles.SmallHeader);
            };

            list.drawElementCallback = (rect, index, isActive, isFocused) =>
            {
                DrawStepElement(rect, list.serializedProperty, index);
            };

            list.elementHeightCallback = index =>
            {
                return GetStepElementHeight(list.serializedProperty, index);
            };

            list.onAddDropdownCallback = (buttonRect, reorderableList) =>
            {
                ShowAddStepMenu(reorderableList.serializedProperty);
            };

            list.onRemoveCallback = reorderableList =>
            {
                RemoveSelectedStep(reorderableList);
            };

            StepLists[key] = list;

            return list;
        }

        private static void DrawStepElement(
            Rect rect,
            SerializedProperty stepsProperty,
            int index)
        {
            SerializedProperty stepProperty = stepsProperty.GetArrayElementAtIndex(index);

            rect.y += 2f;
            rect.height -= 4f;

            if (Event.current.type == EventType.ContextClick &&
                rect.Contains(Event.current.mousePosition))
            {
                ShowStepContextMenu(stepsProperty, index, stepProperty);
                Event.current.Use();
            }

            Rect stepRect = new Rect(
                rect.x,
                rect.y,
                rect.width,
                GetStepPropertyHeight(stepProperty));

            if (stepProperty.managedReferenceValue == null)
            {
                EditorGUI.HelpBox(
                    stepRect,
                    "Missing function step. Replace this entry with a valid step type or remove it.",
                    MessageType.Warning);
            }
            else
            {
                EditorGUI.PropertyField(stepRect, stepProperty, true);
            }
        }

        private static float GetStepsListHeight(
            SerializedProperty chainProperty,
            SerializedProperty stepsProperty)
        {
            ReorderableList stepsList = GetOrCreateStepsList(chainProperty, stepsProperty);
            return stepsList.GetHeight();
        }

        private static float GetStepElementHeight(
            SerializedProperty stepsProperty,
            int index)
        {
            SerializedProperty stepProperty = stepsProperty.GetArrayElementAtIndex(index);

            float height = 0f;
            height += GetStepPropertyHeight(stepProperty);
            height += 6f;

            return height;
        }

        private static float GetStepPropertyHeight(SerializedProperty stepProperty)
        {
            if (stepProperty.managedReferenceValue == null)
                return EditorGUIUtility.singleLineHeight * 2f;

            return EditorGUI.GetPropertyHeight(stepProperty, true);
        }

        private static void RemoveSelectedStep(ReorderableList list)
        {
            if (list.index < 0 || list.index >= list.serializedProperty.arraySize)
                return;

            RemoveStepAtIndex(list.serializedProperty, list.index);

            list.index = Mathf.Clamp(
                list.index,
                0,
                list.serializedProperty.arraySize - 1);
        }

        private static void RemoveStepAtIndex(SerializedProperty stepsProperty, int index)
        {
            if (index < 0 || index >= stepsProperty.arraySize)
                return;

            stepsProperty.serializedObject.Update();
            stepsProperty.DeleteArrayElementAtIndex(index);
            stepsProperty.serializedObject.ApplyModifiedProperties();
        }

        private static void ShowStepContextMenu(
            SerializedProperty stepsProperty,
            int index,
            SerializedProperty stepProperty)
        {
            GenericMenu menu = new GenericMenu();

            System.Type currentType = stepProperty.managedReferenceValue?.GetType();

            foreach (CardFunctionMetadata metadata in CardFunctionRegistry.GetAllFunctions())
            {
                string menuPath =
                    $"Replace Step Type/{metadata.Category}/{metadata.DisplayName}";

                if (metadata.StepType == currentType)
                {
                    menu.AddDisabledItem(new GUIContent($"{menuPath} Current"));
                    continue;
                }

                menu.AddItem(new GUIContent(menuPath), false, () =>
                {
                    ReplaceStep(stepsProperty, index, metadata);
                });
            }

            menu.AddSeparator("");

            menu.AddItem(new GUIContent("Remove Step"), false, () =>
            {
                RemoveStepAtIndex(stepsProperty, index);
            });

            menu.ShowAsContext();
        }

        private static void ShowAddStepMenu(SerializedProperty stepsProperty)
        {
            GenericMenu menu = new GenericMenu();

            foreach (CardFunctionMetadata metadata in CardFunctionRegistry.GetAllFunctions())
            {
                string menuPath = $"{metadata.Category}/{metadata.DisplayName}";

                menu.AddItem(new GUIContent(menuPath), false, () =>
                {
                    AddStep(stepsProperty, metadata);
                });
            }

            menu.ShowAsContext();
        }

        private static void AddStep(SerializedProperty stepsProperty, CardFunctionMetadata metadata)
        {
            stepsProperty.serializedObject.Update();

            int index = stepsProperty.arraySize;
            stepsProperty.InsertArrayElementAtIndex(index);

            SerializedProperty newElement = stepsProperty.GetArrayElementAtIndex(index);
            newElement.managedReferenceValue = System.Activator.CreateInstance(metadata.StepType);

            stepsProperty.serializedObject.ApplyModifiedProperties();
        }

        private static void ReplaceStep(
            SerializedProperty stepsProperty,
            int index,
            CardFunctionMetadata metadata)
        {
            stepsProperty.serializedObject.Update();

            SerializedProperty element = stepsProperty.GetArrayElementAtIndex(index);
            element.managedReferenceValue = System.Activator.CreateInstance(metadata.StepType);

            stepsProperty.serializedObject.ApplyModifiedProperties();
        }

        private static void DrawChainValidationWarnings(
            Rect rect,
            SerializedProperty stepsProperty)
        {
            if (!FirstEnabledStepUsesPreviousResult(stepsProperty))
                return;

            EditorGUI.HelpBox(
                rect,
                "The first enabled step cannot use Previous Result as an input.",
                MessageType.Warning);
        }

        private static float GetChainValidationHeight(SerializedProperty stepsProperty)
        {
            if (FirstEnabledStepUsesPreviousResult(stepsProperty))
                return ValidationWarningHeight;

            return 0f;
        }

        private static bool FirstEnabledStepUsesPreviousResult(SerializedProperty stepsProperty)
        {
            for (int i = 0; i < stepsProperty.arraySize; i++)
            {
                SerializedProperty stepProperty = stepsProperty.GetArrayElementAtIndex(i);

                if (stepProperty.managedReferenceValue == null)
                    continue;

                SerializedProperty enabledProperty = stepProperty.FindPropertyRelative("Enabled");

                if (enabledProperty != null && !enabledProperty.boolValue)
                    continue;

                return StepUsesPreviousResultInput(stepProperty);
            }

            return false;
        }

        private static bool StepUsesPreviousResultInput(SerializedProperty stepProperty)
        {
            SerializedProperty iterator = stepProperty.Copy();
            SerializedProperty endProperty = iterator.GetEndProperty();

            bool enterChildren = true;

            while (iterator.NextVisible(enterChildren) &&
                   !SerializedProperty.EqualContents(iterator, endProperty))
            {
                enterChildren = true;

                SerializedProperty sourceTypeProperty =
                    iterator.FindPropertyRelative("SourceType");

                if (sourceTypeProperty == null)
                    continue;

                if (sourceTypeProperty.enumValueIndex == (int)ValueSourceType.PreviousResult)
                    return true;
            }

            return false;
        }

        private static float GetResponsiveLabelWidth(float availableWidth)
        {
            if (availableWidth < 260f)
                return 82f;

            if (availableWidth < 360f)
                return 105f;

            return 140f;
        }

        private static string GetListKey(SerializedProperty property)
        {
            int targetId = property.serializedObject.targetObject == null
                ? 0
                : property.serializedObject.targetObject.GetInstanceID();

            return $"{targetId}:{property.propertyPath}";
        }
    }
}