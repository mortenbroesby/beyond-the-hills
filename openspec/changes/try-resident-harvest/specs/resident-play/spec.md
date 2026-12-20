## ADDED Requirements

### Requirement: Direct first harvest
The personal map SHALL support a first harvest with hints off and the portrait menu closed.

#### Scenario: Find and select
- **WHEN** a resident selects a known patch or crop
- **THEN** the map identifies the target without collecting or spending anything

#### Scenario: Grow and deliver
- **WHEN** the player confirms gathering, previews soil, confirms planting and selects mature grain
- **THEN** the resident works on arrival and the player can choose Pack or To hall before reaping

#### Scenario: Change direction
- **WHEN** the player steers away during a planting approach
- **THEN** the approach ends without using a seed

#### Scenario: Ordinary walking
- **WHEN** the player walks, pans, pinches or releases the stick
- **THEN** that gesture alone cannot order work or spend goods
