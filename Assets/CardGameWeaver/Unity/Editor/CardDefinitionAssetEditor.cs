using System.Collections.Generic;
using CardGameWeaver.Core;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Custom inspector for CardDefinitionAsset.
    ///
    /// Groups identity, tags, metadata, function chains, validation, and debug tools
    /// into a more user friendly card authoring layout.
    /// Tool buttons stack when the inspector is narrow.
    /// </summary>
    [CustomEditor(typeof(CardDefinitionAsset))]
    public class CardDefinitionAssetEditor : UnityEditor.Editor
    {
        private const float NarrowInspectorWidth = 430f;

        private SerializedProperty cardIdProperty;
        private SerializedProperty displayNameProperty;
        private SerializedProperty tagsProperty;
        private SerializedProperty metadataProperty;
        private SerializedProperty functionChainsProperty;

        private void OnEnable()
        {
            cardIdProperty = serializedObject.FindProperty("cardId");
            displayNameProperty = serializedObject.FindProperty("displayName");
            tagsProperty = serializedObject.FindProperty("tags");
            metadataProperty = serializedObject.FindProperty("metadata");
            functionChainsProperty = serializedObject.FindProperty("functionChains");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.BeginVertical(GUILayout.MaxWidth(CardGameWeaverEditorStyles.MaxInspectorContentWidth));

            serializedObject.Update();

            CardDefinitionAsset card = (CardDefinitionAsset)target;

            DrawIdentitySection();
            DrawTagsSection();
            DrawMetadataSection();
            DrawFunctionChainsSection();

            serializedObject.ApplyModifiedProperties();

            CardGameWeaverEditorStyles.DrawSeparator();

            DrawValidation(card);

            CardGameWeaverEditorStyles.DrawSeparator();

            DrawTools(card);
            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.EndVertical();
        }

        private void DrawIdentitySection()
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Card Identity");

            EditorGUILayout.PropertyField(cardIdProperty, new GUIContent("Card Id"));
            EditorGUILayout.PropertyField(displayNameProperty, new GUIContent("Display Name"));
        }

        private void DrawTagsSection()
        {
            if (tagsProperty.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "This card has no tags. Tags are used by queries and scoring functions.",
                    MessageType.Info);
            }

            EditorGUILayout.PropertyField(tagsProperty, true);
        }

        private void DrawMetadataSection()
        {
            if (metadataProperty.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "This card has no metadata. Metadata is useful for values like coreValue, cost, attack, health, rank, or suit.",
                    MessageType.Info);
            }

            EditorGUILayout.PropertyField(metadataProperty, true);
        }

        private void DrawFunctionChainsSection()
        {
            if (functionChainsProperty.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "This card has no function chains. Add a chain when this card needs custom scoring or behavior.",
                    MessageType.Info);
            }

            EditorGUILayout.PropertyField(functionChainsProperty, true);
        }

        private void DrawValidation(CardDefinitionAsset card)
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Validation");

            List<string> errors = card.ValidateCard();

            if (errors.Count == 0)
            {
                EditorGUILayout.HelpBox(
                    "Card validation passed.",
                    MessageType.Info);

                return;
            }

            EditorGUILayout.HelpBox(
                $"Card has {errors.Count} validation issue(s).",
                MessageType.Warning);

            foreach (string error in errors)
            {
                EditorGUILayout.HelpBox(error, MessageType.Warning);
            }
        }

        private void DrawTools(CardDefinitionAsset card)
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Tools");

            if (IsNarrowInspector())
            {
                if (GUILayout.Button("Validate Card"))
                    LogValidation(card);

                if (GUILayout.Button("Log Core Definition"))
                    LogCoreDefinition(card);

                return;
            }

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Validate Card"))
                LogValidation(card);

            if (GUILayout.Button("Log Core Definition"))
                LogCoreDefinition(card);

            EditorGUILayout.EndHorizontal();
        }

        private bool IsNarrowInspector()
        {
            return EditorGUIUtility.currentViewWidth < NarrowInspectorWidth;
        }

        private void LogValidation(CardDefinitionAsset card)
        {
            List<string> errors = card.ValidateCard();

            if (errors.Count == 0)
            {
                Debug.Log($"Card '{card.name}' validation passed.");
                return;
            }

            Debug.LogWarning($"Card '{card.name}' has {errors.Count} validation issue(s).");

            foreach (string error in errors)
            {
                Debug.LogWarning(error);
            }
        }

        private void LogCoreDefinition(CardDefinitionAsset card)
        {
            CardDefinition definition = CardDefinitionAssetConverter.ToCoreDefinition(card);

            if (definition == null)
            {
                Debug.LogWarning($"Card '{card.name}' could not convert to a core CardDefinition.");
                return;
            }

            Debug.Log($"Core Definition: {definition.Id}, Display Name: {definition.DisplayName}");

            foreach (string tag in definition.Tags)
            {
                Debug.Log($"Tag: {tag}");
            }

            foreach (KeyValuePair<string, object> metadata in definition.Metadata)
            {
                Debug.Log($"Metadata: {metadata.Key} = {metadata.Value}");
            }

            Debug.Log($"Function Chains: {card.FunctionChains.Count}");
        }
    }
}
