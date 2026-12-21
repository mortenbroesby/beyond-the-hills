## ADDED Requirements

### Requirement: Explain the daily balance
Players SHALL be able to trace a shared good from its daily balance to the limiting workshop, load or worker.

#### Scenario: Moving flour
- **WHEN** a porter picks up flour, walks and unloads it
- **THEN** the balance counts it once throughout, with available, held and carried amounts distinguished and no production credited for unloading.

### Requirement: Locate the cause
The report SHALL distinguish missing inputs, transport, labour, tools and blocked output using measured time.

#### Scenario: Same empty oven
- **WHEN** flour is en route in one village and the baker is absent in another
- **THEN** each report names its own cause, shows time lost and links to the relevant delivery or workplace.

### Requirement: Reach the market and economy
The game SHALL expose economy, knowledge and market directions from play without requiring a tutorial.

#### Scenario: Portrait navigation
- **WHEN** a player taps food, inspects a chain, opens the trading post on the map and returns
- **THEN** the sheet preserves context, the post offers Visit and no movement, role change or spending occurs without a command.

### Requirement: First daily comparison
Goods SHALL show daily net movement across stock, carried and held goods. Bread SHALL distinguish baking, supper, biscuit use and remaining net changes for today and the previous day, with links to the chain, studies and market.

#### Scenario: Supper interrupted by dawn
- **WHEN** a player checks the report after supper and again after restoring past dawn
- **THEN** yesterday retains its totals, today's opening equals the preceding close and unfinished deliveries do not count as new production.

### Requirement: Next village supper
Village players SHALL see the next meal, reserve and last outcome together before deciding where to intervene.

#### Scenario: Mixed food before supper
- **WHEN** eight villagers have one fish, one root and two public loaves with another loaf on a worker
- **THEN** the overview shows six covered, two short and zero full suppers, and distinguishes carried bread without counting it as ready

#### Scenario: Packed and served
- **WHEN** a packed supper is available and the player checks again after it is served
- **THEN** the packed meal covers everyone exactly once, the served result stays separate and the next forecast uses remaining supplies

#### Scenario: Inspect and return
- **WHEN** a player opens Overview from Village on a phone or desktop and inspects Goods or the bread chain
- **THEN** the reports remain reachable, inspection changes no orders, time or supplies, and the resident toolbar remains personal

### Requirement: Seven days of resource flows
Village players SHALL compare daily production, use and net change for food portions and individual shared goods, with trade and personal movements distinguished from unexplained gains or losses.

#### Scenario: History at dawn
- **WHEN** a village advances through nine days and the player resumes a checkpoint
- **THEN** the last seven completed days remain in order, today is partial and earlier missing history is never represented by invented zero days

#### Scenario: Production and transfer
- **WHEN** a bakery produces two loaves that cross dawn on a carrier, reach the hall and feed three people
- **THEN** the history records four portions made once, four used at service and no new production on delivery

#### Scenario: Sustainable supply
- **WHEN** a player imports a good, gives a personal item, consumes supplies or removes stock
- **THEN** production and use remain distinct from trade, personal transfers and other changes and the movements reconcile to shared closing stock

#### Scenario: Read a week on the phone
- **WHEN** the player opens Trends from Village overview and switches from food to a material and selects a day
- **THEN** the completed period, partial day and selected day's breakdown fit the screen and closing Trends returns to Overview without issuing orders

### Requirement: Construction commitments before confirmation
Village players SHALL see the remaining plank and stone budget after active projects, timber protection and a proposed building, and locate affected sites without issuing orders.

#### Scenario: An early cottage competes with the timber chain
- **WHEN** three planks remain and a cottage needs one while the first woodcutter and sawmill are unsecured
- **THEN** the preview shows no spare plank after that cottage, and ordering either timber supplier does not count its protected plank twice

#### Scenario: Materials move between places
- **WHEN** a windmill needs two stones and one travels from shared stock to the gate
- **THEN** its outstanding amount drops once at dispatch, stays stable on arrival and disappears at completion without counting unrelated cargo or recoveries as spendable stock

#### Scenario: Review an order
- **WHEN** a site is paused, resumed or cancelled and a player opens Projects
- **THEN** only active outstanding costs reduce free stock, paused projects remain identifiable, and the player can focus an unfinished site including the founding hall

#### Scenario: Check a rotated proposal on a phone
- **WHEN** a player opens Projects from a rotated preview or from Overview and closes it
- **THEN** the previous screen, target and bearing survive and no supplies, orders or control roles change, even during a projected shortfall

### Requirement: Trace the bread chain by workplace
The Village bread report SHALL expose individual farm, windmill and bakery measurements for today and yesterday and link each record to its workplace without changing priorities or staff.

#### Scenario: An empty bakery has different causes
- **WHEN** flour is absent, a load is booked, or flour is available without a free worker
- **THEN** the site reports input wait, incoming delivery or labour wait respectively, with different guidance, and continuing the simulation records production when baking starts

#### Scenario: Work is paused, blocked or finished
- **WHEN** a user pauses a mill, sets a target, runs out of storage, blocks a gate or leaves completed output waiting for pickup
- **THEN** these states remain distinguishable and every completed site contributes exactly one observation per tick even with an appointment

#### Scenario: Trace yesterday without issuing orders
- **WHEN** a player resumes across dawn and opens the chain from Yesterday on a phone or desktop
- **THEN** the previous day's durations and supper result remain available alongside clearly marked current quantities, including in villages with multiple or missing workshops, and returning preserves the selected day

#### Scenario: Follow the failing stage
- **WHEN** a player selects a stage and opens a particular workplace
- **THEN** the existing site inspector opens there and priorities, movement, staffing and the player's role remain unchanged

### Requirement: Compare two closed workplace days
Village SHALL compare the same food workplace across the two latest completed days without counting an unfinished day or changing an order.

#### Scenario: Check an intervention
- **WHEN** a player opens a particular bakery from the chain, explicitly changes its work priority and reviews it after the next dawn with two closed days
- **THEN** Compare shows dated output, observed duration, working, input wait, labour wait, delivery time and village supper results from each day and keeps these figures on same-build recovery

#### Scenario: Partial or missing records
- **WHEN** a village or workplace is too new for a comparison
- **THEN** a missing day is explained or marked unavailable, a short day shows its observed duration and an observed idle day can show zero output

#### Scenario: Compare safely
- **WHEN** a player opens and closes Compare or changes workplace on phone or desktop
- **THEN** the site and day controls remain usable and viewing the report cannot assign staff, change priorities or switch role

### Requirement: Trace supply delays from Projects
Village SHALL expose site-specific construction and fuel production, delays and two closed days from Projects while preserving the player's plan and orders.

#### Scenario: An empty sawmill
- **WHEN** a mill has no log, a porter books a rack pickup and the mill processes a batch
- **THEN** the report distinguishes missing logs, delivery and production and separates shared logs from racks and mill inputs

#### Scenario: Identify a supplier
- **WHEN** a woodcutter has a full rack or lacks mature trees, a quarry reaches a limit or a site is suspended
- **THEN** the selected site reports the corresponding cause and the player can open that exact supplier from management without an automatic order

#### Scenario: Fuel needs an explicit order
- **WHEN** no batch is ordered, inputs are missing, labour is busy or a batch is burning
- **THEN** the kiln and smith distinguish those situations and record finished charcoal and iron separately from available stock through dawn and save recovery

#### Scenario: Return to the plan
- **WHEN** the player traces supplies from an unplaced plan on desktop or phone
- **THEN** closing the trace restores the Projects page and returning to placement preserves position, rotation, resources and site count
