## ADDED Requirements

### Requirement: Recover one lantern
A resident SHALL be able to take a single lantern explicitly in a searched cabin without losing existing equipment or supplies.

#### Scenario: Return with room
- **WHEN** a resident tries before searching, outside the room or with a full pack
- **THEN** no lantern is taken and a later valid attempt with a free slot succeeds once

#### Scenario: Share the find
- **WHEN** a lantern is stored, exchanged or restored
- **THEN** the same item remains unique, cannot be forged, upgraded or recycled and can be retrieved at the ruin if its owner departs

### Requirement: Scout with the equipped light
Only movement by the controlled lantern carrier SHALL extend ordinary scouting.

#### Scenario: Walk and put away
- **WHEN** the carrier crosses a cell by direct or routed movement while equipped
- **THEN** discovery extends ten tiles instead of seven and putting it away or switching control ends the bonus without hiding explored land
