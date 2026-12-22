## ADDED Requirements

### Requirement: Order regional goods
The village SHALL be able to promise one batch at a time after adopting a river craft and settle at most once per day.
#### Scenario: Explicit order
- **WHEN** a player views an offer without confirming or cancels before collection
- **THEN** no stock, quota or personal contract changes
#### Scenario: Interrupted pickup
- **WHEN** the promised surplus, two stored suppers or import space are missing at collection
- **THEN** wait without partial payment and show the shortage until resolved or withdrawn
#### Scenario: Recovery
- **WHEN** a pending order resumes across save or dawn and supplies permit
- **THEN** exchange once, log both goods and lock both offers until the next dawn
