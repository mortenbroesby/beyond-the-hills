## ADDED Requirements

### Requirement: Player-selected outdoor pace
The player SHALL choose Runa’s direct outdoor pace without changing world time.

#### Scenario: Choose a pace
- **WHEN** a player first holds the outdoor stick fully out
- **THEN** Runa walks until two clean boot taps within 350 ms toggle running
- **AND** release stops her without forgetting the selection and another pair restores walking

#### Scenario: Keep control
- **WHEN** the player drags, cancels or taps once
- **THEN** the selected pace stays unchanged and a tap never issues a movement order

#### Scenario: Cross the meadow
- **WHEN** directly steering at full throw at normal speed on clear ground
- **THEN** Runa walks about 1.85 or runs about 3.67 tiles per second with footfalls following travel
- **AND** keyboard steering offers both paces without accelerating village work
