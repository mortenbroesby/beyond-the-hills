## ADDED Requirements

### Requirement: Defer animal sightings
The playable valley SHALL omit temporary hare and fox sightings in all motion modes.

#### Scenario: An explored grove remains in view
- **WHEN** a player waits through several previous sighting intervals
- **THEN** no hare or fox appears and the animal sprite sheet is absent from the player

#### Scenario: Existing village life continues
- **WHEN** the farm wakes the hill keeper and a resident offers bread
- **THEN** the keeper remains visible and the offering completes as before

#### Scenario: Only the interactive keeper remains
- **WHEN** time passes in an explored clearing with motion enabled
- **THEN** no wandering stone troll or temporary woodland visitor object appears and the keeper still has its original artwork
