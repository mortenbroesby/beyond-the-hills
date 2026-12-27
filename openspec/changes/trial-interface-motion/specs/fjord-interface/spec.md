## ADDED Requirements

### Requirement: Responsive interface motion
The game SHALL offer brief visual feedback for title and setup, journal and chest interactions without waiting to handle input.
#### Scenario: Opening and dismissing
- **WHEN** a player presses an icon or opens and immediately dismisses a menu, journal or chest
- **THEN** the requested state takes effect immediately and the next screen receives no residual offset or stale action
#### Scenario: Room chest
- **WHEN** a player opens and closes an accessible private or public chest in a room
- **THEN** its lid follows the selected chest and the inventory remains usable throughout the transition
#### Scenario: Reduced motion
- **WHEN** Reduce motion is on
- **THEN** controls, panel artwork and lid go directly to their final states without animated travel
