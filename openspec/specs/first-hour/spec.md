# first-hour Specification

## Purpose
Connect Runa’s first trips to the village through craft lessons, merchant routes and seasonal discoveries. Each choice leaves a lasting outcome after travel and recovery.

## Requirements

### Requirement: Bring a smith's lesson home

Runa SHALL be able to befriend the travelling smith and pass his technique to a resident independently of equipment orders.

#### Scenario: Two visits
- **WHEN** Runa chooses to talk to Sindre at a service point and returns on a later day
- **THEN** he remembers the meeting and offers a lesson through a second conversation
- **AND** same-day repeats, payment, remote inspection and Back cannot earn friendship or alter the lesson

#### Scenario: Teach at home
- **WHEN** Runa confirms a named idle learner at the finished hall after becoming friends
- **THEN** that resident alone learns the technique and can use it in Village view
- **AND** a changed candidate, busy worker, second attempt or remote offer has no effect

#### Scenario: A real charge
- **WHEN** an eligible apprentice and another available worker could smelt the same iron order
- **THEN** the apprentice is preferred and needs ten percent fewer base smelting ticks with unchanged ore, charcoal and output
- **AND** prior or missing study, supply runs, kilns and collection cannot receive a second reward

#### Scenario: Restore the lesson
- **WHEN** returning to the same build after meeting, teaching or starting the charge
- **THEN** the same friend, learner, order and remaining work persist
- **AND** impossible dates, an unearned lesson, multiple apprentices or a hero as learner are rejected

### Requirement: Mark Rowan Pass for merchants

After surveying the watchtower Runa SHALL be able to open a pass by travelling to its far end and explicitly paying one personal log.

#### Scenario: A choice in the hills
- **WHEN** Runa follows the tower clue, surveys and walks the upper trail
- **THEN** the route remains closed until she confirms the shown cost at the far end
- **AND** leaving, arriving without timber, inspecting remotely and a second confirmation spend nothing
- **AND** an opened route survives role changes, founding and same-build recovery while an unsurveyed opening fails validation

#### Scenario: Compare two dispatches
- **WHEN** a qualified village calls the same regional merchant with and without a marked path connected through the watchtower to its hall
- **THEN** the offers and countdown show the connected relay taking 35 seconds at 1× and the usual road taking 70
- **AND** an existing journey keeps its selected route through opening, loss of access and recovery
- **AND** the same cancellation, once-daily receipt, supper, storage and project checks still apply

#### Scenario: Arrive without reopening the journal
- **WHEN** Runa stops at the far end after the survey
- **THEN** the nearby discovery action opens the pass choice and remains available to revisit after marking
- **AND** arrival, inspection and leaving keep the pack unchanged

### Requirement: Return to Rowan Pass together

The marked pass SHALL offer a voluntary return walk from the hall with an available neighbour and a hammer.

#### Scenario: An invitation with a cost in time
- **WHEN** Runa equips a hammer at the hall and confirms a named free neighbour on a connected route with sufficient daylight
- **THEN** both travel on foot and the neighbour is unavailable for another job
- **AND** a missing hammer, stale invitation, blocked route or second invitation sends nobody else and charges nothing

#### Scenario: Interrupted walk
- **WHEN** the player changes roles and restores the same build on the way
- **THEN** the same neighbour continues with the remaining wait and cannot be duplicated by a malformed save
- **AND** cancellation, lost access or timeout sends the neighbour home without signing or moving Runa on their behalf

#### Scenario: Two names on the marker
- **WHEN** Runa and her neighbour reach their separate places at the pass
- **THEN** only an explicit confirmation with the hammer equipped signs both names and starts the return to the hall
- **AND** the same tool remains equipped, the credit persists through recovery and no second signing or trade bonus is possible

#### Scenario: Prepare in the village
- **WHEN** a player uses the inn, skiff freight and hall crafting on a return journey
- **THEN** a packaged replay demonstrates the lodging, cargo transfer, actual tool payment and accompanied walk through handoff and recovery
- **AND** solo visits remain possible without these preparations

#### Scenario: Runa arrives ahead of her companion
- **WHEN** Runa waits at the pass for longer than the ordinary idle delay during a return walk
- **THEN** waiting on the map advances the guest without assigning Runa automatic work in either role
- **AND** cancellation or expiry restores ordinary eligibility for idle help

### Requirement: Read a seasonal stone circle

The River Meadow stone circle SHALL offer a local weather reading and keep a single valley-wide choice through changes of season.

#### Scenario: An unclaimed circle
- **WHEN** Runa follows the clue, inspects the stones and leaves
- **THEN** the seasonal clue and local reading match the real calendar including the next seven days across season and year boundaries
- **AND** no gift is claimed and no action changes the weather

#### Scenario: Two histories for one circle
- **WHEN** Runa takes a loose stone or opens a view beyond the mist
- **THEN** only the chosen gift takes effect and its day is recorded once
- **AND** no space or an already charted horizon leaves the corresponding choice unavailable without recording a visit as a gift

#### Scenario: A different season
- **WHEN** Runa follows the journal back to the circle after the season changes and a same-build reload
- **THEN** both branches remember the chosen gift and original season alongside the new local reading
- **AND** no repeat or alternate gift is possible and a missing, future or unearned choice date fails validation

### Requirement: Choose the future of Violet Wood

Both River Meadow openings SHALL offer a reachable medicinal woodland, independent of the prior discoveries.

#### Scenario: An untouched clearing
- **WHEN** Runa follows the clue, inspects the blooms and walks away
- **THEN** the site remains intact and unclaimed without spending or granting anything
- **AND** a remote player cannot make the choice and the seven prior destinations remain accessible

#### Scenario: Seeds or knowledge
- **WHEN** Runa takes the seed heads
- **THEN** three mixed seeds join the garden supply once, the flowers are gone and herbs still make one remedy
- **WHEN** Runa instead studies the plants
- **THEN** no seeds or remedies appear at the clearing and the flowers remain
- **AND** a real herb harvest shows two remedies in transit and delivers two at the hall with the usual one seed, without changing other crops

#### Scenario: Return after a season
- **WHEN** the player founds a village, changes roles or reloads and returns in another season
- **THEN** the clearing and journal remember the same choice and season with no second or alternate reward
- **AND** invalid outcomes, dates or an unseen claimed site fail checkpoint validation

### Requirement: Visit the Reedbank fishing community

Both River Meadow openings SHALL offer a visit to the Netters without changing the prior eight leads.

#### Scenario: Room beside the river
- **WHEN** a bridge is planned or restored beside the fishing hut
- **THEN** the complete yard retains two clear tiles, including before discovery
- **AND** a legal neighbouring crossing remains possible and Runa can walk to the hut and fish

#### Scenario: Supper or a knot
- **WHEN** Runa inspects the nets and leaves
- **THEN** both choices remain available on a later visit and neither can be taken remotely
- **WHEN** Runa accepts the fish
- **THEN** one fish joins her solo supplies or travels in her hands to the hall, surviving recovery on the road
- **WHEN** she learns the knot instead
- **THEN** her ordinary shore casts take 20 fewer ticks (3.5 seconds at 1×) at the same skill and still yield one catch with ordinary practice and delivery

#### Scenario: Returning to the Netters
- **WHEN** Runa returns after founding, a season change or same-build recovery
- **THEN** the journal and hut remember the choice and its season without a second reward
- **AND** invalid choices, unseen claims and inconsistent dates fail validation

#### Scenario: Meeting the fishers from a rotating camera
- **WHEN** the player rotates around the unmodified Reedbank approach
- **THEN** the hut remains identifiable across the four reference and four intermediate bearings without clearing any harvestable trees

### Requirement: Decide the future of Alder Ford

Both River Meadow starts SHALL lead Runa to a ruined crossing without granting a route by discovery alone.

#### Scenario: An unclaimed span
- **WHEN** a player approaches, inspects, leaves or tries an order remotely
- **THEN** the gap remains impassable and no pack or village materials change
- **AND** the deck, both ramps and two free tiles are protected from building and ordinary bridge work cannot bypass the decision

#### Scenario: Rebuild or reclaim
- **WHEN** Runa pays a personal plank beside the stone
- **THEN** the completed bridge carries Runa across, retaining the building margin through founding and same-build recovery
- **WHEN** she salvages the span instead
- **THEN** one plank enters the pack, open water remains, and the unused margin is released for ordinary village orders
- **AND** a missing plank, blocked deck or full pack prevents the corresponding action without partial changes

#### Scenario: A second season
- **WHEN** Runa returns after a season or the village later builds on a salvaged reach
- **THEN** the journal recalls the original choice without another reward
- **AND** malformed dates, claims without discovery, conflicting work and missing or duplicate restored decks fail validation

### Requirement: Bring a gift home from Birch Abbey

Both River Meadow starts SHALL offer a voluntary monastery visit.

#### Scenario: A traveller at the door
- **WHEN** Runa follows the clue, inspects the scriptorium or walks away
- **THEN** the keeper retains both gifts and a distant order cannot take one
- **WHEN** she accepts the loaves
- **THEN** both enter her pack together or a shortage of room leaves the choice open

#### Scenario: Keep a copy
- **WHEN** Runa takes a manuscript even before founding
- **THEN** no points appear until a scholar works at the House of Learning
- **AND** that first study adds 20 pooled points exactly once alongside ordinary study without purchasing a plan

#### Scenario: Return after a season
- **WHEN** Runa returns after a same-build reload and seasonal change
- **THEN** the journal recalls her choice and the copy's reading status without a second reward
- **AND** malformed or undiscovered claims fail checkpoint validation

#### Scenario: Recognise the bell tower from the bank
- **WHEN** the player rotates around the abbey in summer
- **THEN** the tower and walls remain identifiable across eight bearings without removing harvestable trees

### Requirement: Prepare for winter at Snowstead

Runa SHALL be able to visit the winter village in either opening and difficulty without committing to a reward.

#### Scenario: Room on the trail
- **WHEN** Runa approaches the growers or leaves without accepting
- **THEN** the village remains reachable and no goods or winter rates change
- **WHEN** she accepts the timber
- **THEN** two logs enter her pack together or a shortage of room leaves the choice open

#### Scenario: Straw on winter beds
- **WHEN** Runa chooses the lesson instead
- **THEN** gardens and farms grow at 60 percent of ordinary speed in Normal winter or 85 percent in Easy winter
- **AND** forecasts agree with eligible steps, barley retains half cadence and other seasons are unchanged

#### Scenario: Visit after snowfall
- **WHEN** Runa returns in winter after a same-build restore
- **THEN** the journal recalls her choice and the season of the visit, with no second grant
- **AND** distant orders, invalid choices, dates and undiscovered claims are rejected

#### Scenario: Approaching from a cottage
- **WHEN** Runa walks to either end of the open frontage
- **THEN** she can speak with the growers there as well as at the tavern

#### Scenario: Compare winter forecasts after restore
- **WHEN** either opening restores a Normal winter checkpoint after choosing logs or straw
- **THEN** a full turnip takes 105 seconds at 1× after choosing logs and 88 seconds after learning straw

### Requirement: Predictable field and inventory choices
The game SHALL keep Pack in a stable slot and describe the nearby action and navigation destinations independently.

#### Scenario: Compare inventory options
- **WHEN** the owner compares the current inventory with two trial densities
- **THEN** the study shows the same items and allows selection, move, split, cancellation and reset without accessing saves

#### Scenario: Consult mine help
- **WHEN** Runa opens Guide from the middle mine shortcut
- **THEN** mining instructions, gallery map and gemstones are available and Back returns to the same position
- **AND** the shortcut bounds match the outdoor row

#### Scenario: Select a stack
- **WHEN** a player selects a stack, single item or empty slot
- **THEN** the selected item and equipped tool remain distinguishable, only valid operations can run and cancelling preserves the contents

#### Scenario: Confirm an action
- **WHEN** a player presses, releases or cancels an action
- **THEN** feedback preserves the target and adjacent layout and reduced motion retains the result without travel

#### Scenario: Look through all 24 positions
- **WHEN** Runa opens Pack at 390 × 844 with phone safe insets
- **THEN** all 24 slots appear in five columns without a scrollbar and slot 24 is selectable
- **AND** at 320 × 568 or short landscape she can scroll four columns to reach the last slot without selecting while dragging

#### Scenario: Finish arranging the solo touch pack
- **WHEN** Runa starts moving or splitting an item
- **THEN** Cancel preserves the stack, Smith and Done are inactive during destination choice and Done returns to the world after cancellation

#### Scenario: Choose a visit
- **WHEN** a resident inspects the quiet mill before supper or can greet a neighbour and propose a walk
- **THEN** only the story lead or greeting has primary emphasis and the other choices remain operable without automatic travel or conversation

#### Scenario: Check a full Pack after founding
- **WHEN** the player fills the final space in hall stores and returns to the Pack grid on a phone
- **THEN** the full contents remain accessible and Done is the single on-screen exit to walking

#### Scenario: Compare reduced field feedback
- **WHEN** a reviewer presses the illustrated collection trial repeatedly with motion off
- **THEN** the count updates once per valid action up to capacity without an animated item or a moving hit area

#### Scenario: Know which inventory is open
- **WHEN** a player views a full stack on the phone Pack page next to My chest and Hall stores
- **THEN** the current page is marked independently from the gold transfer action
- **AND** choosing another page leaves the selected stack and village stock unchanged

#### Scenario: Cancel demolition in the building inspector
- **WHEN** a player opens removal for a furnished home and goes back
- **THEN** the same home remains in the village and its orders are still accessible
