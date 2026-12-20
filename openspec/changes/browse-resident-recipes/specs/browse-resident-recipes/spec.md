## ADDED Requirements

### Requirement: Recipe inspection
The player SHALL be able to inspect personal recipes and see the expected result and cost before spending.

#### Scenario: Browse while away
- **WHEN** a resident selects a pickaxe recipe away from the forge
- **THEN** the interface explains its use, station and requirements without crafting or starting a walk

#### Scenario: Protected timber
- **WHEN** only protected planks could cover a shortage
- **THEN** show the missing amount and reservation reason and disable crafting

### Requirement: Explicit crafting
The simulation SHALL charge only the displayed sources and produce one tool per successful craft.

#### Scenario: Mixed payment
- **WHEN** a resident confirms an axe costing one packed plank and one available hall stone
- **THEN** deduct those items once, equip the new axe and preserve other tools and chest contents

#### Scenario: Last slot
- **WHEN** a full pack will free a slot by paying the cost
- **THEN** crafting can use the freed slot
- **WHEN** payment would leave no room
- **THEN** show the capacity problem without deducting anything

#### Scenario: Changed supplies
- **WHEN** stock or payment sources change before confirmation
- **THEN** refresh the quote and require a new confirmation without spending
