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
- **THEN** the village day has no icon or reserved gap, the text and bar use the available width and tapping the former icon area opens the daily report

### Requirement: Complete player presentation
The Unity player SHALL present live screens with UI Toolkit and preserve the original commands, artwork and screen geometry.

#### Scenario: Starting and learning
- **WHEN** a player opens the title, maps, setup, lessons and guide and returns
- **THEN** the version stays visible where required, chapters scroll and clip correctly, and the same return screens and start choices are available

#### Scenario: Ordinary work
- **WHEN** a player uses the resident and village bars, tools, alerts, selection and camera controls
- **THEN** the five village actions and personal controls keep their original hit areas, the world remains accessible outside the controls and a HUD gesture cannot also act on the map

#### Scenario: Building
- **WHEN** a player drags or wheels the construction catalog, selects a project, previews a road or bridge or inspects a crew
- **THEN** scrolling never chooses a project and previews, costs, confirmations and worker commands remain intact

#### Scenario: Residents and belongings
- **WHEN** a player opens the roster, council, food, goods, rooms, furnishings, chest or backpack
- **THEN** information, selection, transfers, capacity limits and return actions keep their previous meaning

#### Scenario: Progress and travel
- **WHEN** a player uses knowledge, trade, contracts, expeditions, discoveries, mining, forge or specialist views
- **THEN** artwork, locked states, actions and recovery remain available in both orientations

#### Scenario: Reuse and transitions
- **WHEN** an unchanged view refreshes or switches to another view
- **THEN** stable elements are reused and stale controls cannot activate after a screen change

### Requirement: Quiet controls across the player
All player screens SHALL use the same simple line-based visual language.

#### Scenario: Navigating between screens
- **WHEN** a player moves from the title through setup, HUD, inspector, Build, backpack, guide and Settings
- **THEN** flat muted backgrounds and fine boundaries replace decorative panels and painted button edges while preserving content and command order

#### Scenario: Recognizing control states
- **WHEN** an action is active, focused, disabled or destructive
- **THEN** the state remains visible without displacement, raised edges or a noisy backdrop
