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
- **WHEN** a forager reaches ripe fruit and carries it to the hall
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
