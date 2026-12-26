## ADDED Requirements

### Requirement: Opaque unexplored ground
The outdoor player SHALL mask unknown ground with solid black without gradient, visible relief or vapour.

#### Scenario: Survey a frontier
- **WHEN** a player views explored and unexplored areas together by day or night
- **THEN** unseen ground is black up to the discovery boundary, without precipitation or terrain detail
- **AND** known trees keep their silhouettes and normal lighting

#### Scenario: Move the camera
- **WHEN** the player pans, zooms or turns
- **THEN** the same known cells remain revealed and the boundary follows the world
