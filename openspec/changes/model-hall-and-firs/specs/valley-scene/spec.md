## ADDED Requirements

### Requirement: Working 3D starting scene

The playable world SHALL present a solid hall and firs beside Marta at each camera scale.

#### Scenario: Arrival and movement

- **WHEN** a resident approaches the starting hall or walks behind its walls
- **THEN** the door faces the existing approach, depth follows geometry, and the same hall remains at the same footprint during zoom

#### Scenario: Working grove

- **WHEN** Marta fells a mature fir and replants a seed
- **THEN** the original model disappears, a smaller fir grows at the chosen square and log delivery and seed counts remain unchanged

#### Scenario: Background trees

- **WHEN** a nearby spruce is outside explored ground or conflicts with an occupied yard
- **THEN** existing woodland visibility rules still apply and scenery cannot be harvested

#### Scenario: Reading the clearing

- **WHEN** viewed together at neighbourhood scale
- **THEN** the hall, firs and carriers SHALL stand out against quieter grass near the opening without altering the route map
