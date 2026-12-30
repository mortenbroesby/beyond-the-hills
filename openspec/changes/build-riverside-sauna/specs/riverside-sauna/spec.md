## ADDED Requirements

### Requirement: Build by the river
Village players SHALL be able to build a sauna with its own 40 knowledge point unlock, independent of Hospitality for one plank and one stone.

#### Scenario: Choose a shore
- **WHEN** a player rotates and places the sauna
- **THEN** the preview and placement require an accessible dry site facing river water, preserve bridge and site clearances and explain incorrect siting

#### Scenario: Recover or remove
- **WHEN** the same build restores a valid sauna or the village dismantles it
- **THEN** ordinary site state, materials and availability rules apply and invalid locations cannot be restored

### Requirement: Visit at leisure
The village SHALL send available neighbours during scheduled free time to completed active saunas.

#### Scenario: Occupied deck
- **WHEN** neighbours arrive for recreation
- **THEN** show actual visitors seated on the jetty, with detailed timber, warm entrance light and steam, avoiding continuous motion in reduced motion

#### Scenario: End of visit
- **WHEN** leisure ends or the sauna closes
- **THEN** guests leave and occupancy effects stop without creating extra workers or goods

#### Scenario: Unlock separately
- **WHEN** a player spends 40 knowledge points on the sauna in Build without owning the tavern
- **THEN** only the sauna plan opens, and buying Hospitality alone does not unlock it

#### Scenario: Shared fishing bank
- **WHEN** a sauna occupies a dry bank row
- **THEN** bank plants and new fishing trips stay off the boards, an active fishing trip prevents overlapping placement, and removal restores the bank
