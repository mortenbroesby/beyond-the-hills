## ADDED Requirements

### Requirement: Village hall cutaway
The village hall SHALL open in its surroundings by default. Other rooms SHALL retain their existing presentation.

#### Scenario: Enter from the doorstep
- **WHEN** a resident enters the village hall
- **THEN** the landscape frames its timber interior and the chart table shows the current stock samples

#### Scenario: Turn and use storage
- **WHEN** the player rotates the hall and selects a shared chest
- **THEN** the near walls and fittings cut away together, the correct lid remains selectable and ordinary storage rules apply

#### Scenario: Leave
- **WHEN** the player uses Outside or visits another room
- **THEN** the hall backdrop and activity disappear without changing the map camera or other interiors

#### Scenario: Recognise the exterior indoors
- **WHEN** the player enters and looks around the hall
- **THEN** the gables, window bays, timber framing, entrance and chart desk belong specifically to this building and the centre aisle is clear

### Requirement: Walk through the village hall entrance
The player SHALL be able to cross the main hall entrance on foot without pressing a button.

#### Scenario: Walk in and back out
- **WHEN** a resident steers inward at the entrance and later outward at the inside threshold
- **THEN** they enter the hall and return to the village without a separate door command, keeping the direction of travel after a turn

#### Scenario: Pass by
- **WHEN** a resident stands still, crosses sideways or arrives on an automatic route
- **THEN** the visit does not start

### Requirement: Shared hall log racks
The hall SHALL show the shared log supply on two racks beside the door with one inventory accessible from inside and outside.

#### Scenario: Outside to inside
- **WHEN** a resident gives a log at the exterior hall exchange and walks in
- **THEN** the log is reflected on the racks and the resident can take it without a second debit

#### Scenario: Inside to outside
- **WHEN** the resident stores a log indoors and walks out
- **THEN** the same log is available at the outside exchange and repeated exchanges cannot duplicate seeds

#### Scenario: Empty or inspecting
- **WHEN** there are no shared logs or the player only inspects the room
- **THEN** empty racks have no decorative logs, inspection moves no goods and the entrance stays passable

#### Scenario: Look into the hall from the entrance
- **WHEN** a resident looks down the runner from the entrance
- **THEN** both horizontal stacks run parallel to the side walls with their cut ends toward the entrance, the old front strip is clear between them and both racks remain selectable

### Requirement: Preserve walking zoom across the hall doorway
The village hall SHALL keep the resident’s on-screen scale and chosen zoom across entry and exit.

#### Scenario: Cross at a personal zoom
- **WHEN** the player walks through the door at a close or wide zoom
- **THEN** the resident remains in view at the same apparent scale and the camera follows the resident inside

#### Scenario: Change magnification indoors
- **WHEN** the resident zooms inside and walks out
- **THEN** the outside view continues at the newly selected zoom and the controls still reach the visible furniture

### Requirement: Hall chest proportions
The hall SHALL keep shared and private chests recognizable at resident zoom within their two-cell footprints.

#### Scenario: Select a larger chest
- **WHEN** a resident looks at the hall storage after crossing the threshold
- **THEN** the chests regain their earlier width relative to the resident and selecting any lid still reaches its own inventory at all four bearings
