using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Requests that one or more cards be drawn from one zone into another zone.
    /// 
    /// This action is intentionally generic.
    /// It can support normal deck to hand drawing, market draws, reward draws,
    /// or any game specific draw style that moves cards from the top of one zone
    /// into another zone.
    /// 
    /// The engine currently draws from index 0 of the source zone.
    /// </summary>
    [Serializable]
    public class DrawCardsAction : GameAction
    {
        /// <summary>
        /// Source zone cards will be drawn from.
        /// Usually this is a deck.
        /// </summary>
        public ZoneReference FromZone;

        /// <summary>
        /// Destination zone cards will be added to.
        /// Usually this is a hand.
        /// </summary>
        public ZoneReference ToZone;

        /// <summary>
        /// Maximum number of cards to draw.
        /// If the source zone has fewer cards, the engine draws as many as possible.
        /// </summary>
        public int Count;

        public DrawCardsAction(
            int actingPlayerId,
            ZoneReference fromZone,
            ZoneReference toZone,
            int count)
            : base(actingPlayerId)
        {
            FromZone = fromZone;
            ToZone = toZone;
            Count = count;
        }
    }
}