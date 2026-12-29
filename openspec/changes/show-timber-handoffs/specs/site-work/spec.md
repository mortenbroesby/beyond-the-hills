## ADDED Requirements

### Requirement: Follow timber into the frame
A player SHALL see a log being cut and staged boards being used in active construction, without any change to the material bill.

#### Scenario: Watch the blade
- **WHEN** a staffed sawmill progresses through a log
- **THEN** bark advances into the blade, cut wood emerges on the output side and only completed planks count as stock

#### Scenario: Receive and use timber
- **WHEN** a carrier delivers a board and builders advance the frame
- **THEN** the board settles onto the site stack and boards leave that stack individually as the structure grows
- **AND** no new supply is created by the animation

#### Scenario: Stop or restore work
- **WHEN** progress pauses, a checkpoint loads or motion is reduced
- **THEN** the displayed material agrees with actual stock and construction progress without replaying a previous delivery
