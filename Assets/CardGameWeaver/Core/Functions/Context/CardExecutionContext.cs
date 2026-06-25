using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Temporary execution state for one card function chain.
    /// 
    /// This is how function steps pass values to later steps.
    /// It supports both:
    /// - named variables, such as soldierCount
    /// - previous result, similar to a pipeline
    /// 
    /// The context also collects produced events and debug logs.
    /// </summary>
    public class CardExecutionContext
    {
        public GameState State { get; }
        public CardGameEngine Engine { get; }
        public CardInstance SourceCard { get; }
        public int ActingPlayerId { get; }
        public string SourceActionId { get; }

        /// <summary>
        /// Most recent result produced by a function step.
        /// Useful for simple step by step chains.
        /// </summary>
        public object PreviousResult { get; private set; }

        /// <summary>
        /// Named values produced or used by function steps.
        /// Example: soldierCount, rawPoints, finalPoints.
        /// </summary>
        public Dictionary<string, object> Variables { get; } = new();

        /// <summary>
        /// Events produced by this function chain.
        /// These events can later drive UI, networking, replay, and debugging.
        /// </summary>
        public List<GameEvent> ProducedEvents { get; } = new();

        /// <summary>
        /// Human readable log of what happened during function execution.
        /// Useful for the future CardGameWeaver Lab editor window.
        /// </summary>
        public List<string> DebugLog { get; } = new();

        public CardExecutionContext(
            GameState state,
            CardGameEngine engine,
            CardInstance sourceCard,
            int actingPlayerId,
            string sourceActionId = "")
        {
            State = state;
            Engine = engine;
            SourceCard = sourceCard;
            ActingPlayerId = actingPlayerId;
            SourceActionId = sourceActionId;
        }

        /// <summary>
        /// Stores a step result as both the previous result and optionally a named variable.
        /// </summary>
        public void SetResult(object value, string storeAs = "")
        {
            PreviousResult = value;
            Variables[CardGameWeaverConstants.PreviousResultVariable] = value;

            if (!string.IsNullOrWhiteSpace(storeAs))
                Variables[storeAs] = value;
        }

        public T GetVariable<T>(string key, T fallback = default)
        {
            if (!Variables.TryGetValue(key, out object value))
                return fallback;

            if (value is T typedValue)
                return typedValue;

            try
            {
                return (T)System.Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return fallback;
            }
        }

        public void AddDebug(string message)
        {
            DebugLog.Add(message);
        }

        public void AddEvent(GameEvent gameEvent)
        {
            ProducedEvents.Add(gameEvent);
        }

        /// <summary>
        /// Changes a player variable and creates a PlayerVariableChangedEvent.
        /// 
        /// Function steps should use this instead of modifying player variables directly
        /// whenever the change needs to be visible to UI or multiplayer clients.
        /// </summary>
        public void ChangePlayerVariable(
            int playerId,
            string variableName,
            object newValue,
            object deltaValue = null,
            string sourceCardInstanceId = "")
        {
            PlayerState player = State.GetPlayer(playerId);

            player.Variables.TryGetValue(variableName, out object oldValue);
            player.SetVariable(variableName, newValue);

            AddEvent(new PlayerVariableChangedEvent(
                ActingPlayerId,
                SourceActionId,
                playerId,
                variableName,
                oldValue,
                newValue,
                deltaValue,
                sourceCardInstanceId));
        }
    }
}