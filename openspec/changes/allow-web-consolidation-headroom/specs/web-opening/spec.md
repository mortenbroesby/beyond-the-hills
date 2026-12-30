## MODIFIED Requirements

### Requirement: Web startup allowance

The trusted Web export and PR report SHALL use a temporary 200,000,000-byte allowance for the existing compressed startup estimate.

#### Scenario: An otherwise valid export fits

- **WHEN** startup measures 80,901,202 or exactly 200,000,000 bytes
- **THEN** the size check permits packaging

#### Scenario: The estimate exceeds the ceiling

- **WHEN** startup measures 200,000,001 bytes
- **THEN** packaging fails before publication with the size and limit
