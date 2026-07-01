using System.Collections.Generic;
using CardGameWeaver.Core;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Converts CardDatabaseAsset objects into CardGameWeaver Core data.
    /// 
    /// This keeps Unity asset authoring separate from the pure C# core.
    /// </summary>
    public static class CardDatabaseAssetConverter
    {
        public static Dictionary<string, CardDefinition> ToCoreDefinitions(CardDatabaseAsset database)
        {
            Dictionary<string, CardDefinition> definitions = new();

            if (database == null)
                return definitions;

            foreach (CardDefinitionAsset cardAsset in database.Cards)
            {
                if (cardAsset == null)
                    continue;

                CardDefinition definition = CardDefinitionAssetConverter.ToCoreDefinition(cardAsset);

                if (definition == null)
                    continue;

                definitions[definition.Id] = definition;
            }

            return definitions;
        }

        public static Dictionary<string, List<CardFunctionChain>> ToCoreFunctionChains(CardDatabaseAsset database)
        {
            Dictionary<string, List<CardFunctionChain>> chainsByCardId = new();

            if (database == null)
                return chainsByCardId;

            foreach (CardDefinitionAsset cardAsset in database.Cards)
            {
                if (cardAsset == null)
                    continue;

                if (string.IsNullOrWhiteSpace(cardAsset.CardId))
                    continue;

                chainsByCardId[cardAsset.CardId] =
                    CardDefinitionAssetConverter.ToCoreFunctionChains(cardAsset);
            }

            return chainsByCardId;
        }

        public static void AddDefinitionsToState(CardDatabaseAsset database, GameState state)
        {
            if (database == null || state == null)
                return;

            Dictionary<string, CardDefinition> definitions = ToCoreDefinitions(database);

            foreach (CardDefinition definition in definitions.Values)
            {
                state.AddCardDefinition(definition);
            }
        }
    }
}