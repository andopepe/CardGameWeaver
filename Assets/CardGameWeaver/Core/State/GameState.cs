using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Authoritative snapshot of the current game.
    /// 
    /// GameState stores logical state only.
    /// It should not contain Unity objects or visual references.
    /// </summary>
    [Serializable]
    public class GameState
    {
        /// <summary>
        /// Players currently in the game.
        /// </summary>
        public List<PlayerState> Players = new();

        /// <summary>
        /// Zones not owned by a specific player.
        /// Examples: shared market, central discard, shared deck.
        /// </summary>
        public Dictionary<string, CardZone> SharedZones = new();

        /// <summary>
        /// Card templates available in this game.
        /// Keyed by CardDefinition.Id.
        /// </summary>
        public Dictionary<string, CardDefinition> CardDefinitions = new();

        /// <summary>
        /// Generic global game variables.
        /// Examples: roundNumber, draftDirection, currentPhase.
        /// </summary>
        public Dictionary<string, object> Variables = new();

        /// <summary>
        /// Player whose turn or priority it currently is.
        /// </summary>
        public int ActivePlayerId = -1;

        /// <summary>
        /// Current turn number.
        /// </summary>
        public int TurnNumber = 0;

        /// <summary>
        /// Current phase name.
        /// Examples: setup, draw, main, scoring.
        /// </summary>
        public string CurrentPhase = "setup";

        public PlayerState GetPlayer(int playerId)
        {
            PlayerState player = Players.Find(p => p.PlayerId == playerId);

            if (player == null)
                throw new KeyNotFoundException($"No player with id '{playerId}' exists.");

            return player;
        }

        public void AddSharedZone(CardZone zone)
        {
            SharedZones[zone.Id] = zone;
        }

        public CardZone GetSharedZone(string zoneId)
        {
            if (!SharedZones.TryGetValue(zoneId, out CardZone zone))
                throw new KeyNotFoundException($"No shared zone with id '{zoneId}' exists.");

            return zone;
        }

        public void AddCardDefinition(CardDefinition definition)
        {
            CardDefinitions[definition.Id] = definition;
        }

        public CardDefinition GetCardDefinition(string definitionId)
        {
            if (!CardDefinitions.TryGetValue(definitionId, out CardDefinition definition))
                throw new KeyNotFoundException($"No card definition with id '{definitionId}' exists.");

            return definition;
        }
    }
}