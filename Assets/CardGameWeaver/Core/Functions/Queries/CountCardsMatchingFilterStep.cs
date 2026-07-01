using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Counts cards that match a reusable CardFilter.
    /// 
    /// This is the more flexible replacement for CountCardsWithTagStep.
    /// CountCardsWithTagStep can stay as a simple shortcut.
    /// </summary>
    [Serializable]
    [CardFunction(
        "core.query.count_cards_matching_filter",
        "Count Cards Matching Filter",
        CardFunctionCategory.Query,
        "Counts cards across one or more zones using tag, visibility, owner, controller, and metadata filters.")]
    public class CountCardsMatchingFilterStep : CardFunctionStep
    {
        /// <summary>
        /// Filter that decides which zones to search and which cards match.
        /// </summary>
        public CardFilter Filter = new();

        public CountCardsMatchingFilterStep()
        {
            StepName = "Count Cards Matching Filter";
        }

        public override void Execute(CardExecutionContext context)
        {
            List<CardInstance> matchingCards =
                CardFilterMatcher.GetMatchingCards(context, Filter);

            int count = matchingCards.Count;

            context.SetResult(count, StoreResultAs);

            context.AddDebug(
                $"Counted {count} card(s) matching filter. Stored as '{StoreResultAs}'.");
        }
    }
}