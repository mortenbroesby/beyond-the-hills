## ADDED Requirements
### Requirement: A continuous view of the countryside
The loader and title SHALL share orientation-specific Nordic countryside art without a troll in the landscape.

#### Scenario: Phone portrait
- **WHEN** loading finishes in portrait
- **THEN** the aurora gives way to daylight over the same village behind the controls with the same illustrated title high above the traveller

#### Scenario: Wide screen
- **WHEN** the player opens the game in landscape
- **THEN** the wide valley changes from night to day and the loader retains its title and progress while the menu shows the controls and version below the illustrated title

### Requirement: One traveller across orientations
The opening SHALL preserve the portrait traveller’s appearance across both orientations and times of day.

#### Scenario: Rotate and finish loading
- **WHEN** a player views the bridge in portrait or landscape
- **THEN** the same red braid, pale shirt, brown pack, blue trousers and boots identify the traveller who carries a lantern only at night

### Requirement: The lantern lettering
The opening SHALL use a single illustrated game name above the valley in both scenes.

#### Scenario: Light gives way to morning
- **WHEN** loading gives way to the main menu
- **THEN** the ivory lettering stays high in the sky with the lantern lit at night and unlit in daylight, clear of the safe edges and sound control

#### Scenario: Opening on the web
- **WHEN** the loader is waiting for Unity
- **THEN** the name is accessible and its artwork is available independently of Unity with progress and version still visible
