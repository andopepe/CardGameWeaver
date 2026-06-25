namespace CardGameWeaver.Core
{
    /// <summary>
    /// Defines where a ValueSource reads its value from.
    /// </summary>
    public enum ValueSourceType
    {
        /// <summary>
        /// A directly configured value.
        /// Example: 2, 5, true, "Soldier".
        /// </summary>
        Constant,

        /// <summary>
        /// A named variable stored in the current CardExecutionContext.
        /// Example: soldierCount, bonusPoints, finalScore.
        /// </summary>
        NamedVariable,

        /// <summary>
        /// The most recent result from the previous function step.
        /// </summary>
        PreviousResult,

        /// <summary>
        /// Metadata from the source card's CardDefinition.
        /// Example: coreValue, cost, attack.
        /// </summary>
        CardMetadata,

        /// <summary>
        /// A variable from a player.
        /// Example: points, energy, health.
        /// </summary>
        PlayerVariable,

        /// <summary>
        /// A variable from the global GameState.
        /// Example: roundNumber, draftDirection, gameMode.
        /// </summary>
        GameVariable
    }
}