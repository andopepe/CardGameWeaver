using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Runs card function chains.
    /// 
    /// This class is responsible for creating execution contexts, executing chains,
    /// and publishing events produced by function steps.
    /// 
    /// Long term, this runner will likely be used by the game engine when events
    /// such as WhenPlayed, AtEndTurn, or AtEndGame occur.
    /// </summary>
    public class CardFunctionRunner
    {
        /// <summary>
        /// Runs one specific function chain from one source card.
        /// </summary>
        public CardExecutionContext RunChain(
            CardGameEngine engine,
            CardInstance sourceCard,
            CardFunctionChain chain,
            int actingPlayerId,
            string sourceActionId = "")
        {
            CardExecutionContext context = new CardExecutionContext(
                engine.State,
                engine,
                sourceCard,
                actingPlayerId,
                sourceActionId);

            chain.Execute(context);

            foreach (GameEvent gameEvent in context.ProducedEvents)
            {
                engine.PublishEvent(gameEvent);
            }

            return context;
        }

        /// <summary>
        /// Finds and runs every card function chain matching a trigger.
        /// 
        /// The provided dictionary maps CardDefinition ids to their function chains.
        /// This method currently searches cards in player zones.
        /// Shared zone scanning can be added when needed.
        /// </summary>
        public List<CardExecutionContext> RunTrigger(
            CardGameEngine engine,
            Dictionary<string, List<CardFunctionChain>> chainsByCardDefinitionId,
            CardFunctionTrigger trigger,
            int actingPlayerId,
            string sourceActionId = "")
        {
            List<CardExecutionContext> contexts = new();

            foreach (PlayerState player in engine.State.Players)
            {
                foreach (CardZone zone in player.Zones.Values)
                {
                    foreach (CardInstance card in zone.Cards)
                    {
                        if (!chainsByCardDefinitionId.TryGetValue(card.DefinitionId, out List<CardFunctionChain> chains))
                            continue;

                        foreach (CardFunctionChain chain in chains)
                        {
                            if (chain.Trigger != trigger)
                                continue;

                            contexts.Add(RunChain(engine, card, chain, actingPlayerId, sourceActionId));
                        }
                    }
                }
            }

            return contexts;
        }
    }
}