## ADDED Requirements

### Requirement: Local forager
A completed hut SHALL let the player dedicate one villager to local food growing and release them again.

#### Scenario: Staff a hut
- **WHEN** a villager starts the role
- **THEN** the hut identifies the worker and the worker visits local ground to establish visible patches without manual planting

#### Scenario: End work
- **WHEN** a worker is released or their hut is suspended or demolished
- **THEN** they cease planting and picking and any basket already picked has one delivery

### Requirement: Berry supper
Each hut SHALL have bounded renewable berry patches and supply food only through completed trips.

#### Scenario: Pick and deliver
- **WHEN** a forager picks ripe fruit and a carrier delivers it to the hall
- **THEN** one portion is available for supper and the harvested patch must regrow before another harvest

#### Scenario: No usable ground
- **WHEN** local land is occupied
- **THEN** the hut explains the shortage and leaves buildings, roads, crops and wild seed finds intact

#### Scenario: Resume
- **WHEN** the current build restores a village during a delivery
- **THEN** the assignment, ripeness and single basket are preserved

### Requirement: Automatic staffing with a named override
An active completed hut SHALL reserve one ordinary villager automatically when available and let the player replace that villager.

#### Scenario: Change the worker
- **WHEN** the owner chooses a different eligible villager
- **THEN** the former worker is released and the selected worker takes up the role when free without dropping a delivery

### Requirement: Shared everyday gardening
Ordinary automated gardening and farming SHALL rotate jobs among available villagers independently of the dedicated forager.

#### Scenario: Several neighbours available
- **WHEN** planting, gathering, care and harvesting are ready in succession
- **THEN** available neighbours take turns and the same bed or seed patch is never claimed twice

#### Scenario: Personal work
- **WHEN** the player stops the garden routine or gives a personal order
- **THEN** pending unstarted garden actions stop, carried goods reach the hall once and hand-planted crops remain under personal control

#### Scenario: Basket handoff
- **WHEN** a basket reaches the hut
- **THEN** only a hauler collects it with an active staffed Post, another available neighbour can collect otherwise, and supper gains exactly one portion on hall arrival

### Requirement: Visible hut inventory
The hut counter and inspector SHALL represent baskets physically present.

#### Scenario: Approaching carrier
- **WHEN** a porter has claimed a waiting basket but has yet to reach the hut
- **THEN** the basket remains on display until pickup, after which only the carrier shows it

### Requirement: Compact hut exterior
The hut SHALL appear one fifth smaller along each axis while retaining its current site and berry patches.

#### Scenario: Basket on the smaller counter
- **WHEN** a player places the hut and a forager returns with berries
- **THEN** the preview and finished hut share the reduced scale and the waiting basket sits on the counter until pickup

### Requirement: Additional painted berries
The hut SHALL accept extra bush orders within the same circular 12-tile door range as farms while retaining three automatic bushes where space permits.

#### Scenario: Plan on a phone
- **WHEN** the player chooses Paint bushes, taps or drags, then cancels or confirms
- **THEN** the farm range guide and marked tiles are visible before commitment, cancellation changes nothing and confirmation reserves only clear reachable tiles without duplicates

#### Scenario: Plant before picking
- **WHEN** a forager reaches a confirmed order, including after recovery
- **THEN** the reserved tile becomes a growing bush, with no harvest until ripe and no food credited before delivery

#### Scenario: Door boundary
- **WHEN** an order contains a blocked tile or a tile outside the 12-tile circle
- **THEN** confirmation rejects the order without partial planting
