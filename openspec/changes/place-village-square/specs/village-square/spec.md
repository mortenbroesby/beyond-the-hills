## ADDED Requirements
### Requirement: Independent village square
The village SHALL be able to place one public outdoor square separately from its hall.
#### Scenario: Choose land
- **WHEN** a player previews and confirms a valid 3×3 site
- **THEN** the square opens there for one spare plank and the plot is reserved but walkable
#### Scenario: Protect resources
- **WHEN** the site conflicts, no plank is spare, the player cancels or the square exists
- **THEN** no second square or spend occurs
#### Scenario: Gather
- **WHEN** visitors or residents come to the square
- **THEN** they appear or gather at its chosen location, which survives same-build recovery
