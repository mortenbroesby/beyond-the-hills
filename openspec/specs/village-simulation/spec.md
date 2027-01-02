# village-simulation Specification

## Purpose
Keep village delivery and construction decisions timely, deterministic and reversible by the player. Require live claims, bounded forecasts and measured replay through save and restore.

## Requirements

### Requirement: Live settlement decisions
The simulation SHALL preserve fixed-step ordering and consult live claims and permissions before assigning work.

#### Scenario: Another worker releases a mill
- **WHEN** a mill is reserved at step entry and becomes free before a receiver query
- **THEN** the query sees the release and any subsequent assignment is visible to the next worker in that pass

#### Scenario: Delivery loses its receiver
- **WHEN** a receiver is suspended or fills after an estimate
- **THEN** the original assignment rules revalidate the trip and preserve all cargo without creating an additional claim

### Requirement: Shared production forecasts
The simulation SHALL estimate usable output by a deadline for food and timber using live inputs, labour, handling, route, processing and receipt constraints without moving stock.

#### Scenario: The final delivery ties with supper
- **WHEN** a loaf becomes usable in the delivery phase of the step that already served supper
- **THEN** it contributes nothing to that supper and a loaf already available before service remains eligible under existing meal rules

#### Scenario: Two lines share one worker
- **WHEN** two otherwise feasible batches need the same worker at overlapping times
- **THEN** the forecast cannot count both as simultaneous work and identifies the constrained operation or an unknown availability

#### Scenario: A plank is already in transit
- **WHEN** a site has one incoming plank and another project asks for that same plank
- **THEN** the forecast reports a single committed unit and preserves the existing timber reserve

### Requirement: Bounded decision work
The simulation SHALL bound planning by deterministic work counts and preserve its answers across camera changes, batching and same-build recovery.

#### Scenario: A derived result becomes stale
- **WHEN** a route changes, a site is replaced or a town is restored
- **THEN** obsolete results cannot authorize action and a direct query or the existing safe decision is used when required

### Requirement: Observation before autonomy
The village SHALL allow proposed choices to be observed without changing simulation state or granting new authority.

#### Scenario: Replay with observation
- **WHEN** identical commands run with diagnostics off and on
- **THEN** decisions, sampled state, stock, random progression and day outcomes match and disabled diagnostics allocate no trace records

#### Scenario: The player takes responsibility
- **WHEN** the player withdraws delegation, directs a project or resumes personal control before commitment
- **THEN** the recommendation cannot issue an unauthorized order, spend reserved goods or take control of Runa

#### Scenario: Trace capacity is reached
- **WHEN** more food receiver evaluations occur than the opt-in record limit
- **THEN** the trace preserves the first records in decision order, reports overflow, and later workers make the same claims as with diagnostics disabled

#### Scenario: Clock partitions
- **WHEN** a fixed command stream is batched or advanced in individual steps with zero-time pauses
- **THEN** each executed step observes the same worker order, service boundary and live receiver decisions and pauses add no records

### Requirement: Shared live delivery facts
Food and timber dispatch SHALL use live worker assignments, roster eligibility and route checks, with each resource counted in exactly one physical location.

#### Scenario: Last Hall slot
- **WHEN** a worker already has a pickup claim for the last available Hall slot
- **THEN** a second carrier cannot reserve it and the original carrier may recheck without counting its own empty-handed claim
- **AND** after collection the loaded return still consumes room even in its own query

#### Scenario: Interrupted collection
- **WHEN** a grain delivery diverts to the Hall and the town is restored
- **THEN** the former receiver is free, the load remains in transit once, and supper and stock use only deposited goods

#### Scenario: Competing mills and fuel
- **WHEN** a carrier has committed the last available rack log to heating or a plank to a construction site
- **THEN** another mill cannot spend that log or claim that plank and the construction report and dispatch agree on the outstanding bill

### Requirement: Conditional batch timing
A fixed crew forecast SHALL use worker movement ticks and recipe timing, state its assumptions and count only final receipts strictly before the deadline.

#### Scenario: An oven is nearer the flour
- **WHEN** a short flour trip ends at an oven with a long return to the Hall
- **THEN** measure each loaf at the Hall and compare with service including a tie on tick 3400

#### Scenario: A builder is available late
- **WHEN** a plank reaches storage before the builder becomes free
- **THEN** a faster saw alone cannot advance the final handoff and a cart with extra logs cannot double the first batch

#### Scenario: A route or crew changes
- **WHEN** a bridge is removed or an operator is lost
- **THEN** a fresh query cannot rely on the previous completion time and neither query commits work

#### Scenario: The final plank requires a tool loan
- **WHEN** a single plank completes a cottage bill and the builder must borrow an available hammer
- **THEN** include the pickup delay before walking and compare with an equipped builder through the actual construction assignment

### Requirement: Bounded alternatives at dispatch
A comparison SHALL finish within a fixed candidate count or decline to recommend a change, regardless of frame time.

#### Scenario: An extra option exceeds the limit
- **WHEN** more eligible alternatives exist than the comparison permits
- **THEN** discard the partial result and retain the current decision without mutating workers or stock

#### Scenario: Repeated reads change between comparisons
- **WHEN** a bridge, crew, rack, suspension or indexed site changes between calls, including beyond the first 64 sites or across a restore
- **THEN** each supported result matches an independent direct calculation in that town and retains no references to the previous call

#### Scenario: A common leg is expensive
- **WHEN** direct calculations repeat route or stock reads for otherwise distinct choices
- **THEN** only accept reuse after paired Release measurements show less targeted work with no steady allocation or repeated tail regression

### Requirement: Shadow decisions with live authority
The headless trial SHALL observe live receiver and delegated review choices without changing serialized state, random progression, stock, timing or worker ownership.

#### Scenario: An alternative saves supper
- **WHEN** a nearer eligible oven has a late return and a farther oven has time to serve
- **THEN** record the receipt difference and retain the original dispatch even when the comparison favours a different oven

#### Scenario: A player decision excludes an option
- **WHEN** a named worker, player priority, active blueprint, suspension or lost delegation precludes a change
- **THEN** keep the existing decision and expose the constraint without issuing an order

#### Scenario: Shelter does not imply admission
- **WHEN** a visitor is considered at the square with spare beds
- **THEN** record actual food eligibility and admission before the next construction choice and preserve the original review number, round and yard

#### Scenario: Goals compete
- **WHEN** a mayor faces a food shortfall, housing need or incomplete renewable timber chain
- **THEN** compare at most those three goals, break ties for the current feasible action, run at most one bounded prerequisite search and distinguish affordability from actual placement

### Requirement: Timely automatic flour pickup
The simulation SHALL change an unassigned automatic flour trip only when the closest eligible receiver misses supper and a bounded comparison finds a timely alternative under the fixed crew assumptions.

#### Scenario: Four missing portions
- **WHEN** the late flour fixture has two stored loaves and no override
- **THEN** the carrier claims the oven nearer home and all eight diners eat, including after a loaded restore

#### Scenario: The player selects the slower oven
- **WHEN** Haul first favours the nearest oven
- **THEN** keep that receiver even though only four diners can eat, and account for both late loaves at dawn

#### Scenario: Conditions change
- **WHEN** a chosen oven closes before or after pickup
- **THEN** release the claim, retain an uncollected sack at its source or return the single loaded sack to the Hall, and never reserve a forecast loaf

#### Scenario: The normal trip already helps
- **WHEN** the closest oven can deliver at least one loaf before supper or the comparison is uncertain, unnecessary or over budget
- **THEN** keep the normal selection and never assign a speculative baker

### Requirement: Delegated food recovery with forestry reserves
A delegated mayor SHALL consider an affordable missing oven ahead of forestry education only when waiting threatens supper and serving food in time is still feasible under stated staffing assumptions.

#### Scenario: An urgent first bakery
- **WHEN** the fixed M5 shortage reaches review 2201 with flour, workers and materials for both goals
- **THEN** improve five-day missed portions, keep at least the baseline adults without extra departures and complete a working forester by the end of day two

#### Scenario: No safe change
- **WHEN** time is insufficient or ample, food is covered, input or workers are unavailable, rebuilding is delayed or stock is needed for renewal
- **THEN** keep the ordinary decision and leave reservations untouched

#### Scenario: A player withdraws delegation
- **WHEN** planning pauses or ends, including during a restored material delivery
- **THEN** existing deliveries keep their normal custody, Runa remains controllable and the mayor issues no new order until authorized again

### Requirement: Cross-player decision acceptance
The accepted delivery and mayor improvements SHALL replay with the same observable results in headless, Mac and Web at both scales, including recovery and player intervention.

#### Scenario: Supper with eight or 32 residents
- **WHEN** a single late flour shipment can still reach the Hall via a different oven
- **THEN** the automatic route recovers the missed portions, a player's explicit order still wins, and restored custody and dawn totals match uninterrupted runs

#### Scenario: Visible authority
- **WHEN** a mayor places the first bakery and the player pauses planning during a material trip, restores and dismisses the mayor
- **THEN** one material arrives, no competing order appears, Runa remains under player control and the outcome matches the headless trace

### Requirement: Disabled observation cost
A warmed receiver query with observation disabled SHALL retain zero managed allocations in the Release regression check.

#### Scenario: Repeat the same contested mill measurement
- **WHEN** the test resolves the contested mill, clears its observer and warms the exact measured path
- **THEN** all 100 consecutive measured queries select the same priority receiver and allocate zero bytes, with no retry or discarded measured samples

### Requirement: Usable residential frontage
The mayor SHALL prefer a residential street only when it serves the selected gate.

#### Scenario: Rear lane
- **WHEN** a lane lies behind the selected entrance or serves only a blocked rotation
- **THEN** the home receives no street bonus and remains eligible if otherwise legal

#### Scenario: Usable lane
- **WHEN** the selected gate or its next outward step meets the street
- **THEN** the home earns the existing street preference across review and restore

### Requirement: Current opening housing stress
The simulation SHALL exercise ordinary delegated expansion from inhabited River Meadow.

#### Scenario: Occupied Runa
- **WHEN** a Normal village grows under its mayor with Runa occupied and a checkpoint during expansion
- **THEN** it completes the starter frame and reaches 32 beds using ordinary supplies, with valid housing, served suppers and repeatable recovery

### Requirement: Feed planned housing
The mayor SHALL consider a second bakery for a large growing village short of food for its target.

#### Scenario: Spare beds and flour
- **WHEN** a village growing to 32 has at least 24 residents, spare beds, flour, one working bakery, insufficient stored supper for the target and an affordable legal yard
- **THEN** the mayor may order a second bakery through normal construction without bypassing admission or paused orders
- **AND** the seed 7 growth replay reaches 32 residents and recovers from interrupted baking

#### Scenario: Player-led comparison
- **WHEN** a player builds and prioritizes bread for the final arrivals
- **THEN** the manual replay reaches 32 by day 40 using ordinary production and passes the same shortage and recovery checks
