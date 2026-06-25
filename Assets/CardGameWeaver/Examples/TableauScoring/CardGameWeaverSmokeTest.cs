using CardGameWeaver.Core;
using UnityEngine;

public class CardGameWeaverSmokeTest : MonoBehaviour
{
    private CardGameEngine engine;

    private void Start()
    {
        GameState state = new GameState();

        CardDefinition soldier = new CardDefinition("soldier", "Soldier");
        soldier.Tags.Add("Soldier");
        soldier.SetMetadata("coreValue", 1);

        CardDefinition captain = new CardDefinition("captain", "Captain");
        captain.Tags.Add("Leader");
        captain.SetMetadata("coreValue", 2);

        state.AddCardDefinition(soldier);
        state.AddCardDefinition(captain);

        PlayerState playerOne = new PlayerState(0, "Player One");

        playerOne.AddZone(new CardZone("deck", "Deck", 0, ZoneVisibility.Hidden));
        playerOne.AddZone(new CardZone("hand", "Hand", 0, ZoneVisibility.OwnerOnly));
        playerOne.AddZone(new CardZone("tableau", "Tableau", 0, ZoneVisibility.Public));
        playerOne.AddZone(new CardZone("discard", "Discard", 0, ZoneVisibility.Public));

        state.Players.Add(playerOne);

        CardZone deck = playerOne.GetZone("deck");

        deck.AddCard(new CardInstance("card_001", "soldier", 0));
        deck.AddCard(new CardInstance("card_002", "captain", 0));
        deck.AddCard(new CardInstance("card_003", "soldier", 0));

        CardGameRandom.Shuffle(deck.Cards, seed: 12345);

        engine = new CardGameEngine(state);
        engine.OnGameEvent += HandleGameEvent;

        ActionResult result = engine.ApplyAction(new DrawCardsAction(
            0,
            ZoneReference.Player(0, "deck"),
            ZoneReference.Player(0, "hand"),
            2));

        Debug.Log($"Action success: {result.WasSuccessful}");

        foreach (string log in result.DebugLog)
        {
            Debug.Log(log);
        }

        Debug.Log($"Deck count: {playerOne.GetZone("deck").Cards.Count}");
        Debug.Log($"Hand count: {playerOne.GetZone("hand").Cards.Count}");
    }

    private void HandleGameEvent(GameEvent gameEvent)
    {
        Debug.Log($"Event #{gameEvent.SequenceNumber}: {gameEvent.EventType}");

        if (gameEvent is CardMovedEvent moved)
        {
            Debug.Log($"Card moved: {moved.CardInstanceId}, {moved.FromZone} -> {moved.ToZone}");
        }
    }
}