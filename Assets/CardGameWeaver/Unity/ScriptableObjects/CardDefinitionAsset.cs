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
        [SerializeField] private string cardId;
        [SerializeField] private string displayName;

        [SerializeField] private List<string> tags = new();

        [SerializeField] private List<CardMetadataEntry> metadata = new();

        [SerializeField] private List<UnityCardFunctionChain> functionChains = new();

        public string CardId => cardId;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? cardId : displayName;
        public IReadOnlyList<string> Tags => tags;
        public IReadOnlyList<CardMetadataEntry> Metadata => metadata;
        public IReadOnlyList<UnityCardFunctionChain> FunctionChains => functionChains;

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

            foreach (UnityCardFunctionChain chain in functionChains)
            {
                if (chain == null)
                {
                    errors.Add("Function chain list contains a null chain.");
                    continue;
                }

                foreach (string chainError in chain.ValidateChain())
                {
                    errors.Add($"Function chain '{chain.ChainName}': {chainError}");
                }
            }

            return errors;
        }
    }
}