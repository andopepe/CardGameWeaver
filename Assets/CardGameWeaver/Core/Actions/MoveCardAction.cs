using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Requests that a specific card instance move from one zone to another.
    /// 
    /// This is one of the most important base actions in CardGameWeaver.
    /// Many card game operations eventually become a move between zones:
    /// playing, discarding, banishing, returning to hand, deploying, or cleaning up.
    /// </summary>
    [Serializable]
    public class MoveCardAction : GameAction
    {
        /// <summary>
        /// Specific runtime card copy to move.
        /// This must be a CardInstance id, not a CardDefinition id.
        /// </summary>
        public string CardInstanceId;

        /// <summary>
        /// Zone the card is expected to currently be in.
        /// Keeping this explicit helps validation and debugging.
        /// </summary>
        public ZoneReference FromZone;

        /// <summary>
        /// Zone the card should move into.
        /// </summary>
        public ZoneReference ToZone;

        /// <summary>
        /// Target index in the destination zone.
        /// Use -1 to append to the end.
        /// </summary>
        public int ToIndex;

        public MoveCardAction(
            int actingPlayerId,
            string cardInstanceId,
            ZoneReference fromZone,
            ZoneReference toZone,
            int toIndex = -1)
            : base(actingPlayerId)
        {
            CardInstanceId = cardInstanceId;
            FromZone = fromZone;
            ToZone = toZone;
            ToIndex = toIndex;
        }
    }
}