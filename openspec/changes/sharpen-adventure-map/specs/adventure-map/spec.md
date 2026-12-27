## ADDED Requirements

### Requirement: Detailed adventure chart
The adventure map SHALL render sub-cell detail at a resolution of at least 632×366 with the village camera’s isometric projection and the same scout targets.

#### Scenario: Inspect the map
- **WHEN** the player opens the adventure map
- **THEN** the gold frontier and river are distinct, the compass points north at the current camera bearing and unexplored areas hide real terrain and paths

#### Scenario: Change the valley
- **WHEN** discovery, roads or bridges change
- **THEN** the chart updates at the same coordinates and only confirmed roads appear

#### Scenario: Follow a scout
- **WHEN** the scout moves across unchanged terrain
- **THEN** the marker moves over the cached chart and the previous travel controls remain available

#### Scenario: Rotate the village
- **WHEN** a player opens the chart at any of the four village bearings
- **THEN** terrain, buildings, destinations and travellers share the same projection, the 46-unit destination targets remain separate from dungeon entry and selecting a destination alone spends nothing

#### Scenario: Return with river notes
- **WHEN** a reward notice appears beside the open chart on a wide layout
- **THEN** the study and close controls remain visible and usable

#### Scenario: Short window
- **WHEN** a reward arrives without room above or beside the chart
- **THEN** the notice uses the reward text area without covering a button, moving the targets or hiding the destination or cost

#### Scenario: Read a local map
- **WHEN** Runa or the village opens Map
- **THEN** a painted header and bound chart frame a parchment key matching the known location numbers
- **AND** walking and viewing remain explicit and closing the map leaves the world unchanged

#### Scenario: Read an expedition
- **WHEN** the player opens Adventure map or follows a scout’s progress
- **THEN** the matching bound chart presents destination and trip details on parchment with distinct dungeon and scouting controls
- **AND** returning notices leave the title and controls accessible

#### Scenario: Touch the frame
- **WHEN** a player presses or drags empty chart space
- **THEN** the underlying world receives no movement or selection
