## ADDED Requirements

### Requirement: Load project layers
The Editor SHALL load TagManager without a parsing error and preserve existing layer assignments.

#### Scenario: Open project
- **WHEN** Unity starts on the tracked project
- **THEN** no TagManager parser failure appears and the 32 slots retain Default at 0, TransparentFX at 1, Ignore Raycast at 2, Water at 4 and UI at 5 with all others empty
- **AND** the default sorting layer retains ID zero and the first rendering layer remains Default
