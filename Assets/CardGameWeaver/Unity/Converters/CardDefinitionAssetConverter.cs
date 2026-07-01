using System.Collections.Generic;
using CardGameWeaver.Core;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Converts one Unity CardDefinitionAsset into core CardGameWeaver data.
    /// </summary>
    public static class CardDefinitionAssetConverter
    {
        public static CardDefinition ToCoreDefinition(CardDefinitionAsset asset)
        {
            if (asset == null)
                return null;

            CardDefinition definition = new CardDefinition(
                asset.CardId,
                asset.DisplayName);

            foreach (string tag in asset.Tags)
            {
                if (string.IsNullOrWhiteSpace(tag))
                    continue;

                if (!definition.Tags.Contains(tag))
                    definition.Tags.Add(tag);
            }

            foreach (CardMetadataEntry metadataEntry in asset.Metadata)
            {
                if (metadataEntry == null)
                    continue;

                if (string.IsNullOrWhiteSpace(metadataEntry.Key))
                    continue;

                definition.SetMetadata(metadataEntry.Key, metadataEntry.GetValue());
            }

            return definition;
        }

        public static List<CardFunctionChain> ToCoreFunctionChains(CardDefinitionAsset asset)
        {
            List<CardFunctionChain> chains = new();

            if (asset == null)
                return chains;

            foreach (UnityCardFunctionChain unityChain in asset.FunctionChains)
            {
                if (unityChain == null)
                    continue;

                chains.Add(unityChain.ToCoreChain());
            }

            return chains;
        }
    }
}