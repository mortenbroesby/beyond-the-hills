# web-opening Specification

## Purpose
Keep the startup download estimate consistent between pull request reports and WebGL packaging.

## Requirements

### Requirement: Web startup allowance

The trusted Web export and PR report SHALL use an 80,000,000-byte allowance for the existing compressed startup estimate.

#### Scenario: An otherwise valid export fits

- **WHEN** startup measures 56,043,962 or exactly 80,000,000 bytes
- **THEN** the size check permits packaging

#### Scenario: The estimate exceeds the ceiling

- **WHEN** startup measures 80,000,001 bytes
- **THEN** packaging fails before publication with the size and limit
