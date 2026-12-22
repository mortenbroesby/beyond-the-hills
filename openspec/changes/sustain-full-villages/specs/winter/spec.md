## ADDED Requirements

### Requirement: Winter at full occupancy
The simulation checks SHALL demonstrate whether ordinary full villages can sustain their population through the entire winter.

#### Scenario: Restore seasonal deliveries
- **WHEN** a manually planned village and a mayor-led village grow to 32 and each replays its own autumn checkpoint with and without a delivery intervention
- **THEN** each comparison reports every winter supper, missing portions, firewood served and required, cold nights and spring population
- **AND** a successful preparation must keep all 32 residents fed and warm through thaw with repeatable results

### Requirement: Prepare for later fires
Winter fires SHALL distinguish a full near-term reserve from sufficient fuel through spring.

#### Scenario: Reserve full and crew stopped
- **WHEN** fewer winter nights are stored than remain but the current target is met
- **THEN** show the nights covered and remaining, and let Village explicitly staff one shared hauler in advance if the crew is empty and a stocked reachable source exists
- **AND** leave stock unchanged and offer no staffing action in personal play or when a source is absent

#### Scenario: No further deliveries needed
- **WHEN** the remaining fires are covered, heating is off or no reserve is due
- **THEN** do not prompt for a future crew
