## ADDED Requirements

### Requirement: Learn a regional craft
A village SHALL be able to turn a discovery from across the river into a choice of two productive trades through the staffed school.

#### Scenario: Bring notes home
- **WHEN** a scout reaches a far bank landmark and returns with the find
- **THEN** the village keeps the discovery at handoff, while local finds, recalls and plain map visibility do not grant it

#### Scenario: Teach the craft
- **WHEN** the village has the discovery and Handcarts
- **THEN** the House of Learning can research the trade with one present scholar, preserving partial work on pause and preventing queue bypass

#### Scenario: Pick a trade
- **WHEN** the player compares the cost and effects and explicitly adopts one learned craft
- **THEN** only future batches of that trade take half the processing time rounded up, with deliveries and inputs unchanged, and a switch waits until dawn

#### Scenario: Continue playing
- **WHEN** the player restores the same build or changes role
- **THEN** the discovery, progress and current craft persist, invalid combinations fail validation and personal work remains independent

#### Scenario: Reach the discovery after expansion
- **WHEN** a building blocks the usual crossing but an explored legal row remains
- **THEN** selecting Bridge suggests a valid row without ordering it or spending a plank
