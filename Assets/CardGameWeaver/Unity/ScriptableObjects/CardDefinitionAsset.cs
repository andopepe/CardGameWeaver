using System.Collections.Generic;
using UnityEngine;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Unity authored version of a CardGameWeaver card definition.
    /// 
    /// This asset is used by designers and developers inside Unity.
    /// At runtime, it converts into the pure C# CardDefinition type used by Core.
    /// </summary>
    [CreateAssetMenu(
        fileName = "New Card Definition",
        menuName = "CardGameWeaver/Card Definition")]
    public class CardDefinitionAsset : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string cardId;
        [SerializeField] private string displayName;

        [Header("Tags")]
        [SerializeField] private List<string> tags = new();

        [Header("Metadata")]
        [SerializeField] private List<CardMetadataEntry> metadata = new();

        /// <summary>
        /// Stable card definition id.
        /// This is the id CardInstances will reference.
        /// </summary>
        public string CardId => cardId;

        /// <summary>
        /// Human readable card name.
        /// </summary>
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? cardId : displayName;

        /// <summary>
        /// Tags used by queries, scoring, conditions, and game rules.
        /// </summary>
        public IReadOnlyList<string> Tags => tags;

        /// <summary>
        /// Game specific key value data.
        /// Examples: coreValue, cost, attack, health, rank, suit.
        /// </summary>
        public IReadOnlyList<CardMetadataEntry> Metadata => metadata;

        /// <summary>
        /// Checks this card for common authoring problems.
        /// </summary>
        public List<string> ValidateCard()
        {
            List<string> errors = new();

            if (string.IsNullOrWhiteSpace(cardId))
                errors.Add("Card id is empty.");

            HashSet<string> seenMetadataKeys = new();

            foreach (CardMetadataEntry entry in metadata)
            {
                if (entry == null)
                {
                    errors.Add("Metadata list contains a null entry.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(entry.Key))
                {
                    errors.Add("Metadata entry has an empty key.");
                    continue;
                }

                if (!seenMetadataKeys.Add(entry.Key))
                {
                    errors.Add($"Duplicate metadata key: '{entry.Key}'.");
                }
            }

            return errors;
        }
    }
}