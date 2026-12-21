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

### Requirement: A daylight wake time
Confirmed cottage sleep SHALL advance the live village to the next 07:00 or local sunrise, whichever is later, and show that time before confirmation.

#### Scenario: Through the night
- **WHEN** Runa sleeps in the evening or after midnight before the 03:00 rollover
- **THEN** village work continues through rollover to the coming morning, no earlier than 07:00

#### Scenario: Early morning
- **WHEN** Runa sleeps after rollover but before today's wake time
- **THEN** she wakes this morning without skipping another day
