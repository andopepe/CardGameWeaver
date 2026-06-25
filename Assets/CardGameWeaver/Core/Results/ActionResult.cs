using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Result returned after the engine attempts to apply an action.
    /// 
    /// This is useful for gameplay, UI, debugging, and multiplayer.
    /// A client can request an action and receive either a failure reason
    /// or the events produced by the accepted action.
    /// </summary>
    public class ActionResult
    {
        /// <summary>
        /// Whether the action was successfully applied.
        /// </summary>
        public bool WasSuccessful;

        /// <summary>
        /// Human readable failure reason when WasSuccessful is false.
        /// </summary>
        public string FailureReason;

        /// <summary>
        /// Events produced by the action.
        /// Unity visuals can animate these events.
        /// Multiplayer adapters can send these events to clients.
        /// </summary>
        public List<GameEvent> Events = new();

        /// <summary>
        /// Human readable debug output from action resolution.
        /// </summary>
        public List<string> DebugLog = new();

        public static ActionResult Success(List<GameEvent> events, List<string> debugLog = null)
        {
            return new ActionResult
            {
                WasSuccessful = true,
                FailureReason = "",
                Events = events ?? new List<GameEvent>(),
                DebugLog = debugLog ?? new List<string>()
            };
        }

        public static ActionResult Failure(string reason)
        {
            return new ActionResult
            {
                WasSuccessful = false,
                FailureReason = reason,
                Events = new List<GameEvent>(),
                DebugLog = new List<string>()
            };
        }
    }
}