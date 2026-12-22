## ADDED Requirements

### Requirement: Diagnose a low workshop target
The Village hall plan SHALL lead to existing production orders when a short material has reached every active supplier's explicit target.

#### Scenario: An order limits the stage
- **WHEN** a selected craft village has insufficient spare planks or stone and all active suppliers for that shortage have reached their manual targets
- **THEN** show the target and site number and let the player inspect that site's orders without changing them or paying

#### Scenario: Another supplier can still help
- **WHEN** a matching active workshop has no explicit limit or has unmet demand, output is due or a matching shipment is returning
- **THEN** do not claim that material is stopped by its target

#### Scenario: Recover without double spending
- **WHEN** a player raises a low target while adding homes
- **THEN** wait for deliveries, protect existing projects and keep the stage unpaid until explicitly funded, including after restore

#### Scenario: Compare specialisations
- **WHEN** otherwise matched ordinary low-stock settlements expand with the two river crafts
- **THEN** record the effect of unchanged orders and the time to recover after allowing production under each craft
