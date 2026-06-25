using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Represents one runtime copy of a card during a match.
    /// 
    /// Multiple CardInstances can point to the same CardDefinition.
    /// For example, a deck may contain three Soldier instances that all use
    /// the same Soldier definition.
    /// </summary>
    [Serializable]
    public class CardInstance
    {
        /// <summary>
        /// Stable id for this specific card copy in the current game.
        /// This is important for multiplayer, visual sync, replays, and debugging.
        /// </summary>
        public string InstanceId;

        /// <summary>
        /// Id of the CardDefinition this instance uses.
        /// </summary>
        public string DefinitionId;

        /// <summary>
        /// Original owning player.
        /// </summary>
        public int OwnerPlayerId;

        /// <summary>
        /// Current controlling player.
        /// This may differ from OwnerPlayerId in games with steal/control effects.
        /// </summary>
        public int ControllerPlayerId;

        /// <summary>
        /// Whether this card is currently face up in the authoritative state.
        /// Visibility filtering may still hide this from some players.
        /// </summary>
        public bool IsFaceUp;

        /// <summary>
        /// Runtime state for this specific card copy.
        /// Examples: damage, tapped, selected, temporaryBonus, upgraded.
        /// </summary>
        public Dictionary<string, object> State = new();

        public CardInstance(string instanceId, string definitionId, int ownerPlayerId)
        {
            if (string.IsNullOrWhiteSpace(instanceId))
                throw new ArgumentException("Card instance id cannot be empty.", nameof(instanceId));

            if (string.IsNullOrWhiteSpace(definitionId))
                throw new ArgumentException("Card definition id cannot be empty.", nameof(definitionId));

            InstanceId = instanceId;
            DefinitionId = definitionId;
            OwnerPlayerId = ownerPlayerId;
            ControllerPlayerId = ownerPlayerId;
            IsFaceUp = false;
        }

        /// <summary>
        /// Reads a typed runtime state value.
        /// </summary>
        public T GetState<T>(string key, T fallback = default)
        {
            if (!State.TryGetValue(key, out object value))
                return fallback;

            return value is T typedValue ? typedValue : fallback;
        }

        /// <summary>
        /// Sets or replaces a runtime state value.
        /// </summary>
        public void SetState(string key, object value)
        {
            State[key] = value;
        }
    }
}