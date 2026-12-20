## ADDED Requirements

### Requirement: Private local storage
A resident SHALL access only their own chest while idle at the camp or hall.

#### Scenario: Another resident visits
- **WHEN** Marta leaves fresh grain in her chest and the player takes over another resident
- **THEN** the visitor sees their own contents and neither hall stock nor available seeds increase

#### Scenario: Away from home
- **WHEN** the player inspects storage away from the gate or during an order
- **THEN** transfers are unavailable and the reason is visible without interrupting the order

### Requirement: Conservation of belongings
Chest operations SHALL preserve item identity, quantities and ownership.

#### Scenario: Transfer with limited space
- **WHEN** only part of a stack fits
- **THEN** the player sees the exact transferable amount and only that confirmed amount moves
- **WHEN** there is no room or the tool is equipped
- **THEN** the player sees the reason and both inventories stay unchanged

#### Scenario: Return after construction
- **WHEN** the camp becomes a hall and the same build reloads
- **THEN** the owner can retrieve the same upgraded tool and fresh grain in their original quantities
- **WHEN** retrieved grain is donated
- **THEN** each eligible seed returns once

#### Scenario: Permanent departure
- **WHEN** the owner leaves the settlement permanently
- **THEN** recover both stores once under the existing departure rules without passing the chest to another worker
