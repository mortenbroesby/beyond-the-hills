## ADDED Requirements

### Requirement: Follow the recorded bread delay
Village players SHALL be able to follow a current input or worker delay without committing an order.

#### Scenario: An empty bakery
- **WHEN** a player follows missing flour or grain
- **THEN** inspect the windmill or farm stage including absent and paused sites without changing the order or stock
#### Scenario: No worker
- **WHEN** the selected bakery cannot get labour
- **THEN** open orders for that specific bakery or staffing for its named appointment and require a further action to change anything
#### Scenario: Historical inspection
- **WHEN** a player reviews yesterday or compares completed days
- **THEN** retain recorded causes without treating them as current action prompts
