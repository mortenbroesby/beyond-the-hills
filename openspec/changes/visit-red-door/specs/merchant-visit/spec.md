## ADDED Requirements

### Requirement: Playable merchant interior
The game SHALL offer a painted shop to Runa in the mine after discovering a gem.

#### Scenario: Browse
- **WHEN** a player enters the red door
- **THEN** three illustrated offers and the coin balance are visible without a character model or joystick
- **AND** the player can browse all six offers without solving a puzzle or starting a conversation

#### Scenario: Purchase and return
- **WHEN** Runa confirms an affordable purchase for a discovered gem type
- **THEN** she pays the shown coins once and gains three appropriate seeds
- **AND** her hand plantings of that variety begin one quarter grown from then on
- **AND** sold gems still unlock stock and no gem is taken
- **AND** saving preserves purchased varieties and rejects impossible unlocks

#### Scenario: Declined sale
- **WHEN** the buyer cancels, lacks coins, lacks the discovery or has no seed capacity
- **THEN** her seeds, gems, coins and planting abilities are unchanged

#### Scenario: Leave
- **WHEN** a visitor leaves
- **THEN** Runa returns to the same expedition with her purchases
- **AND** a standalone preview instead returns to title without transferring anything

#### Scenario: Make a spending choice
- **WHEN** the buyer has sold one gem of each kind and spends those 21 village coins in gallery order
- **THEN** the first three distinct packets cost 19 and the fourth is out of reach
- **AND** refills use the lower displayed price without spending personal inn earnings

### Requirement: Daily demand for village goods
The post SHALL show a shared four-unit daily sale allowance and a rotating order for two units, paying at most the purchase price.

#### Scenario: Fill the order
- **WHEN** a player sells three matching goods
- **THEN** only the first two earn the displayed premium, the third earns base price and one sale remains across stores and ores

#### Scenario: Exhaust demand
- **WHEN** the fourth sale succeeds and the player reopens the post or restores a save
- **THEN** ordinary sales stay closed while purchases and gem sales remain independent
- **AND** advancing to the next day restores four slots and changes the order

#### Scenario: Rejected sale
- **WHEN** the player cannot transfer a good or receive payment
- **THEN** neither the order nor the allowance changes
