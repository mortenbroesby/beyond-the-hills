## ADDED Requirements

### Requirement: Nearby entry
Runa SHALL be able to visit every completed village building with an interior from within 2.5 tiles of its centre, without a facing or gate alignment requirement.
#### Scenario: Choose a building
- **WHEN** Runa stops near two buildings
- **THEN** a nearby action targets the closest and either building can be selected explicitly without walking into the other
#### Scenario: Approach and exit
- **WHEN** Runa selects a distant building or an unfinished site
- **THEN** distance requires walking first and construction must finish before entry
#### Scenario: Visit a workshop
- **WHEN** Runa enters a finished workplace from the side
- **THEN** she can walk, place a chest, use it and leave at her original spot without gaining housing or free storage
#### Scenario: Timber and lost cabin
- **WHEN** Runa stands near a rack or a discovered cabin
- **THEN** she can explicitly handle timber or visit the cabin without snapping to its gate

### Requirement: Nearby merchant
Runa SHALL be able to trade, access contracts and visit the independent post from the same nearby radius.
#### Scenario: Visit merchant
- **WHEN** Runa is beside the post
- **THEN** she can trade directly or from its interior without furnishing the merchant premises
#### Scenario: Out of range
- **WHEN** Runa is outside interaction range or cannot act
- **THEN** the merchant cannot transfer goods or accept a contract

### Requirement: Preserve workplace actions
For buildings with interiors, personal inspections SHALL retain access to a workplace’s existing orders and staffing alongside entry.
#### Scenario: Inspect and enter
- **WHEN** Runa chooses Workplace from a building inspection
- **THEN** the existing work controls appear without changing roles and closing them returns to the entry controls for the same building
