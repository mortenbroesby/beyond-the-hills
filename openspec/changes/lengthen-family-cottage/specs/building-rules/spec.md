## MODIFIED Requirements

### Requirement: Shared physical building rules
Except for the deeper family cottage yard, each existing building SHALL retain its yard, room dimensions, number of floors, housing limit, access and material cost.

#### Scenario: Placement through completion
- **WHEN** a building is previewed, rotated through four bearings and completed
- **THEN** its dimensions and costs match the current plan and only completed indoor sites can be entered

#### Scenario: Storage and housing
- **WHEN** the settlement queries a home or outdoor storage site
- **THEN** housing capacity and floor addresses remain consistent with the original layout and completion state

#### Scenario: Catalog change detection
- **WHEN** a kind is added or an existing definition changes
- **THEN** a parity test requires explicit coverage of the changed rule

#### Scenario: Longer family home
- **WHEN** a family cottage is placed or rotated
- **THEN** its three-wide, four-deep plot includes the same forward gate and a third covered row behind it
- **AND** all stages fit that plot and the completed cottage retains four beds, dormers and its original build price
