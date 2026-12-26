## ADDED Requirements

### Requirement: Opaque unexplored ground
The outdoor player SHALL mask unknown ground with soft, drifting frontier fog that reaches solid black beyond a bounded band with fine wisps.

#### Scenario: Survey a frontier
- **WHEN** a player views explored and unexplored areas together by day or night
- **THEN** visible ground blends smoothly into mist that conceals all unknown terrain and fades to pure black without distant relief or precipitation
- **AND** known trees keep their silhouettes and normal lighting

#### Scenario: Inspect the mist up close
- **WHEN** the player zooms in
- **THEN** fine strands are visible across the wider outer bank while the same ground remains playable

#### Scenario: Move the camera
- **WHEN** the player pans, zooms or turns
- **THEN** the same known cells remain revealed and the boundary follows the world
