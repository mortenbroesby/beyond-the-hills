## ADDED Requirements

### Requirement: Read a work shift without panels

The game SHALL make current work, its physical handoffs and the end of a shift observable from the map, with movement and sound tied to actual work.

#### Scenario: From ripe wheat to the receiving board

- **WHEN** a worker harvests wheat and an eligible hauler with handcart research collects the grain
- **THEN** the worker binds the wheat and the hauler visibly loads, rolls and unloads the same load at the actual receiver
- **AND** a hand delivery remains distinguishable and the two-log cart remains intact

#### Scenario: Flour and loaves

- **WHEN** a staffed mill processes grain and a staffed bakery receives flour
- **THEN** grinding, collection, kneading, baking and counter display follow the real inputs, production phases and outputs
- **AND** motion and local sound mark the work without continuing an idle or interrupted operation

#### Scenario: A quiet or paused shift

- **WHEN** the player pauses, mutes sound, enables reduced motion or reloads during a shift
- **THEN** pause freezes the work, mute silences its sounds, reduced motion preserves readable state and restoring does not replay a completed handoff

#### Scenario: Beyond the bread line

- **WHEN** an observer watches another workplace waiting, active, finished or blocked
- **THEN** each supported state is distinguishable through the site, tools, load, motion and sound without opening a panel

#### Scenario: An interrupted cart

- **WHEN** a researched porter is collecting flour and the oven closes before or after pickup
- **THEN** a cancelled empty trip takes nothing and a loaded return still shows exactly one sack until the hall receives it
- **AND** an ordinary producer or unresearched porter continues to carry the food by hand
