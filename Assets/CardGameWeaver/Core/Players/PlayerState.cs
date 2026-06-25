using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Represents one player in the current game state.
    /// 
    /// PlayerState stores generic data only:
    /// zones, variables, id, and display name.
    /// 
    /// Specific games can decide what variables and zones each player needs.
    /// </summary>
    [Serializable]
    public class PlayerState
    {
        /// <summary>
        /// Stable player id used by actions, events, zones, and multiplayer.
        /// </summary>
        public int PlayerId;

        /// <summary>
        /// Human readable player name.
        /// </summary>
        public string DisplayName;

        /// <summary>
        /// Zones owned by this player.
        /// Examples: deck, hand, tableau, discard.
        /// </summary>
        public Dictionary<string, CardZone> Zones = new();

        /// <summary>
        /// Generic player values.
        /// Examples: points, health, energy, coins, actionsRemaining.
        /// </summary>
        public Dictionary<string, object> Variables = new();

        public PlayerState(int playerId, string displayName)
        {
            PlayerId = playerId;
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? $"Player {playerId}" : displayName;
            Variables[CardGameWeaverConstants.PointsVariable] = 0;
        }

        /// <summary>
        /// Adds or replaces a player owned zone.
        /// </summary>
        public void AddZone(CardZone zone)
        {
            Zones[zone.Id] = zone;
        }

        /// <summary>
        /// Gets a player owned zone by id.
        /// Throws if the zone does not exist because missing zones usually indicate
        /// setup or game module errors.
        /// </summary>
        public CardZone GetZone(string zoneId)
        {
            if (!Zones.TryGetValue(zoneId, out CardZone zone))
                throw new KeyNotFoundException($"Player {PlayerId} does not have zone '{zoneId}'.");

            return zone;
        }

        /// <summary>
        /// Convenience getter for the common points variable.
        /// </summary>
        public int GetPoints()
        {
            return GetVariable<int>(CardGameWeaverConstants.PointsVariable, 0);
        }

        /// <summary>
        /// Adds points directly.
        /// 
        /// Function steps should prefer CardExecutionContext.ChangePlayerVariable
        /// when the change needs to produce an event.
        /// </summary>
        public void AddPoints(int amount)
        {
            int current = GetPoints();
            SetVariable(CardGameWeaverConstants.PointsVariable, current + amount);
        }

        /// <summary>
        /// Reads a typed player variable.
        /// Returns fallback if the key does not exist or cannot be converted.
        /// </summary>
        public T GetVariable<T>(string key, T fallback = default)
        {
            if (!Variables.TryGetValue(key, out object value))
                return fallback;

            return value is T typedValue ? typedValue : fallback;
        }

        /// <summary>
        /// Sets or replaces a player variable.
        /// This does not create an event by itself.
        /// </summary>
        public void SetVariable(string key, object value)
        {
            Variables[key] = value;
        }
    }
}