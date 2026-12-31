# waterways Specification

## Purpose
Let the player compare crossings, repair landings and follow fishing, freight and merchant journeys through delivery and recovery.

## Requirements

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

### Requirement: Working harbour round trips

The repaired skiff SHALL carry one optional net or market order at a time between the two known landings and return its result to the original bank.

#### Scenario: Supper by water
- **WHEN** Runa explicitly sends the empty boat to fish
- **THEN** it turns at the other landing with one visible catch and returns to wait for collection
- **AND** taking it once gives solo food or starts Runa carrying it home before the hall gains a fish

#### Scenario: The cart shares its boards
- **WHEN** Runa trades a staged log during an unsold boards offer
- **THEN** launch sells the same cart lot and the return leg carries exactly two visible planks even if the market closes
- **AND** the boat holds both until collected together, with no second sale, village charge or refund

#### Scenario: Interrupted passage
- **WHEN** time pauses, the player switches roles or a same-build checkpoint resumes either leg
- **THEN** the route, remaining time and single cargo persist, with no remote receipt, competing dispatch or transfer midstream
- **AND** an impossible voyage, inconsistent cargo or missing landing fails validation

#### Scenario: Order from the bank
- **WHEN** the player opens the harbour beside the skiff
- **THEN** the anchored controls separate a one-way dispatch from a round trip, show cost, availability and destination and allow leaving without spending
- **AND** the returning cargo, journey status and collection remain readable at phone and desktop sizes

#### Scenario: Check stock from the landing
- **WHEN** Runa has traded by skiff and checks the open market from the journal away from the cart
- **THEN** it shows the boards as sold and names the other offers
- **AND** a walk still waits for the current delivery to finish and normal in-person barter remains available for unsold lots

### Requirement: Read trade time at normal speed

Harbour timers SHALL use the same normal-speed clock as regional trade.

#### Scenario: Working trip and one-way freight
- **WHEN** a player compares the skiff orders and checks after 100 ticks of a round trip
- **THEN** a full round trip is 70 seconds at 1×, 53 seconds remain after 100 ticks and a one-way crossing takes 35 seconds
- **AND** the clock correction leaves cargo and simulation timing unchanged
