## ADDED Requirements

### Requirement: Managed tree lifecycle
A managed fir SHALL show four distinct shapes and respond to successful felling.

#### Scenario: Growing
- **WHEN** a managed fir reaches 0, 15, 30 and 45 seconds
- **THEN** the four rooted forms appear in order and only the mature form can be felled

#### Scenario: Final cut
- **WHEN** a resident or woodcutter finishes cutting
- **THEN** the trunk tips once at its base and clears without changing the log or seed count

#### Scenario: Interrupted or paused
- **WHEN** a worker stops before completion or the game pauses
- **THEN** a standing tree stays rooted and a fall already in motion holds its pose

#### Scenario: Reduced motion
- **WHEN** reduced motion is enabled
- **THEN** retain all four growth shapes and suppress falling and chips
