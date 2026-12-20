## ADDED Requirements

### Requirement: Optional role lessons
The player SHALL choose free play or a role tutorial without losing normal controls.

#### Scenario: Ignore the introduction
- **WHEN** a resident starts with default settings
- **THEN** walking, direct harvesting and fishing are available without completing or declining a prompt

#### Scenario: Manage the village
- **WHEN** the player opts into a village tutorial
- **THEN** the lessons explain village work and reflect the starting camp or hall without ordering construction

#### Scenario: Leave and return
- **WHEN** the player skips pages, dismisses a lesson and restores the same game
- **THEN** the lesson stays dismissed, active work is preserved and tutorials are available again on request
