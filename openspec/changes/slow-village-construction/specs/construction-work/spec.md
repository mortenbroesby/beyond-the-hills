## MODIFIED Requirements

### Requirement: Preserve construction transitions
Local building work SHALL use four labour units for a turf cottage, five for a family cottage, four for the sawmill, one for the founding hall and two per plank for other sites while preserving material and training rules independently of workshop production.

#### Scenario: Delivery before the last material
- **WHEN** a carrier arrives with a load and a material is still missing
- **THEN** the site keeps that load and the carrier returns without starting work

#### Scenario: Resume with a tool
- **WHEN** a builder reaches a staged site with partial progress
- **THEN** full duration reflects cost, hammer, training and settlement benefits and remaining time is rounded with a minimum of one tick

#### Scenario: Complete with a crew
- **WHEN** a worker finishes the site
- **THEN** only processing builders on that site gain practice, travelling crew return with their cargo and unrelated assignments stay intact

#### Scenario: Spending labour on a small house
- **WHEN** an untrained worker uses a borrowed hammer at a supplied turf cottage without bonuses
- **THEN** the work takes 480 ticks and a second equally equipped builder working alongside halves the time without a second bill

#### Scenario: Resume a slower build
- **WHEN** an unfinished house with a bare-handed worker is saved and restored
- **THEN** its full trial duration and earned progress survive and a duration beyond its bare-handed maximum is rejected

#### Scenario: An opening project under the planner
- **WHEN** the planner orders early shelter or supply buildings before the first homes are ready
- **THEN** it can request helpers within existing staffing limits, leaving player orders and subsequent crew edits intact

#### Scenario: An opening hall takes the first order
- **WHEN** a camp needs a hall before workshops
- **THEN** the planner keeps the first review and can review the first workshop sooner after the hall order, returning to normal intervals after the opening
