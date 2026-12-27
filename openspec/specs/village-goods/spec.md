# village-goods Specification

## Purpose
Give Overview an accurate count of village goods by accounting for transferable, held and carried items once and excluding personal property.

## Requirements

### Requirement: Reconciled village goods
The simulation SHALL provide public goods quantities for Overview using the same custody and transfer rules as play.

#### Scenario: Protected and travelling stock
- **WHEN** public materials are protected, staged, carried, queued for recovery or stored in a machine
- **THEN** each owned unit appears exactly once in free, carried or held and the sum equals inventory
- **AND** free equals the transferable quantity

#### Scenario: Personal property
- **WHEN** a resident holds goods in a pack or private chest
- **THEN** those goods remain outside public totals

#### Scenario: Change period
- **WHEN** the player switches between today and yesterday
- **THEN** current ownership stays fixed and the change column uses the existing daily balance for that period
