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
        /// <summary>
        /// Converts all valid card assets in a database into core CardDefinition objects.
        /// </summary>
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

        /// <summary>
        /// Adds all card definitions from a database to an existing GameState.
        /// </summary>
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