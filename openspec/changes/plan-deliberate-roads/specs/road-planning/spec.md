## ADDED Requirements

### Requirement: Explicit road network

Roads SHALL consist of deliberate cardinal connections with at most one simple paved route between any two points.

#### Scenario: Overlap or obstruction

- **WHEN** a player proposes a point, retraces any paved segment in either direction or crosses protected land
- **THEN** the proposal is rejected without changing traffic, road links or revisions, including valid portions of a failed extension

#### Scenario: Junctions and nearby tracks

- **WHEN** new edges meet an existing end, branch or cross at a point without closing a loop
- **THEN** the connections are accepted and persist after same-build restoration
- **WHEN** workers walk between adjacent parallel roads or across a diagonal trail
- **THEN** the gap is neither paved nor accelerated solely because its endpoints are paved

### Requirement: Informed commitment

Village road planning SHALL show the route, trip benefit and a separate confirmation.

#### Scenario: Preview and revise

- **WHEN** the player selects two endpoints
- **THEN** display the route and length, show the current and proposed trip time for valid plans or explain the blockage, and allow the other elbow where applicable
- **WHEN** the player cancels, changes the end or switches tools
- **THEN** no road is laid and any superseded preview is removed

#### Scenario: Working shortcut

- **WHEN** the player confirms a valid road
- **THEN** the committed trip matches its preview and visible paving follows only constructed edges
- **WHEN** comparing the same plank delivery across a clear corridor with and without that road
- **THEN** the paved delivery arrives earlier while an unpaved delivery still succeeds

#### Scenario: Touch and mouse

- **WHEN** planning from the village on phone or desktop
- **THEN** projection follows the active camera and the controls leave the route adjustable without an accidental order

#### Scenario: Connecting workplaces

- **WHEN** a player chooses the hall gate shortcut or selects a building body as an endpoint
- **THEN** the endpoint uses the same gate as carriers, and the player still needs to confirm the proposal
- **WHEN** an intermediate building blocks the route
- **THEN** it cannot be paved through

#### Scenario: Forestry changes during planning

- **WHEN** a managed fir on an open road preview is cut and the route is otherwise clear
- **THEN** the preview allows confirmation without reselecting endpoints
- **WHEN** a fir is planted back on that route
- **THEN** the preview blocks confirmation again

#### Scenario: Another way between the same gates

- **WHEN** a different bend, reversed connection, series of short placements or intermediate crossing would close a paved loop
- **THEN** explain the existing connection, disable confirmation and reject the whole order without changing state
- **WHEN** restoring a checkpoint containing a reciprocal paved loop
- **THEN** reject the checkpoint

#### Scenario: Clear ground

- **WHEN** residents or carriers walk repeatedly across the meadow, diagonally or beside an existing road
- **THEN** only explicitly confirmed roads appear on the ground and chart and movement still reveals the valley
