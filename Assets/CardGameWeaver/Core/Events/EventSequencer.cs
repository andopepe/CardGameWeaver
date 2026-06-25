namespace CardGameWeaver.Core
{
    /// <summary>
    /// Assigns increasing sequence numbers to game events.
    /// 
    /// Sequence numbers are required for multiplayer and visual sync.
    /// Clients should process authoritative events in sequence order.
    /// </summary>
    public class EventSequencer
    {
        private long nextSequenceNumber = 1;

        /// <summary>
        /// Assigns the next sequence number to an event and advances the counter.
        /// </summary>
        public void AssignSequence(GameEvent gameEvent)
        {
            gameEvent.SequenceNumber = nextSequenceNumber;
            nextSequenceNumber++;
        }

        /// <summary>
        /// Resets the sequencer.
        /// This is useful when starting a new game, loading a replay, or running tests.
        /// </summary>
        public void Reset(long startingSequenceNumber = 1)
        {
            nextSequenceNumber = startingSequenceNumber;
        }
    }
}