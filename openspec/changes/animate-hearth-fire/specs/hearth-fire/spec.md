## ADDED Requirements

### Requirement: Fire signals usable heat
The world SHALL show a warm, animated fire only at completed stops and during hot workshop activity.

#### Scenario: Light and look around
- **WHEN** Runa completes a cooking stop or home
- **THEN** curved flames rise from a bright bed inside the ring with intermittent fading sparks from every bearing
- **AND** unfinished or removed stops show no flame or glow

#### Scenario: Work changes
- **WHEN** bakery, kiln or smith work becomes hot or cold
- **THEN** the fire in the opening follows the existing activity signal

#### Scenario: Still frame
- **WHEN** the world pauses or reduced motion is enabled
- **THEN** fire remains readable without advancing flame or spark animation

#### Scenario: Cook over embers
- **WHEN** a cooking stop or shelter is lit
- **THEN** distinct red and amber coals remain visible around low, gently moving flames with sparse drifting sparks
- **AND** the surrounding stone ring remains clear at normal play scale
