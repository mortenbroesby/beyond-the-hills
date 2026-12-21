## ADDED Requirements

### Requirement: Keep a household at home
The village SHALL keep residents in their own cottage while it stands.

#### Scenario: Losing a home
- **WHEN** a cottage is removed or a resident leaves
- **THEN** other occupants stay put and unplaced villagers fill spare beds in roster order

#### Scenario: Restore households
- **WHEN** a checkpoint is loaded
- **THEN** valid assignments survive and duplicate, unknown, ineligible or excess claims fail validation

### Requirement: Rest with a housemate
Free housemates SHALL be able to visit their furnished home together.

#### Scenario: Afternoon break
- **WHEN** an outing selects a furnished home and the other occupant is free with time for the trip and two workers to spare
- **THEN** both walk home and rest without spending food

#### Scenario: Short staffed
- **WHEN** the companion would leave fewer than two free workers
- **THEN** only the original guest goes
