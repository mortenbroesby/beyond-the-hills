## ADDED Requirements

### Requirement: Mayor building orientation
The mayor SHALL choose among the four legal rotations for new building orders.

#### Scenario: Growing village
- **WHEN** the mayor adds workshops and homes around the hall
- **THEN** their gates use varied directions and favour nearby streets or the village centre
- **AND** placement preserves access, spacing, food plots and costs

#### Scenario: Constrained lot
- **WHEN** a preferred orientation is blocked
- **THEN** the mayor considers other valid rotations on the same lot

#### Scenario: Stable orders
- **WHEN** the same state is reviewed or restored
- **THEN** the choice stays stable and the placed site uses the planned rotation
- **AND** no existing building or player placement changes direction

#### Scenario: Growing around neighbours
- **WHEN** more than one suitable lot has a comparable cost
- **THEN** homes favour residential lanes, timber and food workshops favour their suppliers and civic buildings favour shared spaces
- **AND** these preferences never veto the last legal lot

#### Scenario: Waking near a rotated wall
- **WHEN** a resident wakes at a crowded hall near a rotated building
- **THEN** the resident stands clear of the wall and other walkers without moving a stationary neighbour
