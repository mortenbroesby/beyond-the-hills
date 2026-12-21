## ADDED Requirements

### Requirement: Village first in daylight
Every new game SHALL open in Village at 09:00 on Spring 1 independently of construction responsibility.

#### Scenario: Either construction choice
- **WHEN** a player starts with manual construction or an appointed mayor
- **THEN** Village controls and the camp are visible in daylight, the chosen planning policy is active and Runa is available to guide

#### Scenario: Continue playing
- **WHEN** the player switches to Runa and restores a later checkpoint
- **THEN** the saved role, time and construction responsibility resume

#### Scenario: Morning label
- **WHEN** the clock shows 09:00 in daylight
- **THEN** the phase reads Morning until 11:00, with no schedule change
