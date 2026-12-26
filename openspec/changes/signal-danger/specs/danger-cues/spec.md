## ADDED Requirements

### Requirement: Contextual health and score
The player SHALL see health during danger and hear an original danger cue when Music is on.

#### Scenario: Peaceful travel
- **WHEN** Runa is safe
- **THEN** the personal map shows energy alone and tapping it still opens health and recovery details

#### Scenario: Exhaustion on Normal
- **WHEN** Runa is guided at zero energy on Normal
- **THEN** health appears beside energy before the first damage tick, the score changes and both return to normal on reaching safety

#### Scenario: Dungeon and mute
- **WHEN** the player faces an enemy in the dungeon, changes Music or returns to the title
- **THEN** the dungeon keeps its own health and stamina, danger music obeys Music independently of Nature and clears outside danger

#### Scenario: Safe after sunset
- **WHEN** Runa stays awake outside at night with energy remaining
- **THEN** nighttime alone causes no health loss, cold warning, forced shelter trip, health meter or danger music

#### Scenario: Quiet cave
- **WHEN** Runa is in a safe area away from enemies and attacks
- **THEN** stamina remains visible, health is hidden and the ordinary score plays
