# asset-demand Specification

## Purpose
Defer settlement geometry and full Web artwork until needed while keeping new and restored worlds usable.

## Requirements

### Requirement: Demand-built settlement detail
A world SHALL defer unused building and equipment geometry until its first visible use.

#### Scenario: Solo start and growth
- **WHEN** a resident starts alone with no hall, industrial loads or advanced gear
- **THEN** unused models stay absent until needed by a view or gameplay and repeated use shares the original mesh

#### Scenario: Restore a developed settlement
- **WHEN** an existing site or load appears on restoration
- **THEN** its correct geometry is available on the first rendered frame and remains owned by the new world

### Requirement: Demand-loaded Web detail
The normal browser player SHALL keep full gameplay artwork out of title requests when there is no consumer and allow play with local previews.

#### Scenario: Opening and playing
- **WHEN** the title is idle and the player later enters the valley
- **THEN** full world artwork is requested only in play, correctly framed on both initial and later objects and reused across visits

#### Scenario: Missing detail
- **WHEN** the network is delayed or unavailable for a sheet
- **THEN** the local image stays usable, with no error blocking input or replacing another world
