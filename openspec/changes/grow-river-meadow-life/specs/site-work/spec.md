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

#### Scenario: An interrupted harvest

- **WHEN** a harvester puts aside the sickle to gather and bind a ripe grain bed
- **THEN** loose stems close between the hands before the tied sheaf is carried, and only the finished harvest grants one unit of grain
- **AND** a cancelled harvest restores the standing crop and a paused or restored bind never repeats a sound
- **AND** roots retain their hoe and produce basket

#### Scenario: One active batch inside and outside

- **WHEN** a miller or baker works on the bread route
- **THEN** the input leaves the waiting shelf for the work surface, grinding follows mill work, and kneading precedes loaves in the hot oven
- **AND** both views show the same phase even after a restore, and a suspended batch returns its input with no finished goods or continuing work sounds
- **AND** completion shows the actual yield including researched bonuses, counting any immediate pickup only once

### Requirement: Hear nearby timber and quarry work

The game SHALL mark an axe bite, sawing through wood and a skip taking its load with distinct sounds local to the work.

#### Scenario: Listen at work
- **WHEN** a resident cuts a tree, a working saw cuts the delivered log or the quarry skip takes on stone or copper
- **THEN** the contact is audible nearby at the corresponding movement or production phase
- **AND** an empty or stopped machine, a distant camera, a muted player and paused time produce no new contact

#### Scenario: Return during a job
- **WHEN** the player restores a shift, changes the view or uses reduced motion
- **THEN** completed contacts are not replayed and the remaining work still corresponds to the same worker, load and production timer
