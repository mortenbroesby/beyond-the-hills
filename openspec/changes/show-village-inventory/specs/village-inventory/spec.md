## ADDED Requirements

### Requirement: Quiet Village map
The map SHALL omit the resource strip and automatic shortage notifications.

#### Scenario: Watch the village
- **WHEN** a player returns to the Village map with a shortage
- **THEN** no resource strip, invisible stock targets or shortage notices obscure play and Overview still reports the shortfall

### Requirement: Village goods
Overview SHALL open a Goods report covering shared supplies independently of personal belongings.

#### Scenario: Move a delivery
- **WHEN** a village load passes from stock to a carrier and a workshop
- **THEN** the owned total stays constant until consumption and the available quantity reflects the transfer

#### Scenario: Review the stores
- **WHEN** the player opens Overview and chooses Goods
- **THEN** building materials, food, seeds, supplies, metal ores, bars and parts can be inspected without including Runa’s backpack or private chests
