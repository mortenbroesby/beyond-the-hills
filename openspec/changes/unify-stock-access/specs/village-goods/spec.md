## ADDED Requirements

### Requirement: Ordered public storage
Public stock operations SHALL use the same live public chests without allocating a collection or retaining a second balance.

#### Scenario: Mixed ownership
- **WHEN** a private chest, an empty public slot and a later partial public stack coexist
- **THEN** the partial public stack fills first and private contents never count toward available goods or space

#### Scenario: Withdrawal order
- **WHEN** a withdrawal spans overflow and multiple chests
- **THEN** loose goods leave first followed by public chests in stable site and furnishing order

### Requirement: Transfer consistency
Chest previews and execution SHALL apply the same access, capacity, equipment and reservation rules.

#### Scenario: Limited transfer
- **WHEN** capacity or protected stock changes between preview and execution
- **THEN** execution respects the current limit and rejection changes neither inventory nor seed or transfer accounts
