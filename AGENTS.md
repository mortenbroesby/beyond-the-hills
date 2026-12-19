# Working on Beyond the Hills

## Reading order

1. Read the opening and contents of [game-design.md](game-design.md), the authority for design intent. Follow the relevant numbered questions, their dependencies and worked examples. Distinguish decisions from proposals, later ambitions and open tuning.
2. Check the [implementation index](game-design.md#implementation-index) against [README.md](README.md), the current working tree, relevant code and tests. The index is dated evidence. The code determines what runs today.
3. For visual work, compare [the visual targets](game-design.md#reading-the-valley) with [actual captures](README.md#directional-porter-verification). [Session 01](prototype.md) is historical. It assigns no work.

## Before choosing an implementation

State the requested outcome, relevant decision IDs and what the player should see or be able to change. Trace the existing behaviour and identify an observable check. A missing future feature is a scope gap. If two rules genuinely conflict, explain the conflict and preserve the agreed intent until the owner resolves it. Follow the assigned task only.

## Delivery

Keep the simulation independent of Godot and testable without a window. Extend the same playable game in small steps. Use original assets, reproducible imports and one art set across zoom levels. The owner directs the art. Minimise manual editing, modelling and animation. Prefer existing tools.

Use the [build and verification instructions](README.md#build-and-check) for relevant changes. Report decision IDs, commands, results, visual evidence where applicable, and untested platforms. For documentation alone check claims, navigation and scope. Update affected status and evidence links. For a design change follow [the amendment process](game-design.md#amending-a-decision).

## Reusable handoff

> Read AGENTS.md and the game manual in game-design.md. Identify the decisions relevant to this task, check the current playable behaviour, and explain what the player should see before choosing an implementation.
