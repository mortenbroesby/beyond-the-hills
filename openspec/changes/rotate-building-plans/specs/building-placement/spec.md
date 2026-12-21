## ADDED Requirements

### Requirement: Oriented construction
Every player-placeable building SHALL support four orientations.

#### Scenario: Turn a preview
- **WHEN** a player turns a proposed building by touch or keyboard
- **THEN** its front and entrance turn about the same centre without turning the camera or spending goods and four turns restore the plan

#### Scenario: Confirm and restore
- **WHEN** the player confirms a rotated plan and restores the same build
- **THEN** its stage, geometry, gate, road clearance and worker destinations retain the chosen orientation and demolition keeps the same pickup edge

#### Scenario: Obstruction
- **WHEN** turning a valid site would cover a road or worker
- **THEN** the new orientation shows as invalid and placement is refused

### Requirement: Opposing elevations
Village buildings SHALL carry intentional architectural or trade details on both front and rear.

#### Scenario: Reverse the view
- **WHEN** a player views the opposite side of a completed workshop or hall
- **THEN** the second elevation has distinctive architectural detail and attachments follow the building
