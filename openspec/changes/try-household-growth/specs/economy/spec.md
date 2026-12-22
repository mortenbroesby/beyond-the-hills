## ADDED Requirements

### Requirement: Try an automatic household arrival

The web player SHALL offer an isolated trial through the family link.

#### Scenario: Compare two dawns

- **WHEN** a player enters the prepared family valley and resumes from the forecast
- **THEN** a child joins automatically at dawn with a bed and food, the adult guest waits and worker count stays fixed
- **AND** stopping growth or losing a prerequisite prevents the birth

#### Scenario: Protect progress

- **WHEN** the player checkpoints, restores and exits the trial
- **THEN** trial state stays in memory and the regular and crowd saves remain unchanged
- **AND** the regular title remains available without entering the trial
