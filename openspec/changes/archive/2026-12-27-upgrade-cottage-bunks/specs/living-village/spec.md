## ADDED Requirements
### Requirement: Upgrade a cottage
The village SHALL support a delivered upgrade from two to four beds.
#### Scenario: Delivery
- **WHEN** a carpenter finishes and delivers the order
- **THEN** two new beds become available, existing residents stay, and upper bunks appear in the cottage
#### Scenario: Interrupted or repeated order
- **WHEN** a delivery is cancelled or another order is attempted
- **THEN** undelivered resources return through hauling and the cottage never exceeds four beds
#### Scenario: Restore and demolition
- **WHEN** a player restores a saved order or upgraded home and later demolishes it
- **THEN** the order or beds survive restore and demolition frees occupants and salvages the bunk set
