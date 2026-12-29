## ADDED Requirements

### Requirement: Hand-carried timber follows the worker
Single logs and building planks SHALL have a supported handoff at their real inventory transitions.

#### Scenario: Take a log
- **WHEN** a hauler approaches a stocked woodcutter and takes one log
- **THEN** the worker reaches for the timber before raising it in both hands and only the remaining stock stays in the rack

#### Scenario: Put timber down
- **WHEN** a worker delivers one log to a sawmill or a board to construction
- **THEN** the worker lowers the load onto the receiving surface and releases it before leaving or using tools
- **AND** one delivery appears once without delaying the job

#### Scenario: Interrupt the motion
- **WHEN** the worker is interrupted, the scene is restored or reduced motion is enabled
- **THEN** the visible timber matches current custody and no abandoned handoff continues

#### Scenario: Room for one
- **WHEN** handcarts are known and the mill has only one unreserved slot for the approaching hauler
- **THEN** the worker reaches for one log even if the source holds several
