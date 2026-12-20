## ADDED Requirements
### Requirement: Physical timber
A completed woodcutter SHALL show one log for each delivered log up to 18.
#### Scenario: First arrival
- **WHEN** a cutter carries the first log home
- **THEN** the shed and yard remain empty until deposit and one log settles onto the rack
#### Scenario: Collection
- **WHEN** a carrier picks up a stored log
- **THEN** the visible count falls by one and the carrier has the log
#### Scenario: Full or restored rack
- **WHEN** the rack has 18 logs or is restored from a checkpoint
- **THEN** the rendered count matches stock, full racks stop cutting and overflows are rejected

### Requirement: Timber deliveries
Workers SHALL supply the hall from racks and residents SHALL be able to transfer logs explicitly.
#### Scenario: Delivery
- **WHEN** a resident takes a stored log and delivers it at a mill or warehouse gate with space
- **THEN** one log moves to mill input or shared stock with no duplicated seed
#### Scenario: Invalid transfer
- **WHEN** the resident is away or the destination lacks capacity
- **THEN** no timber changes hands
