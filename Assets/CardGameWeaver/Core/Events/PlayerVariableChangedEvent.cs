using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Event produced when a player variable changes.
    /// 
    /// Examples:
    /// points changed
    /// energy changed
    /// health changed
    /// coins changed
    /// actions remaining changed
    /// 
    /// Values are stored as strings for simple serialization and debugging.
    /// The authoritative GameState still stores the actual variable object.
    /// </summary>
    [Serializable]
    public class PlayerVariableChangedEvent : GameEvent
    {
        /// <summary>
        /// Player whose variable changed.
        /// </summary>
        public int PlayerId;

        /// <summary>
        /// Name of the variable that changed.
        /// Examples: points, energy, health.
        /// </summary>
        public string VariableName;

        /// <summary>
        /// Previous value as a display and serialization friendly string.
        /// </summary>
        public string OldValue;

        /// <summary>
        /// New value as a display and serialization friendly string.
        /// </summary>
        public string NewValue;

        /// <summary>
        /// Change amount if the variable change has a meaningful delta.
        /// For example, gaining 4 points would use DeltaValue = 4.
        /// </summary>
        public string DeltaValue;

        /// <summary>
        /// Optional card instance responsible for this change.
        /// Useful for score popups, card highlights, and debug logs.
        /// </summary>
        public string SourceCardInstanceId;

        public PlayerVariableChangedEvent(
            int actingPlayerId,
            string sourceActionId,
            int playerId,
            string variableName,
            object oldValue,
            object newValue,
            object deltaValue,
            string sourceCardInstanceId = "")
            : base("PlayerVariableChanged", actingPlayerId, sourceActionId)
        {
            PlayerId = playerId;
            VariableName = variableName;
            OldValue = oldValue?.ToString() ?? "";
            NewValue = newValue?.ToString() ?? "";
            DeltaValue = deltaValue?.ToString() ?? "";
            SourceCardInstanceId = sourceCardInstanceId;
        }
    }
}