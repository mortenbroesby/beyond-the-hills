## ADDED Requirements

### Requirement: Independent village exchange
The game SHALL offer a reachable post per map and require an explicit transaction by a visitor at its gate.

#### Scenario: Logging economy
- **WHEN** a resident arrives, sells two stored logs or one spare plank and buys a stone
- **THEN** the quoted coins and goods change once per tap, stone reaches village storage without mining and the balance survives reload

#### Scenario: Refused purchase or sale
- **WHEN** the visitor is away, payment or space is missing, or a plank is protected
- **THEN** refuse without side effects and explain the constraint in the trading view

#### Scenario: Find the post
- **WHEN** a player requests directions or inspects the building
- **THEN** show a way to visit on foot without crossing the river, buying or recruiting

#### Scenario: Reach the door by steering
- **WHEN** a resident stops inside the gate cell without snapping to its exact centre
- **THEN** offer the same visit and show a balance of one as “1 coin”
