## ADDED Requirements

### Requirement: Ordinary grouped Settings
The game SHALL present the owner-approved grouped Settings by default on title and in play.

#### Scenario: Settings and return
- **WHEN** a player uses the settings rows, opens the roadmap, returns and closes Settings
- **THEN** the five states, visible version, persistence rules and correct return panel are preserved without double activation

#### Scenario: Saved game
- **WHEN** the player opens Settings in play
- **THEN** the clock stays paused, restore is disabled without a checkpoint, save feedback is visible and returning to title requires a successful save

#### Scenario: Layout change
- **WHEN** Settings opens or the viewport changes between portrait and landscape
- **THEN** controls remain visible inside the safe area and can be activated by touch or mouse

### Requirement: Explicit confirmation
New valley, quit and building removal SHALL use the shared design and preserve their original commands.

#### Scenario: Cancellation
- **WHEN** a player dismisses a confirmation
- **THEN** the previous screen returns without committing the operation

#### Scenario: Protected contents
- **WHEN** a building contains belongings
- **THEN** the screen explains how to proceed and confirmation cannot remove the building

#### Scenario: Confirmed choice
- **WHEN** a permitted confirmation is explicitly activated
- **THEN** exactly the corresponding game command runs and hidden controls stop receiving input

### Requirement: Flat controls
Both rendering paths SHALL keep primary and secondary actions flat.
#### Scenario: Holding a control
- **WHEN** a player holds an primary or secondary button
- **THEN** the face and label remain stationary with clean edges at compact and wide sizes and releasing outside cancels activation

#### Scenario: Choosing a palette
- **WHEN** the owner compares the muted alternatives
- **THEN** the same landing screen and grouped Settings are visible in each palette before any color is adopted

#### Scenario: Panel treatment
- **WHEN** comparing Settings within one palette
- **THEN** the player can compare plain and decorated surrounds with identical control layout

#### Scenario: Painted control study
- **WHEN** comparing a short Close action with a full-width save action
- **THEN** both show stationary clipped ends, quiet inset shading and crisp labels without random edge wear or a raised foot

#### Scenario: Commands over the village
- **WHEN** a player views resources, opens services or inspects a sawmill
- **THEN** action labels remain legible on dark surfaces, icon rows retain their targets, and demolition is visually distinct and still requires confirmation

#### Scenario: Opening Build
- **WHEN** the player chooses Build from the original five village actions
- **THEN** the existing construction screen opens directly with its hall prerequisite and full catalog behavior intact, without an extra row of project shortcuts

### Requirement: Retained game interface
Each migrated game screen SHALL use Unity UI Toolkit with shared visual styles and existing game commands.
#### Scenario: Migrating a flow
- **WHEN** a screen passes its adoption checks
- **THEN** its older IMGUI controls are removed, the game action occurs once and closing or switching screens leaves no active hidden controls

#### Scenario: Identifying the current day
- **WHEN** a player switches from the resident to the village
- **THEN** a small clock replaces the portrait beside the village day, with the existing progress bar and daily report action intact
