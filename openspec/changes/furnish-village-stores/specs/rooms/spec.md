## ADDED Requirements
### Requirement: Furnished buildings
The village SHALL provide starter furnishings only on completion.
#### Scenario: Housing and workshops
- **WHEN** a cottage, woodcutter or sawmill opens
- **THEN** a private chest is available and the cottage has two usable beds
#### Scenario: Storage
- **WHEN** a hall or warehouse opens or a game starts with the hall built
- **THEN** a distinct fixed village chest and a removable private chest are accessible
#### Scenario: Recovery
- **WHEN** a resident removes or moves furnishings and restores the same build
- **THEN** their edits remain without duplicating goods or replacing removed furniture
### Requirement: Village chest custody
A resident SHALL exchange goods with pooled settlement stock at a village chest.
#### Scenario: Exchange
- **WHEN** goods move between the pack and a village chest
- **THEN** the village trade balance changes exactly once, fresh seeds credit once and reserved planks stay protected
#### Scenario: Restricted access
- **WHEN** the visitor leaves or attempts access at another room or a demolished building
- **THEN** the exchange fails and the private inventory is unchanged
