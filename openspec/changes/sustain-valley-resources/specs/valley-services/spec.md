## ADDED Requirements

### Requirement: Permanent independent services
Every playable map SHALL start with a reachable independent shop and mine.

#### Scenario: A new valley
- **WHEN** a player starts either role on any map and difficulty
- **THEN** both sites have accessible approaches without requiring a village quarry, bridge, paid road or hall upgrade
- **WHEN** the player builds nearby or changes roles
- **THEN** neither service can be removed or cut off and no road is added automatically

### Requirement: Personal exchange
Residents SHALL be able to buy and sell at the independent shop with explicit settlement of the displayed trade.

#### Scenario: Trade and leave
- **WHEN** a resident confirms an affordable purchase or eligible sale
- **THEN** the shown goods and payment move once and other residents, private chests, loans, reserved stock and job cargo remain untouched
- **WHEN** the quote changes, the pack lacks room, payment is short or the player cancels
- **THEN** explain the outcome without moving any goods or payment

#### Scenario: Recover without capital
- **WHEN** a resident has no money, pickaxe or ore and local deposits are exhausted
- **THEN** repeatable work accessible without a pickaxe can fund a replacement tool without buying the required inputs first

### Requirement: Sustainable mineral access
The public mine SHALL continue supplying ore through work after local deposits are exhausted.

#### Scenario: Mine after exhaustion
- **WHEN** all shared seams and Iron Tor are empty and the resident completes two public mine hauls with room in the pack
- **THEN** enough ore for one iron can be brought home and the original deposits stay empty
- **WHEN** the player repeats the journey after a same-build restore
- **THEN** work can earn more ore without duplicating previous rewards or resetting the finite deposits
