## ADDED Requirements
### Requirement: Visit and furnish a cottage
A controlled resident SHALL be able to visit a completed cottage at its gate and arrange a single removable stool independently of housing.

#### Scenario: Approach
- **WHEN** a resident requests entry away from the door or during construction
- **THEN** they remain outside until the cottage is complete and they have reached its gate

#### Scenario: Arrange
- **WHEN** the visitor walks on the empty floor and explicitly places a stool
- **THEN** it occupies one free square, leaves the doorway clear and persists in that cottage across same-build recovery

#### Scenario: Leave
- **WHEN** the visitor removes the stool and leaves
- **THEN** the room is empty and map control resumes at the gate with bed capacity unchanged

### Requirement: Walk inside a visible room
The interior SHALL show the active resident and furniture in the same space with an unobstructed view of the floor.

#### Scenario: Reach across the room
- **WHEN** a resident selects a free destination beyond a stool
- **THEN** the resident moves along open squares around it without moving the furniture or ordering an exterior walk

#### Scenario: Furnish explicitly
- **WHEN** the visitor enables placement
- **THEN** show legal positions and reserve the door and occupied square
- **WHEN** the visitor cancels or walks without entering placement
- **THEN** no furniture changes

#### Scenario: Keep outside play intact
- **WHEN** the resident spends time inside then exits
- **THEN** the selected simulation speed and exterior camera bearing are preserved, control resumes at the same entrance and tutorial, harvest and chest interactions remain available

#### Scenario: Room boundary
- **WHEN** a resident enters or rotates the room
- **THEN** the house is surrounded by solid black outside its cutaway and tapping beyond the floor cannot move the resident, place furniture or command the village
