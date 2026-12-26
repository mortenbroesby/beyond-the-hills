## ADDED Requirements

### Requirement: Deliberate removal
Village management SHALL offer removal on all eligible buildings and protect personal property.

#### Scenario: Check consequences
- **WHEN** a player inspects demolition
- **THEN** show material recovery, storage, staffing and housing consequences before committing and allow cancellation without change.

#### Scenario: Protect belongings
- **WHEN** a private chest contains anything or the target is the hall
- **THEN** refuse demolition, identify private blockers and allow the player to retrieve belongings before trying again.

### Requirement: Dismantling
Removal SHALL preserve worker custody and require physical work on finished buildings.

#### Scenario: Dismantle and recover
- **WHEN** a completed building is removed
- **THEN** appointments end, occupants lose those beds and workers return with cargo. The footprint stays solid while a worker dismantles it in three visible stages. No work advances in the worker's absence.

#### Scenario: Keep planning
- **WHEN** the player removes or cancels an order
- **THEN** the steward stays appointed and skips that building kind temporarily without blocking manual orders.

### Requirement: Salvage
Recoverable materials SHALL remain accounted for through return trips.

#### Scenario: Collect crates
- **WHEN** work finishes or the player cancels construction
- **THEN** deposited construction materials, stock and public contents remain visible at the former gate until picked up. Workers or Runa can retrieve goods, tools retain upgrades and carpenter sets can furnish another building.

#### Scenario: Restore in progress
- **WHEN** the player reloads in the same build
- **THEN** preserve dismantling, pending and carried goods without duplication. Reject other builds.

#### Scenario: Rebuild from deliveries
- **WHEN** workers dismantle a completed family cottage and return the salvaged materials to public stores
- **THEN** two planks and one stone become spendable exactly once and can fund another family cottage without new supply
