# rooms Specification

## Purpose
Keep outdoor workplaces usable directly from the map. Runa can handle goods deliberately while reservations, public storage and access to nearby rooms remain intact.

## Requirements

### Requirement: Outdoor sawmill
The sawmill SHALL stay on the map with no enterable room.

#### Scenario: Approach the mill
- **WHEN** Runa approaches or selects a completed mill
- **THEN** no Enter action targets it and a walk to the loading area moves no goods
- **AND** other nearby rooms remain available

#### Scenario: Loading
- **WHEN** Runa confirms delivery of a log or collection of a free plank within reach
- **THEN** one unit changes hands outdoors and the workplace, stock and public storage persist on restore

#### Scenario: Unavailable transfer
- **WHEN** the worker reserves the output, the pack fills or the site is unavailable
- **THEN** a blocked request leaves goods and jobs unchanged

#### Scenario: Watch the loading area
- **WHEN** Runa selects the sawmill on a wide map
- **THEN** the controls sit to one side and the mill stays visible

### Requirement: Outdoor workplaces
The quarry, hauling post, forester’s lodge, fishery and woodcutter SHALL operate outdoors.

#### Scenario: Approach outdoor work
- **WHEN** a resident walks to or selects any of the five workplaces
- **THEN** no room, furniture or Enter prompt is available there and workplace controls remain accessible
- **AND** other nearby doors still work and the quarry still supports deliberate mine trips with the pickaxe

#### Scenario: Outdoor rack
- **WHEN** Runa explicitly stacks or takes a log at the woodcutter
- **THEN** the pack and rack reflect one transfer, reservations remain protected and same-build recovery preserves stock and public storage
- **AND** walking alone, missing goods, a full pack or an unavailable rack cannot cause a transfer

### Requirement: Initialise the cutaway safely
The world SHALL initialise its door transition rendering state after Unity has constructed the component.

#### Scenario: Measure Building rush
- **WHEN** the development performance player starts Building rush with a fixed camera
- **THEN** the world opens without a constructor exception and completes the requested sample with 32 residents

#### Scenario: Walk through the hall and mill
- **WHEN** Runa enters and exits after world initialisation
- **THEN** the threshold still opens and closes with the step and honours reduced motion

#### Scenario: Return to the doorway proof after measuring
- **WHEN** a Mac Proof build follows the Mac Performance run in the same project
- **THEN** Unity does not serialize the proof-only voice count and both the threshold and sound checks remain runnable
