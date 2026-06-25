using CardGameWeaver.Core;
using UnityEngine;

public class CardGameWeaverFunctionTest : MonoBehaviour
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

        CardZone tableau = playerOne.GetZone("tableau");

        tableau.AddCard(new CardInstance("card_001", "soldier", 0) { IsFaceUp = true });
        tableau.AddCard(new CardInstance("card_002", "soldier", 0) { IsFaceUp = true });
        tableau.AddCard(new CardInstance("card_003", "captain", 0) { IsFaceUp = true });

        engine = new CardGameEngine(state);
        engine.OnGameEvent += HandleGameEvent;

        CardInstance captainCard = tableau.FindCard("card_003");

        CardFunctionChain captainScoringChain = new CardFunctionChain(
            "Captain End Game Scoring",
            CardFunctionTrigger.AtEndGame);

        captainScoringChain.Steps.Add(new CountCardsWithTagStep(
            ZoneReference.Player(0, "tableau"),
            "Soldier",
            "soldierCount"));

        captainScoringChain.Steps.Add(new MultiplyNumberStep(
            ValueSource.NamedVariable("soldierCount"),
            2,
            "bonusPoints"));

        captainScoringChain.Steps.Add(new CapNumberStep(
            ValueSource.NamedVariable("bonusPoints"),
            10,
            "finalPoints"));

        captainScoringChain.Steps.Add(new GainPointsStep(
            0,
            ValueSource.NamedVariable("finalPoints")));

        CardFunctionRunner runner = new CardFunctionRunner();

        CardExecutionContext context = runner.RunChain(
            engine,
            captainCard,
            captainScoringChain,
            0);

        foreach (string log in context.DebugLog)
        {
            Debug.Log(log);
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