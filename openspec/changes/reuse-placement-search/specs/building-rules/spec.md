## ADDED Requirements

### Requirement: Preserve all access when checking a yard

A placement SHALL preserve access from the anchor to every required destination under the proposed terrain.

#### Scenario: Another gate is blocked
- **WHEN** the proposed entrance can reach the anchor but a later required gate is enclosed
- **THEN** placement fails with blocked access

#### Scenario: Reconsider a changed proposal
- **WHEN** a yard rotates or switches between a cut and a foundation
- **THEN** only the new obstacles and heights determine the result
