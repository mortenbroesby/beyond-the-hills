## ADDED Requirements

### Requirement: Independent simulation
The simulation SHALL compile without Unity engine references and retain the same checkpoint behaviour.

#### Scenario: Compile and restore
- **WHEN** the headless suite and Unity compile the simulation and the packaged proof saves during work
- **THEN** the same build restores progress, another build is rejected and presentation can interpolate movement without serialized animation samples

### Requirement: Shared geography with local changes
Settlements SHALL share only immutable geography for a given preset.

#### Scenario: Independent neighbours
- **WHEN** two settlements use the same preset but only one has a bridge, discovery or paving
- **THEN** their heights and shoreline agree while crossings, known ground and roads remain independent

### Requirement: Predictable steward decisions
Planning SHALL return the same project, location, readiness and explanation without consuming stock or advancing time.

#### Scenario: Preview and commit
- **WHEN** the player previews repeatedly, pauses, changes pace or restores during construction
- **THEN** the next order and subsequent settlement state match the original simulation at the same tick

### Requirement: Shared stock and timber protection
Stock queries SHALL account for current deliveries, recoveries and warehouse capacity and preserve one plank per unsecured timber supplier.

#### Scenario: Protect a supplier
- **WHEN** stock is scarce and a supplier is secured, interrupted or released
- **THEN** the supplier can use its own reserved plank and discretionary spending reflects the remaining protection immediately

#### Scenario: Capacity and custody
- **WHEN** goods move between a site, a recovery and a carrier or a warehouse closes
- **THEN** the counts reflect each current location and overflow remains spendable

### Requirement: Construction notices
Simulation advancement SHALL report construction transitions exactly for the current call without changing the existing player messages.

#### Scenario: Multiple steps in one frame
- **WHEN** a steward orders and finishes a hall, commissions sites or workers finish a bridge during an advance
- **THEN** the result records the corresponding transitions and identifies the first commissioned site
- **AND** the UI prefers hall completion to the founding order if both occurred

#### Scenario: No stale announcements
- **WHEN** the player pauses, advances less than a tick, restores after completion or starts with a finished hall
- **THEN** no previous order or completion is announced again
