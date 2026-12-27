## ADDED Requirements

### Requirement: Matched reward experiments
Developer comparisons SHALL exercise real village jobs without adopting experimental rules in the player.

#### Scenario: Recover extra bread
- **WHEN** a bakery produces one extra loaf every second batch or every batch
- **THEN** the assigned carrier and rack recover without losing or duplicating bread and the next batch keeps its cadence
- **AND** overfilled racks fail validation

#### Scenario: Growing village
- **WHEN** several builders work on projects with staged supplies and a 20 percent duration reduction
- **THEN** deliveries and material prices stay unchanged and the trial reports observed completion times against an untreated village
