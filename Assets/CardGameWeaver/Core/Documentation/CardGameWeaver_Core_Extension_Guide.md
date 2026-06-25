# CardGameWeaver Core Extension Guide

This guide explains how developers can plug into CardGameWeaver Core and add their own game functionality.

CardGameWeaver is designed so specific card games can add custom card functions, actions, events, rules, scoring systems, Unity visuals, and later networking adapters without rewriting the framework.

## Core Philosophy

CardGameWeaver Core should remain mostly pure C#.

The core should not depend on Unity objects like `GameObject`, `MonoBehaviour`, `Transform`, `Sprite`, `Button`, or `RectTransform`.

Unity should be used for:

1. ScriptableObject authoring
2. Views
3. Prefabs
4. Drag and drop
5. Animations
6. Editor tools
7. Testing windows

Core should be used for:

1. Game state
2. Cards
3. Zones
4. Players
5. Actions
6. Events
7. Function chains
8. Rules
9. Scoring
10. Multiplayer ready data flow

## Main Extension Points

You can extend CardGameWeaver through these systems:

1. Custom card function steps
2. Custom actions
3. Custom events
4. Custom variables and metadata
5. Custom zones
6. Custom game modules
7. Custom Unity views
8. Custom networking adapters later

## Current Function Inheritance Standard

Custom card functionality should usually be added by creating a new class that inherits from `CardFunctionStep`.

Every reusable function step should also use the `CardFunction` attribute.

The standard pattern is:

```csharp
using System;

namespace CardGameWeaver.Core
{
    [Serializable]
    [CardFunction(
        "mygame.effect.gain_energy",
        "Gain Energy",
        CardFunctionCategory.Effect,
        "Adds energy to a player and emits a PlayerVariableChangedEvent.")]
    public class GainEnergyStep : CardFunctionStep
    {
        public int TargetPlayerId = -1;
        public ValueSource Amount = ValueSource.Constant(1);

        public GainEnergyStep()
        {
            StepName = "Gain Energy";
        }

        public override void Execute(CardExecutionContext context)
        {
            int playerId = TargetPlayerId >= 0 ? TargetPlayerId : context.ActingPlayerId;
            int amount = Amount.Resolve<int>(context, 0);

            PlayerState player = context.State.GetPlayer(playerId);
            int oldEnergy = player.GetVariable<int>("energy", 0);
            int newEnergy = oldEnergy + amount;

            context.ChangePlayerVariable(
                playerId,
                "energy",
                newEnergy,
                amount,
                context.SourceCard.InstanceId);

            context.SetResult(newEnergy, StoreResultAs);
            context.AddDebug($"Player {playerId} gained {amount} energy. Total: {newEnergy}.");
        }
    }
}
```

## Why Function Attributes Exist

The `CardFunction` attribute lets CardGameWeaver discover custom function steps automatically.

This is important for:

1. The future CardGameWeaver Lab editor window
2. Function picker menus
3. Validation tools
4. Documentation tools
5. User made game modules
6. Plugin style extension

Without the attribute, a function step can still exist in code, but the editor may not know how to list it as an available card function.

## Function Id Naming Standard

Function ids should be stable and namespaced.

Use this pattern:

```text
namespace.category.function_name
```

Examples:

```text
core.effect.gain_points
core.query.count_cards_with_tag
core.math.multiply_number
core.branching.if_number_comparison
mygame.effect.gain_energy
mygame.query.count_dragons
```

Use `core` only for functions that belong to the reusable CardGameWeaver framework.

Use your game or plugin name for custom functions.

Good:

```text
mygame.effect.gain_energy
tableau.query.count_clans
deckbuilder.effect.exhaust_card
```

Avoid:

```text
gain_energy
custom_function
test
```

Short ids are more likely to conflict with other game modules later.

## CardFunctionCategory Values

Function categories describe what kind of job a function step performs.

These categories are used by editor tools, validation, documentation, and future function picker UI.

### Query

A Query reads game state and returns a value.

Queries should usually avoid changing game state.

Use Query for functions that count, find, inspect, or calculate from existing state.

Examples:

```text
Count Cards With Tag
Count Cards In Zone
Get Card Metadata
Get Player Variable
Get Zone Count
Get Top Card
Find Cards Matching Tag
```

Example use:

```text
Count all Soldier cards in the owner's tableau and store the result as soldierCount.
```

### Effect

An Effect changes game state.

Effects should emit events when the change matters for visuals, multiplayer, replay, or debugging.

Use Effect for functions that move cards, change variables, draw cards, score points, reveal cards, or otherwise mutate the game.

Examples:

```text
Gain Points
Draw Cards
Move Card
Gain Resource
Set Player Variable
Set Card State
Reveal Card
Shuffle Zone
Destroy Card
```

Example use:

```text
Gain points equal to finalPoints and emit PlayerVariableChangedEvent.
```

### Math

A Math function takes numeric input and produces numeric output.

Math functions usually do not change game state directly.

Use Math for calculations inside a chain.

Examples:

```text
Add Number
Subtract Number
Multiply Number
Divide Number
Cap Number
Clamp Number
Round Number
Minimum Number
Maximum Number
```

Example use:

```text
Take soldierCount, multiply it by 2, and store the result as bonusPoints.
```

### Condition

A Condition checks whether something is true or false.

Conditions should usually return a boolean value.

Use Condition for reusable checks that may be used by branching steps or validators.

Examples:

```text
Number Is At Least
Card Has Tag
Zone Has At Least Cards
Player Has Resource
Card Is Face Up
Variable Exists
```

Example use:

```text
Check whether soldierCount is at least 3.
```

### Branching

A Branching function controls which child steps run.

Branching functions may contain lists of other function steps.

Use Branching for if then else logic, loops, or other flow control.

Examples:

```text
If Number Comparison
If Boolean
If Card Has Tag
For Each Card
Repeat Steps
Choose One Branch
```

Example use:

```text
If soldierCount is at least 3, gain 8 points. Otherwise, gain 2 points.
```

### Targeting

A Targeting function chooses or stores what later steps should affect.

Targeting functions may select cards, players, zones, or positions.

Use Targeting for cards that require choices or target filters.

Examples:

```text
Select Card Target
Select Player Target
Get Owner Player
Get Opponent Player
Get Cards In Zone
Get Cards With Tag
Get Top Card Of Zone
```

Example use:

```text
Select one enemy card, then deal damage to the selected card.
```

### Utility

A Utility function supports the chain but does not clearly fit another category.

Use Utility for debug, variable management, conversion, or helper behavior.

Examples:

```text
Set Context Variable
Clear Context Variable
Debug Log
Convert Value To Number
Copy Previous Result
Stop Chain
```

Example use:

```text
Store the previous result under a new variable name for later steps.
```

### Custom

Custom is a fallback category for user functions that do not fit the standard groups.

Try to use a specific category first.

Use Custom only when the function is game specific and does not cleanly behave like a Query, Effect, Math, Condition, Branching, Targeting, or Utility step.

Examples:

```text
Resolve Poker Hand
Evaluate Trick Winner
Calculate Draft Direction Bonus
Apply Custom Scenario Rule
```

## Choosing The Right Category

Use this decision guide:

```text
Does it change GameState?
Use Effect.

Does it read GameState and return a value?
Use Query.

Does it calculate a number from another number?
Use Math.

Does it return true or false?
Use Condition.

Does it choose which child steps run?
Use Branching.

Does it select cards, players, zones, or positions?
Use Targeting.

Does it help manage chain data or debugging?
Use Utility.

Does it only make sense for one very specific game?
Use Custom.
```

## Custom Function Example: Query

This example counts cards with a specific metadata value.

```csharp
using System;

namespace CardGameWeaver.Core
{
    [Serializable]
    [CardFunction(
        "mygame.query.count_cards_with_metadata_value",
        "Count Cards With Metadata Value",
        CardFunctionCategory.Query,
        "Counts cards in a zone whose definitions have a matching metadata value.")]
    public class CountCardsWithMetadataValueStep : CardFunctionStep
    {
        public ZoneReference Zone;
        public string MetadataKey;
        public string RequiredValue;

        public CountCardsWithMetadataValueStep()
        {
            StepName = "Count Cards With Metadata Value";
        }

        public override void Execute(CardExecutionContext context)
        {
            CardZone zone = Zone.Resolve(context.State);
            int count = 0;

            foreach (CardInstance card in zone.Cards)
            {
                CardDefinition definition = context.State.GetCardDefinition(card.DefinitionId);
                string value = definition.GetMetadata<string>(MetadataKey, "");

                if (value == RequiredValue)
                    count++;
            }

            context.SetResult(count, StoreResultAs);
            context.AddDebug($"Counted {count} cards where {MetadataKey} equals {RequiredValue} in {Zone}.");
        }
    }
}
```

## Custom Function Example: Effect

This example spends a player resource.

```csharp
using System;

namespace CardGameWeaver.Core
{
    [Serializable]
    [CardFunction(
        "mygame.effect.spend_resource",
        "Spend Resource",
        CardFunctionCategory.Effect,
        "Subtracts a resource from a player and emits a PlayerVariableChangedEvent.")]
    public class SpendResourceStep : CardFunctionStep
    {
        public int TargetPlayerId = -1;
        public string ResourceName = "energy";
        public ValueSource Amount = ValueSource.Constant(1);

        public SpendResourceStep()
        {
            StepName = "Spend Resource";
        }

        public override void Execute(CardExecutionContext context)
        {
            int playerId = TargetPlayerId >= 0 ? TargetPlayerId : context.ActingPlayerId;
            int amount = Amount.Resolve<int>(context, 0);

            PlayerState player = context.State.GetPlayer(playerId);
            int oldValue = player.GetVariable<int>(ResourceName, 0);
            int newValue = oldValue - amount;

            context.ChangePlayerVariable(
                playerId,
                ResourceName,
                newValue,
                -amount,
                context.SourceCard.InstanceId);

            context.SetResult(newValue, StoreResultAs);
            context.AddDebug($"Player {playerId} spent {amount} {ResourceName}. Remaining: {newValue}.");
        }
    }
}
```

## Custom Function Example: Branching

This example runs child steps if a player has enough of a resource.

```csharp
using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    [Serializable]
    [CardFunction(
        "mygame.branching.if_player_has_resource",
        "If Player Has Resource",
        CardFunctionCategory.Branching,
        "Runs then or else steps depending on whether a player has enough of a resource.")]
    public class IfPlayerHasResourceStep : CardFunctionStep
    {
        public int TargetPlayerId = -1;
        public string ResourceName = "energy";
        public ValueSource RequiredAmount = ValueSource.Constant(1);

        public List<CardFunctionStep> ThenSteps = new();
        public List<CardFunctionStep> ElseSteps = new();

        public IfPlayerHasResourceStep()
        {
            StepName = "If Player Has Resource";
        }

        public override void Execute(CardExecutionContext context)
        {
            int playerId = TargetPlayerId >= 0 ? TargetPlayerId : context.ActingPlayerId;
            int required = RequiredAmount.Resolve<int>(context, 0);

            PlayerState player = context.State.GetPlayer(playerId);
            int current = player.GetVariable<int>(ResourceName, 0);

            bool passed = current >= required;

            context.SetResult(passed, StoreResultAs);
            context.AddDebug($"If player {playerId} has at least {required} {ResourceName}: {passed}.");

            List<CardFunctionStep> branch = passed ? ThenSteps : ElseSteps;

            foreach (CardFunctionStep step in branch)
            {
                if (step == null || !step.Enabled)
                    continue;

                context.AddDebug($"Branch step: {step.GetType().Name}");
                step.Execute(context);
            }
        }
    }
}
```

## Important Rule For Function Steps

If a function step changes something that the UI or multiplayer clients need to know about, it should produce an event.

For player variables, use:

```csharp
context.ChangePlayerVariable(...)
```

For other state changes, create and add a custom event:

```csharp
context.AddEvent(new YourCustomEvent(...));
```

Do not silently change important state without producing an event.

Silent state changes can cause visual desync, multiplayer desync, broken replays, and confusing debug logs.

## Value Passing In Function Chains

Function chains pass values through `CardExecutionContext`.

There are two supported styles:

1. Previous result
2. Named variables

Example:

```csharp
context.SetResult(4, "soldierCount");
```

This stores:

```text
PreviousResult = 4
Variables["soldierCount"] = 4
Variables["_previousResult"] = 4
```

Later steps can read either:

```csharp
ValueSource.PreviousResult()
```

or:

```csharp
ValueSource.NamedVariable("soldierCount")
```

## Adding a Custom Action

Actions represent player or system requests.

Examples:

```text
Move card
Draw cards
Play card
End turn
Select target
Buy card
Attack card
```

To add a custom action, inherit from `GameAction`.

```csharp
using System;

namespace CardGameWeaver.Core
{
    [Serializable]
    public class EndTurnAction : GameAction
    {
        public EndTurnAction(int actingPlayerId)
            : base(actingPlayerId)
        {
        }
    }
}
```

Then update the action handling system to recognize and apply it.

The current engine uses a switch in `CardGameEngine.ApplyAction`.

Long term, action handling may move into modular action resolvers so new game modules do not need to edit `CardGameEngine` directly.

## Adding a Custom Event

Events represent state changes that already happened.

Events are used by:

1. Unity visuals
2. Multiplayer sync
3. Replays
4. Debug logs
5. Spectator mode
6. Reconnect recovery

To add a custom event, inherit from `GameEvent`.

```csharp
using System;

namespace CardGameWeaver.Core
{
    [Serializable]
    public class TurnChangedEvent : GameEvent
    {
        public int OldActivePlayerId;
        public int NewActivePlayerId;

        public TurnChangedEvent(
            int actingPlayerId,
            string sourceActionId,
            int oldActivePlayerId,
            int newActivePlayerId)
            : base("TurnChanged", actingPlayerId, sourceActionId)
        {
            OldActivePlayerId = oldActivePlayerId;
            NewActivePlayerId = newActivePlayerId;
        }
    }
}
```

## Event Design Rules

Events should be plain serializable data.

Good event data:

```csharp
public int PlayerId;
public string CardInstanceId;
public string VariableName;
public int Amount;
```

Avoid Unity specific event data:

```csharp
public GameObject CardObject;
public Transform TargetTransform;
public Sprite Artwork;
```

Unity visuals should look up their own objects using ids from events.

## Adding Custom Card Metadata

Card definitions contain a metadata dictionary.

Use metadata for game specific values that CardGameWeaver Core should not hardcode.

Examples:

```csharp
card.SetMetadata("cost", 3);
card.SetMetadata("attack", 2);
card.SetMetadata("health", 4);
card.SetMetadata("coreValue", 5);
card.SetMetadata("rank", "Ace");
card.SetMetadata("suit", "Spades");
```

Read metadata like this:

```csharp
int cost = definition.GetMetadata<int>("cost", 0);
```

Use metadata for values that belong to the card type.

Use card instance state for values that belong to one runtime copy of the card.

## Card Definition Versus Card Instance

Use `CardDefinition` for template data.

Examples:

```text
Name
Tags
Cost
Core value
Rules text
Base stats
```

Use `CardInstance` for runtime data.

Examples:

```text
Damage taken
Face up or face down
Temporary buffs
Current controller
Whether it has acted this turn
```

## Adding Custom Zones

Zones are named containers.

```csharp
player.AddZone(new CardZone("deck", "Deck", player.PlayerId, ZoneVisibility.Hidden));
player.AddZone(new CardZone("hand", "Hand", player.PlayerId, ZoneVisibility.OwnerOnly));
player.AddZone(new CardZone("tableau", "Tableau", player.PlayerId, ZoneVisibility.Public));
```

Specific games can define whatever zones they need.

Examples:

```text
battlefield
market
graveyard
exile
banished
fleet
institute
shop
prize
discard
```

## Visibility And Multiplayer

Zone visibility matters for multiplayer.

Use:

```text
Public when all players can see the cards
Hidden when nobody should see the cards directly
OwnerOnly when only the owning player should see the cards
TopCardVisible when only the top card should be visible
CountOnly when players should only know how many cards are there
```

Future multiplayer state filtering will use this data.

## Recommended Pattern For New Game Modules

A game module should define:

1. Card definitions
2. Starting zones
3. Setup routine
4. Legal actions
5. Function chains
6. Scoring rules
7. UI skin
8. Test scenarios

A game module should not modify the core unless it needs a reusable feature that benefits multiple card games.

## Multiplayer Design Rule

Multiplayer should send actions and events.

Do not sync Unity transforms directly.

Recommended flow:

```text
Client requests action
Authority validates action
Authority applies action
Authority emits ordered events
Clients receive events
Clients animate local views from events
```

## Visual Sync Design Rule

Unity visuals should be rebuildable from state.

If visuals ever desync, the Unity layer should be able to:

1. Clear current views
2. Read the latest visible game state
3. Recreate CardViews
4. Reapply ZoneViews
5. Continue processing new events

This is why every important state change should produce an ordered event.
