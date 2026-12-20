## ADDED Requirements

### Requirement: Maintain working farms
Each working farm SHALL manage two beds with separate sowing, tending and harvesting work and paid seed on sowing.

#### Scenario: Decide the next trip
- **WHEN** a ripe bed and an empty bed compete with seed available
- **THEN** the farm preference selects harvest or sowing first and the other work remains available

#### Scenario: Interrupted work
- **WHEN** work stops after sowing
- **THEN** the seed stays with its bed until recovered on demolition or delivered with harvested grain, including across restore

### Requirement: Discover the river keeper
The first delivered farm grain SHALL reveal an optional map encounter with a daily choice paid in bread.

#### Scenario: Bring a loaf
- **WHEN** a carrier reaches the bridge with the offering
- **THEN** only the selected effect occurs, either longer sight or ripe tended fields, and another offering waits until dawn

#### Scenario: No supplies
- **WHEN** the hall lacks bread or an available carrier
- **THEN** no offering, discovery or crop change occurs

#### Scenario: Tend a later crop in sunlight
- **WHEN** a farmer tends a second crop on the day of a sunlight offering
- **THEN** it ripens immediately but still needs a harvester, and ordinary growth returns at dawn
