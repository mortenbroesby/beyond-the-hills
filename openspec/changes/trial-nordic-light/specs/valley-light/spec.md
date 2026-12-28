## ADDED Requirements
### Requirement: Optional rendering passes
Settings SHALL allow players to compare individual lighting passes with the original view, preserving controls, saves and clock.
#### Scenario: First launch
- **WHEN** no lighting preference exists
- **THEN** Ambient shadows, Sun and clouds, Lamplight and bloom and Surfaces and focus start enabled
- **AND** these are the only four switches and All effects restores exactly them

#### Scenario: Saved choices
- **WHEN** a player returns with a saved subset or Original
- **THEN** the retained selections are respected and no retired pass renders

#### Scenario: Compare a paused village
- **WHEN** the player switches between original and enhanced lighting
- **THEN** the same village at the same time and camera shows the selected passes without changing the simulation
### Requirement: Daylight and depth
Outdoor lighting SHALL show contact shade, bounced colour, directional sunlight and shadows, drifting cloud shade, and legible silhouettes without added mist or light shafts.
#### Scenario: Follow the sun
- **WHEN** the player compares sunrise, midday and sunset
- **THEN** the sun changes bearing and shadow length, low light warms the highlights, and the discovery edge remains intact
### Requirement: Night and weather
The game SHALL keep local light, bloom, reflections and winter aurora. Rain and snow remain ordinary weather without bonus weather particles, wet tracks or visible breath.
#### Scenario: Loss of supply
- **WHEN** a powered district goes dark
- **THEN** the affected lamp pools and halos fade or disappear
#### Scenario: Reduced motion
- **WHEN** reduced motion is enabled
- **THEN** drifting effects stop while time and seasonal colours remain readable
### Requirement: Surface and camera response
Lighting SHALL distinguish water, foliage, timber, metal, stone, snow and windows, retain legible residents and support subtle distant focus and cave adaptation.
#### Scenario: Change views
- **WHEN** a player zooms out or enters a cave
- **THEN** focus or exposure changes spare controls and outdoor weather remains outside

### Requirement: Readable light at village scale
The retained lighting groups SHALL distinguish contact, low sun and pools of warm light at normal play zoom without changing the controls or simulation.

#### Scenario: Ground contact
- **WHEN** Ambient shadows is enabled
- **THEN** foundations, trunks, rocks and feet meet the ground with visible contact shade that stays attached through camera rotation

#### Scenario: Golden hour
- **WHEN** the sun is low in clear weather
- **THEN** the lit surfaces warm against cooler shade and cast shadows extend away from the sun, with a gentler effect under cloud cover

#### Scenario: Night spill
- **WHEN** Lamplight and bloom is enabled after dusk
- **THEN** lit doorways cast warm light toward their gates, active hearths and lanterns light nearby ground, and unpowered district lamps lose their spill

#### Scenario: Light falls on different surfaces
- **WHEN** a lit pole stands on grass or near a path at night
- **THEN** the surface texture remains visible through the light without a second orange disc painted over it
