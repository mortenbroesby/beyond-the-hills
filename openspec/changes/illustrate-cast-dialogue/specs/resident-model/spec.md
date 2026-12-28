## MODIFIED Requirements

### Requirement: Portraits follow fitted appearances

The gameplay HUD, map and People list SHALL identify a person with a portrait derived from their fitted model and clothing variant.

#### Scenario: An arrival shares a model

- **WHEN** a resident appears as a founder, later arrival or at a slot beyond the current population limit
- **THEN** the same appearance selects the same portrait regardless of slot or list order
- **AND** different clothing variants retain their own colours

#### Scenario: Speak with a host

- **WHEN** a local speaker and resident share a name or model
- **THEN** the HUD identifies the host with a distinct view of their fitted appearance and the resident keeps their own portrait in People

#### Scenario: Update a character

- **WHEN** the population proof renders the roster
- **THEN** the generated sheet covers every fitted appearance, Runa and all five speakers

#### Scenario: Return to the journal after supper

- **WHEN** Runa closes My supper in a founded settlement
- **THEN** the Journal returns on the map and the player can reach the miller’s portrait through the mill story

## ADDED Requirements

### Requirement: Illustrated speakers

Conversations, signed letters and story quest portraits SHALL use paintings that match the model’s defining features.

#### Scenario: A neighbour speaks

- **WHEN** a resident speaks at home or at the inn
- **THEN** their design determines the illustrated portrait across roster slots and wool colours
- **AND** their name and the dialogue choices remain available

#### Scenario: Read a story

- **WHEN** a player views a named sender or quest speaker
- **THEN** the painting matches the speaker and the village hall keeps its own seal
- **AND** returning to People shows fitted portraits again
