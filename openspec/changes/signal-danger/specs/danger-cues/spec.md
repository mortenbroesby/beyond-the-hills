## ADDED Requirements

### Requirement: Contextual health and score
The player SHALL see health during danger and hear an original danger cue when Music is on.

#### Scenario: Peaceful travel
- **WHEN** Runa is safe
- **THEN** the personal map shows energy alone and tapping it still opens health and recovery details

#### Scenario: Outdoor exposure
- **WHEN** Runa is guided into conditions that risk health loss
- **THEN** health appears beside energy before the first damage tick, the score changes and both return to normal on reaching safety

#### Scenario: Dungeon and mute
- **WHEN** the player enters the dungeon, changes Music or returns to the title
- **THEN** the dungeon keeps its own health and stamina, danger music obeys Music independently of Nature and clears outside danger
