using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace CardGameWeaver.Unity.Editor
{
    /// <summary>
    /// Custom inspector for CardDatabaseAsset.
    ///
    /// Provides a cleaner card list, selected card details, validation, and simple tools.
    /// The card list stacks controls when the inspector is narrow.
    /// </summary>
    [CustomEditor(typeof(CardDatabaseAsset), true)]
    public class CardDatabaseAssetEditor : UnityEditor.Editor
    {
        private const float NarrowInspectorWidth = 430f;

        private SerializedProperty cardsProperty;

        private bool showCards = true;
        private int selectedCardIndex = -1;

        private void OnEnable()
        {
            cardsProperty = serializedObject.FindProperty("cards");
        }

        public override void OnInspectorGUI()
        {
            EditorGUILayout.BeginVertical(GUILayout.MaxWidth(CardGameWeaverEditorStyles.MaxInspectorContentWidth));

            serializedObject.Update();

            CardDatabaseAsset database = (CardDatabaseAsset)target;

            DrawSummary(database);
            CardGameWeaverEditorStyles.DrawSeparator();

            DrawCardsList();
            serializedObject.ApplyModifiedProperties();

            CardGameWeaverEditorStyles.DrawSeparator();

            DrawSelectedCardDetails(database);

            CardGameWeaverEditorStyles.DrawSeparator();

            DrawValidation(database);

            CardGameWeaverEditorStyles.DrawSeparator();

            DrawTools(database);

            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.EndVertical();
        }

        private void DrawSummary(CardDatabaseAsset database)
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Card Database");

            int totalCards = 0;
            int missingCards = 0;
            int cardsWithFunctions = 0;

            foreach (CardDefinitionAsset card in database.Cards)
            {
                if (card == null)
                {
                    missingCards++;
                    continue;
                }

                totalCards++;

                if (card.FunctionChains.Count > 0)
                    cardsWithFunctions++;
            }

            EditorGUILayout.LabelField("Total Cards", totalCards.ToString());
            EditorGUILayout.LabelField("Missing References", missingCards.ToString());
            EditorGUILayout.LabelField("Cards With Function Chains", cardsWithFunctions.ToString());
        }

        private void DrawCardsList()
        {
            showCards = EditorGUILayout.Foldout(
                showCards,
                $"Cards ({cardsProperty.arraySize})",
                true);

            if (!showCards)
                return;

            EditorGUI.indentLevel++;

            int removeIndex = -1;
            bool isNarrow = IsNarrowInspector();

            for (int i = 0; i < cardsProperty.arraySize; i++)
            {
                SerializedProperty cardProperty = cardsProperty.GetArrayElementAtIndex(i);
                CardDefinitionAsset card = cardProperty.objectReferenceValue as CardDefinitionAsset;

                bool removeRequested = isNarrow
                    ? DrawNarrowCardRow(i, cardProperty, card)
                    : DrawWideCardRow(i, cardProperty, card);

                if (removeRequested)
                {
                    removeIndex = i;
                    break;
                }
            }

            if (removeIndex >= 0)
                RemoveCardAt(removeIndex);

            EditorGUILayout.Space(4f);

            if (GUILayout.Button("Add Card Slot"))
            {
                cardsProperty.arraySize++;

                if (selectedCardIndex < 0)
                    selectedCardIndex = cardsProperty.arraySize - 1;
            }

            EditorGUI.indentLevel--;
        }

        private bool DrawWideCardRow(
            int index,
            SerializedProperty cardProperty,
            CardDefinitionAsset card)
        {
            bool removeRequested = false;

            EditorGUILayout.BeginHorizontal(CardGameWeaverEditorStyles.Box);

            bool isSelected = selectedCardIndex == index;

            bool clicked = GUILayout.Toggle(
                isSelected,
                $"Card {index}",
                "Button",
                GUILayout.Width(72f));

            if (clicked && !isSelected)
                selectedCardIndex = index;

            EditorGUILayout.LabelField(
                GetCardRowLabel(card),
                GUILayout.MinWidth(120f));

            cardProperty.objectReferenceValue = EditorGUILayout.ObjectField(
                cardProperty.objectReferenceValue,
                typeof(CardDefinitionAsset),
                false);

            if (GUILayout.Button("Remove", GUILayout.Width(72f)))
                removeRequested = true;

            EditorGUILayout.EndHorizontal();

            return removeRequested;
        }

        private bool DrawNarrowCardRow(
            int index,
            SerializedProperty cardProperty,
            CardDefinitionAsset card)
        {
            bool removeRequested = false;

            EditorGUILayout.BeginVertical(CardGameWeaverEditorStyles.Box);

            EditorGUILayout.BeginHorizontal();

            bool isSelected = selectedCardIndex == index;

            bool clicked = GUILayout.Toggle(
                isSelected,
                $"Card {index}",
                "Button",
                GUILayout.Width(72f));

            if (clicked && !isSelected)
                selectedCardIndex = index;

            EditorGUILayout.LabelField(GetCardRowLabel(card));

            EditorGUILayout.EndHorizontal();

            cardProperty.objectReferenceValue = EditorGUILayout.ObjectField(
                "Card Asset",
                cardProperty.objectReferenceValue,
                typeof(CardDefinitionAsset),
                false);

            if (GUILayout.Button("Remove"))
                removeRequested = true;

            EditorGUILayout.EndVertical();

            return removeRequested;
        }

        private void DrawSelectedCardDetails(CardDatabaseAsset database)
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Selected Card");

            if (cardsProperty.arraySize == 0)
            {
                EditorGUILayout.HelpBox(
                    "The database has no card slots.",
                    MessageType.Info);
                return;
            }

            if (selectedCardIndex < 0 || selectedCardIndex >= cardsProperty.arraySize)
            {
                EditorGUILayout.HelpBox(
                    "Select a card from the list above to view details.",
                    MessageType.Info);
                return;
            }

            CardDefinitionAsset selectedCard = database.Cards[selectedCardIndex];

            if (selectedCard == null)
            {
                EditorGUILayout.HelpBox(
                    $"Card slot {selectedCardIndex} is empty.",
                    MessageType.Warning);
                return;
            }

            EditorGUILayout.BeginVertical(CardGameWeaverEditorStyles.Box);

            EditorGUILayout.LabelField(
                selectedCard.DisplayName,
                CardGameWeaverEditorStyles.SectionHeader);

            EditorGUILayout.LabelField("Slot", selectedCardIndex.ToString());
            EditorGUILayout.LabelField("Card Id", string.IsNullOrWhiteSpace(selectedCard.CardId) ? "(empty)" : selectedCard.CardId);
            EditorGUILayout.LabelField("Display Name", string.IsNullOrWhiteSpace(selectedCard.DisplayName) ? "(empty)" : selectedCard.DisplayName);
            EditorGUILayout.LabelField("Tags", selectedCard.Tags.Count.ToString());
            EditorGUILayout.LabelField("Metadata Entries", selectedCard.Metadata.Count.ToString());
            EditorGUILayout.LabelField("Function Chains", selectedCard.FunctionChains.Count.ToString());

            List<string> cardErrors = selectedCard.ValidateCard();

            if (cardErrors.Count > 0)
            {
                EditorGUILayout.HelpBox(
                    $"This card has {cardErrors.Count} validation issue(s).",
                    MessageType.Warning);

                foreach (string error in cardErrors)
                {
                    EditorGUILayout.HelpBox(error, MessageType.Warning);
                }
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Selected card validation passed.",
                    MessageType.Info);
            }

            if (IsNarrowInspector())
            {
                if (GUILayout.Button("Select Card"))
                {
                    Selection.activeObject = selectedCard;
                    EditorGUIUtility.PingObject(selectedCard);
                }

                if (GUILayout.Button("Ping"))
                    EditorGUIUtility.PingObject(selectedCard);
            }
            else
            {
                EditorGUILayout.BeginHorizontal();

                if (GUILayout.Button("Select Card"))
                {
                    Selection.activeObject = selectedCard;
                    EditorGUIUtility.PingObject(selectedCard);
                }

                if (GUILayout.Button("Ping"))
                    EditorGUIUtility.PingObject(selectedCard);

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawValidation(CardDatabaseAsset database)
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Validation");

            List<string> errors = database.ValidateDatabase();

            if (errors.Count == 0)
            {
                EditorGUILayout.HelpBox(
                    "Database validation passed.",
                    MessageType.Info);

                return;
            }

            EditorGUILayout.HelpBox(
                $"Database has {errors.Count} validation issue(s).",
                MessageType.Warning);

            foreach (string error in errors)
            {
                EditorGUILayout.HelpBox(error, MessageType.Warning);
            }
        }

        private void DrawTools(CardDatabaseAsset database)
        {
            CardGameWeaverEditorStyles.DrawSectionHeader("Tools");

            if (IsNarrowInspector())
            {
                if (GUILayout.Button("Validate Database"))
                    LogValidation(database);

                if (GUILayout.Button("Log Card Ids"))
                    LogCardIds(database);

                if (GUILayout.Button("Sort By Card Id"))
                    SortByCardId();

                if (GUILayout.Button("Remove Missing"))
                    RemoveMissingCards();

                return;
            }

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Validate Database"))
                LogValidation(database);

            if (GUILayout.Button("Log Card Ids"))
                LogCardIds(database);

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Sort By Card Id"))
                SortByCardId();

            if (GUILayout.Button("Remove Missing"))
                RemoveMissingCards();

            EditorGUILayout.EndHorizontal();
        }

        private void RemoveCardAt(int index)
        {
            cardsProperty.DeleteArrayElementAtIndex(index);

            if (selectedCardIndex == index)
                selectedCardIndex = -1;
            else if (selectedCardIndex > index)
                selectedCardIndex--;
        }

        private bool IsNarrowInspector()
        {
            return EditorGUIUtility.currentViewWidth < NarrowInspectorWidth;
        }

        private string GetCardRowLabel(CardDefinitionAsset card)
        {
            if (card == null)
                return "(empty slot)";

            if (!string.IsNullOrWhiteSpace(card.CardId))
                return card.CardId;

            if (!string.IsNullOrWhiteSpace(card.DisplayName))
                return card.DisplayName;

            return card.name;
        }

        private void LogValidation(CardDatabaseAsset database)
        {
            List<string> errors = database.ValidateDatabase();

            if (errors.Count == 0)
            {
                Debug.Log($"Card database '{database.name}' validation passed.");
                return;
            }

            Debug.LogWarning($"Card database '{database.name}' has {errors.Count} validation issue(s).");

            foreach (string error in errors)
            {
                Debug.LogWarning(error);
            }
        }

        private void LogCardIds(CardDatabaseAsset database)
        {
            Debug.Log($"Card database '{database.name}' contains {database.Cards.Count} card slot(s).");

            foreach (CardDefinitionAsset card in database.Cards)
            {
                if (card == null)
                {
                    Debug.LogWarning("Missing card reference.");
                    continue;
                }

                Debug.Log($"Card Id: {card.CardId}, Display Name: {card.DisplayName}");
            }
        }

        private void SortByCardId()
        {
            serializedObject.Update();

            List<CardDefinitionAsset> cards = new();

            for (int i = 0; i < cardsProperty.arraySize; i++)
            {
                SerializedProperty cardProperty = cardsProperty.GetArrayElementAtIndex(i);
                cards.Add(cardProperty.objectReferenceValue as CardDefinitionAsset);
            }

            cards.Sort((left, right) =>
            {
                if (left == null && right == null)
                    return 0;

                if (left == null)
                    return 1;

                if (right == null)
                    return -1;

                return string.Compare(left.CardId, right.CardId, System.StringComparison.OrdinalIgnoreCase);
            });

            for (int i = 0; i < cards.Count; i++)
            {
                SerializedProperty cardProperty = cardsProperty.GetArrayElementAtIndex(i);
                cardProperty.objectReferenceValue = cards[i];
            }

            selectedCardIndex = -1;

            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }

        private void RemoveMissingCards()
        {
            serializedObject.Update();

            for (int i = cardsProperty.arraySize - 1; i >= 0; i--)
            {
                SerializedProperty cardProperty = cardsProperty.GetArrayElementAtIndex(i);

                if (cardProperty.objectReferenceValue == null)
                    cardsProperty.DeleteArrayElementAtIndex(i);
            }

            selectedCardIndex = -1;

            serializedObject.ApplyModifiedProperties();
            EditorUtility.SetDirty(target);
        }
    }
}
