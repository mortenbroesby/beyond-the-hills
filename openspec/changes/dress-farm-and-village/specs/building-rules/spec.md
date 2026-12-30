## ADDED Requirements
### Requirement: Optional village ornaments
The village SHALL allow separate placement of a scarecrow, haystack, flower tub, hedge, stone wall and lantern.

#### Scenario: Dress a field
- **WHEN** a player chooses a decoration and previews free ground
- **THEN** the actual model appears before confirmation and stays after placing and saving without spending stock
- **AND** decorations cannot overwrite fields, crops or roads

#### Scenario: Change a border
- **WHEN** matching hedge or wall pieces are placed or cleared alongside each other
- **THEN** adjacent ends and corners follow the remaining pieces without changing walkability
