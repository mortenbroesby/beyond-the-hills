## ADDED Requirements

### Requirement: A skippable river arrival

The game SHALL introduce fresh solo play with a live cinematic, using the chosen landscape and ending at Runa, without advancing the simulation or consuming a gameplay action.

#### Scenario: The player skips
- **WHEN** a player skips the sequence
- **THEN** the ordinary camera returns to Runa and no work or promise starts

#### Scenario: Returning or managing
- **WHEN** a save is loaded or the village start is chosen
- **THEN** the arrival does not run

### Requirement: A personal first day

Letters SHALL lead to optional missions that reflect actual progress and keep reading distinct from agreeing.

#### Scenario: A letter can wait
- **WHEN** the player postpones Signe's note
- **THEN** the journal still provides the letter and no promise is made

#### Scenario: Supper progresses
- **WHEN** Runa catches and grills a fish
- **THEN** the next suggestion changes to bringing the meal to Signe

### Requirement: Small games on the trail

The trail SHALL offer optional skill games without granting duplicate resources or requiring them to proceed.

#### Scenario: Practice ends
- **WHEN** Runa finishes or leaves a challenge
- **THEN** the result is clear and normal play remains available with no automatic order

### Requirement: Physical feedback on arrival and during play

The introduction and optional games SHALL show the consequences of movement and input on the subject in the scene.

#### Scenario: Approaching the bank
- **WHEN** the boat approaches land
- **THEN** its motion leaves a wake that settles at the bank and Runa steps ashore to take the letter directly from Signe

#### Scenario: A player throws a stone
- **WHEN** a player throws a stone in the skipping game
- **THEN** the flight and contacts with the surface are visible before the result
