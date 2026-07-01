using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Defines a card template.
    /// 
    /// A CardDefinition describes what a card is, such as its id, display name,
    /// tags, and metadata. It does not represent a specific copy of a card
    /// during a match.
    /// 
    /// Example:
    /// "Soldier" is a CardDefinition.
    /// "card_001", a specific Soldier in a player's tableau, is a CardInstance.
    /// </summary>
    [Serializable]
    public class CardDefinition
    {
        /// <summary>
        /// Stable unique id for this card type.
        /// This should not change once cards or save data reference it.
        /// </summary>
        public string Id;

        /// <summary>
        /// Human readable name shown to players.
        /// </summary>
        public string DisplayName;

        /// <summary>
        /// Generic labels used by rules, functions, scoring, and filters.
        /// Examples: Soldier, Leader, Spell, Fire, Gold.
        /// </summary>
        public List<string> Tags = new();

        /// <summary>
        /// Flexible game-specific data.
        /// Examples: coreValue, cost, rank, suit, attack, health.
        /// 
        /// The core framework intentionally does not hardcode these fields.
        /// Specific games can decide what metadata keys they use.
        /// </summary>
        public Dictionary<string, object> Metadata = new();

        public CardDefinition(string id, string displayName)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Card id cannot be empty.", nameof(id));

            Id = id;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        }

        /// <summary>
        /// Returns true if this card definition has the provided tag.
        /// Tags are treated as case insensitive rule ids so authoring does not break
        /// because of casing differences like Soldier, soldier, or SOLDIER.
        /// </summary>
        public bool HasTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag) || Tags == null)
                return false;

            foreach (string existingTag in Tags)
            {
                if (string.Equals(
                        existingTag,
                        tag,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Reads a typed metadata value.
        /// Returns fallback if the key does not exist or cannot be cast.
        /// </summary>
        public T GetMetadata<T>(string key, T fallback = default)
        {
            if (!Metadata.TryGetValue(key, out object value))
                return fallback;

            return value is T typedValue ? typedValue : fallback;
        }

        /// <summary>
        /// Sets or replaces a metadata value.
        /// </summary>
        public void SetMetadata(string key, object value)
        {
            Metadata[key] = value;
        }
    }
}