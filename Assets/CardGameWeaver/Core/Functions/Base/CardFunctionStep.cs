using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Base class for one reusable card function block.
    /// 
    /// Function steps are the building blocks used to construct card behavior.
    /// Examples:
    /// - Count cards with tag
    /// - Multiply number
    /// - Gain points
    /// - Draw cards
    /// - If number comparison
    /// </summary>
    [Serializable]
    public abstract class CardFunctionStep
    {
        /// <summary>
        /// Optional display name for editor/debugging.
        /// </summary>
        public string StepName;

        /// <summary>
        /// Disabled steps are skipped when the chain runs.
        /// Useful for testing card behavior in the editor.
        /// </summary>
        public bool Enabled = true;

        /// <summary>
        /// Optional variable name where this step should store its result.
        /// The result is always also stored as PreviousResult.
        /// </summary>
        public string StoreResultAs;

        /// <summary>
        /// Executes this function step using the shared chain context.
        /// </summary>
        public abstract void Execute(CardExecutionContext context);
    }
}