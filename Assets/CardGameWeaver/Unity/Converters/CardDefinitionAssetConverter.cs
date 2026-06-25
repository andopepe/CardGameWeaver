using CardGameWeaver.Core;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Converts one Unity CardDefinitionAsset into one core CardDefinition.
    /// 
    /// The core CardDefinition should not know anything about Unity assets,
    /// ScriptableObjects, Sprites, or editor data.
    /// </summary>
    public static class CardDefinitionAssetConverter
    {
        /// <summary>
        /// Converts a Unity card asset into a core card definition.
        /// </summary>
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
    }
}