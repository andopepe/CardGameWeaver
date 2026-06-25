using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Base class for all events produced by the authoritative game engine.
    /// 
    /// Events are the main bridge between game logic, multiplayer, replay,
    /// debugging, and Unity visuals.
    /// 
    /// The engine changes state, emits ordered events, and the Unity layer
    /// animates those events.
    /// </summary>
    [Serializable]
    public abstract class GameEvent
    {
        /// <summary>
        /// Monotonically increasing number assigned by the authoritative engine.
        /// Clients should process events in sequence order.
        /// </summary>
        public long SequenceNumber;

        /// <summary>
        /// Unique id for this event.
        /// </summary>
        public string EventId;

        /// <summary>
        /// Id of the action that caused this event.
        /// Can be empty for manually run tests or system generated events.
        /// </summary>
        public string SourceActionId;

        /// <summary>
        /// Player responsible for the action or trigger that created this event.
        /// </summary>
        public int ActingPlayerId;

        /// <summary>
        /// Stable string event type for serialization, debugging, and networking.
        /// </summary>
        public string EventType;

        protected GameEvent(string eventType, int actingPlayerId, string sourceActionId)
        {
            EventId = Guid.NewGuid().ToString("N");
            EventType = eventType;
            ActingPlayerId = actingPlayerId;
            SourceActionId = sourceActionId;
        }
    }
}