## ADDED Requirements

### Requirement: Ready village growth
A ready River Meadow village SHALL begin with active planning and build through ordinary labour and supply.

#### Scenario: Watch without input
- **WHEN** the player starts with a village and waits in daylight
- **THEN** real construction starts and completes without player orders
- **AND** choosing to plan personally still stops automatic orders

### Requirement: Idle help
Runa SHALL help a founded village after a short idle delay only in Village view.

#### Scenario: Need fish
- **WHEN** Village control is active and Runa is free in daylight and village food needs work
- **THEN** she walks to a known bank, fishes and brings the catch home without changing the view or spending pack goods

#### Scenario: Take over
- **WHEN** a player steers or takes control before a catch
- **THEN** Runa yields immediately without awarding a fish or overwriting explicit work
- **AND** a catch already earned remains subject to ordinary delivery

#### Scenario: Hands off the journey
- **WHEN** Runa is still travelling alone or the player gave her another job
- **THEN** the idle routine leaves that state untouched

#### Scenario: Resume
- **WHEN** restoring an idle or helping Runa
- **THEN** she continues without duplicating work, cargo or rewards

### Requirement: Sustainable delegated growth
The delegated planner SHALL provide a route from two settlers to further occupied homes using ordinary labour, food and admission rules.

#### Scenario: Growing past the first house
- **WHEN** a ready or delegated settlement can afford additional housing and food
- **THEN** it plans a square, creates capacity and welcomes eligible visitors with real beds and supper
- **AND** it considers additional current food sources subject to unlocks and staffing

#### Scenario: Keep player direction
- **WHEN** the player stops planning, changes a bed goal or chooses personal planning at founding
- **THEN** the planner respects the decision and does not restore its own growth target

#### Scenario: Growing beyond twelve
- **WHEN** a delegated settlement has further buildable land, food and material reserves
- **THEN** its default bed goal supports growth past twelve and the planner considers larger homes
- **AND** a fisher hut requires actual study at a school and an eligible shore site

### Requirement: Needs-based work
Idle Runa SHALL respond to timber shortages as well as food needs.

#### Scenario: An empty timber rack
- **WHEN** supper is covered and an open woodcutter needs logs for the village
- **THEN** Runa can walk to an unclaimed mature tree, cut it and deliver the log to the rack
- **AND** interrupting before cutting leaves the tree intact while a cut log is delivered once

#### Scenario: No safe timber job
- **WHEN** the rack is full, the job paused or there is no reachable eligible tree
- **THEN** she leaves those trees alone and may choose useful fishing instead

### Requirement: Responsibility follows the mayor
A founded River Meadow village SHALL use delegated growth whenever a mayor is in charge.

#### Scenario: Choose when to hand over
- **WHEN** a player starts with a village
- **THEN** Marta is already mayor
- **AND** a Runa-first player who chooses personal planning can appoint a mayor later to enable the same growth
