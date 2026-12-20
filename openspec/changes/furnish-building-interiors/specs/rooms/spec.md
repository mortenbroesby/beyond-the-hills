## ADDED Requirements
### Requirement: Resident visits
Residents SHALL enter completed buildings from their gates without disrupting ordinary work.
#### Scenario: Visit
- **WHEN** a resident walks to an eligible building and explicitly enters
- **THEN** the named cutaway opens, the clock continues, and leaving restores the original gate and camera
#### Scenario: Incomplete building
- **WHEN** a building is still under construction
- **THEN** entry is unavailable

### Requirement: Usable furnishings
The grid SHALL accept useful furniture without blocking passage or altering housing.
#### Scenario: Chest
- **WHEN** a visitor opens a placed chest and transfers an item
- **THEN** the existing personal inventory changes and closing returns to the room
#### Scenario: Recovery
- **WHEN** a resident removes a chest or restores a checkpoint
- **THEN** the resident keeps their contents and saved layouts belong only to their individual sites
#### Scenario: Invalid placement
- **WHEN** a space is occupied, reserved or would leave floor unreachable
- **THEN** placement is refused

### Requirement: Sleep
A resident SHALL explicitly confirm sleeping in a placed cottage bed.
#### Scenario: Confirm
- **WHEN** a resident selects a bed and confirms sleep
- **THEN** normal work and daily events run until next morning and the resident wakes inside the same room
#### Scenario: Cancel
- **WHEN** a resident cancels or walks without confirming
- **THEN** no time is skipped and no housing or belongings change
#### Scenario: First five building types
- **WHEN** an occupied valley has completed cottages, a hall, warehouses, woodcutters and sawmills
- **THEN** residents can visit each of those five types, use a chest there and place beds in cottages only

### Requirement: Indoor chest tools
The private chest SHALL allow a resident to unequip a tool at a placed chest under the same access conditions as storage.
#### Scenario: Store an equipped tool
- **WHEN** a resident chooses Unequip first inside a room with a chest
- **THEN** the tool stays in its pack slot until explicitly stored and keeps its upgrades
#### Scenario: No chest
- **WHEN** a resident away from the hall has no usable chest
- **THEN** unequipping through chest controls remains unavailable
