using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Represents a logical location that can contain cards.
    /// 
    /// Examples:
    /// deck, hand, discard, tableau, battlefield, market, banished.
    /// 
    /// Zones are logical state, not Unity UI containers.
    /// Unity ZoneViews should render the contents of these zones.
    /// </summary>
    [Serializable]
    public class CardZone
    {
        /// <summary>
        /// Stable id used by actions, events, and game rules.
        /// Examples: deck, hand, tableau.
        /// </summary>
        public string Id;

        /// <summary>
        /// Human readable zone name.
        /// </summary>
        public string DisplayName;

        /// <summary>
        /// Owning player id.
        /// Use -1 for shared zones.
        /// </summary>
        public int OwnerPlayerId;

        /// <summary>
        /// Visibility rule for this zone.
        /// This is important for multiplayer and hidden information.
        /// </summary>
        public ZoneVisibility Visibility;

        /// <summary>
        /// Ordered list of cards in this zone.
        /// Order matters for decks, hands, tableau rows, markets, and discard piles.
        /// </summary>
        public List<CardInstance> Cards = new();

        public CardZone(
            string id,
            string displayName,
            int ownerPlayerId,
            ZoneVisibility visibility)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Zone id cannot be empty.", nameof(id));

            Id = id;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
            OwnerPlayerId = ownerPlayerId;
            Visibility = visibility;
        }

        public bool Contains(string cardInstanceId)
        {
            return Cards.Exists(card => card.InstanceId == cardInstanceId);
        }

        public int IndexOf(string cardInstanceId)
        {
            return Cards.FindIndex(card => card.InstanceId == cardInstanceId);
        }

        public CardInstance FindCard(string cardInstanceId)
        {
            return Cards.Find(card => card.InstanceId == cardInstanceId);
        }

        /// <summary>
        /// Removes a card from this zone and reports the index it was removed from.
        /// The index is needed for visual sync events.
        /// </summary>
        public bool RemoveCard(string cardInstanceId, out CardInstance removedCard, out int removedIndex)
        {
            removedIndex = Cards.FindIndex(card => card.InstanceId == cardInstanceId);

            if (removedIndex < 0)
            {
                removedCard = null;
                return false;
            }

            removedCard = Cards[removedIndex];
            Cards.RemoveAt(removedIndex);
            return true;
        }

        /// <summary>
        /// Adds a card to this zone.
        /// If index is invalid or omitted, the card is added to the end.
        /// Returns the final index of the inserted card.
        /// </summary>
        public int AddCard(CardInstance card, int index = -1)
        {
            if (card == null)
                throw new ArgumentNullException(nameof(card));

            if (index < 0 || index > Cards.Count)
            {
                Cards.Add(card);
                return Cards.Count - 1;
            }

            Cards.Insert(index, card);
            return index;
        }
    }
}