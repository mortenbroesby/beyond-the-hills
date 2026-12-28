## ADDED Requirements

### Requirement: Portraits follow fitted appearances

The game SHALL identify a person with a portrait derived from their fitted model and clothing variant.

#### Scenario: An arrival shares a model

- **WHEN** a resident appears as a founder, later arrival or at a slot beyond the current population limit
- **THEN** the same appearance selects the same portrait regardless of slot or list order
- **AND** different clothing variants retain their own colours

#### Scenario: Speak with a host

- **WHEN** a local speaker and resident share a name or model
- **THEN** the host has a distinct view of their own fitted appearance and the resident keeps their own portrait

#### Scenario: Update a character

- **WHEN** the population proof renders the roster
- **THEN** the generated sheet covers every fitted appearance, Runa and all five speakers

#### Scenario: Return to the journal after supper

- **WHEN** Runa closes My supper in a founded settlement
- **THEN** the Journal returns on the map and the player can reach the miller’s portrait through the mill story
