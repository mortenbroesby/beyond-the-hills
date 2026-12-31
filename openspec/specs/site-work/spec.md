# site-work Specification

## Purpose
Assign workers and lend hammers in a predictable order. When work stops, recall the affected workers and account for each load of cargo exactly once.

## Requirements

### Requirement: Deterministic work assignment
The simulation SHALL preserve the existing eligibility, ordering and load of work at a site.

#### Scenario: Competing work
- **WHEN** a demolition and a chest order can both start
- **THEN** demolition claims the first eligible unappointed worker and fitting uses a remaining eligible worker
- **AND** only the appropriate job borrows a hammer and only the chest takes a plank

#### Scenario: No spare worker
- **WHEN** every eligible worker is busy
- **THEN** work waits without taking a plank or hammer

### Requirement: End work without losing cargo
The settlement SHALL recall related workers and preserve the identities of unrelated jobs.

#### Scenario: Suspension
- **WHEN** a building with workers and pickups is suspended
- **THEN** associated workers return with their loads and unrelated site indices do not change

#### Scenario: Removal
- **WHEN** the same building is removed
- **THEN** workers return their loads exactly once and later destinations shift by one to retain the original building

### Requirement: Read a work shift without panels

The game SHALL make current work, its physical handoffs and the end of a shift observable from the map, with movement and sound tied to actual work.

#### Scenario: From ripe wheat to the receiving board

- **WHEN** a worker harvests wheat and an eligible hauler with handcart research collects the grain
- **THEN** the worker binds the wheat and the hauler visibly loads, rolls and unloads the same load at the actual receiver
- **AND** a hand delivery remains distinguishable and the two-log cart remains intact

#### Scenario: Flour and loaves

- **WHEN** a staffed mill processes grain and a staffed bakery receives flour
- **THEN** grinding, collection, kneading, baking and counter display follow the real inputs, production phases and outputs
- **AND** motion and local sound mark the work without continuing an idle or interrupted operation

#### Scenario: A quiet or paused shift

- **WHEN** the player pauses, mutes sound, enables reduced motion or reloads during a shift
- **THEN** pause freezes the work, mute silences its sounds, reduced motion preserves readable state and restoring does not replay a completed handoff

#### Scenario: Beyond the bread line

- **WHEN** an observer watches another workplace waiting, active, finished or blocked
- **THEN** each supported state is distinguishable through the site, tools, load, motion and sound without opening a panel

#### Scenario: An interrupted cart

- **WHEN** a researched porter is collecting flour and the oven closes before or after pickup
- **THEN** a cancelled empty trip takes nothing and a loaded return still shows exactly one sack until the hall receives it
- **AND** an ordinary producer or unresearched porter continues to carry the food by hand

#### Scenario: An interrupted harvest

- **WHEN** a harvester puts aside the sickle to gather and bind a ripe grain bed
- **THEN** loose stems close between the hands before the tied sheaf is carried, and only the finished harvest grants one unit of grain
- **AND** a cancelled harvest restores the standing crop and a paused or restored bind never repeats a sound
- **AND** roots retain their hoe and produce basket

#### Scenario: One active batch inside and outside

- **WHEN** a miller or baker works on the bread route
- **THEN** the input leaves the waiting shelf for the work surface, grinding follows mill work, and kneading precedes loaves in the hot oven
- **AND** both views show the same phase even after a restore, and a suspended batch returns its input with no finished goods or continuing work sounds
- **AND** completion shows the actual yield including researched bonuses, counting any immediate pickup only once

### Requirement: Hear nearby timber and quarry work

The game SHALL mark an axe bite, sawing through wood and a skip taking its load with distinct sounds local to the work.

#### Scenario: Listen at work
- **WHEN** a resident cuts a tree, a working saw cuts the delivered log or the quarry skip takes on stone or copper
- **THEN** the contact is audible nearby at the corresponding movement or production phase
- **AND** an empty or stopped machine, a distant camera, a muted player and paused time produce no new contact

#### Scenario: Return during a job
- **WHEN** the player restores a shift, changes the view or uses reduced motion
- **THEN** completed contacts are not replayed and the remaining work still corresponds to the same worker, load and production timer

### Requirement: See why a production site has stopped

The map SHALL distinguish a manual suspension from a reported production obstacle and routine waiting at every site with a production shift.

#### Scenario: An undisturbed waiting bay
- **WHEN** a site has no shift sample, awaits an order or worker, reaches a target, grows crops, works or awaits normal pickup
- **THEN** its work bay remains clear and the normal tools and output remain visible

#### Scenario: Stop and resume while watching
- **WHEN** a player suspends a site, saves, restores and resumes it
- **THEN** crossed red rails appear immediately, survive restore and clear on resume
- **AND** the site retains its real input, original entrance and controls

#### Scenario: The supply is blocked
- **WHEN** dispatch reports a missing resource, unavailable route, full store or rack, or unpowered automatic feed
- **THEN** a single ochre rail stands inside the yard until a new observation clears it or the player suspends the site
- **AND** neither rail adds a delivery, obstruction, tap target or hovering marker

### Requirement: Hear furnace work nearby
The game SHALL mark an arriving kiln charge and the forge hammer hitting iron with distinct local effects.

#### Scenario: Charge the kiln
- **WHEN** a real log reaches an idle firing position within hearing range
- **THEN** a short crackle accompanies the charge once, including with reduced motion
- **AND** neither the journey to the kiln nor the return with two charcoal repeats the sound

#### Scenario: Strike under each drive
- **WHEN** the hand, water, electric or steam hammer reaches the iron
- **THEN** one impact accompanies the first sparks of each stroke
- **AND** the lift, held pose, steady reduced-motion view and finished iron are quiet

#### Scenario: Listen through interruptions
- **WHEN** the player mutes, pauses, leaves earshot, suspends a batch, skips time or restores work in progress
- **THEN** no new sound is played for a missed contact or a repeated frame
- **AND** ordinary input return, completion and collection remain unchanged

### Requirement: Read work away from the hut
The game SHALL mark successful staffed outdoor work at the worker's destination.

#### Scenario: Tending a patch
- **WHEN** a forager or forester works at a patch
- **THEN** the worker reaches towards the patch and holds a steady pose under reduced motion
- **AND** a basket filling or new cultivated tree gives a local rustle or soil contact

#### Scenario: Landing a staffed catch
- **WHEN** the worker at a fishery finishes a cast and takes a trout home
- **THEN** one splash accompanies the change from rod to fish at the bank
- **AND** walking to the bank, carrying the fish and unloading it add no splash

#### Scenario: No harvest
- **WHEN** the patch is unassigned, the lodge lacks seeds, a job is suspended or the player pauses, mutes or restores
- **THEN** no cargo or contact is invented and prior contacts are not replayed

### Requirement: Read service buildings from the street
The game SHALL show actual furniture making, school attendance and tavern meals at their buildings.

#### Scenario: Make and deliver furniture
- **WHEN** a carpenter reaches the bench with a plank
- **THEN** the worker planes the board with one tool and a local scrape on the cutting stroke
- **AND** the plank gives way to a single furniture bundle that fits the ordered destination on arrival

#### Scenario: Arrive at school and sit down for a meal
- **WHEN** the first scholar reaches school or the guests begin sharing one loaf
- **THEN** a page turns with the study lamp or a table contact accompanies the smoking tavern flue
- **AND** the cues end with attendance or the meal

#### Scenario: Interrupt the work
- **WHEN** the player suspends a service, attempts an unfunded order, pauses, mutes or restores the game
- **THEN** no new work sound or output is invented and suspended services show the crossed stand
- **AND** reduced motion holds the plane steady

### Requirement: See the independent mill order from the river

The repaired Meadow mill SHALL expose the actual work and uncollected flour at its entrance without taking goods or producing another order.

#### Scenario: Repair and collect the gift
- **WHEN** Runa explicitly fits the recovered hub with a log
- **THEN** the wheel runs and a gift sack waits until claimed
- **AND** an empty repaired mill can turn its wheel without showing or sounding a grinding order

#### Scenario: Watch and recover a paid batch
- **WHEN** Runa hands over one carried grain and a batch is running
- **THEN** visible grain and the moving runner accompany nearby grinding until the order is ready
- **AND** reduced motion holds the runner still, and pause, mute, distance, restore and time jumps do not replay missed contacts

#### Scenario: Return with room
- **WHEN** the finished sack cannot fit in Runa's pack
- **THEN** it stays at the mill through recovery and leaves only on successful collection
- **AND** the hall receives flour only when Runa stores it

### Requirement: Read an engineering order at the winding bench

The map SHALL distinguish the two workshop recipes and show when work cannot proceed without changing the order economy.

#### Scenario: An order waits
- **WHEN** an order lacks a spare plank or copper ingot
- **THEN** a supply rail appears inside the workshop and clears on cancellation or supply
- **AND** suspension replaces it with crossed rails even after restore

#### Scenario: An engineer works
- **WHEN** the worker reaches the workshop and advances a paid batch
- **THEN** only the selected reel or gear turns, tracking actual work with and without power
- **AND** reduced motion holds the equipment still and a nearby listener hears the work and its completion
- **AND** pause, mute, distance, recovery, time jumps and replacement do not replay missed contacts

#### Scenario: An order finishes
- **WHEN** the last work tick pays out
- **THEN** the machine stops and four wire or one gear enters shared stock exactly once
- **AND** restoring a suspended paid order and resuming it does not spend a second input

### Requirement: Follow ordered timber to the firebox

Generator and boiler racks SHALL show actual delivered stock and distinguish a stalled order from a suspended machine.

#### Scenario: Heat comes first
- **WHEN** an outstanding delivery has no assigned carrier and no eligible spare log or no hauling crew
- **THEN** a supply rail appears without consuming the heating reserve
- **AND** it clears on assignment or cancellation, and crossed rails replace it on suspension

#### Scenario: Carry and cancel
- **WHEN** a log is reserved, picked up, saved and recalled
- **THEN** it remains in exactly one place, returns through ordinary storage and makes no delivery sound

#### Scenario: Deliver and burn
- **WHEN** a hauler delivers to a generator, boiler or twin boiler
- **THEN** a nearby listener hears the handoff once and only unburned whole logs remain on the rack
- **AND** immediate consumption can light a grate without losing the handoff
- **AND** pause, restore, mute, distance, replacement and time jumps do not play missed contacts

#### Scenario: Check the controls before managing fuel
- **WHEN** Runa rests, steers and releases the stick on a fresh riverbank
- **THEN** the journal remains reachable with both letters unread and no Later prompt
- **AND** the stick stays anchored at the lower left before and after founding

### Requirement: Follow a root harvest to the gate

Field carrots and potatoes SHALL visibly pass from ripe bed to hands to pantry without changing ownership early.

#### Scenario: Exchange the hoe for a basket
- **WHEN** a farmer finishes digging a ripe carrot or potato bed
- **THEN** the hoe gives way to the correct basket, the standing plants disappear and both hands raise the load
- **AND** the lift gives no produce or seed until work finishes, with a steady pose for reduced motion

#### Scenario: Restore or suspend the lift
- **WHEN** a partly raised basket is restored or the farm is suspended
- **THEN** restore reconstructs the lift and interruption shows the still-ripe bed without a duplicate load

#### Scenario: Deliver beside a full grain store
- **WHEN** a farmer carries the picked basket to the farm gate
- **THEN** the pantry receives two carrot or four potato servings and one mixed seed once, independently of grain storage
- **AND** local soil and basket contacts follow the work without replay on pause, mute, distance, restore or time jumps

### Requirement: Read local public storage from the yard

A completed hall or warehouse SHALL show the supply rail exactly when its public chests have neither a free slot nor room in any existing stack.

#### Scenario: The loading platforms look full
- **WHEN** a warehouse displays 24 items but one blue chest has room for a matching item
- **THEN** the door remains unmarked even if other stores are full
- **AND** private goods never appear on the platforms or contribute space

#### Scenario: The final deposit
- **WHEN** a bread cart delivers at the hall and the public deposit fills the last local stack
- **THEN** the existing unloading sound accompanies the handoff once and the receiving store shows a single rail
- **AND** the hall still shows up to four public loaves across all stores

#### Scenario: Change public capacity while paused
- **WHEN** the last empty blue chest becomes private or a withdrawal frees space
- **THEN** the rail follows current public room without a dispatch tick
- **AND** restoring the store reproduces the goods and rail without replaying delivery

### Requirement: Read the shared hauling crew outdoors

The hauling post SHALL reflect both free hauling positions and live trips without changing the dispatch order.

#### Scenario: An available position
- **WHEN** a completed active post has a free porter
- **THEN** its bay is open and after Handcarts one empty cart stands beside the gate
- **AND** busy positions do not hide another position's availability

#### Scenario: The appointed driver changes
- **WHEN** the only porter leaves, a replacement is appointed and the trip is restored
- **THEN** the cart remains away until that position is free again
- **AND** the original driver delivers once with the normal unloading contact

#### Scenario: No porter can leave
- **WHEN** no porter is free and no delivery is in flight
- **THEN** one rail marks the unavailable crew
- **AND** suspending the post shows crossed rails without adding a delivery, stopping basic hauling or playing a handoff sound

### Requirement: Hear a riverside visit begin
The sauna SHALL signal the first seated guest once per visit using the local nature setting.

#### Scenario: Walk to the jetty
- **WHEN** neighbours walk to an empty sauna during social time
- **THEN** the approach stays quiet and the first occupied frame starts one local steam sound
- **AND** another guest, continued seating or restoring an occupied deck does not repeat it

#### Scenario: Quiet arrival
- **WHEN** the first arrival is muted, distant, paused, skipped or shown with reduced motion
- **THEN** returning to ordinary nearby play does not replay the missed sound

#### Scenario: Leave the deck
- **WHEN** the visit ends normally or the sauna closes
- **THEN** the seats, steam and light clear without a departure sound

### Requirement: Read a drive or battery without its panel
The village SHALL distinguish stopped and disconnected equipment from available equipment without consuming energy to draw it.

#### Scenario: Lose a supply
- **WHEN** an engine or dynamo lacks a boiler, its boiler is suspended or out of fuel, or a dynamo or battery lacks a pole in range
- **THEN** a single rail marks the affected machine until supply returns
- **AND** suspending that machine takes precedence with crossed rails

#### Scenario: Supply without demand
- **WHEN** a connected bank is empty, full or protecting its last quarter, or a supplied drive waits for demand
- **THEN** the rails clear and the charge, reserve and motion agree with the live grid
- **AND** repeated views and checkpoint recovery do not spend fuel or charge

#### Scenario: Start a drive
- **WHEN** a visible resting converter starts turning in nearby ordinary play
- **THEN** one mechanical contact accompanies the start with no repeated sound on continued work or initial restore
- **AND** paused, skipped, reduced, muted or distant starts do not replay later

#### Scenario: District blackout
- **WHEN** a blackout isolates electrical equipment in the test district
- **THEN** a bank or dynamo shows the missing supply rail while a mechanical drive retains its independent steam connection
- **AND** the charge reading and feeder reserve stay intact

### Requirement: Hear nearby work in a crowd
The game SHALL keep coincident trade effects within a shared volume limit.

#### Scenario: Several simultaneous contacts
- **WHEN** distant and close hits of the same kind coincide with hits of other kinds
- **THEN** the closest hit plays once for its kind and different kinds remain audible in proportion to distance
- **AND** the sum of trade source volumes including playing tails stays within two full close hits

#### Scenario: Quiet again
- **WHEN** the player pauses or disables nature sounds and then resumes
- **THEN** trade sources stop without replaying missed contacts and an isolated new hit keeps its normal level

### Requirement: Acknowledge a log at the sawmill

A sawmill waiting for timber SHALL acknowledge a personal delivery immediately.

#### Scenario: Before another simulation tick
- **WHEN** Runa successfully supplies the first log while the mill is waiting for timber
- **THEN** the heading acknowledges receipt, the rack shows the input and the recorded shift stays unchanged
- **AND** a refused handoff or a mill with an unrelated status keeps its current message
- **AND** the world clears the sawmill’s missing-log stop immediately while preserving other stop reasons and suspension
