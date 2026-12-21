## ADDED Requirements
### Requirement: A continuous view of the countryside
The loader and title SHALL share orientation-specific Nordic countryside art without a troll in the landscape.

#### Scenario: Phone portrait
- **WHEN** loading finishes in portrait
- **THEN** the aurora gives way to daylight over the same village behind the controls without repeating the game name

#### Scenario: Wide screen
- **WHEN** the player opens the game in landscape
- **THEN** the wide valley changes from night to day and the loader retains its title and progress while the menu shows the controls and version without the title or its rule

### Requirement: One traveller across orientations
The opening SHALL preserve the portrait traveller’s appearance across both orientations and times of day.

#### Scenario: Rotate and finish loading
- **WHEN** a player views the bridge in portrait or landscape
- **THEN** the same red braid, pale shirt, brown pack, blue trousers and boots identify the traveller who carries a lantern only at night
