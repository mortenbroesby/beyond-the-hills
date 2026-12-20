## ADDED Requirements

### Requirement: Repeatable profiling
Dedicated builds SHALL exercise the same settlement and isolate their saves.

#### Scenario: Player run
- **WHEN** a profiling build starts
- **THEN** it measures five idle minutes, crosses 24-cell landscape boundaries, saves with private keys and restarts the settlement ten times
- **AND** ordinary builds retain normal startup and save behavior

### Requirement: Auditable results
Reports SHALL distinguish measured samples from unavailable data.

#### Scenario: Compare players
- **WHEN** both logs complete
- **THEN** report sample counts, p95 and worst frame, simulation and save times, allocation availability, memory after restarts, platform limitations and ranked investigations

#### Scenario: Interrupted run
- **WHEN** an input is missing a phase or the end marker
- **THEN** analysis fails instead of publishing a partial baseline

#### Scenario: Initialize a world
- **WHEN** a development or ordinary player enters a valley
- **THEN** the world creates material properties during initialization and loads its figures without a constructor exception

#### Scenario: Investigate crossing and allocation costs
- **WHEN** the current settlement crosses a boundary and draws the map
- **THEN** report discovery time separately from mesh work and compare native whole-frame allocations in control, HUD-only, advance-only and save conditions without treating unavailable counters as zero

#### Scenario: Profile input isolation
- **WHEN** a pointer or keyboard event reaches a profiling build
- **THEN** the HUD remains visible without accepting gameplay or preference changes

#### Scenario: Compile ordinary player
- **WHEN** profiling is disabled
- **THEN** the game loop, HUD and landscape have no timing calls or sample state in the compiled player

#### Scenario: Browser reports export errors
- **WHEN** a profiling page logs a console error
- **THEN** the browser driver rejects the run even if player messages would otherwise complete
