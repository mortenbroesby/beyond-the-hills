## ADDED Requirements

### Requirement: Budget a cottage before ordering
Village SHALL show the proposed housing balance and food needed for two suppers at supported occupancy before confirming a cottage.

#### Scenario: Room to grow
- **WHEN** a cottage is proposed alongside active and paused orders
- **THEN** include active housing and bunk deliveries once, show the balance after housing current neighbours and cap new arrivals at population capacity

#### Scenario: No vacant space
- **WHEN** the proposal still leaves residents without beds
- **THEN** show the bed shortfall and budget food for every current resident

#### Scenario: Tonight first
- **WHEN** the player compares plots before or after supper
- **THEN** reserve tonight once, show the extra loaves needed at full occupancy and leave stock, commitments and settlement policy untouched

#### Scenario: Confirm
- **WHEN** the player rotates, inspects costs, returns or confirms
- **THEN** retain site and winter advice, place only on confirmation and count the new beds as planned until completion
