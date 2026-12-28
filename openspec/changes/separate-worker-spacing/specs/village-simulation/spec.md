## ADDED Requirements

### Requirement: Preserve resident movement in distinct simulation phases

Worker movement SHALL retain the existing order and exact foot positions while sharing current wall geometry within a spacing pass.

#### Scenario: Crowded lanes
- **WHEN** a resident passes a waiting neighbour or joins a crew
- **THEN** movement and foot corrections match the original ordered simulation on every tick

#### Scenario: Same number of walls after a change
- **WHEN** a solid moves or is replaced before the next spacing pass
- **THEN** residents keep clear of the current walls without stale geometry
