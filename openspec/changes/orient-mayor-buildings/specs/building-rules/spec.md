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
