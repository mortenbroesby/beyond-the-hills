## ADDED Requirements

### Requirement: Explain the daily balance
Players SHALL be able to trace a shared good from its daily balance to the limiting workshop, load or worker.

#### Scenario: Moving flour
- **WHEN** a porter picks up flour, walks and unloads it
- **THEN** the balance counts it once throughout, with available, held and carried amounts distinguished and no production credited for unloading.

### Requirement: Locate the cause
The report SHALL distinguish missing inputs, transport, labour, tools and blocked output using measured time.

#### Scenario: Same empty oven
- **WHEN** flour is en route in one village and the baker is absent in another
- **THEN** each report names its own cause, shows time lost and links to the relevant delivery or workplace.

### Requirement: Reach the market and economy
The game SHALL expose economy, knowledge and market directions from play without requiring a tutorial.

#### Scenario: Portrait navigation
- **WHEN** a player taps food, inspects a chain, opens the trading post on the map and returns
- **THEN** the sheet preserves context, the post offers Visit and no movement, role change or spending occurs without a command.
