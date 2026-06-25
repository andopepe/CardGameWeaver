using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Event produced when a card instance moves from one zone to another.
    /// 
    /// Unity visuals should listen to this event to animate cards between ZoneViews.
    /// Multiplayer clients should process these events in sequence order to keep
    /// logical visuals synced.
    /// </summary>
    [Serializable]
    public class CardMovedEvent : GameEvent
    {
        /// <summary>
        /// Runtime card copy that moved.
        /// </summary>
        public string CardInstanceId;

        /// <summary>
        /// Logical source zone.
        /// </summary>
        public ZoneReference FromZone;

        /// <summary>
        /// Logical destination zone.
        /// </summary>
        public ZoneReference ToZone;

        /// <summary>
        /// Index the card was removed from in the source zone.
        /// Useful for visual sync, replay, and debugging.
        /// </summary>
        public int FromIndex;

        /// <summary>
        /// Index the card was inserted at in the destination zone.
        /// Useful for deterministic zone layouts.
        /// </summary>
        public int ToIndex;

        public CardMovedEvent(
            int actingPlayerId,
            string sourceActionId,
            string cardInstanceId,
            ZoneReference fromZone,
            ZoneReference toZone,
            int fromIndex,
            int toIndex)
            : base("CardMoved", actingPlayerId, sourceActionId)
        {
            CardInstanceId = cardInstanceId;
            FromZone = fromZone;
            ToZone = toZone;
            FromIndex = fromIndex;
            ToIndex = toIndex;
        }
    }
}