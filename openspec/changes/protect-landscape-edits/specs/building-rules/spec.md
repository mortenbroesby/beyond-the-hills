## ADDED Requirements

### Requirement: Preserve established uses of land
In the Hillside trial the game SHALL evaluate the entire proposed terrain footprint against current reservations before changing ground and explain conflicts to the player.

#### Scenario: An existing building or delivery gate
- **WHEN** a single point or the edge of a larger tool overlaps a reserved yard or its entry
- **THEN** the proposal is refused without changing the grade, building state or entrance

#### Scenario: An assigned crop square
- **WHEN** one square of a larger brush touches assigned farmland
- **THEN** the proposed edit identifies the field, changes no part of the brush and preserves the crop and its work

#### Scenario: Working infrastructure
- **WHEN** a proposed edit crosses a road, water margin or utility reservation
- **THEN** it cannot move the occupied ground or interrupt an existing connection

#### Scenario: A stale preview
- **WHEN** a placement or field reservation appears between preview and confirmation
- **THEN** confirmation checks again and rejects the whole edit if it is now obstructed

#### Scenario: Unoccupied land beside the village
- **WHEN** a valid edit is applied outside protected land
- **THEN** the ground and travel costs update without moving the established village or adopting a new economy
