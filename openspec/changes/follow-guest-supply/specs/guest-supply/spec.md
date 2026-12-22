## ADDED Requirements

### Requirement: Follow a guest's bread from order to invitation
Village Growth SHALL distinguish orders, work and stored food while preserving explicit control.

#### Scenario: An order will stop too early
- **WHEN** a Village bed goal has an empty place and every operating oven has too low a target for dawn
- **THEN** show the limiting target, required stock and whole-batch flour equivalent of the gap and let the player inspect orders without spending

#### Scenario: The target is sufficient but food is missing
- **WHEN** any operating oven is unlimited or has a sufficient order and a dawn shortfall remains
- **THEN** show a route to that oven's current shift and recorded activity if present, with no promise of delivery
- **AND** keep the shortage until public food covers it and do not give Runa remote management controls

#### Scenario: Review an arrival
- **WHEN** the visitor waits at the square
- **THEN** Growth can open the square without inviting anyone and the normal eligibility check still applies

#### Scenario: Compare a single order
- **WHEN** the player follows the guest trial link
- **THEN** offer a temporary village with a low target and a spare bed, isolate the regular checkpoint and compare the results with and without intervention through dawn
