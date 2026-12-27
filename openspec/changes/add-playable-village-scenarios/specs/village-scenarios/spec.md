## ADDED Requirements

### Requirement: Playable scenarios
Title Settings SHALL offer three reproducible temporary settlements.

#### Scenario: Established
- **WHEN** a player opens the small settlement
- **THEN** occupied homes, working suppliers and a mayor are already in place

#### Scenario: Building under load
- **WHEN** a player opens the maximum scenario
- **THEN** 32 residents have homes and workers advance several building orders using supplies

#### Scenario: Power in use
- **WHEN** a player opens the electric settlement
- **THEN** a live grid powers production that advances in ordinary play
- **AND** the player can inspect and change the network

### Requirement: Isolated checkpoints
Scenarios SHALL leave ordinary and separate stress saves intact.

#### Scenario: Retry and exit
- **WHEN** a player checkpoints, retries and exits any scenario
- **THEN** the trial can resume in the same build and the original title save remains available
