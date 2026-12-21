## ADDED Requirements

### Requirement: Maintain working farms
Each working farm SHALL manage two beds with separate sowing, tending and harvesting work and paid seed on sowing.

#### Scenario: Decide the next trip
- **WHEN** a ripe bed and an empty bed compete with seed available
- **THEN** the farm preference selects harvest or sowing first and the other work remains available

#### Scenario: Interrupted work
- **WHEN** work stops after sowing
- **THEN** the seed stays with its bed until recovered on demolition or delivered with harvested grain, including across restore
