## ADDED Requirements

### Requirement: One cut length through the saw
A mill SHALL keep the cut length from the input deck to the finished boards without changing production.

#### Scenario: Staffed cut
- **WHEN** a porter delivers a log and a worker advances it into the saw
- **THEN** the incoming timber and split section meet at the blade and their combined length equals the delivered piece
- **AND** the split section creates no inventory

#### Scenario: Output
- **WHEN** the mill produces boards
- **THEN** only awarded boards reach the deck and their length matches both the log and carried planks

#### Scenario: Powered and quiet work
- **WHEN** power stops or a powered stroke is restored
- **THEN** the gripper and timber follow the saved feed position
- **AND** reduced motion presents stationary stock without extra timber

#### Scenario: Supported deck crossing
- **WHEN** a single piece transfers between either deck and the roller bed
- **THEN** the deck supports it at roller height and the side guard leaves the path clear

#### Scenario: The operator takes the first board
- **WHEN** a staffed batch gives a plank directly to the worker at the lever
- **THEN** the worker stays facing the bed until the first board reaches both hands
- **AND** the deck receives only the remaining stock
