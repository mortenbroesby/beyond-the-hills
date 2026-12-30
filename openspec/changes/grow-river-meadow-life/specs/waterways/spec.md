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

### Requirement: Restore the north reach by hand

River Meadow SHALL provide two repairable landings on one continuously navigable reach, with a single skiff and one place for timber.

#### Scenario: Survey and repair
- **WHEN** Runa visits both landings and explicitly repairs one while on foot
- **THEN** only her pack pays one log and the other landing needs its own visit and payment
- **AND** movement, missing timber, repeat orders, remote inspection and an unknown destination spend nothing

#### Scenario: Preserve the waterway
- **WHEN** a completed or ordered bridge crosses the route or enters the two-tile landing margin, or a sauna occupies a landing
- **THEN** repairs cannot start
- **AND** once work starts, conflicting bridge and sauna orders are refused but other crossings remain available

#### Scenario: Timber round the bend
- **WHEN** both ends are repaired and Runa stages a log
- **THEN** she may recover it before launch, or send the skiff along the river and collect it at the far end
- **AND** it stays in one place through pause, role change, reload, a full pack and an empty return trip
- **AND** invalid journey time, missing repairs, impossible cargo and conflicting structures invalidate recovery

### Requirement: Follow the harbour from shore

The player SHALL find both ends from Runa’s outdoor controls and inspect a landing from the world without paying or starting a cast.

#### Scenario: An unfamiliar bank
- **WHEN** Runa opens Harbour, walks to a named landing and selects its bank
- **THEN** the landing, fishing and cancellation remain available and no timber is spent
- **AND** the card explains survey, crossing protection and personal cost before a repair

#### Scenario: A visible load
- **WHEN** the player loads a log and launches
- **THEN** the painted skiff carries the log along the simulated channel, including after reload
- **AND** the far bank keeps the visible load until a successful receipt and an empty return shows no log

#### Scenario: Small screens
- **WHEN** the journey is played on desktop and both phone layouts
- **THEN** travel, repair, loading, recall of a staged log, launch and receipt use distinct legible controls on anchored panels without covering the steering base

### Requirement: Compare freight on the same route

The packaged player SHALL replay the same timber order by hand and by skiff without changing production rules.

#### Scenario: One tree, one mill
- **WHEN** both runs load the same pre-harvest checkpoint
- **THEN** the same selected fir yields one fresh log, the same empty sawmill receives it once and a worker cuts matching planks
- **AND** the report distinguishes elapsed ticks to delivery and output from pack and skiff occupancy, never counting a log twice
