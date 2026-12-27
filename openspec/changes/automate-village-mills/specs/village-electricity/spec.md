## ADDED Requirements

### Requirement: Upgrade the village sawmill
The village SHALL automate the existing sawmill after fitting a motor and SHALL retain physical deliveries.
#### Scenario: Supplying the saw
- **WHEN** haulers have spare logs and a mill needs stock
- **THEN** up to four spare logs and one cutting position are available with finished boards stacked separately and no duplicate deliveries
#### Scenario: Cutting without an operator
- **WHEN** a player upgrades a motor and supplies timber and electricity
- **THEN** a moving feeder cuts one log into two planks without an operator and villagers collect them
- **AND** a power cut or reload preserves progress, idle recovery returns parts and the separate factory is absent

### Requirement: Battery protection
The grid SHALL report actual battery flow and let players protect a quarter of capacity for automatic feeders.
#### Scenario: Calm weather
- **WHEN** wind falls short and protection is enabled
- **THEN** assisted loads cannot consume protected charge, automatic feeders can use it and the local readout explains charge, direction and remaining time

### Requirement: Endgame electrical trial
Electric city SHALL demonstrate a working, geographically distributed supply chain.
#### Scenario: Start or retry the trial
- **WHEN** the player opens Electric city
- **THEN** villagers move timber between working sites, connected generation, storage and backup serve both mill upgrades and engineering, and the ordinary save remains separate

### Requirement: Connected battery blocks
The player SHALL grow a battery vertically and see adjacent stacks connect on the same network.
#### Scenario: Growing and recovering storage
- **WHEN** a player adds a cell and later removes empty storage
- **THEN** materials, transfer rate and capacity reflect the cells in use and no energy is lost or created
#### Scenario: Visual connection
- **WHEN** two adjacent stacks connect to the same network
- **THEN** visible links join their matching levels and disappear when the grids split
