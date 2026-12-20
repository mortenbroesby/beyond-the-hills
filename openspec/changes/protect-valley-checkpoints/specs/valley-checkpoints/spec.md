## ADDED Requirements

### Requirement: Safe checkpoint rotation
The game SHALL keep a readable same-build checkpoint through an interrupted or rejected replacement.

#### Scenario: Write fails
- **WHEN** a candidate fails validation, exceeds storage capacity or stops before publication
- **THEN** the committed settlement remains recoverable and a rejected candidate is never reported as saved

#### Scenario: Damaged slot or marker
- **WHEN** either slot is unreadable or the head is missing or out of range
- **THEN** load inspects only the two real slots and can recover a valid settlement

#### Scenario: Build isolation
- **WHEN** a checkpoint belongs to a different build
- **THEN** it cannot be resumed

### Requirement: Capacity and restart evidence
Packaged checks SHALL use isolated local preferences and the ordinary checkpoint code.

#### Scenario: Return after closing the browser
- **WHEN** two developed saves are published and the browser restarts on the same origin
- **THEN** the latest state restores with its inventory, buildings and roads, the earlier state survives damage to the latest slot and the pair size is recorded

#### Scenario: Check ordinary save latency
- **WHEN** the current packaged Mac and Web profiles complete the standard workload
- **THEN** the report requires the same current opening on both platforms and 20 successful timed saves per run
