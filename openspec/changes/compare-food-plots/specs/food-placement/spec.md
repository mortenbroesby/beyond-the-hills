## ADDED Requirements

### Requirement: Compare river soil and food neighbours
Village placement SHALL show the growing advantage and workshop proximity before committing a food site.

#### Scenario: Turn the farm
- **WHEN** a player turns a proposed farm near the river
- **THEN** the preview counts its two actual beds within three tiles of fresh water and measures door distance to the nearest open windmill

#### Scenario: Follow the bread chain
- **WHEN** a mill or bakery is selected for placement
- **THEN** the player can compare nearby upstream workshop distances, see an absent supplier and distinguish a nearby bakery for mill output without assigning a delivery

#### Scenario: Grow and extend
- **WHEN** wheat and barley grow in starter or expansion beds
- **THEN** each eligible river bed gains an extra growth step every fourth scheduled step outside winter, wheat still stops for tending and no crop can pass ripeness

#### Scenario: Inspect and recover
- **WHEN** a field is enlarged or a saved farm crosses into winter
- **THEN** the expansion count matches its actual beds, winter pauses the extra growth and the restored countdown to care or harvest follows simulation progress

#### Scenario: Walk away
- **WHEN** a player cancels a preview or selects blocked ground
- **THEN** no orders or spending result and blocked ground keeps its warning without stale advice

#### Scenario: Weigh the walk home
- **WHEN** a player turns a proposed farm with or without a receiving mill
- **THEN** the preview also shows the grid distance to the hall from that door and keeps the fertile bed count visible
