using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Counts cards in a zone whose card definition has a required tag.
    /// 
    /// This is a common scoring and condition building block.
    /// Example:
    /// Count all cards tagged Soldier in the owner's tableau.
    /// </summary>
    [Serializable]
    [CardFunction(
        "core.query.count_cards_with_tag",
        "Count Cards With Tag",
        CardFunctionCategory.Query,
        "Counts cards in a zone whose definitions have a required tag.")]
    public class CountCardsWithTagStep : CardFunctionStep
    {
        /// <summary>
        /// Zone to search.
        /// </summary>
        public ZoneReference Zone;

        /// <summary>
        /// Required tag on the CardDefinition.
        /// </summary>
        public string RequiredTag;

        public CountCardsWithTagStep()
        {
            StepName = "Count Cards With Tag";
        }

        public CountCardsWithTagStep(ZoneReference zone, string requiredTag, string storeResultAs)
        {
            StepName = "Count Cards With Tag";
            Zone = zone;
            RequiredTag = requiredTag;
            StoreResultAs = storeResultAs;
        }

        public override void Execute(CardExecutionContext context)
        {
            CardZone zone = Zone.Resolve(context.State);
            int count = 0;

            foreach (CardInstance card in zone.Cards)
            {
                CardDefinition definition = context.State.GetCardDefinition(card.DefinitionId);

                if (definition.HasTag(RequiredTag))
                    count++;
            }

            context.SetResult(count, StoreResultAs);
            context.AddDebug($"Counted {count} cards with tag '{RequiredTag}' in {Zone}.");
        }
    }
}