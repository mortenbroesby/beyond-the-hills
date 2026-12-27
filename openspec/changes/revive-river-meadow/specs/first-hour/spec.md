## ADDED Requirements
### Requirement: Inhabited Village opening
The public Village start SHALL provide six housed villagers plus Runa, a furnished hall, two occupied cottages and a cultivated garden without requiring a tutorial.

#### Scenario: Choosing the planner
- **WHEN** a player selects Village on Easy or Normal
- **THEN** the settlement appears before choosing manual or delegated planning and all six neighbours have a home
- **AND** restoring the planner decision preserves the buildings, residents, inventory and choice

#### Scenario: Independent life
- **WHEN** a player starts as Runa
- **THEN** she remains alone with her original supplies and may explore, camp or found her own settlement

#### Scenario: First meals
- **WHEN** a fresh settlement runs through supper
- **THEN** food is consumed from real stock and the six residents can eat without needing Runa to abandon her journey

### Requirement: A village with work in progress
The Village start SHALL have unfinished housing, a weathered hall, a broken cart and a communal fire.

#### Scenario: An unfinished home
- **WHEN** a player first sees the settlement
- **THEN** a framed cottage with scaffolding and staged materials awaits ordinary builders
- **AND** six people remain housed, four planks are available and the unfinished home provides no beds
- **WHEN** work finishes
- **THEN** the scaffold disappears and two beds become available through the usual housing rules

#### Scenario: The square at supper
- **WHEN** evening falls
- **THEN** the square fire lights beside the benches and the damaged cart has a visibly displaced wheel
- **AND** the visitor, hall entrance and paths remain usable without creating a personal campsite

### Requirement: Optional restoration work
A direct Village start SHALL offer a mill, field and crossing through the mayor in any order, with individual costs, a recommendation and no forced tutorial.

#### Scenario: An independent first order
- **WHEN** the player chooses a project under either planner
- **THEN** the listed materials are spent once, recovered timber goes into the work and the job can finish with ordinary labour
- **AND** completed work provides a working sawmill, cultivable farm or traversable new crossing respectively

#### Scenario: Deferred and interrupted work
- **WHEN** players leave the choice, lack materials or cannot use the site
- **THEN** no stock is spent and the player can return later
- **WHEN** they restore a checkpoint after ordering
- **THEN** the commitment and its cost persist and the same salvage cannot be claimed twice
- **AND** solo founding and the independent river mill remain unaffected

### Requirement: Readable building progress
The player SHALL see construction progress through five distinct model states with deliveries, hammering and cutting tied to real work.

#### Scenario: Watching builders
- **WHEN** a crew builds a home
- **THEN** stakes, foundation, timber frame, enclosure and the finished home appear in sequence
- **AND** workers deliver materials and use a hammer and a hand saw during appropriate stages
- **AND** the finished home is furnished and ready for occupants

#### Scenario: Reduced motion
- **WHEN** reduced motion is enabled or the player pauses
- **THEN** the saw stays at the workpiece without cycling and the build keeps its simulation state

### Requirement: A family at the square
A settled village SHALL occasionally receive a family with skills and luggage, with temporary shelter, permanent housing or departure under explicit player control.

#### Scenario: An offer of shelter
- **WHEN** a travelling household reaches the square
- **THEN** the player can see the pair, cart and belongings and hear their offer
- **WHEN** the player offers shelter
- **THEN** they stay for two additional nights without joining the workforce and cannot extend the visit indefinitely

#### Scenario: A permanent welcome
- **WHEN** the player has two beds together and provisions for both guests
- **THEN** a permanent invitation houses both together and grants the carpenter’s speed benefit and apprentice training
- **AND** these effects survive recovery

#### Scenario: Passing through
- **WHEN** the player declines or time runs out
- **THEN** both guests leave without spending stock and ordinary visitors remain possible
- **AND** the mayor cannot accept the pair without an explicit decision

### Requirement: A portable home
Runa SHALL be able to turn a fire into a tent and store possessions independently of village founding.

#### Scenario: Make a home on the road
- **WHEN** Runa explicitly adds a tent at her fire with one extra log
- **THEN** the fire and food remain, one log is spent and the shelter gives access to sleep, cooking and personal storage
- **WHEN** she packs and pitches again
- **THEN** only the shelter log is recovered and her personal items persist across checkpoint recovery

#### Scenario: Safe storage
- **WHEN** Runa lacks the log, is away from camp or already has a shelter
- **THEN** adding a tent cannot change her pack or camp
- **AND** village storage transfers preserve the public timber reserve and round-trip the original quantities

### Requirement: A permanent personal cabin
Runa SHALL be able to build a timber cabin independently of the village, enter it and improve it with her own supplies.

#### Scenario: Choosing a site
- **WHEN** Runa pays four logs to turn her tent into a permanent cabin
- **THEN** the cabin appears there with a working door, fireplace, bed and private chest
- **AND** she can sleep, cook, furnish and craft while remaining the only inhabitant

#### Scenario: Furnishing a home
- **WHEN** she pays to furnish the cabin
- **THEN** the weapon rack and chosen decoration are visible indoors
- **AND** the furniture, contents and choice persist after save and recovery

#### Scenario: A later village
- **WHEN** Runa orders a hall after building her cabin
- **THEN** she must choose a separate site and the cabin and its contents remain available
- **AND** the village cannot assign her bed or use her stored goods

### Requirement: A recognisable home
The personal cabin SHALL have blue boards and a warm timber door, distinct from village cottages.

#### Scenario: Finding home after settlers arrive
- **WHEN** Runa builds a cabin, restores her journey and later invites settlers
- **THEN** her walls stay blue at each bearing and the front door stays honey coloured
- **AND** ordinary turf cottages in the same scene keep their red siding and olive doors

### Requirement: Independent homestead
Runa SHALL be able to keep hens and grow a kitchen garden without inviting villagers.

#### Scenario: Growing food at home
- **WHEN** Runa explicitly spends two personal boards at her furnished home
- **THEN** a garden and two hens appear by the cabin without blocking entry
- **AND** from the following morning she can bake one oatcake per day from vegetables and eggs

#### Scenario: Keeping the garden
- **WHEN** she restores her journey or later founds a village
- **THEN** the garden, hens and last harvest persist
- **AND** a full snack allowance, repeated collection or being away prevents harvesting without consuming produce

### Requirement: Overnight personal orders
Runa SHALL be able to improve her axe, rod, spear, pack and clothing through three visible levels with a smith independently of village construction.

#### Scenario: Ordering work
- **WHEN** Runa at camp, hall or trading post confirms an affordable improvement
- **THEN** only her own materials and any submitted axe leave her pack
- **AND** no other order or same-day collection succeeds

#### Scenario: Collecting on a later day
- **WHEN** she returns to a service point on a later day, including after saving or founding
- **THEN** she can collect the improvement exactly once, with a full pack preserving an outstanding axe
- **AND** the new tier visibly changes the item and improves its associated action without changing automated village fishing

#### Scenario: Inspecting away from home
- **WHEN** she opens the order book away from service points
- **THEN** she can inspect progress and benefits but cannot spend supplies or collect equipment

#### Scenario: Wearing the collected kit
- **WHEN** Runa walks, chops, casts, visits a room or holds her spear in the cave
- **THEN** the visible kit reflects collected upgrades and the current axe, including after reload
- **AND** other residents keep their own clothing and tools

### Requirement: Chests in proportion
Chests SHALL be smaller relative to the person beside them and retain the same inventory and interaction rules.

#### Scenario: Approaching outdoor treasure
- **WHEN** Runa stands beside a wilderness cache or vault
- **THEN** the closed lid sits below her waist, both locations use the same scale, and opening reveals a hollow detailed box

#### Scenario: Selecting a smaller room chest
- **WHEN** a resident selects a private or public chest in a room
- **THEN** smaller boards and hardware distinguish the lid, the private red and public blue colours remain clear, and the previous selection envelope and storage capacity are preserved

#### Scenario: Room stick beside the chest controls
- **WHEN** a resident selects a chest with the action row clear of the lower-left corner
- **THEN** the joystick sits against that safe edge while narrow screens keep it above the prompt and buttons

### Requirement: Solo rumours and expeditions
Runa SHALL have access to the trail journal, world discoveries and troll cave without a village.

#### Scenario: Exploring from the first morning
- **WHEN** a player on foot follows a rumour in a new journey
- **THEN** she can reach the place within two minutes at normal speed and make a deliberate choice on arrival
- **AND** walking to the arch leaves combat inactive until she chooses to enter

#### Scenario: A solo expedition
- **WHEN** Runa enters the cave from the ruins, saves, resumes and is defeated
- **THEN** she returns with her belongings to the cabin or tent, the fire or her initial meadow as applicable
- **AND** she can resume the same journey without becoming a settlement

### Requirement: Seven early wilderness places
Both openings SHALL offer a reachable lumber camp, waterfall, orchard, hunter cabin, stone circle, cave and lookout.

#### Scenario: Choosing a discovery
- **WHEN** the player follows a lead on either difficulty
- **THEN** a distinct landmark appears before the player chooses its action
- **AND** the lumber camp preserves the cache and a separate recoverable tool, the hunter offers a clue and the circle still offers two exclusive gifts

#### Scenario: Carrying discoveries home
- **WHEN** Runa takes a seedling or silver fly or surveys the lookout
- **THEN** her garden yield, personal fishing window or explored area improves respectively
- **AND** the reward persists without another pickup after recovery or founding

### Requirement: Third morning market
The meadow SHALL offer time-limited personal barter to both openings every third day.

#### Scenario: Travelling day
- **WHEN** the third morning arrives
- **THEN** the cart appears at the square or the post, an arrival cue respects sound settings and the journal offers directions
- **AND** the cart leaves at 19:00 and returns three days later with different stock

#### Scenario: A single bargain
- **WHEN** Runa explicitly accepts an available offer there with the required logs and space
- **THEN** she pays once from her pack, receives the goods and sees that lot sold, including after reload
- **AND** a remote, unaffordable, conflicting, expired or repeated purchase leaves both private and public property intact

#### Scenario: Bringing home supplies
- **WHEN** Runa opens the appropriate cabin action after buying furniture or hens
- **THEN** the kit replaces the material cost once and the room or garden is available as usual

### Requirement: Long casting and fish records
A guided meadow player SHALL be able to play a fish for a measured catch without changing automatic food production.

#### Scenario: An accurate cast and controlled fight
- **WHEN** Runa casts in the band, pulls a fish close and manages the line through its surges
- **THEN** a single fish is landed, its species, size and quality are reported and its best length survives recovery
- **AND** time, rain and the fly can change what takes the lure

#### Scenario: Lost fish
- **WHEN** the line snaps, goes slack or the player stops
- **THEN** no catch or skill is awarded and the next cast starts cleanly

#### Scenario: Ordinary work
- **WHEN** a villager fishes, Runa helps automatically or the player leaves an ordinary cast alone
- **THEN** existing timing and delivery continue without a required prompt

### Requirement: Life after work
The meadow SHALL show evening routines at home and at the independent Lantern Inn.

#### Scenario: Supper and the walk home
- **WHEN** the inhabited village reaches supper and the end of the shift
- **THEN** the square and occupied cottages show evening activity, neighbours travel home and night work can continue

#### Scenario: Evening at the Lantern
- **WHEN** Runa joins Edda at the table
- **THEN** she can get a meal, hear local advice and enjoy music with the existing sound preferences
- **AND** she can leave without buying anything or founding a settlement

#### Scenario: An invited worker waits for the doors
- **WHEN** a guided Runa in a founded village chooses to wait at the inn
- **THEN** village work continues and Runa is still at the inn at opening time, able to join the table

### Requirement: Optional requests from neighbours
An established meadow SHALL present two time-limited personal stories with different ways to help.

#### Scenario: Explicit community help
- **WHEN** a player accepts a current request with available village supplies
- **THEN** the village supplies and reward change exactly once, the speaker replies and the answer persists through a checkpoint

#### Scenario: Declining or missing a visit
- **WHEN** the player declines, waits past the deadline, lacks supplies or remains independent
- **THEN** no payment is made, no penalty follows and later requests remain independent

### Requirement: First gathering
A growing meadow SHALL mark its first ten villagers with a single gathering and a lasting direction choice.

#### Scenario: Room to gather
- **WHEN** at least ten villagers have a square and two free visitors can fit a break before supper
- **THEN** real residents walk there, dance and return to work, with music, food, flags and lanterns visible for the gathering
- **AND** nobody has to attend and no work or order is cancelled

#### Scenario: Decide later
- **WHEN** the player waits past the gathering, restores and selects trade, farming, craft or exploration
- **THEN** only the selected benefit applies, the choice persists and the festival cannot repeat

### Requirement: First-hour guidance and chest replay
The game SHALL describe the current meadow journeys and keep public storage selectable at the smaller chest size.

#### Scenario: Choosing a first activity
- **WHEN** a player opens About and roadmap
- **THEN** the playable guide explains starting choices, optional village decisions, home, travel and fishing

#### Scenario: Public stores after a delivery
- **WHEN** the player builds a warehouse on a legal site, enters the hall or warehouse and selects the public lid
- **THEN** shared storage opens and the player can return outdoors
