## ADDED Requirements

### Requirement: Bounded checkpoint scratch space
The checkpoint codec SHALL limit reads to the declared, validated length and prevent any reuse of scratch space from changing the published data or restored town.

#### Scenario: Write a small settlement after a large one
- **WHEN** a large and then smaller valid snapshot are encoded and restored
- **THEN** the smaller town matches its own save without trailing bytes and remains independent of the live town

#### Scenario: Interrupted or corrupt checkpoint
- **WHEN** the payload is oversized, truncated, from another build or invalid after decompression
- **THEN** it cannot displace the valid same-build backup and staging memory is released

#### Scenario: Slow browser frame during a restart trial
- **WHEN** the Unity checkpoint trial reports success before its frame has returned to the browser
- **THEN** the browser runner starts its persistence delay after that frame and still requires the next launch to restore the expected data
