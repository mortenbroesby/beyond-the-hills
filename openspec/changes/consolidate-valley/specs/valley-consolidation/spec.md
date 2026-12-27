## ADDED Requirements

### Requirement: Representative simulation
Village Lab SHALL exercise the public village and personal starts and distinguish them from historical experiments.
#### Scenario: Replay a start
- **WHEN** a supported River Meadow start and activity are repeated with the same seed
- **THEN** the roster, role, daily records and checkpoint digests agree and absent village meals are not counted as successes

### Requirement: Independent village
A delegated village SHALL pursue real food when Runa cannot assist.
#### Scenario: Busy Runa
- **WHEN** Runa remains occupied without providing food on a fresh ready village
- **THEN** villagers reduce missed meals through real work while respecting personal supplies, player orders and manual control

### Requirement: Independent decisions
Simulation policies SHALL be testable without a live Town or Unity.
#### Scenario: Compare a refactor
- **WHEN** identical commands run before and after policy extraction
- **THEN** the state, timing and outcome order match

### Requirement: Separate proof builds
Ordinary builds SHALL exclude the scripted player test drivers.
#### Scenario: Select a build
- **WHEN** a proof build runs a named scenario and a normal build starts
- **THEN** the proof records its result and the normal build follows ordinary startup without the scenario runner

### Requirement: Shared screen behaviour
Related Toolkit screens SHALL reuse navigation and controls without changing the player's action.
#### Scenario: Return
- **WHEN** the player opens a child view and returns on a phone or desktop
- **THEN** the intended parent and controls return without triggering a world action

### Requirement: Populated player evidence
Profiling SHALL exercise populated settlements on packaged Mac and Web.
#### Scenario: Compare players
- **WHEN** matching workloads complete
- **THEN** report frame timings, memory measurements, save behaviour and measurement limitations per platform
