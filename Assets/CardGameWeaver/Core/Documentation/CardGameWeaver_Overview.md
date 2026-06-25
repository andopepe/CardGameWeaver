# CardGameWeaver Overview

CardGameWeaver is a reusable Unity card game framework.

The framework is designed around three layers:

1. Core
   Pure C# game logic. This layer should avoid Unity-specific types whenever possible.

2. Unity
   ScriptableObjects, editor tools, views, drag and drop, animations, and visual binding.

3. Game Modules
   Specific games built on top of the framework, such as tableau scoring games, deckbuilders, traditional card games, or TCG-style games.

## Core Design Goals

CardGameWeaver is built around these ideas:

- Cards are data plus modular function chains.
- Game logic is driven by serializable actions.
- State changes produce ordered game events.
- Unity visuals listen to game events and animate them.
- Multiplayer sync should use actions and events, not synced Unity transforms.
- Card functions can pass values using named variables and previous result.
- Hidden information is supported through zone visibility.

## Current Version

The current version supports:

- Card definitions
- Card instances
- Players
- Zones
- Game state
- Move card action
- Draw cards action
- Ordered game events
- Action results
- Function chains
- Execution context
- Named variables
- Previous result
- Basic scoring functions
- If number comparison branching

## Visual Sync Rule

The authoritative game state changes first.

Then the engine emits ordered events.

Unity visuals consume those events and animate toward the new state.

This keeps visuals syncable for multiplayer, replay, reconnect, and debugging.

## Multiplayer Rule

The core should not depend on Mirror, Netcode, FishNet, or any other networking library.

Networking should eventually be handled by adapters that send action requests and receive ordered event streams.

The core only needs to know:

- What action was requested
- Whether it was legal
- What events were produced