using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// A named list of function steps that runs from a specific trigger.
    /// 
    /// Cards can have multiple chains.
    /// Example:
    /// Chain 1: WhenPlayed, draw one card.
    /// Chain 2: AtEndGame, score points per Soldier.
    /// </summary>
    [Serializable]
    public class CardFunctionChain
    {
        public string ChainName;
        public CardFunctionTrigger Trigger;

        /// <summary>
        /// Ordered list of function steps.
        /// In the future this may be represented visually with a node graph,
        /// but the first implementation uses a simple list.
        /// </summary>
        public List<CardFunctionStep> Steps = new();

        public CardFunctionChain(string chainName, CardFunctionTrigger trigger)
        {
            ChainName = chainName;
            Trigger = trigger;
        }

        public void Execute(CardExecutionContext context)
        {
            context.AddDebug($"Running chain: {ChainName}");

            foreach (CardFunctionStep step in Steps)
            {
                if (step == null)
                    continue;

                if (!step.Enabled)
                {
                    context.AddDebug($"Skipped disabled step: {step.GetType().Name}");
                    continue;
                }

                context.AddDebug($"Step: {step.GetType().Name}");
                step.Execute(context);
            }

            context.AddDebug($"Finished chain: {ChainName}");
        }
    }
}