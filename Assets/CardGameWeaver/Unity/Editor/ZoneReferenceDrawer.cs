using CardGameWeaver.Core;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Cleaner drawer for ZoneReference.
    ///
    /// The goal is to avoid confusion between shared zones and player zones.
    /// Instead of exposing IsSharedZone directly, the inspector shows a clearer
    /// Zone Type dropdown.
    /// </summary>
    [CustomPropertyDrawer(typeof(ZoneReference))]
    public class ZoneReferenceDrawer : PropertyDrawer
    {
        private const float Spacing = 2f;

        private enum ZoneReferenceEditorType
        {
            PlayerZone,
            SharedZone
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            SerializedProperty isSharedZoneProperty = property.FindPropertyRelative("IsSharedZone");
            SerializedProperty playerIdProperty = property.FindPropertyRelative("PlayerId");
            SerializedProperty zoneIdProperty = property.FindPropertyRelative("ZoneId");

            EditorGUI.BeginProperty(position, label, property);

            Rect currentRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight);

            property.isExpanded = EditorGUI.Foldout(
                currentRect,
                property.isExpanded,
                label,
                true);

            if (property.isExpanded)
            {
                EditorGUI.indentLevel++;

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;

                ZoneReferenceEditorType zoneType = isSharedZoneProperty.boolValue
                    ? ZoneReferenceEditorType.SharedZone
                    : ZoneReferenceEditorType.PlayerZone;

                zoneType = (ZoneReferenceEditorType)EditorGUI.EnumPopup(
                    currentRect,
                    "Zone Type",
                    zoneType);

                isSharedZoneProperty.boolValue = zoneType == ZoneReferenceEditorType.SharedZone;

                if (!isSharedZoneProperty.boolValue)
                {
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.PropertyField(currentRect, playerIdProperty, new GUIContent("Player Id"));
                }

                currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                EditorGUI.PropertyField(currentRect, zoneIdProperty, new GUIContent("Zone Id"));

                if (string.IsNullOrWhiteSpace(zoneIdProperty.stringValue))
                {
                    currentRect.y += EditorGUIUtility.singleLineHeight + Spacing;
                    EditorGUI.HelpBox(
                        currentRect,
                        "Zone Id is empty.",
                        MessageType.Warning);
                }

                EditorGUI.indentLevel--;
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded)
                return EditorGUIUtility.singleLineHeight;

            SerializedProperty isSharedZoneProperty = property.FindPropertyRelative("IsSharedZone");
            SerializedProperty zoneIdProperty = property.FindPropertyRelative("ZoneId");

            int rowCount = isSharedZoneProperty.boolValue ? 3 : 4;

            if (string.IsNullOrWhiteSpace(zoneIdProperty.stringValue))
                rowCount++;

            return rowCount * EditorGUIUtility.singleLineHeight
                   + (rowCount - 1) * Spacing;
        }
    }
}