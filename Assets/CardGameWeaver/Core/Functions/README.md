# CardGameWeaver Function System

The function system lets cards be built from reusable ordered steps.

A card can have multiple function chains. Each chain has a trigger and a list of steps.

Function steps run through a shared `CardExecutionContext`. Steps can pass values forward through named variables or the previous result.

## Folder Layout

```text
Functions/
  Base/
  Branching/
  Conditions/
  Context/
  Effects/
  Math/
  Queries/
  Registry/
  Runner/
  Triggers/
  Values/
```

## Folder Descriptions

### Base

Core abstractions for the function system.

Contains:

```text
CardFunctionChain
CardFunctionStep
```

Use this folder for base types that all function categories depend on.

### Branching

Steps that choose which child steps run.

Examples:

```text
If Number Comparison
If Boolean
If Card Has Tag
For Each Card
Repeat Steps
```

Branching functions are allowed to contain nested step lists.

### Conditions

Shared condition types and comparison enums.

Examples:

```text
NumberComparisonType
BooleanComparisonType later
TagComparisonType later
```

Use this folder for reusable condition data that multiple branching or condition steps need.

### Context

Execution state for running function chains.

Contains:

```text
CardExecutionContext
```

The context stores:

```text
GameState
Source card
Acting player
Previous result
Named variables
Produced events
Debug log
```

### Effects

Steps that change game state.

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

Effects should produce events when the change matters for visuals, multiplayer, replay, or debugging.

### Math

Steps that transform numeric values.

Examples:

```text
Add Number
Subtract Number
Multiply Number
Divide Number
Cap Number
Clamp Number
Round Number
```

Math steps should usually read values through `ValueSource` and write results through `context.SetResult`.

### Queries

Steps that read game state and return values.

Examples:

```text
Count Cards With Tag
Count Cards In Zone
Get Card Metadata
Get Player Variable
Get Zone Count
Get Top Card
```

Queries should usually avoid changing game state.

### Registry

Discovery and metadata for available function step types.

Contains:

```text
CardFunctionAttribute
CardFunctionCategory
CardFunctionMetadata
CardFunctionRegistry
```

The registry lets the future editor show function picker menus without hardcoding every function type.

### Runner

Code that executes chains.

Contains:

```text
CardFunctionRunner
```

The runner creates execution contexts, runs chains, and publishes events produced by function steps.

### Triggers

Trigger types that decide when chains should run.

Contains:

```text
CardFunctionTrigger
```

Examples:

```text
Manual
WhenPlayed
AtStartTurn
AtEndTurn
AtEndGame
```

### Values

Input value resolution.

Contains:

```text
ValueSource
ValueSourceType
```

`ValueSource` lets a function input read from constants, previous result, named variables, card metadata, player variables, or game variables.

## Function Inheritance Standard

All reusable function steps should inherit from `CardFunctionStep`.

All reusable function steps should also use the `CardFunction` attribute.

Example:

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

## CardFunction Attribute

The `CardFunction` attribute describes a function step to the framework.

```csharp
[CardFunction(
    "core.effect.gain_points",
    "Gain Points",
    CardFunctionCategory.Effect,
    "Adds points to a player and emits a PlayerVariableChangedEvent.")]
```

The four values are:

```text
Function id
Display name
Category
Description
```

## Function Id Rules

Function ids should be stable and namespaced.

Use:

```text
namespace.category.function_name
```

Examples:

```text
core.effect.gain_points
core.query.count_cards_with_tag
core.math.multiply_number
mygame.effect.gain_energy
```

Use `core` only for reusable CardGameWeaver functions.

Use your game or plugin name for custom functions.

## Category Guide

### Query

Reads game state and returns a value.

Examples:

```text
Count Cards With Tag
Count Cards In Zone
Get Card Metadata
Get Player Variable
Get Zone Count
```

### Effect

Changes game state.

Examples:

```text
Gain Points
Draw Cards
Move Card
Gain Resource
Set Player Variable
Reveal Card
Destroy Card
```

### Math

Transforms numeric values.

Examples:

```text
Add Number
Multiply Number
Cap Number
Clamp Number
Round Number
```

### Condition

Checks whether something is true or false.

Examples:

```text
Card Has Tag
Player Has Resource
Zone Has At Least Cards
Number Is At Least
```

### Branching

Chooses which child steps run.

Examples:

```text
If Number Comparison
If Boolean
If Card Has Tag
For Each Card
```

### Targeting

Selects cards, players, zones, or positions.

Examples:

```text
Select Card Target
Select Player Target
Get Owner Player
Get Cards In Zone
Get Top Card Of Zone
```

### Utility

Supports chain execution without clearly being a query, effect, math, condition, branching, or targeting step.

Examples:

```text
Set Context Variable
Clear Context Variable
Debug Log
Copy Previous Result
Stop Chain
```

### Custom

Fallback for game specific behavior that does not fit another category.

Examples:

```text
Resolve Poker Hand
Evaluate Trick Winner
Calculate Draft Direction Bonus
Apply Custom Scenario Rule
```

## Value Passing

Function chains support two value passing styles.

### Previous Result

Each step can store its output as the previous result.

```csharp
context.SetResult(result);
```

A later step can read it with:

```csharp
ValueSource.PreviousResult()
```

### Named Variables

A step can also store output using a name.

```csharp
context.SetResult(result, "soldierCount");
```

A later step can read it with:

```csharp
ValueSource.NamedVariable("soldierCount")
```

## Event Rule

If a function step changes important game state, it should produce an event.

For player variables, use:

```csharp
context.ChangePlayerVariable(...)
```

For custom changes, create and add a custom event:

```csharp
context.AddEvent(new YourCustomEvent(...));
```

This keeps visuals, multiplayer, replay, and debugging synced.
