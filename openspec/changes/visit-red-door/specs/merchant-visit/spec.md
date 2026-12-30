## ADDED Requirements

### Requirement: Playable merchant interior
The game SHALL offer a painted shop to Runa in the mine from her first visit.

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

### Requirement: Mosgrim’s round door
The mine SHALL have a physical round red door near each gallery arrival and require proximity for entry and purchases.

#### Scenario: Approach the arch
- **WHEN** Runa arrives or walks away from the door
- **THEN** no remote shop action or purchase is available
- **AND** approaching the door before the first discovery offers explicit entry

#### Scenario: Visit the troll
- **WHEN** Runa approaches with or without discoveries and chooses to enter while ready and unpaused
- **THEN** the dim painted shop shows Mosgrim, the stone-skinned mountain troll
- **AND** leaving restores her exact position in the same gallery without changing the existing coin and seed rules

#### Scenario: Open while walking away
- **WHEN** Runa presses F at the edge of the threshold while holding a movement key
- **THEN** opening consumes that frame, the expedition stays still and an affordable unlocked purchase remains enabled

#### Scenario: Approach the stone surround
- **WHEN** Runa walks from the landing to the door and back on any depth
- **THEN** the rock and floor meet on both sides without exposing the background
- **AND** the stones leave the red door and threshold clear

#### Scenario: Light the entrance
- **WHEN** a player approaches the shop
- **THEN** the dimmer stone shows soft cool reflections from small crystals without the doorway lantern, bracket or its light spill
- **AND** these accents add no mining actions or rewards

#### Scenario: Deeper shadow at the threshold
- **WHEN** Runa approaches the red door on any mine floor
- **THEN** the sill and surrounding stone are slightly darker than in the first crystal pass while the wood, crystals and route remain readable and the rest of the mine retains its brightness

#### Scenario: First expedition
- **WHEN** Runa enters Mosgrim’s shop with zero discoveries
- **THEN** she can browse and leave without mining and cannot buy an undiscovered variety even with enough coins
