## ADDED Requirements
### Requirement: Efficient resident animation
The game SHALL avoid unnecessary deformation without changing visible poses or simulation.
#### Scenario: Focus on one neighbourhood
- **WHEN** a resident walks outside the view
- **THEN** movement continues and the game can skip that resident’s mesh work
#### Scenario: Return to the crowd
- **WHEN** the camera returns, rotates or zooms out
- **THEN** the resident has the current pose, direction and held item on the first visible frame
