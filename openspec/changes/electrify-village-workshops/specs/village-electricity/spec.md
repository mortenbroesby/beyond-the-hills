## ADDED Requirements

### Requirement: Village supply without electricity
The village SHALL be able to make gears and wire by hand and smelt public copper at the hall without taking control of Runa.

#### Scenario: Stone storage is full
- **WHEN** a staffed quarry has accessible copper, available copper storage and a copper order while stone storage is full
- **THEN** the worker extracts copper against the shared seam and delivers it once, even if the next order changes to stone

#### Scenario: First components
- **WHEN** the player orders smelting with two available public copper ore and one log, then wire and wooden gears with sufficient planks
- **THEN** villagers can finish the orders without power, spending each input once and leaving personal goods untouched

#### Scenario: Expanded production
- **WHEN** a staffed engineering workshop and hall complete equal supplied component batches under comparable conditions
- **THEN** the workshop takes less processing time and the hall remains usable

### Requirement: Local electrical networks
The game SHALL automatically connect eligible nearby poles and buildings and show the result before construction.

#### Scenario: Remove a critical pole
- **WHEN** the only link between a turbine and a running motor is removed
- **THEN** the motor loses that supply and retains work in progress, and replacing the pole restores connectivity without duplicate spans

#### Scenario: Wind returns
- **WHEN** a staffed inland mill has a log and sufficient connected wind generation
- **THEN** its visible motor speeds up the cut without changing yield or removing the operator

### Requirement: Conserved energy and delivered timber
Each grid SHALL store surplus locally and burn only explicitly delivered fuel for unmet demand.

#### Scenario: Calm night
- **WHEN** a bank has 120 energy, output limit 20 and constant demand 20 with no generation
- **THEN** it covers six simulation hours including any same-build save and reload, after which even plentiful public logs cannot start an empty generator

#### Scenario: Cancel during transport
- **WHEN** a two-log delivery is cancelled with one load travelling and one reserved
- **THEN** the carried log returns to storage, the reservation is released and neither produces power

#### Scenario: One authorised log
- **WHEN** one eligible log reaches the fuel rack during a shortage
- **THEN** the rack visibly receives it, the generator can spend its energy once and no replacement is requested without another order

### Requirement: Dedicated automation
Unattended production SHALL require a separate larger factory with physical input and output logistics.

#### Scenario: A full factory
- **WHEN** a powered factory with delivered inputs and no operator fills its output storage
- **THEN** production waits for collection and resumes when space is available without hiring an operator

#### Scenario: Tight site
- **WHEN** a motorised workshop fits but the factory footprint does not
- **THEN** the placement preview rejects the factory and the workshop cannot bypass staffing by upgrading in place

### Requirement: Reversible local wind trial
During the trial the village SHALL be able to borrow a single visible wind assembly for a completed inland sawmill without spending goods.

#### Scenario: Losing wind during a cut
- **WHEN** a staffed trial mill loses wind during a batch
- **THEN** the treadle continues the remaining work without another log, another operator or a yield change

#### Scenario: Return and reuse
- **WHEN** the assembly is in use
- **THEN** a second installation and a waterwheel installation are unavailable, and returning the kit makes it available at another eligible mill

#### Scenario: Recovery
- **WHEN** the player reloads a same-build checkpoint
- **THEN** the installation and wind phase are restored and duplicate or ineligible installations are rejected
