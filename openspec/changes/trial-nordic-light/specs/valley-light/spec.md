## ADDED Requirements
### Requirement: Optional rendering passes
Settings SHALL allow players to compare individual lighting passes with the original view, preserving controls, saves and clock.
#### Scenario: Compare a paused village
- **WHEN** the player switches between original and enhanced lighting
- **THEN** the same village at the same time and camera shows the selected passes without changing the simulation
### Requirement: Daylight and depth
Outdoor lighting SHALL show contact shade, bounced colour, directional sunlight and shadows, drifting cloud shade, atmospheric depth, low mist and directional shafts.
#### Scenario: Follow the sun
- **WHEN** the player compares sunrise, midday and sunset
- **THEN** the sun changes bearing and shadow length, low light warms the highlights, and haze respects exploration
### Requirement: Night and weather
The trial SHALL show local light, bloom, reflections, winter aurora and weather detail including lingering wet ground, seasonal motes, wind and breath.
#### Scenario: Loss of supply
- **WHEN** a powered district goes dark
- **THEN** the affected lamp pools and halos fade or disappear
#### Scenario: Reduced motion
- **WHEN** reduced motion is enabled
- **THEN** drifting effects stop while time and seasonal colours remain readable
### Requirement: Surface and camera response
The trial SHALL distinguish water, foliage, timber, metal, stone, snow and windows, retain legible residents and support subtle distant focus and cave adaptation.
#### Scenario: Change views
- **WHEN** a player zooms out or enters a cave
- **THEN** focus or exposure changes spare controls and outdoor weather remains outside
