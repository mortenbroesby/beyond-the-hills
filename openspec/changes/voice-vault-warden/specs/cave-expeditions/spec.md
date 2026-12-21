## ADDED Requirements

### Requirement: Audible, coloured vault warden
The boss SHALL have distinct voice and impact feedback under the Nature sounds preference and a coloured hide.
#### Scenario: Challenge
- **WHEN** the warden awakens, hits the ground, swings the club or takes damage with sound enabled
- **THEN** each event has a distinct sound and both existing warning calls remain audible
#### Scenario: Quiet play
- **WHEN** Nature sounds are disabled or play is paused
- **THEN** boss sounds stop and the moss-coloured boss and visual warnings remain readable
#### Scenario: Return
- **WHEN** an in-progress fight restores
- **THEN** the awakening sound does not repeat
