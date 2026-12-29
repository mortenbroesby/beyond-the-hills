## ADDED Requirements

### Requirement: Prepare for slower winter growth
Automatic villagers SHALL use the upcoming winter suppers to adjust the existing food work priority under both planners.

#### Scenario: Approaching winter
- **WHEN** exactly two suppers are covered and the next three suppers include winter before spring
- **THEN** a free villager may prepare the missing third supper ahead of routine extraction
- **AND** existing firewood relief, explicit orders and delivery constraints still apply

#### Scenario: Spring approaches
- **WHEN** fewer than three suppers remain before spring or the next three are all outside winter
- **THEN** the extra third-meal priority ends while the normal two-meal protection continues
- **AND** the boundary follows supper time on both calendars
