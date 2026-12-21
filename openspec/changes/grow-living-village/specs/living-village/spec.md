## ADDED Requirements

### Requirement: Preserve a named workplace
The village SHALL keep the assigned forager during personal play and resume work on release when eligible.

#### Scenario: Empty hands
- **WHEN** a player takes over a forager and walks away
- **THEN** the hut retains their name, reports personal control and dispatches no replacement or new gathering order

#### Scenario: Loaded handoff
- **WHEN** a player takes over during the return with berries and the hut remains accessible
- **THEN** the forager deposits one basket there before becoming available for manual movement and a separate carrier credits supper only on arrival

#### Scenario: Return and recovery
- **WHEN** a same-build restore occurs during the loaded return or manual control and the player releases or switches residents
- **THEN** the same appointment survives and the worker resumes at the next eligible shift without duplicate goods or roles

#### Scenario: Explicit staffing wins
- **WHEN** a player assigns a replacement or suspends the hut during personal play
- **THEN** release cannot reclaim the old appointment and duplicate or invalid appointments fail restore

### Requirement: Follow one loaf
The economy SHALL move physical loads between workplaces and local consumers.

#### Scenario: Mill demand
- **WHEN** the farm has grain and a reachable mill needs it
- **THEN** a carrier can deliver directly without a hall detour and the player can trace the resulting flour, bread and meal

### Requirement: Cultivate fields
Village and resident orders SHALL share seed costs and growing plots.

#### Scenario: Staggered harvest
- **WHEN** several beds ripen at different times with automatic replant enabled
- **THEN** workers harvest ready crops while others grow and stop sowing when eligible seed runs out

### Requirement: Visible work
The world SHALL reveal production and congestion without a menu.

#### Scenario: Full workplace
- **WHEN** output fills a local store and a carrier comes for it
- **THEN** visible stacks remain until pickup and work resumes as space opens

### Requirement: Delegate economic choices
The steward SHALL honour optional player targets and production and hauling priorities.

#### Scenario: Shortage
- **WHEN** the player raises the priority of flour shipments after a bread shortage
- **THEN** eligible deliveries respond and the next day reports the resulting output and remaining bottleneck

### Requirement: Local specialisation
Professions, geography and adventure rewards SHALL change settlement choices.

#### Scenario: Return from the grove
- **WHEN** a traveller brings back a new seed variety
- **THEN** the player can cultivate it using local skills and land or continue supplying meals through an existing route

### Requirement: Explicit personal handback
A player taking over an appointed forager SHALL retain control without automatically starting garden work.

#### Scenario: Check on the village
- **WHEN** the player opens Village or changes zoom and returns to the same worker
- **THEN** the appointment and personal control are retained until the player switches people or explicitly hands back the job

#### Scenario: Resume job
- **WHEN** the idle forager chooses Resume job
- **THEN** the village view opens, personal control ends and the retained appointment is eligible for normal scheduling
