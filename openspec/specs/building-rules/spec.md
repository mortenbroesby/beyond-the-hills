# building-rules Specification

## Purpose
Keep building plans and completed structures consistent by sharing the rules for yards, room dimensions, floors, access, housing capacity and material costs.

## Requirements

### Requirement: Shared physical building rules
Each existing building SHALL retain its yard, room dimensions, number of floors, housing limit, access and material cost.

#### Scenario: Placement through completion
- **WHEN** a building is previewed, rotated through four bearings and completed
- **THEN** its dimensions and costs match the original and only completed indoor sites can be entered

#### Scenario: Storage and housing
- **WHEN** the settlement queries a home or outdoor storage site
- **THEN** housing capacity and floor addresses remain consistent with the original layout and completion state

#### Scenario: Catalog change detection
- **WHEN** a kind is added or an existing definition changes
- **THEN** a parity test requires explicit coverage of the changed rule
