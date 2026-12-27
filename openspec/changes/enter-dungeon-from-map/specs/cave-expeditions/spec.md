## ADDED Requirements

### Requirement: Walk to the marked dungeon
Runa SHALL reach the ruined arch on foot before entering the dungeon.

#### Scenario: First day
- **WHEN** a player opens either chart before discovery
- **THEN** a distinct selectable marker indicates the entrance without revealing terrain or awarding a discovery

#### Scenario: Follow the marker
- **WHEN** a player chooses the dungeon with Runa available
- **THEN** she walks toward its doorstep and can be redirected
- **AND** arrival reveals the arch and a separate action enters the cave

#### Scenario: Busy or away
- **WHEN** Runa is unavailable or scouting
- **THEN** map access cannot interrupt her task or start a fight

#### Scenario: Save and retreat
- **WHEN** a player restores a cave visit and retreats
- **THEN** the encounter restores paused and Runa returns to the arch with her progress
