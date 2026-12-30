## ADDED Requirements

### Requirement: Chest exchange
A chest SHALL identify the owner or shared use, both slot counts, selected source and allowed amount.
#### Scenario: Browse belongings
- **WHEN** a resident chooses an item in a chest or pack
- **THEN** selection alone moves nothing and a transfer shows its direction and legal quantity or why it is unavailable
#### Scenario: Return
- **WHEN** the player goes back
- **THEN** the chest returns to its pack or room

### Requirement: Hall exchange
The hall SHALL distinguish available withdrawals from packed goods and preserve deliberate deposits.
#### Scenario: Withdraw supplies
- **WHEN** a resident selects a supply
- **THEN** the panel reflects free stock and pack space before a single or stack withdrawal
#### Scenario: Give all
- **WHEN** the player starts a bulk deposit
- **THEN** the quantity is shown, cancelling transfers nothing and confirming retains tools
