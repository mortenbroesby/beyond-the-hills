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

### Requirement: Clear bridge approaches
Bridges and building yards SHALL keep at least one free tile between them regardless of build order or orientation.

#### Scenario: Bridge first
- **WHEN** a building yard would occupy or adjoin a deck or landing tile of a completed or ordered crossing
- **THEN** the preview explains the conflict and neither the player nor steward can place the building

#### Scenario: Building first
- **WHEN** a bridge is proposed beside a planned, completed or dismantling building
- **THEN** placement is blocked before spending a plank or dispatching a builder and becomes available once the obstruction clears
