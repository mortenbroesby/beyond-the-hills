## ADDED Requirements

### Requirement: Contextual health and score
The player SHALL see health during danger and hear an original fight cue only for cave threats when Music is on.

#### Scenario: Peaceful travel
- **WHEN** Runa is safe
- **THEN** the personal map shows energy alone and tapping it still opens health and recovery details

#### Scenario: Exhaustion on Normal
- **WHEN** Runa is guided at zero energy on Normal
- **THEN** health appears beside energy before the first damage tick, the ordinary score continues and health hides on recovery

#### Scenario: Dungeon and mute
- **WHEN** the player faces an enemy in the dungeon, changes Music or returns to the title
- **THEN** the dungeon keeps its own health and stamina, danger music obeys Music independently of Nature and clears outside danger

#### Scenario: Safe after sunset
- **WHEN** Runa stays awake outside at night with energy remaining
- **THEN** nighttime alone causes no health loss, cold warning, forced shelter trip, health meter or danger music

#### Scenario: Quiet cave
- **WHEN** Runa is in a safe area away from enemies and attacks
- **THEN** stamina remains visible, health is hidden and the ordinary score plays

#### Scenario: Exit during combat
- **WHEN** the player retreats or returns to the title while combat music is playing
- **THEN** the fight cue stops without a fade carrying it outside the cave
