## ADDED Requirements

### Requirement: Fish for supper
A player SHALL be able to order a personal catch or commission a hut that automatically sends a fisherman.
#### Scenario: Resident outing
- **WHEN** a resident requests fishing at a known shore
- **THEN** a timed cast grants experience and one carried fish, counted once on delivery
- **AND** walking alone or cancelling early grants nothing
#### Scenario: Village fishery
- **WHEN** a completed hut has a reachable bank and an available villager
- **THEN** a fisherman can cast, walk home and restock until supper is covered
- **AND** interruption and restore conserve the catch
#### Scenario: Mixed meals
- **WHEN** stored fish and loaves are available for supper
- **THEN** each fish feeds one person before bread covers remaining diners
- **AND** a bread-only village remains viable
