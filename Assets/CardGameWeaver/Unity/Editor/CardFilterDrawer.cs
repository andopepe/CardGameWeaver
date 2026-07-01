using System.Collections.Generic;
using CardGameWeaver.Core;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Compact drawer for CardFilter.
    ///
    /// Common filter settings are shown first.
    /// Less common settings are placed behind foldouts so simple filters stay readable.
    /// </summary>
    [CustomPropertyDrawer(typeof(CardFilter))]
    public class CardFilterDrawer : PropertyDrawer
    {
        private const float Spacing = 4f;
        private const float BoxPadding = 6f;

        private static readonly Dictionary<string, bool> FoldoutStates = new();

        private static float WarningBoxHeight =>
            EditorGUIUtility.singleLineHeight * 2f + 4f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty zonesProperty = property.FindPropertyRelative("Zones");

            SerializedProperty hasTagProperty = property.FindPropertyRelative("HasTag");
            SerializedProperty hasAnyTagProperty = property.FindPropertyRelative("HasAnyTag");
            SerializedProperty hasAllTagsProperty = property.FindPropertyRelative("HasAllTags");
            SerializedProperty doesNotHaveTagsProperty = property.FindPropertyRelative("DoesNotHaveTags");

            SerializedProperty faceUpOnlyProperty = property.FindPropertyRelative("FaceUpOnly");

            SerializedProperty ownerFilterModeProperty = property.FindPropertyRelative("OwnerFilterMode");
            SerializedProperty ownerPlayerIdProperty = property.FindPropertyRelative("OwnerPlayerId");

            SerializedProperty controllerFilterModeProperty = property.FindPropertyRelative("ControllerFilterMode");
            SerializedProperty controllerPlayerIdProperty = property.FindPropertyRelative("ControllerPlayerId");

            SerializedProperty metadataComparisonsProperty = property.FindPropertyRelative("MetadataComparisons");

            EditorGUI.BeginProperty(position, label, property);

            Rect boxRect = new Rect(
                position.x,
                position.y,
                Mathf.Min(position.width, CardGameWeaverEditorStyles.MaxDrawerContentWidth),
                position.height);

            GUI.Box(boxRect, GUIContent.none, CardGameWeaverEditorStyles.Box);

            Rect currentRect = new Rect(
                boxRect.x + BoxPadding,
                boxRect.y + BoxPadding,
                boxRect.width - BoxPadding * 2f,
                EditorGUIUtility.singleLineHeight);

            property.isExpanded = EditorGUI.Foldout(
                currentRect,
                property.isExpanded,
                label,
                true);

            if (property.isExpanded)
            {
                float oldLabelWidth = EditorGUIUtility.labelWidth;
                EditorGUIUtility.labelWidth = GetResponsiveLabelWidth(currentRect.width);

                EditorGUI.indentLevel++;

                DrawValidationWarnings(
                    ref currentRect,
                    zonesProperty,
                    hasTagProperty,
                    hasAnyTagProperty,
                    hasAllTagsProperty,
                    doesNotHaveTagsProperty,
                    faceUpOnlyProperty,
                    ownerFilterModeProperty,
                    controllerFilterModeProperty,
                    metadataComparisonsProperty);

                DrawSectionLabel(ref currentRect, "Common");
                DrawProperty(ref currentRect, zonesProperty, "Search Zones");
                DrawProperty(ref currentRect, hasTagProperty, "Required Tag");
                DrawProperty(ref currentRect, faceUpOnlyProperty, "Face Up Only");

                DrawOptionalTagLists(
                    ref currentRect,
                    property,
                    hasAnyTagProperty,
                    hasAllTagsProperty,
                    doesNotHaveTagsProperty);

                DrawOwnershipSection(
                    ref currentRect,
                    property,
                    ownerFilterModeProperty,
                    ownerPlayerIdProperty,
                    controllerFilterModeProperty,
                    controllerPlayerIdProperty);

                DrawMetadataSection(
                    ref currentRect,
                    property,
                    metadataComparisonsProperty);

                EditorGUI.indentLevel--;

                EditorGUIUtility.labelWidth = oldLabelWidth;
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

            SerializedProperty zonesProperty = property.FindPropertyRelative("Zones");

            SerializedProperty hasTagProperty = property.FindPropertyRelative("HasTag");
            SerializedProperty hasAnyTagProperty = property.FindPropertyRelative("HasAnyTag");
            SerializedProperty hasAllTagsProperty = property.FindPropertyRelative("HasAllTags");
            SerializedProperty doesNotHaveTagsProperty = property.FindPropertyRelative("DoesNotHaveTags");

            SerializedProperty faceUpOnlyProperty = property.FindPropertyRelative("FaceUpOnly");

            SerializedProperty ownerFilterModeProperty = property.FindPropertyRelative("OwnerFilterMode");
            SerializedProperty ownerPlayerIdProperty = property.FindPropertyRelative("OwnerPlayerId");

            SerializedProperty controllerFilterModeProperty = property.FindPropertyRelative("ControllerFilterMode");
            SerializedProperty controllerPlayerIdProperty = property.FindPropertyRelative("ControllerPlayerId");

            SerializedProperty metadataComparisonsProperty = property.FindPropertyRelative("MetadataComparisons");

            height += GetValidationWarningsHeight(
                zonesProperty,
                hasTagProperty,
                hasAnyTagProperty,
                hasAllTagsProperty,
                doesNotHaveTagsProperty,
                faceUpOnlyProperty,
                ownerFilterModeProperty,
                controllerFilterModeProperty,
                metadataComparisonsProperty);

            height += GetSectionHeight();
            height += GetPropertyHeight(zonesProperty);
            height += GetPropertyHeight(hasTagProperty);
            height += GetPropertyHeight(faceUpOnlyProperty);

            height += GetOptionalTagListsHeight(
                property,
                hasAnyTagProperty,
                hasAllTagsProperty,
                doesNotHaveTagsProperty);

            height += GetOwnershipSectionHeight(
                property,
                ownerFilterModeProperty,
                ownerPlayerIdProperty,
                controllerFilterModeProperty,
                controllerPlayerIdProperty);

            height += GetMetadataSectionHeight(
                property,
                metadataComparisonsProperty);

            height += BoxPadding;

            return height;
        }

        private static void DrawOptionalTagLists(
            ref Rect currentRect,
            SerializedProperty rootProperty,
            SerializedProperty hasAnyTagProperty,
            SerializedProperty hasAllTagsProperty,
            SerializedProperty doesNotHaveTagsProperty)
        {
            bool hasContent =
                hasAnyTagProperty.arraySize > 0 ||
                hasAllTagsProperty.arraySize > 0 ||
                doesNotHaveTagsProperty.arraySize > 0;

            bool expanded = GetFoldoutState(rootProperty, "OptionalTags", hasContent);

            DrawFoldout(
                ref currentRect,
                rootProperty,
                "OptionalTags",
                "Optional Tag Lists",
                expanded,
                out expanded);

            if (!expanded)
                return;

            EditorGUI.indentLevel++;

            DrawProperty(ref currentRect, hasAnyTagProperty, "Has Any Of These Tags");
            DrawProperty(ref currentRect, hasAllTagsProperty, "Has All Of These Tags");
            DrawProperty(ref currentRect, doesNotHaveTagsProperty, "Must Not Have These Tags");

            EditorGUI.indentLevel--;
        }

        private static float GetOptionalTagListsHeight(
            SerializedProperty rootProperty,
            SerializedProperty hasAnyTagProperty,
            SerializedProperty hasAllTagsProperty,
            SerializedProperty doesNotHaveTagsProperty)
        {
            bool hasContent =
                hasAnyTagProperty.arraySize > 0 ||
                hasAllTagsProperty.arraySize > 0 ||
                doesNotHaveTagsProperty.arraySize > 0;

            bool expanded = GetFoldoutState(rootProperty, "OptionalTags", hasContent);

            float height = GetFoldoutHeight();

            if (!expanded)
                return height;

            height += GetPropertyHeight(hasAnyTagProperty);
            height += GetPropertyHeight(hasAllTagsProperty);
            height += GetPropertyHeight(doesNotHaveTagsProperty);

            return height;
        }

        private static void DrawOwnershipSection(
            ref Rect currentRect,
            SerializedProperty rootProperty,
            SerializedProperty ownerFilterModeProperty,
            SerializedProperty ownerPlayerIdProperty,
            SerializedProperty controllerFilterModeProperty,
            SerializedProperty controllerPlayerIdProperty)
        {
            bool hasContent =
                ownerFilterModeProperty.enumValueIndex != (int)CardPlayerFilterMode.Any ||
                controllerFilterModeProperty.enumValueIndex != (int)CardPlayerFilterMode.Any;

            bool expanded = GetFoldoutState(rootProperty, "Ownership", hasContent);

            DrawFoldout(
                ref currentRect,
                rootProperty,
                "Ownership",
                "Ownership",
                expanded,
                out expanded);

            if (!expanded)
                return;

            EditorGUI.indentLevel++;

            DrawProperty(ref currentRect, ownerFilterModeProperty, "Owner Filter");

            CardPlayerFilterMode ownerMode =
                (CardPlayerFilterMode)ownerFilterModeProperty.enumValueIndex;

            if (ownerMode == CardPlayerFilterMode.SpecificPlayer)
                DrawProperty(ref currentRect, ownerPlayerIdProperty, "Owner Player Id");

            DrawProperty(ref currentRect, controllerFilterModeProperty, "Controller Filter");

            CardPlayerFilterMode controllerMode =
                (CardPlayerFilterMode)controllerFilterModeProperty.enumValueIndex;

            if (controllerMode == CardPlayerFilterMode.SpecificPlayer)
                DrawProperty(ref currentRect, controllerPlayerIdProperty, "Controller Player Id");

            EditorGUI.indentLevel--;
        }

        private static float GetOwnershipSectionHeight(
            SerializedProperty rootProperty,
            SerializedProperty ownerFilterModeProperty,
            SerializedProperty ownerPlayerIdProperty,
            SerializedProperty controllerFilterModeProperty,
            SerializedProperty controllerPlayerIdProperty)
        {
            bool hasContent =
                ownerFilterModeProperty.enumValueIndex != (int)CardPlayerFilterMode.Any ||
                controllerFilterModeProperty.enumValueIndex != (int)CardPlayerFilterMode.Any;

            bool expanded = GetFoldoutState(rootProperty, "Ownership", hasContent);

            float height = GetFoldoutHeight();

            if (!expanded)
                return height;

            height += GetPropertyHeight(ownerFilterModeProperty);

            CardPlayerFilterMode ownerMode =
                (CardPlayerFilterMode)ownerFilterModeProperty.enumValueIndex;

            if (ownerMode == CardPlayerFilterMode.SpecificPlayer)
                height += GetPropertyHeight(ownerPlayerIdProperty);

            height += GetPropertyHeight(controllerFilterModeProperty);

            CardPlayerFilterMode controllerMode =
                (CardPlayerFilterMode)controllerFilterModeProperty.enumValueIndex;

            if (controllerMode == CardPlayerFilterMode.SpecificPlayer)
                height += GetPropertyHeight(controllerPlayerIdProperty);

            return height;
        }

        private static void DrawMetadataSection(
            ref Rect currentRect,
            SerializedProperty rootProperty,
            SerializedProperty metadataComparisonsProperty)
        {
            bool hasContent = metadataComparisonsProperty.arraySize > 0;
            bool expanded = GetFoldoutState(rootProperty, "Metadata", hasContent);

            DrawFoldout(
                ref currentRect,
                rootProperty,
                "Metadata",
                "Advanced Metadata",
                expanded,
                out expanded);

            if (!expanded)
                return;

            EditorGUI.indentLevel++;
            DrawProperty(ref currentRect, metadataComparisonsProperty, "Metadata Comparisons");
            EditorGUI.indentLevel--;
        }

        private static float GetMetadataSectionHeight(
            SerializedProperty rootProperty,
            SerializedProperty metadataComparisonsProperty)
        {
            bool hasContent = metadataComparisonsProperty.arraySize > 0;
            bool expanded = GetFoldoutState(rootProperty, "Metadata", hasContent);

            float height = GetFoldoutHeight();

            if (!expanded)
                return height;

            height += GetPropertyHeight(metadataComparisonsProperty);

            return height;
        }

        private static void DrawValidationWarnings(
            ref Rect currentRect,
            SerializedProperty zonesProperty,
            SerializedProperty hasTagProperty,
            SerializedProperty hasAnyTagProperty,
            SerializedProperty hasAllTagsProperty,
            SerializedProperty doesNotHaveTagsProperty,
            SerializedProperty faceUpOnlyProperty,
            SerializedProperty ownerFilterModeProperty,
            SerializedProperty controllerFilterModeProperty,
            SerializedProperty metadataComparisonsProperty)
        {
            if (zonesProperty.arraySize == 0)
            {
                DrawWarningBox(
                    ref currentRect,
                    "This filter has no search zones, so it will not find any cards.");
            }

            if (!HasAnyCriteria(
                    hasTagProperty,
                    hasAnyTagProperty,
                    hasAllTagsProperty,
                    doesNotHaveTagsProperty,
                    faceUpOnlyProperty,
                    ownerFilterModeProperty,
                    controllerFilterModeProperty,
                    metadataComparisonsProperty))
            {
                DrawWarningBox(
                    ref currentRect,
                    "This filter has no criteria, so it will match every card in its search zones.");
            }
        }

        private static float GetValidationWarningsHeight(
            SerializedProperty zonesProperty,
            SerializedProperty hasTagProperty,
            SerializedProperty hasAnyTagProperty,
            SerializedProperty hasAllTagsProperty,
            SerializedProperty doesNotHaveTagsProperty,
            SerializedProperty faceUpOnlyProperty,
            SerializedProperty ownerFilterModeProperty,
            SerializedProperty controllerFilterModeProperty,
            SerializedProperty metadataComparisonsProperty)
        {
            float height = 0f;

            if (zonesProperty.arraySize == 0)
                height += Spacing + WarningBoxHeight;

            if (!HasAnyCriteria(
                    hasTagProperty,
                    hasAnyTagProperty,
                    hasAllTagsProperty,
                    doesNotHaveTagsProperty,
                    faceUpOnlyProperty,
                    ownerFilterModeProperty,
                    controllerFilterModeProperty,
                    metadataComparisonsProperty))
            {
                height += Spacing + WarningBoxHeight;
            }

            return height;
        }

        private static bool HasAnyCriteria(
            SerializedProperty hasTagProperty,
            SerializedProperty hasAnyTagProperty,
            SerializedProperty hasAllTagsProperty,
            SerializedProperty doesNotHaveTagsProperty,
            SerializedProperty faceUpOnlyProperty,
            SerializedProperty ownerFilterModeProperty,
            SerializedProperty controllerFilterModeProperty,
            SerializedProperty metadataComparisonsProperty)
        {
            if (!string.IsNullOrWhiteSpace(hasTagProperty.stringValue))
                return true;

            if (StringListHasUsableEntry(hasAnyTagProperty))
                return true;

            if (StringListHasUsableEntry(hasAllTagsProperty))
                return true;

            if (StringListHasUsableEntry(doesNotHaveTagsProperty))
                return true;

            if (faceUpOnlyProperty.boolValue)
                return true;

            if (ownerFilterModeProperty.enumValueIndex != (int)CardPlayerFilterMode.Any)
                return true;

            if (controllerFilterModeProperty.enumValueIndex != (int)CardPlayerFilterMode.Any)
                return true;

            if (metadataComparisonsProperty.arraySize > 0)
                return true;

            return false;
        }

        private static bool StringListHasUsableEntry(SerializedProperty listProperty)
        {
            for (int i = 0; i < listProperty.arraySize; i++)
            {
                SerializedProperty element = listProperty.GetArrayElementAtIndex(i);

                if (!string.IsNullOrWhiteSpace(element.stringValue))
                    return true;
            }

            return false;
        }

        private static void DrawFoldout(
            ref Rect currentRect,
            SerializedProperty rootProperty,
            string key,
            string label,
            bool currentState,
            out bool newState)
        {
            currentRect.y += currentRect.height + Spacing;
            currentRect.height = EditorGUIUtility.singleLineHeight;

            newState = EditorGUI.Foldout(
                currentRect,
                currentState,
                label,
                true);

            SetFoldoutState(rootProperty, key, newState);
        }

        private static float GetFoldoutHeight()
        {
            return Spacing + EditorGUIUtility.singleLineHeight;
        }

        private static bool GetFoldoutState(
            SerializedProperty rootProperty,
            string key,
            bool defaultValue)
        {
            string stateKey = GetStateKey(rootProperty, key);

            if (!FoldoutStates.TryGetValue(stateKey, out bool value))
            {
                value = defaultValue;
                FoldoutStates[stateKey] = value;
            }

            return value;
        }

        private static void SetFoldoutState(
            SerializedProperty rootProperty,
            string key,
            bool value)
        {
            FoldoutStates[GetStateKey(rootProperty, key)] = value;
        }

        private static string GetStateKey(SerializedProperty rootProperty, string key)
        {
            int targetId = rootProperty.serializedObject.targetObject == null
                ? 0
                : rootProperty.serializedObject.targetObject.GetInstanceID();

            return $"{targetId}:{rootProperty.propertyPath}:{key}";
        }

        private static void DrawSectionLabel(ref Rect currentRect, string text)
        {
            currentRect.y += currentRect.height + Spacing;
            currentRect.height = EditorGUIUtility.singleLineHeight;

            EditorGUI.LabelField(
                currentRect,
                text,
                CardGameWeaverEditorStyles.SmallHeader);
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

        private static void DrawWarningBox(ref Rect currentRect, string message)
        {
            currentRect.y += currentRect.height + Spacing;
            currentRect.height = WarningBoxHeight;

            EditorGUI.HelpBox(
                currentRect,
                message,
                MessageType.Warning);
        }

        private static float GetSectionHeight()
        {
            return Spacing + EditorGUIUtility.singleLineHeight;
        }

        private static float GetPropertyHeight(SerializedProperty property)
        {
            return Spacing + EditorGUI.GetPropertyHeight(property, true);
        }

        private static float GetResponsiveLabelWidth(float availableWidth)
        {
            if (availableWidth < 260f)
                return 88f;

            if (availableWidth < 360f)
                return 112f;

            return 145f;
        }
    }
}