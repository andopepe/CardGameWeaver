using CardGameWeaver.Core;
using CardGameWeaver.Unity;
using UnityEngine;

public class CardGameWeaverAssetDatabaseTest : MonoBehaviour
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

        RunDatabaseValidation();

        GameState state = new GameState();

        CardDatabaseAssetConverter.AddDefinitionsToState(cardDatabase, state);

        Debug.Log($"Loaded {state.CardDefinitions.Count} card definitions into GameState.");

        LogLoadedCard("soldier", state);
        LogLoadedCard("captain", state);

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

    private void RunDatabaseValidation()
    {
        var errors = cardDatabase.ValidateDatabase();

        if (errors.Count == 0)
        {
            Debug.Log("Card database validation passed.");
            return;
        }

        foreach (string error in errors)
        {
            Debug.LogError(error);
        }
    }

    private void LogLoadedCard(string cardId, GameState state)
    {
        if (!state.CardDefinitions.TryGetValue(cardId, out CardDefinition definition))
        {
            Debug.LogWarning($"Card definition '{cardId}' was not found in the database.");
            return;
        }

        int coreValue = definition.GetMetadata<int>("coreValue", 0);

        Debug.Log(
            $"Loaded card definition: {definition.Id}, " +
            $"name: {definition.DisplayName}, " +
            $"coreValue: {coreValue}");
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