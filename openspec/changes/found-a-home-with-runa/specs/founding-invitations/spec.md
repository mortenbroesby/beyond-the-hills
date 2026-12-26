## ADDED Requirements

### Requirement: Choose a start
The opening SHALL offer a solo journey and a working village without requiring a tutorial.
#### Scenario: Immediate building
- **WHEN** a player starts with a village
- **THEN** a completed hall, Runa and two settlers are present, four planks remain and the player can plan construction immediately

### Requirement: Choose the hall location
Runa SHALL be able to found a village directly from Actions with or without a camp.
#### Scenario: Preview and cancel
- **WHEN** the player moves or rotates the preview, tries blocked land or backs out of the role selection
- **THEN** the hall, stock, camp and invitation remain unchanged and invalid sites cannot be committed
#### Scenario: Confirm a site
- **WHEN** the player confirms valid ground and chooses who plans
- **THEN** one cart travels to the chosen hall, the old stop is packed, and the role and site survive recovery
#### Scenario: Begin construction
- **WHEN** unloading finishes
- **THEN** one grant and two settlers arrive, building starts automatically and the player manages the village or continues as Runa with Marta planning
