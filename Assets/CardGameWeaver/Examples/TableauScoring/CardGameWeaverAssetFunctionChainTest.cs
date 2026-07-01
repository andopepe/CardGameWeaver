using System.Collections.Generic;
using CardGameWeaver.Core;
using CardGameWeaver.Unity;
using UnityEngine;

public class CardGameWeaverAssetFunctionChainTest : MonoBehaviour
{
    [Header("CardGameWeaver Assets")]
    [SerializeField] private CardDatabaseAsset cardDatabase;

    private CardGameEngine engine;

    private void Start()
    {
        if (cardDatabase == null)
        {
            Debug.LogError("Card database is missing. Assign a CardDatabaseAsset in the Inspector.");
            return;
        }

        List<string> errors = cardDatabase.ValidateDatabase();

        if (errors.Count > 0)
        {
            foreach (string error in errors)
                Debug.LogError(error);

            return;
        }

        GameState state = new GameState();
        CardDatabaseAssetConverter.AddDefinitionsToState(cardDatabase, state);

        Dictionary<string, List<CardFunctionChain>> chainsByCardId =
            CardDatabaseAssetConverter.ToCoreFunctionChains(cardDatabase);

        PlayerState playerOne = new PlayerState(0, "Player One");
        playerOne.AddZone(new CardZone("deck", "Deck", 0, ZoneVisibility.Hidden));
        playerOne.AddZone(new CardZone("discard", "Discard", 0, ZoneVisibility.Public));
        playerOne.AddZone(new CardZone("hand", "Hand", 0, ZoneVisibility.OwnerOnly));
        playerOne.AddZone(new CardZone("tableau", "Tableau", 0, ZoneVisibility.Public));

        state.Players.Add(playerOne);

        CardZone tableau = playerOne.GetZone("tableau");

        tableau.AddCard(new CardInstance("card_001", "soldier", 0) { IsFaceUp = true });
        tableau.AddCard(new CardInstance("card_002", "soldier", 0) { IsFaceUp = true });
        tableau.AddCard(new CardInstance("card_003", "captain", 0) { IsFaceUp = true });

        engine = new CardGameEngine(state);
        engine.OnGameEvent += HandleGameEvent;

        CardFunctionRunner runner = new CardFunctionRunner();

        List<CardExecutionContext> contexts = runner.RunTrigger(
            engine,
            chainsByCardId,
            CardFunctionTrigger.AtEndGame,
            0);

        foreach (CardExecutionContext context in contexts)
        {
            foreach (string log in context.DebugLog)
            {
                Debug.Log(log);
            }
        }

        Debug.Log($"Final points: {playerOne.GetPoints()}");
    }

    private void HandleGameEvent(GameEvent gameEvent)
    {
        Debug.Log($"Event #{gameEvent.SequenceNumber}: {gameEvent.EventType}");

        if (gameEvent is PlayerVariableChangedEvent variableChanged)
        {
            Debug.Log(
                $"Player {variableChanged.PlayerId} variable changed: " +
                $"{variableChanged.VariableName} {variableChanged.OldValue} -> {variableChanged.NewValue}");
        }
    }
}