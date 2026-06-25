namespace CardGameWeaver.Core
{
    /// <summary>
    /// Shared constant values used by CardGameWeaver Core.
    /// 
    /// Keep framework level string keys here when multiple systems need to agree
    /// on the same variable name.
    /// </summary>
    public static class CardGameWeaverConstants
    {
        /// <summary>
        /// Default player variable key used by scoring games.
        /// Games can still define their own variables, but this gives scoring
        /// functions and examples a common points value.
        /// </summary>
        public const string PointsVariable = "points";

        /// <summary>
        /// Reserved execution context variable name for the most recent step result.
        /// This supports simple pipeline style function chains.
        /// </summary>
        public const string PreviousResultVariable = "_previousResult";
    }
}