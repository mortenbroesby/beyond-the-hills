## ADDED Requirements

### Requirement: Camera scale never selects a role
Zooming SHALL preserve the active role and controls at every supported scale.

#### Scenario: Resident or hero at maximum zoom out
- **WHEN** a player zooms out during personal play and resumes stick or keyboard movement or taps a destination
- **THEN** the same character responds at that scale and the personal controls including Village stay available

#### Scenario: Explicit return to Village
- **WHEN** the player chooses Village and zooms in beside a resident
- **THEN** Village controls remain until an explicit personal action and the existing hero handoff is respected

#### Scenario: Ongoing work
- **WHEN** the player zooms while travelling, gathering, fishing or choosing a garden square
- **THEN** the job, preview, pause and speed persist without issuing another order

### Requirement: Switching roles keeps the camera scale
The role control SHALL preserve the chosen zoom in both directions.

#### Scenario: Plan from a close view
- **WHEN** the player chooses Village while close to Runa
- **THEN** the camera keeps its centre and scale and the next small zoom gesture changes scale smoothly

#### Scenario: Find Runa after panning
- **WHEN** the player pans away in Village and chooses Runa
- **THEN** the camera moves to Runa at the current scale with the usual headroom
