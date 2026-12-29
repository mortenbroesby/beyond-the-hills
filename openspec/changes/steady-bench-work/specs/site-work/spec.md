## ADDED Requirements

### Requirement: Woodcutter stock matches deliveries
The woodcutter SHALL show only the logs currently stored at the lodge.

#### Scenario: Empty or cleared lodge
- **WHEN** a woodcutter opens or the final log leaves its rack
- **THEN** no stored logs remain visible and the chopping block stays in place

#### Scenario: Timber arrives
- **WHEN** a cutter delivers logs
- **THEN** the visible pile matches the stored count

#### Scenario: Loading deck stays inside the workshop
- **WHEN** a sawmill is built or viewed from different bearings
- **THEN** the front stops remain inside the workshop boundary and stock stays centred on both decks
