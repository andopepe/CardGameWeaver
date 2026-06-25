namespace CardGameWeaver.Core
{
    /// <summary>
    /// Describes how much information players should be able to see about a zone.
    /// 
    /// This is important for multiplayer, hidden information, spectators, and
    /// filtered player views.
    /// </summary>
    public enum ZoneVisibility
    {
        /// <summary>
        /// All players can see the cards in this zone.
        /// Example: tableau, discard pile, battlefield.
        /// </summary>
        Public,

        /// <summary>
        /// Cards are hidden.
        /// Example: face down deck contents.
        /// </summary>
        Hidden,

        /// <summary>
        /// Only the owning player should see card identities.
        /// Example: player hand.
        /// </summary>
        OwnerOnly,

        /// <summary>
        /// Only the top card should be visible.
        /// Example: some discard piles or reveal decks.
        /// </summary>
        TopCardVisible,

        /// <summary>
        /// Only the number of cards should be visible.
        /// Example: opponent deck count.
        /// </summary>
        CountOnly
    }
}