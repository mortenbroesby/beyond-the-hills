## ADDED Requirements

### Requirement: Compare food direction and supper readiness
Village Overview SHALL distinguish the change in shared food from the portions actually available for supper.

#### Scenario: Positive week and falling stock
- **WHEN** a village has at least two stored suppers but yesterday ended with fewer food portions than it began with
- **THEN** show yesterday’s actual loss alongside coverage and allow inspection of yesterday’s production, consumption and transfers
- **AND** opening and closing the report leaves time, stock and orders unchanged

#### Scenario: Empty stores recover
- **WHEN** a village starts empty and gains food before supper
- **THEN** distinguish today’s partial gain from completed history and never count bread in transit as ready
- **AND** omit yesterday’s change until the first day is complete

#### Scenario: An urgent decision
- **WHEN** a packed supper, missing meal, recorded bakery delay, construction commitment or winter warning matters
- **THEN** preserve its explanation or action and keep the regular Trends route to today without changing Runa’s controls
