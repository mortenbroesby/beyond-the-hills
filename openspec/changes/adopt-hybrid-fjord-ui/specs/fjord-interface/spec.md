## ADDED Requirements

### Requirement: Hybrid Fjord interface
The game SHALL present coherent, readable controls across the player experience.

#### Scenario: Use everyday controls
- **WHEN** the player opens a settlement, uses personal controls, inspects work or changes settings
- **THEN** rounded dark surfaces, light text, selection, warning and focus states preserve the existing actions and their meaning

#### Scenario: Read the living clock
- **WHEN** time advances or pauses on the trail or in the village
- **THEN** the sky dial and time track the existing simulation, including daylight, night, season and dawn rollover without changing time or light rules

#### Scenario: Hear a neighbour
- **WHEN** Runa speaks with Edda, Signe, Marta or another resident
- **THEN** the matching portrait, name and line are legible in a brass-framed conversation, with the original choices and exit available

#### Scenario: Begin and return
- **WHEN** the player loads, starts, saves or returns to the game
- **THEN** the fjord painting, ivory title, aurora, version in loading, title and Settings, and recovery behaviour are preserved

### Requirement: Quiet trail
The solo trail SHALL keep common actions reachable without showing the entire work menu.

#### Scenario: Arrive alone
- **WHEN** Runa enters the Meadow alone
- **THEN** the header shows the living sky and journal without a portrait or a dedicated pause key, with numeric time hidden by default
- **AND** energy and contextual health sit clear of Actions and the optional contextual action

#### Scenario: Control the day
- **WHEN** the player opens the dial
- **THEN** they can pause or resume and choose whether to keep exact time visible, without changing the daylight rules

#### Scenario: Find more actions
- **WHEN** the player opens Actions
- **THEN** other work and Find Runa remain accessible, and dismissing the drawer does not spend resources

#### Scenario: Decide where to settle
- **WHEN** Runa arrives on open ground
- **THEN** a bolt identifies energy, a drop identifies health during danger, tapping the gauges opens named values, and Settle here is in Actions under Camp
- **AND** opening or cancelling its preview leaves the site unclaimed

### Requirement: Camera settings
The player SHALL be able to rotate the camera without floating arrow buttons during play.

#### Scenario: Turn while exploring
- **WHEN** a player chooses Rotate left or Rotate right from in-game Settings where camera turns are available
- **THEN** the view returns with one quarter turn and retains the current work context, and Q and E remain available during play

#### Scenario: Fish on the trail
- **WHEN** Runa fishes
- **THEN** her needs, care warnings and stop action remain available

#### Scenario: Open Settings from the trail or a room
- **WHEN** a player activates the brass cog
- **THEN** the named Settings control opens the appropriate settings with camera actions and a route back

### Requirement: Reusable satin controls in Settings
Settings SHALL use the opening menu’s midnight and brass finishes while retaining native controls and clear states.

#### Scenario: Settings on the title and in a valley
- **WHEN** a player opens Settings from the title, a room or the valley
- **THEN** the panel has a brass frame, secondary actions use midnight plates and the primary return uses a warm plate, with readable captions, close control and version

#### Scenario: Use a setting
- **WHEN** the player focuses, presses or toggles a control
- **THEN** visual feedback stays within its control, the switch shows both its state and knob position, and the original behaviour and Back route remain intact

#### Scenario: Settings and Scenarios hierarchy
- **WHEN** Settings opens from the title
- **THEN** Scenarios uses a quieter tertiary colour, About & roadmap keeps the secondary treatment and Back remains primary

#### Scenario: Close a satin dialog
- **WHEN** a player opens Settings or its scenario picker
- **THEN** an ivory X is centred on the close button face, the button retains a target of at least 44 by 44 logical units and Close returns to the previous screen

#### Scenario: Hybrid Settings finish
- **WHEN** Settings or the scenario chooser opens
- **THEN** the panel has one fine brass rim and the buttons have soft gradients and shallow shadows

#### Scenario: Choose a valley action
- **WHEN** the player opens Settings with rotation available
- **THEN** an eight-unit gap separates the rotation row from the switches and both rotation buttons are tertiary
- **AND** in a valley Resume valley is primary, Save now and Restore save are secondary, and Save and return to title is tertiary

#### Scenario: Compact Settings title
- **WHEN** Settings opens
- **THEN** a smaller uppercase SETTINGS title sits above the unchanged version without colliding with Close

#### Scenario: Quiet in-play action outlines
- **WHEN** a player opens Settings in play
- **THEN** save and restore use a faint blue edge and rotation and exit have a still quieter edge when present
- **AND** Resume stays gold, labels retain their contrast and keyboard focus remains distinct

#### Scenario: Quiet Scenarios entry
- **WHEN** Settings opens from the title
- **THEN** Scenarios has the faint tertiary edge while About and Back keep their existing outlines

#### Scenario: Consistent gap after Settings switches
- **WHEN** a Settings action row follows switches in its column
- **THEN** Scenarios and rotation have the same eight logical units of space above the row
- **AND** the panel accommodates the gap without reducing hit areas or changing the scenario picker

### Requirement: Stable navigation across founding

The personal trail, mine and village SHALL share the same three navigation controls beside the sky clock.

#### Scenario: Found the village
- **WHEN** Runa walks alone and later switches between personal and village control
- **THEN** Map, Journal and Settings retain their positions without a separate Runa portrait button
- **AND** the role tab appears only after founding and Runa’s day remains reachable through the solo journal
