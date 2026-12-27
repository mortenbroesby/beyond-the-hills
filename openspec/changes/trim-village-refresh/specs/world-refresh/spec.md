## ADDED Requirements

### Requirement: Attributed refresh samples
The profiling build SHALL distinguish resident, building, garden and remaining CPU refresh work.
#### Scenario: Populated player
- **WHEN** Building rush is profiled on Mac and Web
- **THEN** each phase records one sample per group per measured frame alongside frame, save and memory results

### Requirement: Equivalent world updates
The player SHALL avoid redundant visual work while retaining visible state changes.
#### Scenario: Activity and visibility
- **WHEN** residents move and work, the camera changes or the settlement is restored
- **THEN** visible figures, goods, crops and structures reflect current state without stale or missing updates
