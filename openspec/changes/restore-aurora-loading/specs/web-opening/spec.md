## ADDED Requirements

### Requirement: One menu after the animated opening
The Web player SHALL show the night loading scene until the game can present the Satin menu.
#### Scenario: Loading
- **WHEN** game data is delayed
- **THEN** the visitor sees the title, real progress, version and music access without a temporary navigation menu
- **AND** decorative motion stops under reduced motion
#### Scenario: Game ready
- **WHEN** loading succeeds
- **THEN** the night scene yields promptly to the game menu with Play or Continue and the same music preference
- **AND** new games and replacements go through the ordinary game controls
#### Scenario: Interrupted download
- **WHEN** loading stalls or fails
- **THEN** retry remains available without discarding the save or looping

### Requirement: Light from the traveller’s lantern
The night loading scene SHALL anchor its warm light to Runa’s painted lantern.

#### Scenario: Rotate while loading
- **WHEN** the loading viewport changes between tall portrait, short portrait, landscape and desktop
- **THEN** the halo remains centred on the painted lamp and no sparks emerge from the glass
- **AND** the glow does not intercept the music or retry controls

#### Scenario: Steady lantern
- **WHEN** reduced motion is requested
- **THEN** the lamp retains a steady warm halo without flicker or drifting lights

#### Scenario: Preserve the painted lantern
- **WHEN** the light reaches its brightest point in either crop
- **THEN** the painted lantern frame stays visible through a smaller, subtler glow than the first pass

#### Scenario: Light across the valley
- **WHEN** the visitor watches either night painting with motion enabled
- **THEN** additional small lights drift and brighten at different times on both sides of Runa
- **AND** they disappear under reduced motion without changing the steady lamp, progress or control access

### Requirement: Continuous aurora
The loading screen SHALL preserve a continuous painted sky throughout the aurora animation.

#### Scenario: Tall phone under motion
- **WHEN** a tall phone shows a bright moving aurora above the mountains
- **THEN** the moving light fades before the top crop meets the shifted painting and no moving edge cuts across the sky
- **AND** the upper sky still moves while the bridge, lamp and controls keep their framing

#### Scenario: Rotate and return
- **WHEN** a player rotates through landscape and back or requests reduced motion
- **THEN** each orientation retains its painting, the join stays continuous and reduced motion leaves the sky still
