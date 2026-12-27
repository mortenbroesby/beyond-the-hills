## ADDED Requirements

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
