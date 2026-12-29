## ADDED Requirements

### Requirement: Temporary workshop help from idle automatic carriers
The village SHALL allow short staffed production to use an otherwise idle automatic carrier for a stocked batch after trip and ordinary job assignments.

#### Scenario: Supplies ready and no regular worker
- **WHEN** a larger village lacks food or a committed project needs planks and a corresponding automatic workshop is ready
- **THEN** a free automatic hauler may process one staged batch through normal work and delivery
- **AND** the slot remains available for hauling when the worker returns without changing crew settings

#### Scenario: Existing obligations
- **WHEN** a trip can start, a position is named, the workshop is staffed or suspended, or no shortage exists
- **THEN** temporary relief does not override the obligation or start unnecessary production
- **AND** role, planner, stock targets, player control and cargo custody are preserved
