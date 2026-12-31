## ADDED Requirements

### Requirement: Deliberate valley pace
The game SHALL advance the whole valley at two sevenths of a valley second per real second at 1×.

#### Scenario: An ordinary working day
- **WHEN** a player watches villagers travel, build and work for 175 seconds at 1×
- **THEN** the valley advances 1000 ticks and a full day takes 840 seconds
- **AND** pause stops activity and fast-forward multiplies the same base rate
- **AND** construction and transport retain their labour and route requirements unless independently rebalanced

#### Scenario: Settlers approach
- **WHEN** Runa calls the cart to an open site
- **THEN** it rolls in over 10.5 seconds, eases to a halt and unloads for 3.5 seconds before the planning choice
- **AND** ordinary villagers cross ground more slowly with bounded stride frequency

#### Scenario: Reading a forecast
- **WHEN** the player reads a normal-speed timer
- **THEN** it uses 175 real milliseconds per tick, rounding remaining whole seconds up

#### Scenario: Repeating a fixed tick measurement
- **WHEN** a fixed-step capture or opening check requests one tick per frame
- **THEN** it uses the real duration of one tick at 1× and still observes the original work milestones
