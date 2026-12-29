## ADDED Requirements

### Requirement: A stored log keeps its cut length
The lodge SHALL show the same individual timber dimensions on both sides of a single-log handoff.

#### Scenario: First deposit
- **WHEN** a cutter brings in one log
- **THEN** the empty lodge gains one log of the same length and diameter and the piece settles on the deck

#### Scenario: Several supported rows
- **WHEN** a rack fills, is restored, or a worker removes its top piece
- **THEN** every stored piece has a supported position with room for all 18 logs
- **AND** hand pickup uses the height of the exposed row and keeps the remaining stock in place

#### Scenario: Resumed or reduced motion
- **WHEN** a player restores a checkpoint, changes motion settings or interrupts a transfer
- **THEN** current custody determines the visible count and no abandoned pose changes log size

#### Scenario: Release at rest
- **WHEN** a single piece passes between the hands and the rack
- **THEN** it turns in the hands before deposit or after collection
- **AND** the stored piece stays seated while the empty hands approach or withdraw
