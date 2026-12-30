## ADDED Requirements

### Requirement: Working plots surround the granary
A completed farm SHALL have a worn earth surround while players retain control of field shape and paths.

#### Scenario: A farm between plots
- **WHEN** a player places paths and plants around a granary
- **THEN** the worn surround meets the paths without adding road edges, consuming tiles or imposing dividers
- **AND** the tread disappears on removal without erasing player paths

#### Scenario: Recognisable growing crops
- **WHEN** a player views planted ground at working zoom
- **THEN** growth, ripening grain and root crops are distinct with varied plants and continuous soil inside cultivated plots
- **AND** free planting remains independent

#### Scenario: Harvest and sow again
- **WHEN** a farmer cuts grain and the game is saved and restored
- **THEN** stubble identifies harvested ground until sowing
- **AND** planting and harvest totals remain unchanged

#### Scenario: Breeze over the planted rows
- **WHEN** living crops are viewed outdoors with motion enabled
- **THEN** a travelling breeze bends raised tips and the same motion follows their shadows while bulbs and soil stay planted
- **AND** reduced motion stops the breeze and cut straw and carried loads stay independent
