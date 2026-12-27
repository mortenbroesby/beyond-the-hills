## ADDED Requirements

### Requirement: Service and report identity

Service navigation SHALL retain the painted destination icon and explain the choice between automatic and manual appointment.

#### Scenario: Opening a drawer
- **WHEN** a resident or planner opens a service group
- **THEN** its header repeats the row icon and Back restores the original root identity

#### Scenario: Reviewing village decisions
- **WHEN** a player opens the mayor, requests, restorations or gathering
- **THEN** the heading identifies the subject instead of showing the default cottage and the existing action remains reachable

#### Scenario: Choosing a mayor
- **WHEN** there is no mayor
- **THEN** the player can tell that automatic appointment chooses an available villager, can still open People and can access requests even when restorations are absent

#### Scenario: Checking short landscape
- **WHEN** the packaged square and chest checks start directly in the target state
- **THEN** the first settled capture includes the full controls and subsequent interactions still work

#### Scenario: Choosing on the trail
- **WHEN** Runa opens People, the permanent cabin decision or the founded Actions menu
- **THEN** Signe and Edda use their letter portraits, keeping a portable tent differs visually from the cabin and Tools repeats the command bar tools

#### Scenario: Choosing a power connection
- **WHEN** a player opens Power grid and returns to Connect
- **THEN** the tower with rotor and timber post appear beside machine portraits using the same catalogue lighting and remain selectable without building a live structure
