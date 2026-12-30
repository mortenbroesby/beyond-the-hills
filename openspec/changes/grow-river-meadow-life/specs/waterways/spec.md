## ADDED Requirements

### Requirement: Check a crossing against measured deliveries

The bridge tool SHALL distinguish a forecast from actual loaded travel and match deliveries by source, receiver, product and quantity.

#### Scenario: Before committing
- **WHEN** a legal second bridge shortens a measured delivery
- **THEN** the player sees the route and load, its elapsed time and the proposed one-way estimate alongside the existing walk comparison
- **AND** moving or cancelling the preview leaves the map, stock, orders and measurements unchanged

#### Scenario: After completion
- **WHEN** the player confirms and a comparable load departs after the span opens and arrives at the same receiver
- **THEN** the tool reports the two measured durations and whether the carrier used the new deck
- **AND** a different quantity, old departure, redirection or invalidated route cannot supply the result

#### Scenario: Return after a break
- **WHEN** the player restores a same-build checkpoint during construction or a tracked trip
- **THEN** only an actual receipt can complete the comparison and further loads cannot overwrite the first match
- **AND** the deck keeps existing cost, clearance and completion rules

#### Scenario: No suitable delivery
- **WHEN** no matching loaded trip is available
- **THEN** access and round-trip guidance still work without inventing a measured saving

#### Scenario: Return to Runa
- **WHEN** a resident previews a different span and cancels
- **THEN** the selected span and its advice agree before leaving, the camera returns to the resident, and no movement, role, delegation, stock or speed change occurs
- **AND** a previous bridge result is visually separate from the next offer

#### Scenario: Room for both approaches
- **WHEN** a player chooses a span with a timed delivery comparison
- **THEN** both ramps fit between the header and the comparison panel in portrait, short landscape and desktop views
