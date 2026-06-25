using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Authoritative core engine for CardGameWeaver.
    /// 
    /// The engine receives actions, changes GameState, and publishes ordered events.
    /// Unity visuals, multiplayer adapters, replays, and debug tools should listen to
    /// these events instead of modifying game state directly.
    /// </summary>
    public class CardGameEngine
    {
        /// <summary>
        /// Authoritative game state.
        /// </summary>
        public GameState State { get; }

        /// <summary>
        /// Assigns sequence numbers to events.
        /// </summary>
        public EventSequencer Sequencer { get; } = new();

        /// <summary>
        /// Raised whenever the engine publishes an event.
        /// Unity visuals and debug tools can subscribe to this.
        /// </summary>
        public event Action<GameEvent> OnGameEvent;

        public CardGameEngine(GameState state)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
        }

        /// <summary>
        /// Publishes a game event by assigning it the next sequence number and notifying listeners.
        /// 
        /// This is used by both normal actions and card function chains.
        /// </summary>
        public void PublishEvent(GameEvent gameEvent)
        {
            if (gameEvent == null)
                return;

            Sequencer.AssignSequence(gameEvent);
            OnGameEvent?.Invoke(gameEvent);
        }

        /// <summary>
        /// Attempts to apply an action to the authoritative state.
        /// 
        /// Current implementation supports MoveCardAction and DrawCardsAction.
        /// Future versions can add rule validation and modular action resolvers.
        /// </summary>
        public ActionResult ApplyAction(GameAction action)
        {
            if (action == null)
                return ActionResult.Failure("Action cannot be null.");

            List<GameEvent> producedEvents = new();
            List<string> debugLog = new();

            try
            {
                switch (action)
                {
                    case MoveCardAction moveCardAction:
                        ApplyMoveCard(moveCardAction, producedEvents, debugLog);
                        break;

                    case DrawCardsAction drawCardsAction:
                        ApplyDrawCards(drawCardsAction, producedEvents, debugLog);
                        break;

                    default:
                        return ActionResult.Failure($"Unsupported action type: {action.GetType().Name}");
                }

                foreach (GameEvent gameEvent in producedEvents)
                {
                    PublishEvent(gameEvent);
                }

                return ActionResult.Success(producedEvents, debugLog);
            }
            catch (Exception exception)
            {
                return ActionResult.Failure(exception.Message);
            }
        }

        /// <summary>
        /// Applies a card movement and creates a CardMovedEvent.
        /// </summary>
        private void ApplyMoveCard(
            MoveCardAction action,
            List<GameEvent> producedEvents,
            List<string> debugLog)
        {
            CardZone fromZone = action.FromZone.Resolve(State);
            CardZone toZone = action.ToZone.Resolve(State);

            if (!fromZone.RemoveCard(action.CardInstanceId, out CardInstance card, out int fromIndex))
                throw new InvalidOperationException($"Card '{action.CardInstanceId}' was not found in zone '{fromZone.Id}'.");

            int toIndex = toZone.AddCard(card, action.ToIndex);

            CardMovedEvent movedEvent = new CardMovedEvent(
                action.ActingPlayerId,
                action.ActionId,
                action.CardInstanceId,
                action.FromZone,
                action.ToZone,
                fromIndex,
                toIndex);

            producedEvents.Add(movedEvent);

            debugLog.Add($"Moved card {action.CardInstanceId} from {action.FromZone} to {action.ToZone}.");
        }

        /// <summary>
        /// Applies a draw action by moving cards from the top of one zone to another.
        /// Each drawn card creates its own CardMovedEvent.
        /// </summary>
        private void ApplyDrawCards(
            DrawCardsAction action,
            List<GameEvent> producedEvents,
            List<string> debugLog)
        {
            CardZone fromZone = action.FromZone.Resolve(State);
            CardZone toZone = action.ToZone.Resolve(State);

            int drawCount = Math.Min(action.Count, fromZone.Cards.Count);

            for (int i = 0; i < drawCount; i++)
            {
                CardInstance card = fromZone.Cards[0];

                if (!fromZone.RemoveCard(card.InstanceId, out CardInstance removedCard, out int fromIndex))
                    throw new InvalidOperationException($"Could not draw card '{card.InstanceId}'.");

                int toIndex = toZone.AddCard(removedCard);

                CardMovedEvent movedEvent = new CardMovedEvent(
                    action.ActingPlayerId,
                    action.ActionId,
                    removedCard.InstanceId,
                    action.FromZone,
                    action.ToZone,
                    fromIndex,
                    toIndex);

                producedEvents.Add(movedEvent);

                debugLog.Add($"Drew card {removedCard.InstanceId} from {action.FromZone} to {action.ToZone}.");
            }
        }
    }
}