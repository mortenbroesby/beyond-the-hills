## ADDED Requirements

### Requirement: Readable village time
Both map roles SHALL show current day, phase, time and a visual indication of progress on phone and wide screens. The display and light SHALL follow the simulation across pause, speed changes, indoor visits and recovery.

#### Scenario: Check the day
- **WHEN** a player checks the clock in either role
- **THEN** day progress and night are recognizable and tapping the clock still opens the daily report

#### Scenario: Light changes
- **WHEN** a day passes
- **THEN** dawn warms to daylight, sunset gives way to cool moonlight with lit windows and the next dawn arrives continuously without changing schedules or exposing unknown terrain

### Requirement: Panoramic field clock
The open meadow and trail SHALL show a legible miniature fjord with smoothly changing daylight without shifting controls.

#### Scenario: Watching the sky
- **WHEN** time advances between printed marks and through dawn, dusk or midnight
- **THEN** the painted scene remains registered while the sky and celestial light change continuously with simulation time
- **AND** pausing stops the movement without obscuring the date or changing the clock target

#### Scenario: Checking time after dark
- **WHEN** the moon is visible in the field panorama or the compact dial
- **THEN** the sky surrounding it has no diagonal rows of bright dots
