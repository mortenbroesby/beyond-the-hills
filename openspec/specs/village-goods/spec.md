# village-goods Specification

## Purpose
Give Overview an accurate count of village goods by accounting for transferable, held and carried items once and excluding personal property.

## Requirements

### Requirement: Reconciled village goods
The simulation SHALL provide public goods quantities for Overview using the same custody and transfer rules as play.

#### Scenario: Protected and travelling stock
- **WHEN** public materials are protected, staged, carried, queued for recovery or stored in a machine
- **THEN** each owned unit appears exactly once in free, carried or held and the sum equals inventory
- **AND** free equals the transferable quantity

#### Scenario: Personal property
- **WHEN** a resident holds goods in a pack or private chest
- **THEN** those goods remain outside public totals

#### Scenario: Change period
- **WHEN** the player switches between today and yesterday
- **THEN** current ownership stays fixed and the change column uses the existing daily balance for that period

### Requirement: Spend a break with a friend

A founded Meadow SHALL let the rotating free-time leader seek a free friend without delaying assigned work or extending the outing window.

#### Scenario: Choose company

- **WHEN** a scheduled break starts and a closer friend is free behind another candidate in the rotation
- **THEN** the leader leaves with that friend and an occupied friend keeps their original task and goods
- **AND** equal friendships and an absence of friends preserve rotation order

#### Scenario: Meet outside the Lantern in rain

- **WHEN** rain falls and the social window has room for the journey to the available Lantern frontage and a whole conversation
- **THEN** the pair goes there together even if there is a fire, without using the evening guest seat
- **AND** the same-build checkpoint keeps their destination and deadline

#### Scenario: Ordinary venues and short windows

- **WHEN** a fair day or insufficient time rules out the rainy outing
- **THEN** the normal venue order applies, disabled windows stay off and a late arrival cannot extend the break

#### Scenario: A household over a day

- **WHEN** a housed family with a child has food and a working adult finishes a shift with time for friends
- **THEN** the observer can trace waking, actual deliveries, play, leisure, supper and a return to the correct home
- **AND** a busy comparison finishes essential deliveries without transferring an occupied carrier to leisure

### Requirement: Trace a physical meal

A visible food delivery and meal SHALL correspond to actual custody and serving records.

#### Scenario: Pause on either side of a handoff

- **WHEN** the player pauses immediately before or after a field, rack, carrier, mill, oven, hall or dinner transfer
- **THEN** the inputs, loads, outputs, stored goods and consumption reconcile once with the actual recipe and each visible quantity has one owner
- **AND** interruption, redirection or same-build restoration cannot duplicate the load or grant a free portion

#### Scenario: Collect supper

- **WHEN** supper is allocated with enough food or with a shortage
- **THEN** collection corresponds to the actual diners and their recorded portions, including children and mixed meals
- **AND** a resident who missed the meal receives no visible portion

### Requirement: See the last handoff at supper

The game SHALL show actual supper portions near their diners while preserving existing work, stock, priorities and control.

#### Scenario: Serve a household
- **WHEN** supper is served while a child is playing and neighbours are idle or hauling
- **THEN** the child stays visible for collection, free hands lift the recorded meal, and the hauler keeps the same cargo and route
- **AND** no portion appears for Runa or an unfed diner

#### Scenario: Pause at collection
- **WHEN** a player pauses, restores, mutes sound or reduces motion during collection
- **THEN** the presentation follows the saved meal and tick without a second sound or spend, respects mute and reduced motion and clears after the interval

### Requirement: Reconcile the bread shift at tick boundaries

The game SHALL account for each grain, flour and bread unit once across production, delivery and supper.

#### Scenario: Freeze a transfer
- **WHEN** play pauses on each side of a harvest, gate transfer, workshop start or finish, load, delivery or supper
- **THEN** each carrier and local display matches its own goods, including the hall display limit
- **AND** reported stocks reconcile with physical holdings and actual batches, and each spend matches the recorded meal

#### Scenario: Close a destination
- **WHEN** a loaded trip loses its destination and the player resumes a checkpoint
- **THEN** the same load returns once without a second copy at either workshop

### Requirement: Inspect a delivery without issuing an order

The player SHALL be able to identify a live delivery from either the person or their visible load.

#### Scenario: From pickup to delivery
- **WHEN** a player selects a worker going to collect food and then selects the load in transit
- **THEN** the work view distinguishes collecting from carrying and shows the good, quantity, actual pickup and receiver
- **AND** a diversion, removal or completed handoff cannot retain an obsolete destination or invent a source

#### Scenario: Return to the map
- **WHEN** a player inspects the delivery and backs out
- **THEN** the existing role and delegation remain intact without a new walk, expenditure, pickup or work assignment

#### Scenario: Inspect an idle bakery
- **WHEN** the player selects a bakery waiting for a batch
- **THEN** the site distinguishes missing flour from an assigned delivery, production, full output and suspension
- **AND** shows what is still required without counting a load twice

#### Scenario: Restore a diverted sack
- **WHEN** a collected sack returns to the hall after its destination closes and the player restores that build’s checkpoint
- **THEN** the route keeps the original producer number even if another building occupies its coordinates
- **AND** depositing the load clears that history before another job

### Requirement: Compare five uses of timber

A player SHALL be able to compare a cottage, sawmill expansion, bridge, winter fuel and a merchant bid from one live village inventory before choosing a commitment.

#### Scenario: Assess a finite pile
- **WHEN** a player reviews the alternatives with a timber reserve and active construction
- **THEN** the book separates logs, planks and stone from personal cargo and shows each project's cost and remaining balance or shortfall
- **AND** staged and carried supplies do not count twice, a first mill can use its reserve, and a bridge still requires an available plank

#### Scenario: Keep warm or sell
- **WHEN** a player compares the current merchant bid to keeping a log
- **THEN** the book shows the live price and remaining sales, warm nights before and after the potential sale and the workshop supply with heating
- **AND** changing day, stock, price, heating or remaining sales changes the comparison without spending anything

#### Scenario: Act through the world
- **WHEN** a player reviews, switches rows, leaves or continues to a destination
- **THEN** preview alone never places, dispatches, heats or sells
- **AND** the existing placement, two-tile bridge clearance, heating and in-person trading rules govern confirmation

#### Scenario: An Easy winter without logs
- **WHEN** the Readiness journey starts on Easy and restores after supper with no logs
- **THEN** the original Easy crossing remains, the report records unmet demand and cold does not penalise work
- **AND** delivering food and fuel before the last supper still warms the homes once

### Requirement: Account for the winter trade through thaw

The village SHALL charge the same stock exactly once for a sale, bread purchase and supper, including across same-build recovery.

#### Scenario: Heat or bread
- **WHEN** a village one loaf short retains all fuel through winter
- **THEN** all fourteen fires are supplied and the last supper records the unserved diners
- **WHEN** the same village sells two logs on day 45 and buys the missing loaf
- **THEN** all diners are fed and the last fires fall short by exactly two logs

#### Scenario: Reload between transactions
- **WHEN** play resumes after each sale, purchase or final supper
- **THEN** the outstanding bonus, ordinary price, sales remaining, purse, stores and meal results agree with uninterrupted play
- **AND** spring ends the cold penalty without refunding spent stock

#### Scenario: Last winter supper
- **WHEN** Readiness opens after the last winter supper
- **THEN** it shows actual diners fed and fuel burned against demand, without claiming all needs are covered after a shortfall

### Requirement: Compare work on one timber route

The village SHALL account for actual loads and delivered boards as the planner changes transport, labour or room at the receiver.

#### Scenario: Improve a specific stage
- **WHEN** a planner compares the same timber job with one-log carries and eligible two-log carts
- **THEN** the extra log leaves the same rack and reaches the mill once
- **AND** a trained cutter with the same tool saves work time without shortening the walk

#### Scenario: Compare a busy receiver with a marked road
- **WHEN** output cannot move because the receiver has no room
- **THEN** the planner can identify the delay and restore flow by freeing room
- **AND** marking the route alone neither creates capacity nor changes walking speed

### Requirement: Follow the sawyer and the logs during a power cut

The village SHALL retain the assigned work, timber and equipment through grid changes and recovery.

#### Scenario: Release the operator
- **WHEN** a player compares a staffed motor with an automatic feeder on the same mill
- **THEN** the motor still uses a sawyer and the feeder allows that same resident to finish another job
- **AND** haulers still have to collect the planks

#### Scenario: Stop during a cut
- **WHEN** a staffed motor loses power mid-cut
- **THEN** its sawyer finishes the same log by hand
- **WHEN** a feeder loses power mid-cut and the checkpoint is restored
- **THEN** it waits with the log and elapsed work intact until power returns
- **AND** the player can recover idle equipment once and return to staffed work after collecting the boards

#### Scenario: Inspect interrupted work
- **WHEN** a player opens the drive panel after losing power
- **THEN** a staffed treadle identifies who continues the cut and an interrupted feeder shows how much work is held and how to resume

#### Scenario: Inspect the same batch
- **WHEN** a player checks a staffed drive during a cut
- **THEN** the panel uses the motor speed of this batch and shows the operator even after the motor has been removed between jobs

### Requirement: Earn a district reputation

A founded River Meadow SHALL remember qualifying post exports and celebrate its leading district in public.

#### Scenario: Grow five futures

- **WHEN** a player completes and runs a fisher hut, farm, sawmill, warehouse or quarry and sells two smoked fish, grain, planks, stone or copper respectively at the post
- **THEN** the matching district leads, the goods leave once for the quoted price and a pair can attend its named public break
- **AND** purchases, refused sales and missing, unfinished or paused workplaces earn no credit

#### Scenario: Keep a reputation through a change of trade

- **WHEN** another district ties and then surpasses the leader across a same-build restore
- **THEN** only the higher total changes leadership and an existing event keeps its host
- **AND** unavailable hands, supper and the first celebration defer a pending invitation without duplicate daily events or gifts

#### Scenario: Decide at the trading post

- **WHEN** a resident or planner opens Districts from Stores or Ores
- **THEN** the board shows each workplace, export count, stock, price and the current leader or threshold
- **AND** an unavailable district sale explains its blocker without spending, a successful sale records a receipt and Back returns to the originating list
- **AND** the board reports pending invitations and the last public event after reload

### Requirement: Exchange goods with a working neighbour

A founded Meadow SHALL trade with Snowstead by agreement and keep both settlements active while away.

#### Scenario: Negotiate and approve one shipment

- **WHEN** Runa visits the growers after their gift and proposes grain for planks or flour for stone
- **THEN** the village can review the terms, decline or dispatch a single measured round trip
- **AND** neither negotiation nor cancellation spends anything or alters personal property

#### Scenario: Reconcile a delayed exchange

- **WHEN** the route breaks mid-trip or protected supplies, food or receiving space prevent settlement
- **THEN** no partial transfer occurs, an interrupted route stops travel and the reason is visible
- **AND** after repair or restocking, including across same-build restore, both stores and the daily trade account settle once

#### Scenario: Return after a dawn away

- **WHEN** an exchange has completed and the player travels elsewhere
- **THEN** the leading trade shapes subsequent dawn production within storage limits, and on return the player can check both places' stocks
- **AND** a named grower can migrate through a connected, provisioned square without displacing guests or joining without consent

#### Scenario: Reverse the leading trade

- **WHEN** the growers sell the last lot of their secondary product
- **THEN** they replenish one unit each dawn until the store fills, so a later agreement can change their specialty
- **AND** equal delivery counts favour the most recent shipment

#### Scenario: Welcome a grower after trading

- **WHEN** an earlier shipment connects the settlements and the square can receive a single visitor at dawn
- **THEN** one named Snowstead grower can arrive without displacing another guest, a family or its lodging
- **AND** the grower takes a bed and a share of supper only after an explicit welcome with sufficient food and housing
- **AND** the same person harvests in 24 base ticks with unchanged yield after restore, while a later occupant of the same roster slot receives no bonus

#### Scenario: Check an exchange in either role

- **WHEN** Runa opens trade at the growers or Village opens Snowstead under Explore and trade
- **THEN** the same account shows both balances, the leading trade, the proposed terms or shipment state, and any grower's origin and contribution
- **AND** only Runa can propose in person and only Village can spend public stock, decline or cancel
- **AND** closing and reopening preserves an agreement without accepting it
