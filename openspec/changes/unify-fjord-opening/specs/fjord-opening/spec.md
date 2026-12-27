## ADDED Requirements
### Requirement: A continuous view of the countryside
The loader and title SHALL share orientation-specific Nordic countryside art without a troll in the landscape.

#### Scenario: Phone portrait
- **WHEN** loading finishes in portrait
- **THEN** the aurora gives way to daylight over the same village behind the controls with the illustrated title first appearing in daylight above the traveller

#### Scenario: Wide screen
- **WHEN** the player opens the game in landscape
- **THEN** the wide valley changes from night to day and the loader retains its progress and clear sky while the menu shows the controls and version below the illustrated title

### Requirement: One traveller across orientations
The opening SHALL preserve the portrait traveller’s appearance across both orientations and times of day.

#### Scenario: Rotate and finish loading
- **WHEN** a player views the bridge in portrait or landscape
- **THEN** the same red braid, pale shirt, brown pack, blue trousers and boots identify the traveller who carries a lantern only at night

### Requirement: The lantern lettering
The opening SHALL show the illustrated game name only on the daylight menu.

#### Scenario: Light gives way to morning
- **WHEN** the menu first appears with normal motion
- **THEN** the daylight landscape shows for one second before the logo fades in over 0.8 seconds, followed by a 1.2 second hold and a 0.6 second button fade
- **AND** the speaker and version stay visible throughout, with no hidden menu choices accepting input during the holds

#### Scenario: Opening on the web
- **WHEN** the loader is waiting for Unity
- **THEN** the name is accessible without visible lettering over the night sky and the sound control, progress and version remain visible

#### Scenario: Skip the introduction
- **WHEN** the player returns to the title or uses Reduce motion
- **THEN** the logo and choices appear immediately

#### Scenario: Light behind the lantern glass
- **WHEN** the illustrated title appears in daylight
- **THEN** a warm light flickers in the lantern without moving the lettering or traveller and remains steady with Reduce motion

#### Scenario: Room for the sky on phones
- **WHEN** a player opens the game in portrait
- **THEN** the night and day views give about ten percent more screen height to the sky, the title and choices sit lower and the speaker and version remain within safe bounds
- **AND** turning to landscape restores the wide layout

#### Scenario: Tap to reveal
- **WHEN** a player taps or clicks the scenery during the loaded title introduction
- **THEN** the complete title and choices appear immediately and the press does not select a newly revealed action
- **AND** the next press can select an action normally, while loading interactions never queue a skip
