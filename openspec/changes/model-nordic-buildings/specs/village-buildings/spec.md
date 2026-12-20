## ADDED Requirements

### Requirement: Solid village buildings
Every building SHALL keep its shape and world orientation as the view rotates.

#### Scenario: Inspect the settlement
- **WHEN** the player turns past the hall, cottage, woodcutter, sawmill, quarry, farm, windmill and bakery
- **THEN** each shows solid sides and roofs or open framing, a distinct working purpose and a clear entrance

#### Scenario: Build by delivery
- **WHEN** a site advances through foundations, frame, enclosure and completion
- **THEN** each model stays on the same parcel and progress still depends on delivered materials and real workers

### Requirement: Working machinery
A waterwheel SHALL run only beside flowing water.

#### Scenario: Inspect a waterfront sawmill
- **WHEN** a mill stands on either riverbank
- **THEN** the wheel reaches the water, the gate stays on land and the blade works during production

#### Scenario: Stop the machinery
- **WHEN** the player pauses, suspends a mill or enables reduced motion
- **THEN** its moving parts hold their pose without changing the existing recipes

#### Scenario: Inland timber supply
- **WHEN** a sawmill is built away from the bank or beside the bridge deck
- **THEN** it shows a dry saw shed with a working blade and the same output, without a waterwheel

#### Scenario: Supplies and tools
- **WHEN** a player turns past delivered stone and planks, stacked timber, or a workshop cart
- **THEN** its shape turns with the workshop and goods stay off the gate and paved apron
