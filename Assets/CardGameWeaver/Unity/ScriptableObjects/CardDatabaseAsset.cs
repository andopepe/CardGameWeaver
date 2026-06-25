using System.Collections.Generic;
using UnityEngine;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Unity asset containing a collection of CardDefinitionAsset objects.
    /// 
    /// A game module can use one database as the source list of cards available
    /// for setup, testing, deck construction, and runtime conversion.
    /// </summary>
    [CreateAssetMenu(
        fileName = "New Card Database",
        menuName = "CardGameWeaver/Card Database")]
    public class CardDatabaseAsset : ScriptableObject
    {
        [SerializeField] private List<CardDefinitionAsset> cards = new();

        /// <summary>
        /// Card assets included in this database.
        /// </summary>
        public IReadOnlyList<CardDefinitionAsset> Cards => cards;

        /// <summary>
        /// Finds a card asset by card id.
        /// Returns null when no matching card is found.
        /// </summary>
        public CardDefinitionAsset FindById(string cardId)
        {
            if (string.IsNullOrWhiteSpace(cardId))
                return null;

            foreach (CardDefinitionAsset card in cards)
            {
                if (card == null)
                    continue;

                if (card.CardId == cardId)
                    return card;
            }

            return null;
        }

        /// <summary>
        /// Checks for common database setup problems.
        /// </summary>
        public List<string> ValidateDatabase()
        {
            List<string> errors = new();
            HashSet<string> seenIds = new();

            for (int i = 0; i < cards.Count; i++)
            {
                CardDefinitionAsset card = cards[i];

                if (card == null)
                {
                    errors.Add($"Card Database has a missing card reference at index {i}.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(card.CardId))
                {
                    errors.Add($"Card '{card.name}' has an empty card id.");
                    continue;
                }

                if (!seenIds.Add(card.CardId))
                {
                    errors.Add($"Duplicate card id found: '{card.CardId}'.");
                }

                foreach (string cardError in card.ValidateCard())
                {
                    errors.Add($"{card.name}: {cardError}");
                }
            }

            return errors;
        }
    }
}