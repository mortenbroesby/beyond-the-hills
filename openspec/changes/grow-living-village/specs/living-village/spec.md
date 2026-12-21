## ADDED Requirements

### Requirement: Preserve a named workplace
The village SHALL keep the assigned forager during personal play and resume work on release when eligible.

#### Scenario: Empty hands
- **WHEN** a player takes over a forager and walks away
- **THEN** the hut retains their name, reports personal control and dispatches no replacement or new gathering order

#### Scenario: Loaded handoff
- **WHEN** a player takes over during the return with berries and the hut remains accessible
- **THEN** the forager deposits one basket there before becoming available for manual movement and a separate carrier credits supper only on arrival

#### Scenario: Return and recovery
- **WHEN** a same-build restore occurs during the loaded return or manual control and the player releases or switches residents
- **THEN** the same appointment survives and the worker resumes at the next eligible shift without duplicate goods or roles

#### Scenario: Explicit staffing wins
- **WHEN** a player assigns a replacement or suspends the hut during personal play
- **THEN** release cannot reclaim the old appointment and duplicate or invalid appointments fail restore

### Requirement: Follow one loaf
The economy SHALL move physical loads between workplaces and local consumers.

#### Scenario: Mill demand
- **WHEN** the farm has grain and a reachable mill needs it
- **THEN** a carrier can deliver directly without a hall detour and the player can trace the resulting flour, bread and meal

### Requirement: Cultivate fields
Village and resident orders SHALL share seed costs and growing plots.

#### Scenario: Staggered harvest
- **WHEN** several beds ripen at different times with automatic replant enabled
- **THEN** workers harvest ready crops while others grow and stop sowing when eligible seed runs out

### Requirement: Visible work
The world SHALL reveal production and congestion without a menu.

#### Scenario: Full workplace
- **WHEN** output fills a local store and a carrier comes for it
- **THEN** visible stacks remain until pickup and work resumes as space opens

### Requirement: Delegate economic choices
The steward SHALL honour optional player targets and production and hauling priorities.

#### Scenario: Shortage
- **WHEN** the player raises the priority of flour shipments after a bread shortage
- **THEN** eligible deliveries respond and the next day reports the resulting output and remaining bottleneck

### Requirement: Local specialisation
Professions, geography and adventure rewards SHALL change settlement choices.

#### Scenario: Return from the grove
- **WHEN** a traveller brings back a new seed variety
- **THEN** the player can cultivate it using local skills and land or continue supplying meals through an existing route

### Requirement: Explicit personal handback
A player taking over an appointed forager SHALL retain control without automatically starting garden work.

#### Scenario: Check on the village
- **WHEN** the player opens Village or changes zoom and returns to the same worker
- **THEN** the appointment and personal control are retained until the player switches people or explicitly hands back the job

#### Scenario: Resume job
- **WHEN** the idle forager chooses Resume job
- **THEN** the village view opens, personal control ends and the retained appointment is eligible for normal scheduling

### Requirement: Keep a named fisherman
A finished fisher hut SHALL remember one eligible neighbour across trips, personal control and same-build recovery. A resident may hold only one hut appointment.

#### Scenario: Choose a worker
- **WHEN** a hut opens with eligible neighbours
- **THEN** it selects the most experienced available fisherman, shows their name and allows explicit replacement without taking another hut’s worker

#### Scenario: Supper covered
- **WHEN** stored portions and work underway cover supper
- **THEN** the hut retains its appointment, stops ordering catches and lets the worker help elsewhere until demand returns

#### Scenario: Take over before and after a catch
- **WHEN** a player takes over during a cast or on the return trip
- **THEN** an unfinished cast grants nothing, a caught fish reaches the hall once and the hut waits for the named worker without starting personal gardening

#### Scenario: Return to the bank
- **WHEN** the worker uses Resume job or the player switches residents
- **THEN** the named worker returns to a known fishing bank when free and needed, unless replaced, suspended or removed

#### Scenario: Personal fishing
- **WHEN** a resident fishes independently from shore
- **THEN** personal catches and experience still work without a hut and a personal cast survives replacement of their hut appointment

#### Scenario: Invalid staffing
- **WHEN** a save duplicates an appointment across huts, names a missing worker or gives a hut cast to another worker
- **THEN** restore rejects the inconsistent state

### Requirement: Name the cutter and forester
Village players SHALL be able to keep automatic staffing or appoint an eligible neighbour to a completed woodcutter or forester’s lodge. Each neighbour can hold one workplace appointment.

#### Scenario: Assign without interrupting
- **WHEN** a player changes the appointment while another worker carries a log
- **THEN** the current trip finishes once, the new worker takes the next eligible job, and returning to automatic staffing releases the appointment

#### Scenario: Full rack
- **WHEN** the rack reaches capacity
- **THEN** cutting stops, the named worker can help elsewhere and the same appointment resumes when space and a mature tree are available

#### Scenario: Managed planting
- **WHEN** an active lodge has a marked grove
- **THEN** the forester plants the selected species inside the grove using a seed on arrival and the woodcutter only harvests mature trees

#### Scenario: Starting village
- **WHEN** no active grove is marked
- **THEN** the existing optional fir replanting at a shed works without a lodge and respects stock, protected groves and the rack limit

#### Scenario: Restore and release
- **WHEN** a player restores the same build or suspends or removes a workplace
- **THEN** valid appointments survive restore, duplicate assignments fail validation and the suspended or removed job releases its worker without losing cargo

### Requirement: Optional farmer and harvester
A completed farm SHALL offer independent automatic or named staffing for sowing and tending versus harvesting and returning grain.
#### Scenario: Mixed or named crews
- **WHEN** a player opens Staff and names one or both workers
- **THEN** the inspector shows both assignments and the current job or blocker, each named worker handles their role and any automatic role keeps rotating
- **AND** Runa and workers already appointed elsewhere cannot be selected
#### Scenario: Busy worker, night and shortage
- **WHEN** the chosen worker is busy or resting, no worker is available, storage is blocked or seeds are missing
- **THEN** the farm explains the wait without replacing a named worker or spending seed and resumes when the blocker clears
#### Scenario: Replace, dismiss or suspend
- **WHEN** staffing changes during a field trip
- **THEN** the trip finishes once before the replacement handles that role and Automatic removes only the chosen appointment
- **AND** suspension releases both roles without losing planted seed or grain already travelling home
#### Scenario: Save during harvest
- **WHEN** a player restores during field work or a loaded return
- **THEN** valid appointments survive and each harvested bed yields one physical grain and one returned seed at the hall only
- **AND** duplicate, missing, hero or invalid workplace assignments are rejected

### Requirement: Shared hauling crew
The village SHALL allow independent named or automatic hauling positions from the woodcutter and the hauling post.

#### Scenario: Name one position
- **WHEN** a player opens the crew from either building, chooses a position and assigns an eligible villager
- **THEN** both buildings show the same appointment and current activity, other positions retain automatic cover and neither Runa nor another named specialist can be appointed

#### Scenario: Change a crew in motion
- **WHEN** the player replaces a hauler before pickup or while carrying a load, restores a save or reduces the crew to zero
- **THEN** the original trip resolves once at its physical destination and replacements cannot double book the position or its goods

#### Scenario: Rest, dismissal and shortages
- **WHEN** a named hauler rests or finishes another job
- **THEN** their position waits, other available positions continue, and Automatic, departure and crew reductions release the corresponding appointments

#### Scenario: Keep delivery rules
- **WHEN** the crew serves mills, hall priority or staffed basket collection
- **THEN** existing pickup, cargo size, suspension and delivery rules apply and invalid saved appointments or duplicated trip positions are rejected

### Requirement: Village construction crew
Players SHALL be able to manage one construction crew across the camp, hall and unfinished building sites while leaving the existing automatic opening viable. Runa stays independent.

#### Scenario: Name the crew
- **WHEN** a player appoints up to three eligible neighbours at camp or hall
- **THEN** the same people get first choice of construction across sites, automatic cover fills vacancies, and an idle builder can help elsewhere

#### Scenario: Limit active projects
- **WHEN** the player limits village building labour to one, two or three
- **THEN** new orders respect both the village cap and the site's one-to-three limit, and existing trips finish even if staffing is reduced or replaced

#### Scenario: Five priorities
- **WHEN** several projects compete for available labour or the last unprotected plank
- **THEN** very high, high, normal, low and very low are considered in order with stable ties, skipping suspended, fully staffed and material-blocked orders without consuming their missing loads

#### Scenario: See the work
- **WHEN** the player inspects the crew and a project
- **THEN** appointments, current duties, available loan tools, crew limit, priority and the reason for waiting can be understood without taking control

#### Scenario: Recover or cancel
- **WHEN** work is paused, restored, suspended, cancelled or completed
- **THEN** appointments and priorities survive same-build restore, tools and materials remain accounted for once, conflicting appointments fail restore and foreign builds are rejected

#### Scenario: An unreachable gate
- **WHEN** a queued building has no walkable route to its gate
- **THEN** it waits without booking a new load or loan, explains the blockage and lets the next feasible project proceed

### Requirement: Millers and bakers
The village SHALL allow independent optional miller and baker appointments on completed active windmills and bakeries.

#### Scenario: Name or release a worker
- **WHEN** a player opens Staff at either workplace
- **THEN** they can see the appointment and current work, choose an eligible neighbour or restore automatic staffing while keeping priority, suspension, demolition and bakery recipe controls

#### Scenario: Work and rest
- **WHEN** the appointment is resting or busy, ingredients are missing or output is full
- **THEN** the site reports the blockage without charging another batch, and resumes with the appointed worker when possible

#### Scenario: Change shifts
- **WHEN** a worker is replaced or released with a load or batch in progress
- **THEN** existing work and goods remain with the current worker, including across same-build restore, and the next order follows the new setting

#### Scenario: Staffing safety
- **WHEN** a villager leaves or a site is suspended
- **THEN** the appointment clears, and conflicting, impossible or foreign-build appointments cannot be restored

### Requirement: Bread chain custody
The village SHALL keep one harvest or batch at each gate and supply reachable local demand before public surplus storage.

#### Scenario: Supper with or without a post
- **WHEN** a ripe bed supplies an empty mill and bakery
- **THEN** grain and flour travel directly, a staffed post can dispatch a carrier, producers can deliver independently, and only loaves physically delivered to public stock count for supper

#### Scenario: Capacity and routes
- **WHEN** a destination is occupied, full or unreachable
- **THEN** another eligible destination or public storage may receive the load, otherwise it waits at source, and road travel uses normal movement costs

#### Scenario: Interrupted trip
- **WHEN** a trip is cancelled before pickup or after loading or restored mid-trip
- **THEN** the source, worker or recipient holds each item once, the harvest seed returns once, private stock stays untouched and invalid bookings fail validation

#### Scenario: Follow the goods
- **WHEN** inspecting the field or workshops in either orientation
- **THEN** the player can see local quantities and where a consignment is heading while retaining staffing and production controls

#### Scenario: Supplies shared with other trades
- **WHEN** delivery schedules change the moment a sawmill draws a public log
- **THEN** a resident can keep forge fuel in their pack through a mining trip and deposit it with the ore before refining, with no free fuel or change to sawmill rules

#### Scenario: Supper takes precedence among automatic jobs
- **WHEN** public loaves fall short of the next supper and a completed automatic bakery can work
- **THEN** it gets first access to spare hands after explicit priorities and appointments, preserving the guided opening's 56 meals over seven days

### Requirement: Village field orders
A farm SHALL keep its starter pair and offer optional extra beds with explicit planting orders.

#### Scenario: Choose land
- **WHEN** a player marks a rectangle by dragging or tapping corners on the map
- **THEN** the preview explains availability, confirmation reserves one to six clear reachable nearby cells, cancel leaves the land untouched and competing farms, roads, groves, gardens and buildings respect the boundary

#### Scenario: Change next crop
- **WHEN** a player switches between wheat and barley
- **THEN** planted crops keep their growth and care needs, wheat needs tending, barley ripens more slowly without it and sowing consumes one actual grain seed per bed

#### Scenario: Plan the next round
- **WHEN** repeat, one round or finish is chosen
- **THEN** the farmer staggers sowing in expanded fields, keeps caring for standing crops and delivers harvests through the farm gate, with no repeat harvest on a spent single-round bed or new planting under finish

#### Scenario: Interruption and recovery
- **WHEN** a field is paused, restored, suspended, dismantled or cleared
- **THEN** keep bed state, assignments and goods accounted for once, reject impossible field saves, protect occupied beds and release empty land explicitly

#### Scenario: Follow the work
- **WHEN** a player inspects an expanded farm
- **THEN** the inspector and world show crop progress, policy and actual trips to marked ground in portrait and landscape

### Requirement: Prepare and sow a short garden row
Runa SHALL be able to choose six crops and order a short row with real seed and shared land checks.

#### Scenario: Prepare then plant
- **WHEN** Runa hoes nearby clear ground and chooses a crop
- **THEN** the garden shows the prepared cells, seed cost, duration and use, and only explicit planting consumes matching seed as each cell is reached

#### Scenario: Interrupted row
- **WHEN** movement interrupts sowing, a cell becomes unavailable or seed runs out
- **THEN** completed plots remain, unused seed stays available and no occupied or farm ground is overwritten

#### Scenario: Six harvests
- **WHEN** wheat, barley, turnips, potatoes, flax and herbs mature
- **THEN** grain feeds milling, roots feed supper, bedding and medicinal herbs defer matching warnings, and one matching seed returns per delivered crop

#### Scenario: Resume an order
- **WHEN** saving during sowing or a return trip
- **THEN** same-build restore preserves the order and cargo without duplication and invalid crop state or another build is rejected

### Requirement: Read a bread shift without menus
The world SHALL show current physical inventory on the bread route from gate through hands to the hall.

#### Scenario: Loading and unloading
- **WHEN** a farm, mill or bakery holds a batch and a worker collects or delivers one unit
- **THEN** the matching 3D good leaves or joins the gate exactly when custody changes and the carrier shows the actual cargo, including flour, loaves and biscuits

#### Scenario: Work and idling
- **WHEN** baking starts, pauses, stops or is suspended
- **THEN** the oven reflects processing, reduced motion hides smoke, and waiting goods remain visible without running a job

#### Scenario: Follow delivery
- **WHEN** the village runs for five minutes without inspectors in desktop and phone layouts
- **THEN** the sheaf, sack and bread can be followed to their destinations, the hall shows up to four available loaves and serving supper updates that display without changing simulation results

### Requirement: Visible trade handoffs
Village work SHALL show real materials and distinguish work from travel without opening an inspector.

#### Scenario: Supper and the shore
- **WHEN** a fisher casts, takes a trout home and delivers it
- **THEN** the rod gives way to the carried fish and a hall tray shows up to four fresh fish only after delivery

#### Scenario: Timber and stone
- **WHEN** woodcutters and quarry workers strike, carry goods and deliver them
- **THEN** tools appear at work, the mill shows stored logs and ready boards, and stone appears in hands and on unfinished sites according to deliveries

#### Scenario: Forge and motion
- **WHEN** fuel reaches the furnace and a smith starts work
- **THEN** the batch appears at the workshop instead of in hands, the smith strikes until collection and reduced motion keeps a static pose

#### Scenario: Bread fits the carrier
- **WHEN** a worker takes a loaf and later carries another item
- **THEN** the loaf sits between closer hands, bench loaves keep their size and other loads retain their own scale

### Requirement: Independent workshop orders
The Village inspector SHALL let the player see output, staffing, stock and blockers and change production and haul preferences independently.

#### Scenario: Flour shortage
- **WHEN** a bakery has delivery priority and a different workplace has production priority
- **THEN** the next eligible flour shipment favours the bakery and the separate labour preference remains in force, with no redirection of committed loads

#### Scenario: Pickup and timber queues
- **WHEN** two sources await pickup or two sawmills need the same log
- **THEN** prefer an eligible selected source or mill, falling back when paused, reserved or blocked

#### Scenario: Enough stock
- **WHEN** the chosen target is met
- **THEN** the workshop reports the stop, accepts no new production order for that output, finishes committed work and releases ready goods, and resumes below target or on return to automatic rules

#### Scenario: Save and dawn
- **WHEN** a player restores the same build, removes a workplace or passes dawn
- **THEN** preserve valid settings, reject malformed orders, keep preferences attached to surviving sites and reset daily production only at dawn

### Requirement: Return planning to the mayor after a shortage
Players SHALL be able to interrupt new building orders temporarily and assess whether a change in flour routing fed more villagers.

#### Scenario: Mayor pause and resume
- **WHEN** a player pauses planning with a mayor, saves, restores and resumes
- **THEN** the same mayor retains the elapsed review time and resumes at the next daylight review, while control of Runa, deliveries and workshop orders continue independently

#### Scenario: Matched supper
- **WHEN** identical shortages are replayed with ordinary distribution and with the player favouring a bakery that can return bread sooner
- **THEN** compare actual supper portions, baked loaves and delay time, account for late loads exactly once and keep the result visible the next day, including after restore

#### Scenario: Unattended village
- **WHEN** a mayor runs a fresh valley without intervention for several days
- **THEN** verify construction and food production continue and record the meals served, population and housing without gifts or forced orders

### Requirement: Delegated planning stays autonomous
The game SHALL keep the mayor’s schedule and proposed choice private and vary daylight intervals within fixed bounds without a player pace selector.

#### Scenario: Leave the mayor in office
- **WHEN** the player opens Mayor with a mayor appointed or paused
- **THEN** they see who has authority and how to transfer it, without a countdown, proposed yard, order override or fast expansion control

#### Scenario: Resume a partially elapsed window
- **WHEN** the village pauses, passes through night or reloads during a review window
- **THEN** the remaining daylight budget is preserved and the next review draws from the same bounded sequence even if no project succeeded

#### Scenario: One mayor runs the village
- **WHEN** the player opens Tools, More, the appointed villager or the in-game guide
- **THEN** Mayor leads directly to the incumbent or appointment choices and no separate council is presented
