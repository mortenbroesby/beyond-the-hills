## ADDED Requirements

### Requirement: Villagers keep working under either planner
The simulation SHALL provide routine shortage relief independently of player role and construction authority.

#### Scenario: Two founders with a player planner
- **WHEN** an automatic carrier is the only hand available for the first sawmill batch
- **THEN** the carrier may run the mill even while Runa is occupied
- **AND** an explicit hauling appointment stays protected and no autonomous building order is placed

#### Scenario: Supper needs flour
- **WHEN** a bakery lacks flour, food is short and grain is available at a working mill or in public stores
- **THEN** an eligible idle villager can mill ahead of routine extraction
- **AND** explicit priorities, suspensions, stocked targets and existing claims remain in force

#### Scenario: Protect future supplies
- **WHEN** a player takes over a settlement with a designated depleted grove or an active growth goal
- **THEN** the same seed-based renewal priority and admission berry reserve apply as under a mayor
- **AND** the player's construction and recreation decisions remain theirs
