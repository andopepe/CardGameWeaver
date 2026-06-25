namespace CardGameWeaver.Core
{
    /// <summary>
    /// Defines when a card function chain should run.
    /// 
    /// Cards can have multiple chains with different triggers.
    /// Example:
    /// One chain runs WhenPlayed.
    /// Another chain runs AtEndGame.
    /// </summary>
    public enum CardFunctionTrigger
    {
        /// <summary>
        /// Used for editor tests, direct manual execution, or special game logic.
        /// </summary>
        Manual,

        /// <summary>
        /// Runs when the card is played.
        /// </summary>
        WhenPlayed,

        /// <summary>
        /// Runs at the start of a player's turn.
        /// </summary>
        AtStartTurn,

        /// <summary>
        /// Runs at the end of a player's turn.
        /// </summary>
        AtEndTurn,

        /// <summary>
        /// Runs during end game scoring.
        /// </summary>
        AtEndGame
    }
}