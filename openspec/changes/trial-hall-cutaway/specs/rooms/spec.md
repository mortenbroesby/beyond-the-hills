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
