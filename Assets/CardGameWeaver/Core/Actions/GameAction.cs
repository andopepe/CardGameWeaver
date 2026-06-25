using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Base class for all player or system requests.
    /// 
    /// Actions are requests to change the game state.
    /// They should be serializable plain data so they can eventually be sent
    /// over a network, saved in a replay, or tested without Unity visuals.
    /// 
    /// Examples:
    /// MoveCardAction
    /// DrawCardsAction
    /// PlayCardAction
    /// EndTurnAction
    /// SelectTargetAction
    /// </summary>
    [Serializable]
    public abstract class GameAction
    {
        /// <summary>
        /// Unique id for this action.
        /// Events produced by this action should store this id as SourceActionId.
        /// </summary>
        public string ActionId;

        /// <summary>
        /// Player who requested or caused this action.
        /// System actions can use a special value later if needed.
        /// </summary>
        public int ActingPlayerId;

        protected GameAction(int actingPlayerId)
        {
            ActionId = Guid.NewGuid().ToString("N");
            ActingPlayerId = actingPlayerId;
        }
    }
}