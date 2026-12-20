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
