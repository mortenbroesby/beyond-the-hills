## ADDED Requirements

### Requirement: Give the player time to explore
The game SHALL run walking and the economy together at five sixths of their previous rate.

#### Scenario: An unattended start
- **WHEN** a new Normal or Hard player leaves relaxed planning on
- **THEN** the camp waits for a full planning interval (42 seconds at 1×) before ordering the hall and later expands without intervention

#### Scenario: Manual intervention
- **WHEN** the player orders the hall early or pauses the steward
- **THEN** the manual order starts immediately or the countdown holds until resumed, including across saves

#### Scenario: Space around buildings
- **WHEN** the steward looks for any building site
- **THEN** the steward prefers room around nearby buildings but can still choose an adjacent legal yard, and manual placement is unchanged

#### Scenario: An open meadow
- **WHEN** a player looks around a starting settlement
- **THEN** the scenic forest starts farther out, with the three working firs still available and distant stands preserved
