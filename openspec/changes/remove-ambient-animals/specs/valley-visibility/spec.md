## ADDED Requirements

### Requirement: Defer animal sightings
The playable valley SHALL omit temporary hare and fox sightings in all motion modes.

#### Scenario: An explored grove remains in view
- **WHEN** a player waits through several previous sighting intervals
- **THEN** no hare or fox appears and the animal sprite sheet is absent from the player

#### Scenario: No temporary visitors
- **WHEN** time passes in an explored clearing with motion enabled
- **THEN** no wandering stone troll or temporary woodland visitor object appears

#### Scenario: Harvest without the hill keeper
- **WHEN** the farm delivers its first harvest and the player restores a checkpoint
- **THEN** the keeper artwork, encounter, controls and saved gift state are absent and no land is reserved for the keeper
