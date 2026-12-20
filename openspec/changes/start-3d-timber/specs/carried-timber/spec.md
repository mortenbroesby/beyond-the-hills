## ADDED Requirements

### Requirement: Timber in transit

The world SHALL show a solid round log or rectangular plank according to live cargo and keep its geometry across zoom changes.

#### Scenario: Live delivery

- **WHEN** a resident carries timber
- **THEN** the matching solid follows the resident and the painted bundle is hidden

#### Scenario: Handoff

- **WHEN** timber is unloaded or exchanged for other goods
- **THEN** the timber disappears and only the current cargo can be seen

#### Scenario: Recovery

- **WHEN** a same-build delivery is restored
- **THEN** the displayed load matches the restored worker without additional inventory

#### Scenario: Wall crossing

- **WHEN** a resident passes a painted building corner carrying timber
- **THEN** the wall depth adjustment SHALL accommodate the full load on the same side as the resident
