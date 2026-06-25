using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Serializable reference to either a shared zone or a player owned zone.
    /// 
    /// Actions and events use ZoneReference instead of direct CardZone references
    /// so they can be serialized, logged, replayed, and sent over a network.
    /// </summary>
    [Serializable]
    public struct ZoneReference
    {
        /// <summary>
        /// True when this points to GameState.SharedZones.
        /// False when this points to a player's zone.
        /// </summary>
        public bool IsSharedZone;

        /// <summary>
        /// Player id when this is a player owned zone.
        /// Ignored for shared zones.
        /// </summary>
        public int PlayerId;

        /// <summary>
        /// Zone id.
        /// Examples: deck, hand, tableau, discard.
        /// </summary>
        public string ZoneId;

        public static ZoneReference Shared(string zoneId)
        {
            return new ZoneReference
            {
                IsSharedZone = true,
                PlayerId = -1,
                ZoneId = zoneId
            };
        }

        public static ZoneReference Player(int playerId, string zoneId)
        {
            return new ZoneReference
            {
                IsSharedZone = false,
                PlayerId = playerId,
                ZoneId = zoneId
            };
        }

        /// <summary>
        /// Resolves this reference into an actual CardZone from GameState.
        /// </summary>
        public CardZone Resolve(GameState state)
        {
            return IsSharedZone
                ? state.GetSharedZone(ZoneId)
                : state.GetPlayer(PlayerId).GetZone(ZoneId);
        }

        public override string ToString()
        {
            return IsSharedZone
                ? $"Shared:{ZoneId}"
                : $"Player:{PlayerId}:{ZoneId}";
        }
    }
}