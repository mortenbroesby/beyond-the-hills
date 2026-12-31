## ADDED Requirements

### Requirement: Explicit door actions
Runa SHALL change building scenes by explicit action and never by walking across the sill.

#### Scenario: Going past and returning
- **WHEN** Runa steers against a hall or mill door
- **THEN** the map remains open and Enter is available in reach
- **WHEN** the player presses Enter, walks toward the exit or taps the doorway
- **THEN** the room remains open with Exit in the corresponding dock area
- **AND** pressing Exit restores the map and its movement controls

### Requirement: Visible shared timber
The hall SHALL represent shared logs separately from goods held in packs and at woodcutters.

#### Scenario: Using the racks
- **WHEN** the hall has zero, one or several shared logs
- **THEN** the racks show the shared count up to sixteen and the log action shows the count
- **AND** taking or storing a log updates the view and distinguishes shared, carried and woodcutter stock
