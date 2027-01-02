# Beyond the Hills

**Grow a village and follow the grain from a farmer’s field to the supper table.**

The village is open-ended. Send a [hero](README.md#paths-beyond-the-bridge) to find stone, mill magic or ore. Collect gemstones in the [mine](README.md#the-gem-mine).

## A day in the valley

*Future design intent, illustrated with one possible journey.*

At dawn the birches cast long shadows across the red boards of the mill. Two porters pass each other beside a fir on the way to the sawmill. A third follows. You leave the road tool alone for a moment and watch.

Marta comes out of the woods with a log. The end grain flashes as she turns. At the river the saw takes it, and soon a porter steps out with a plank. You follow it past the fork. There are two building sites, and the one you put first has just gained a timber frame. Now you know where the traffic comes from. Perhaps a road past the fir would shorten that trip.

*For the Unity village, see [captures](README.md#captures) and [Play today](#play-today). The expedition below belongs to the longer-term design.*

By midday the first loaves are cooling. A porter loads bread for the expedition while the hero waits by the bridge. You could follow her into the mist. Instead you linger by the oven. For a few minutes the pleasure is simply seeing the place work without you.

She returns at dusk. The baker has two loaves ready and a scout wants to leave for Iron tor. Can the village spare a loaf before supper?

[Visual direction under review](art-direction.md#reference-order) · [Playable settlement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Settlement.png) · [3D roadmap](openspec/roadmap.md)

## Contents

- [How to read this manual](#how-to-read-this-manual) · [Play today](#play-today) · [Who can use a load](#who-can-use-a-load)
- [01–06 · Getting started and exploring](#getting-started-and-exploring)
- [07–12 · People, place and construction](#people-place-and-construction)
- [13–18 · Population, knowledge and ownership](#population-knowledge-and-ownership)
- [19–24 · Labour, resources and infrastructure](#labour-resources-and-infrastructure) · [Normal and Casual](#normal-and-casual)
- [25–30 · Territory, controls and the first session](#territory-controls-and-the-first-session)
- [Nordic art direction](art-direction.md) · [Reading the valley](#reading-the-valley) · [Engineering direction](#engineering-direction)
- [Roadmap](#roadmap) · [Deferred expedition proposal](#the-mill-beyond-the-bridge) · [Current and trial quantities](#two-sets-of-numbers) · [Longer horizon](#the-far-bank-in-winter)
- [Implementation index](#implementation-index) · [Open questions](#open-questions) · [Glossary](#glossary) · [Amending a decision](#amending-a-decision)

## How to read this manual

This is the authority for game mechanics and player intent. The [art guide](art-direction.md) governs visual identity, gameplay geometry and target interface presentation. The numbered player questions carry the agreed intent, including explicit provisional choices. The letters after their names record the original choice only. Use the [implementation index](#implementation-index) to jump directly to any ID. Link to the permanent fragment `#decision-02`, for example, even if a question is reworded. The examples explain the consequences of those choices. Their particular characters, prices, events and presentation are illustrative.

| Reading a claim | What it means |
| --- | --- |
| Design intent | What the game should allow. A decision can be agreed years before it is playable. |
| Current implementation | A specific observation about the [reviewed build](#implementation-index). Check the checkout before relying on it. |
| Proposed demo | One way to test the complete loop. Timings and quantities can change. |
| Later ambition | A direction to keep possible without putting it in the first half hour. |
| Open question | An unresolved detail. An example or a temporary constant cannot settle it. |

### The experience we are protecting

The heart of the game is managing a living civilisation. Shape conditions, watch people respond, intervene where the result matters and let them get on with it. A peaceful valley is a worthwhile place to stay. Improving a journey can be satisfying even if it never leads to a fight.

The Settlers I–III inspire the pleasure of tracing a product through many hands. Heroes of Might and Magic III suggests a landscape full of reasons to take a detour. Majesty inspires adventurers who can make progress while your attention is elsewhere. Black & White suggests looking down on a whole community and then leaning in to see a single task. Stardew Valley and The Guild suggest the attachment that grows when a familiar person has a trade, a routine and relationships. These are touchstones for an original game. You need no knowledge of them to play.

## Play today

[River Meadow](README.md#find-a-home-in-river-meadow) offers a completed village or independent life as Runa on Easy or Normal. Explore as long as you like. A fire and a shelter are optional.

The [free play](README.md#free-play-and-tutorials) example below follows the early village route. Lessons are optional.

**Release rule.** Save and restore within one build only. A new build starts a fresh settlement. Earlier versions have no compatibility guarantee and no migration path.

*Worked example · current implementation · [controls and launch](README.md#build-and-check)*

1. Start with a village and choose **I’ll build** or **Explore as Runa** with Marta planning. If starting alone, choose **Build → Found village** on the phone or **Actions → Found village** on desktop, position the entrance and choose **Confirm site → Call the cart**. When the cart arrives, choose **I’ll build** or **Appoint mayor**. Founding keeps you in control of Runa.
2. If Marta is planning, use **More → Mayor → Take charge** in Village. Press **B**, choose a woodcutter, select clear ground in the meadow and choose **Build here**. Add a sawmill, quarry, farm, windmill and bakery. The hall protects enough planks to start timber production. After the sawmill, two stone remain towards the four needed for the windmill and bakery.
3. Watch workers carry supplies from the hall and bring products back. Press **G** to inspect goods. Press **R**, start at the hall gate and select a workshop. Compare the trip times, adjust the bend and choose **Lay road**. Watch a worker make the trip.
4. Inspect the [farm beds](README.md#the-first-sheaf), choose which job goes first and follow the harvester to the hall. The windmill turns grain into flour and the bakery turns flour into bread. Watch the hall’s stock. A loaf still in a worker’s hands does not count towards the four you need.
5. Check the [bread report](README.md#where-did-the-bread-go) and decide whether you can spare a loaf for a scout.

**Trade as a hero.** Visit the [trading post](README.md#trade-timber-as-runa) to trade timber for stone. She can explore under direct control or wait for a journey without displacing a village worker.

**Send a scout.** [Compare the first crossing](README.md#build-a-crossing) for a specific discovery before ordering it. Open [More → Explore and trade → Adventure map](README.md#paths-beyond-the-bridge) in Village. Scout a destination on your side of the river, or [build a crossing](README.md#build-a-crossing) before sending a worker to the other bank. The worker must bring the find home to change the stock. Returned river notes give Village a [route to the next study](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/AtlasNotes.png) from the adventure map. Compare a loaf sent to the grove for three extra planks with one kept for supper.

**Share the work.** [The mayor](README.md#leave-someone-in-charge) plans homes and workshops while you play or watch. The mayor reviews village needs at varied intervals during daylight. The first check commissions the hall if needed. You can start sooner. The mayor weighs available supplies, housing needs, walking distance and room between yards. Buildings can still stand side by side. Every automatic order refreshes the saved preferences for the next project and nearby clear yards. Open Mayor to see who is in charge. The village announces decisions once orders are placed. The mayor can add a missing supplier when a manual project stalls. Suspending work pauses orders. You keep control of roads, priorities and recipes. Take charge in Mayor until you appoint someone. Existing orders continue.

**Explore for seeds.** [Gather wild seeds and grow firs](README.md#find-seeds-and-grow-a-grove). Each patch can be gathered once. When the last has been picked, dawn can bring one new patch on clear, reachable ground. A farm or garden spends a grain seed to sow, and the next delivery from that harvest returns a seed. Fell a mature managed fir for a log and a fir seed. Leave replanting to the woodcutter’s forester or switch it off and plant by hand.

**Share supper.** Follow the optional [first harvest](README.md#your-first-supper). Check the day report for residents who need a bed or missed a meal. Easy and Normal include a packed first supper. Other meals use fish first and then bread from hall stock, including a portion for your character wherever you are. There is no separate delivery to each house. The mayor plans a two-bed cottage alongside the first timber workshops. Once the six workshops are open, the housing target grows to two beds per elapsed or current day until everyone has one.

**Go underground.** [Enter a working quarry](README.md#mine-and-refine) with a pickaxe. Pack logs for lower levels or save them for smelting. Iron improves tools for personal work and automatic jobs. [Compare trades and exchange tools](README.md#packs-and-tools) at the hall.

**Try a garden.** [Decorate the village](README.md#decorate-the-village) from **More**. [Play as Runa](README.md#play-as-runa) to hoe a short row, try seven crops and place flowers or fence sections beside a workshop. Harvest one ripe square. Watch the grain enter the same hall stock as the farm’s grain. You can also demolish a completed workshop and watch workers salvage the materials.

**Watch construction.** The hall sends one load at a time. A plot stays marked until all its supplies arrive and a villager starts work at the gate. The [foundation, timber frame and enclosure](README.md#captures) show thirds of the labour. The last carrier can do the building. A replacement brings their own tools and experience to the remaining work.

**Try competing orders.** In a fresh valley, pause with **Space** and place a farm and a bakery. Prioritise one before resuming. Only one starting plank is free for those two sites. Switching priority after dispatch affects future assignments. To recall the load, suspend its destination. Resume keeps staged supplies. Cancelling an unfinished site removes it and workers collect its staged supplies at the former gate.

[Current quantities](#two-sets-of-numbers) · [Controls](Assets/Play/ValleyGame.cs) · [Production and roads](Tests/Program.cs)

## Who can use a load

*Design intent · follow a loaf through the intended supply system. See [12](#decision-12), [16](#decision-16), [17](#decision-17), [19](#decision-19) and [20](#decision-20).*

A worker, a destination and an item answer different questions. The town finds someone to do the work. Distribution chooses a useful destination. The item's location and commitment determine who may use it.

| State | Where the item is and who can use it |
| --- | --- |
| Available | A loaf sits at the bakery. A household or expedition can request it. Only one can receive it. |
| Reserved | Still on the shelf, committed to one order. No other order may spend it. Releasing a reservation makes it available where it sits. |
| Carried | The porter has taken it. Neither the shelf nor the receiving pack can offer it. Changing a destination does not move it instantly. |
| Delivered | The receiving party has it and may use it. At a work site a delivered plank might still be waiting for a builder. |
| Installed or consumed | A fitted plank is part of the frame. An eaten loaf is gone. Neither is loose inventory. For a recipe, account for the inputs consumed and the new outputs created. |

**Check the handoff.** Pause with a loaf on the road. Change the route, resume and inspect both ends. The same loaf must reach the hero once, even if the carrier takes a detour. Ownership of money and physical custody of the loaf are different questions.

**Boundary today.** [The hall](Assets/Simulation/Town.cs) records free stock separately from cargo, workshop inputs, waiting outputs and recoveries. A worker carries one job load at a time. [Personal packs](README.md#packs-and-tools) hold 24 ordered slots for stacks and individual tools. At the entrance each resident has 24 additional [private chest slots](README.md#packs-and-tools). Crafting uses the pack first and eligible hall supplies second. The player must retrieve private ingredients before use. An unfinished site tracks staged planks and stone separately. Completed buildings other than the hall can be [dismantled](README.md#demolish-a-building) once their private chests are empty. Packed goods become available for communal use when given to the hall or deposited in a [blue village chest](README.md#go-inside) in any furnished building. A private indoor chest keeps its own 24 slots at that location.

## Getting started and exploring

The first path tells you where people have already decided to go. The first expedition tells you where you might want them to go next.

<a id="decision-01"></a>

### 01 · What can I do in the first minute?

**Hybrid opening (D)**

**Village arrival · 29 December 2026 · Decisions 01, 08 and 27.** The owner wants the village to feel like a fresh start. Players used to inherit letters from the solo journey and had to switch views to explore after appointing a mayor. Begin with an empty inbox and [choose a first activity](openspec/changes/redesign-first-thirty-minutes/design.md#first-morning-in-an-existing-village). Lead construction directly or guide Runa while Marta plans. The schedule for later mail is open to tuning.

**Inhabited start · 27 December 2026 · Decisions 01, 08, 18, 19, 27 and 30.** The hall-only opening left room for building but little sign of an existing community. The owner chose [six neighbours](openspec/changes/revive-river-meadow/tasks.md) for the direct Village start. A turf cottage and a family cottage house them. The square can receive visitors. Two suppers of bread leave time to inspect the garden and choose where to build. Starting alone keeps the existing supplies and two-person invitation. Neither path commits the player to a tutorial.

**One opening amendment · 26 December 2026.** The owner chose [one continuous game](openspec/changes/start-in-river-meadow/design.md) to avoid splitting play across demos. This supersedes direct Village starts, terrain selection and public trials. Keep Easy and Normal. Only explicit confirmation at the shelter starts the village. No deadline applies. Other maps and preset villages remain development fixtures.

**From shelter to village · 26 December 2026.** The owner wants Runa to do the work herself until she chooses to invite others. In the first invitation trial the guests only tended camp. To make their help useful without fixing the pace, try a separate [hall order](openspec/changes/raise-a-meadow-village/design.md) after they arrive. Spend one plank and put these two people to work at the chosen site. Keep [planning](README.md#leave-someone-in-charge) reversible and [personal control](#decision-27) available. The cart load and timing of the handover are trial choices.

**Building by hand · 26 December 2026.** The owner clarified the [solo opening](finding-a-home.md) after the crate trial. Runa arrives alone and does the work herself. Give her enough supplies to start, let her cut more timber, and separate a temporary cooking stop from a conscious choice to settle. Offer invitations only after she has built her home. The cart comes with the invited party. A permanent hall and mayor still belong to a later step.

**Owner amendment · 26 December 2026 · Decisions 01, 11, 12 and 27.** Preserve both immediate construction and the freedom to choose a site. Offer a finished hall at 09:00 for the first route. On the second, previewing a hall costs nothing. Confirming who plans calls the settlers and starts construction after unloading. This supersedes mandatory shelter, letter and separate hall orders. [Founding rules](openspec/changes/found-a-home-with-runa/specs/founding-invitations/spec.md).

**Difficulty amendment · 20 December 2026.** The owner chose [three starts](README.md#difficulty). Easy keeps the original headquarters and a finished crossing. Normal opens with a marked supply camp, no completed buildings and no bridges. The first order raises the village hall for one plank. In resident play the steward orders the hall on the first daytime simulation tick. The crew must still carry the plank and build it. Scouting and fishing are available from camp. No tutorial completion is required.

Hard uses the same camp and workers. As a tuning trial, remove the first packed supper so one [food decision](#decision-18) matters on day one. Keep work speeds, resource yields and hunger consequences unchanged. Check [both roles](openspec/changes/choose-starting-difficulty/tasks.md) before settling the tuning.

Open in direct control of Runa after map and difficulty. Only Runa is directly playable. Keep Village within reach and let players inspect villagers without interrupting them. The first choice is where to put your attention. Commission the woodcutter and follow the hero, then try the opposite order. In both runs the starting crew should make itself useful while you look away. If the hero stands idle until a prescribed building is complete, the opening has lost its point. See [automatic employment](#decision-19) and the [two openings](#the-mill-beyond-the-bridge).

**Direct control amendment · 31 December 2026.** The owner reserves idle time for the player. Runa starts automatic village jobs only in Village view. Following an existing cast still allows reeling. [Decision 27 control checks](openspec/changes/reserve-runa-for-player/tasks.md)

**One protagonist amendment · 21 December 2026.** The previous opening kept every worker playable for flexibility. The owner chose a single protagonist so players can concentrate on Runa while villagers keep working. Runa can gather, fell trees, garden and fish. Selection reveals the worker’s status and practice. Appointments and delegated scouting remain available. [Owner direction and checks](openspec/changes/guide-only-runa/tasks.md)

**Daylight opening amendment · 21 December 2026.** The owner wants every new game to open on the village in daylight, including with a mayor. Runa waits at camp until selected. The opening time applies only to fresh games. [Opening rules](openspec/changes/open-village-in-daylight/design.md)

**Starting hero amendment · 21 December 2026.** The overview prioritised construction and the post offered a later introduction to adventuring. The owner chose a consistent protagonist from day one. Runa begins at camp, separate from the workforce. Other villagers remain playable. [Owner direction and implementation](openspec/changes/start-as-runa/proposal.md)

**One valley amendment · 20 December 2026.** Choosing a role made both paths visible but delayed building. Start above the village and let the player choose a person in the world. [Owner direction](openspec/changes/guide-one-valley/proposal.md)

<a id="decision-02"></a>

### 02 · Do I need roads before anyone can move goods?

**Choose where to lay roads**

Settlers cross accessible ground freely. Walking leaves no visible trail. You choose where a road goes and confirm it to lay a worn earth track. Join separate roads or branch toward another gate. Keep at most one road connection between any two points, including building gates. Dedicated carriers and greater capacity remain longer-term goals.

An unplanned walk is information. Watching boots converge at a ford tells you where a junction might pay for itself. Send timber across an unpaved meadow, improve only the busiest stretch, then compare loads arriving over the same period. The last few yards to the customer still work on foot. A road that accelerates an empty trip may do little for a mill starved of logs. Read [distribution](#decision-17) before blaming the surface.

**Amendment · 20 December 2026.** The original choice E used worn paths to highlight frequent journeys. In the owner’s version 36 playtest, automatic tracks looked like overlapping roads and a second bend could duplicate a connection. The owner requested deliberate placement and at most one road between buildings. Watch carriers to spot demand and preview the journey before committing under [11](#decision-11). See the [version 36 review](openspec/changes/plan-deliberate-roads/tasks.md).

<a id="decision-03"></a>

### 03 · How much of a hero’s journey can I delegate?

**Heroes take orders or travel independently (E)**

Click a destination, queue waypoints or delegate an expedition. The hero can return to resupply. Let the player take over mid-journey and choose whether important encounters pause the simulation.

You should be able to leave a safe trip to the hero while you sort out a shortage. Try taking over at a fork, ordering a return for food and delegating again. You should be able to tell from the party’s direction and remaining provisions which intention it is pursuing. Delegating travel and deciding when to interrupt the player are separate choices. [Encounter orders](#decision-04) apply on the same journey.

<a id="decision-04"></a>

### 04 · Can I intervene during a battle?

**Real-time combat with tactical pause (D)**

Encounters unfold on the same terrain as the village. Units defend themselves. Pause to inspect threats, reposition the party, pick targets or issue ability orders. Resume to see those orders play out.

**28 December 2026 · Safe gem mine (04, 08, 26, 27).** The owner replaced the cave encounters, treasure challenge and battle score with peaceful mineral collecting. The battle design above remains deferred. Walk to the arch before entering. Runa can explore alone from day one, find ladder shafts under loose rocks, descend through varied galleries and collect rarer stones at depth. Return straight to the hall, camp or starting spot from any level. Selling a gemstone never removes the discovery from her journal. See the [mine trial](openspec/changes/explore-gem-mine/tasks.md).

Attention is scarce when two things go wrong at once. If a carrier is threatened while you are inspecting a quarry, self-defence buys time. Pause, order the party to withdraw along the road and look back at the quarry. The quarry should have made no further progress until you resume. A player who prefers to avoid the encounter should be able to recognise the risk in advance under [10](#decision-10).

<a id="decision-05"></a>

### 05 · How does exploring change my economy?

**Interconnected progression (E)**

Food and equipment extend the reach of expeditions. Discoveries introduce industries, people and routes. A new industry changes where the player wants to settle and what the next expedition should seek.

A good discovery changes a decision you could already make. Compare the next destination you can reach before and after the [oven experiment](#the-mill-beyond-the-bridge). Can you point to the ingredient, worker or workshop now in short supply? If the return merely adds a trophy, the outward journey has no economic consequence. [Research](#decision-15) offers another route from an intriguing find to a useful change.

<a id="decision-06"></a>

### 06 · When does magic enter everyday life?

**Progressive low fantasy (B toward E)**

Open with familiar farms, workshops and woodland. Introduce the extraordinary through clues, ruins and rare encounters. A magical settlement still needs skilled craftspeople, food and carriers.

Let players learn what ordinary work costs before asking them to judge a wonder. A strange light by a ruined sluice might invite investigation. If a discovery lets the mill use that water, follow the grain again. Where does it enter? Who carries the flour out? The exception should make the underlying [production chain](#decision-20) more interesting to watch.

[The hill has a baker too](art/folklore-study/README.md) explores three possible encounters. These are proposals for owner review.

## People, place and construction

Follow the route back to its starting point. Who lives here, what does the land permit, and what will it take to put another roof beside the river?

<a id="decision-07"></a>

### 07 · How does my civilisation acquire a distinct culture?

**Cultural exchange (E)**

Start with a human settlement. Other populations enter through exploration, diplomacy and migration. New residents bring building traditions and practical knowledge. A visiting craftsperson might teach a local apprentice a new technique.

A town should look different because of whom it welcomed. Two valleys might start alike. In one, a newcomer teaches a local builder a roof technique. When a later workshop uses that roof, the player should be able to connect it to the teacher or the apprentice. The precise traditions are open. Tie change to [people](#decision-08) and [usable knowledge](#decision-15), so that even a peaceful visit can matter.

<a id="decision-08"></a>

### 08 · What makes one settler different from another?

**Persistent inhabitants (E)**

Give each settler a name, appearance, home, profession, experience, personality and routine. Let deeper stories emerge around particular people through relationships, accomplishments and reputations. The resident you follow can make progress while watched or while you plan. Begin with a garden, then test how preferences could distinguish neighbours.

The pleasure of recognising a porter after a long absence depends on continuity. Follow a woodcutter who leaves the forest for a different trade. When timber demand returns, her old experience should still mean something. A change of clothes can show a new job without erasing the person. [Employment](#decision-19) decides who takes the work. [Personal play](#one-world-at-two-scales) should deepen the same history.

**Meadow friendships · 26 December 2026.** The owner wants individual routines and reasons for villagers to visit each other. Ordinary outings keep two workers available, leaving the first two founders without a social break. Try [after-supper conversations and paired visits](README.md#meet-your-neighbours) in the founded Meadow. Idle neighbours remain available while chatting at the hall. A player can suggest a walk together or leave it to the [work scheduler](#decision-19) when the crew grows. A shared stop builds a memory. The four interests and the number of shared days needed to become friends are [trial choices](openspec/changes/grow-meadow-friendships/design.md).

**The Lantern Inn · 26 December 2026.** The mill gives Runa a reason to return for supplies. The owner also wants a reason to return for company. Try [a standing invitation](README.md#an-evening-at-the-lantern-inn) with a remembered game and an evening story. Leave the keeper independent even when the village surrounds her. [The trial](openspec/changes/gather-at-the-lantern-inn/design.md) gives Runa a free bed. An overnight stay advances the shared clock, with no change to [ownership](#decision-16). Keep invitation frequency and lodging costs open to review.

**The miller’s return · 26 December 2026.** The owner wants places with their own keepers and stories. The shared supper already changed Signe’s table. Try a [longer favour](README.md#the-millers-return) that changes what a neighbour can do. Nils keeps his mill and Runa carries each order herself. The service follows [personal and shared ownership](#decision-16). Keep [the timing and reward](openspec/changes/restore-the-meadow-mill/design.md) open to review.

**One valley amendment · 20 December 2026.** Direct control made movement predictable but left the selected person waiting. Give the active resident a seed-to-harvest routine with an explicit hold. [Owner direction](openspec/changes/guide-one-valley/proposal.md)

<a id="decision-09"></a>

### 09 · Do distant settlements keep running when I leave?

**A continuous world (E)**

Generate a persistent landscape from a seed and populate it with handcrafted encounters and storylines. Distant settlements stay active and connected. Offer River Meadow and Grassy Highlands for both the solo and village openings. Keep temporary settlement tests in developer builds.

Distance should create a planning problem. Leave a stocked settlement working, travel upriver, then check whether the expected goods arrived. If they did not, look for a real interruption such as a blocked [connection](#decision-24). The camera must never be the reason production stopped. A known layout in [the first valley](#the-mill-beyond-the-bridge) makes it easier to tell a design problem from a difficult seed.

**Coast and crossings amendment · 20 December 2026.** The previous fixed bridge guaranteed immediate access to both banks. The owner requested buildable crossings and a landscape mixing hills, a river and the sea. On Normal and Hard start with open water and let the player choose when and where to spend a plank. A completed span opens routes for [heroes](#decision-03), deliveries and [roads](#decision-24). Stone Crown’s river reaches a fishable northern beach. [Implementation and checks](openspec/changes/build-river-crossings/tasks.md) cover the starting layouts. Lakes, desert terrain and sailing remain open.

**River Meadow trial · 26 December 2026.** The 690 × 690 maps gave room to travel but left little continuous open land near the start. In the [founding discussion](finding-a-home.md) the owner chose River Meadow first and then requested a larger map. Try 770 × 770 here, with a broader level clearing in the solo opening. Keep the other presets at 690 × 690 and defer procedural generation. The trial dimensions are tuning.

**Long valleys and fishing amendment · 20 December 2026.** The owner chose ten times each dimension after the starting map trial. Each [690 × 690 valley](openspec/changes/sculpt-fjord-valleys/design.md) has its own connected river and bridge. Keep discovery rewards and mill production independent of river position. The owner added [shore fishing](openspec/changes/fish-from-shore/design.md) as the exception. A resident may fish by choice under [27](#decision-27), or a village may commission a fisherman under [08](#decision-08). A delivered catch feeds one person and spares bread under [19](#decision-19). Keep the farm route viable. Harbour trade remains a [later transport trial](openspec/changes/sculpt-fjord-valleys/design.md#later-harbour-trial).

**River Meadow amendment · 29 December 2026.** Both openings offer Grassy Highlands with its northwest ridge or River Meadow with mostly level fields. The highlands are selected by default. Retire the other three map definitions and the separate Hillside entry. Keep Established village, Electric city and Building rush available as temporary scenarios. On Grassy Highlands in Village mode, reshape clear explored highland plots and fit cottages to gentle slopes. Save the resulting ground with the settlement. Runa runs at her level-ground pace when guided outdoors, including uphill destinations. The slope still matters for worker routes and delivery estimates.

**Developer scenarios amendment · 30 December 2026.** The previous Settings picker made repeatable settlements easy to inspect. In the 30 December scenario and size discussion the owner asked to remove all such starts from regular play while retaining stress tests and future concept trials. Keep the four villages and separate stress checkpoint in developer tools. Ordinary players still choose a landscape and role, including [who plans construction](#decision-18).

<a id="decision-10"></a>

### 10 · What brings danger to my settlement?

**Tension follows ambition (E)**

Keep the starting area relatively safe. A remote supply route may attract bandits, an excavation may disturb a guardian and a frontier post may provoke a neighbour. Show the cause of danger and let peaceful development remain viable.

A player who knowingly opens a mountain pass has made a different choice from one tending fields at home. Try delaying the pass. There should still be useful, enjoyable work in the valley. If trouble does come, the player should understand what exposed the route and where withdrawing or protecting supply could help. [Territorial reach](#decision-25) makes that exposure visible. Relative safety is no promise of invulnerability.

<a id="decision-11"></a>

### 11 · Where can I build and what can I change?

**Bridge approaches · 30 December 2026.** The owner reported a building overlapping a bridge during [River Meadow M3](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#bridge-clearance-detour-within-m3) and asked to keep buildings well away. The previous one-tile minimum left a walking lane. The placement check now keeps two whole tiles clear of building yards so both landings read clearly. Under decisions 09 and 11 this applies in either build order. The lane stays open for roads and walkers.

**Outdoor sawmill amendment · 27 December 2026.** The owner chose to keep the open working floor [on the map](openspec/specs/rooms/spec.md). Under decisions 11, 12, 17 and 27, Runa can approach the mill and explicitly deliver a log or take an unclaimed plank. The mill keeps its public storage capacity and has no separate room. The owner extended outdoor access to the woodcutter, quarry, hauling post, forester’s lodge and fishery. Keep rack transfers outside and start a mine trip separately from the pickaxe. Other buildings keep their existing entry rules.

**Terrain-aware placement (E)**

Use a hidden grid for predictable footprints and navigation. Snap to suitable terrain, roads and neighbouring structures. Allow alignment and rotation where supported. Preview slope, clearance and costs before committing.

A pretty position for a sawmill can be a miserable place to unload logs. Move the preview along the bank, turn the entrance toward a path and check what would need clearing. The player should understand the compromise before paying. Predictable footprints can sit under an irregular village. [Earthworks](#decision-21) may later turn an awkward plot into a useful one. Exact tolerances remain open.

<a id="decision-12"></a>

### 12 · When does a building actually progress?

**Physical construction (E)**

Workers prepare the site and deliver materials in stages. Show the foundation, frame, roof and equipment as they arrive. Allow priorities, pause and cancellation. Specialised crews and supply depots can support larger projects later.

Prioritising the bakery should change the next useful journey. It cannot conjure a roof. Stop the timber halfway and the visible stage should hold. Inspect what is missing, restore the supply and watch work resume. This is how construction makes a bottleneck legible. The [load states](#who-can-use-a-load) distinguish waiting stock from fitted beams. [Current plots](#play-today) compress some of those stages.

## Population, knowledge and ownership

The frame of a house is easy to count. The knowledge and expectations that arrive with a new household are harder to see. Both shape the next decision.

<a id="decision-13"></a>

### 13 · Where do new residents come from and why might they leave?

**Population growth (E)**

Housing, work, provisions, prosperity and safety attract migrants. Specialists can be recruited. Families contribute to growth over time. Show newcomers arriving with belongings. Persistent hardship can lead to departures.

An empty house is a possibility. Whether it becomes a home also depends on the life a newcomer can make there. Invite a specialist to a prosperous but poorly supplied district and watch the pressure on [household needs](#decision-18). A family arriving or packing up tells a story a changing population total cannot. Arrival thresholds and how long hardship must persist are open.

<a id="decision-14"></a>

### 14 · Who can become a hero and what happens after adventuring?

**Heroes with histories (E)**

Heroes can rise from the workforce, join in a tavern or arrive through diplomacy. Practice builds skill. Specialisation, equipment and personal ties shape their roles. Veterans may eventually teach, govern or establish guilds.

Recruiting from within can cost the town a skilled pair of hands. Follow a miller on a first expedition and see how [automatic staffing](#decision-19) copes with the vacancy. If she later teaches a recruit, her former occupation and what she learned abroad should help explain why she is valuable at home. The paths available in retirement belong to the longer horizon.

<a id="decision-15"></a>

### 15 · How do discoveries become usable technologies?

**Innovation and directed research (E)**

Workers improve their craft through practice. Up to three scholars earn Knowledge Points for the village at the House of Learning. Players choose which plans to buy or delegate everyday decisions to the mayor.

Show the reward and any local condition before spending. A carpenter needs a completed sawmill for its plan. A tavern needs the carpenter. River crafts require notes brought home from the far bank. Spending points never orders construction or chooses a regional craft.

**Workshop research amendment · 27 December 2026.** The owner chose two optional rewards after [village trials](openspec/changes/measure-research-rewards/tasks.md). Learn Batch baking after milling to stretch flour when stocking up. Learn Timber framing after Joinery to shorten new building work by a fifth. Leave both choices to the player. [Rules and winter checks](openspec/changes/adopt-research-rewards/tasks.md)

**Knowledge Points amendment · 27 December 2026.** Directed study and its queue made the path to a plan visible but added a separate sequence to manage. The owner chose pooled points, local building requirements and up to three scholars in the research design conversation. This supersedes study paths, including the earlier prerequisites for baking and framing. Both optional benefits remain. [Rules and checks](openspec/changes/bank-village-knowledge/tasks.md)

<a id="decision-16"></a>

### 16 · Who owns resources and what do people buy?

**Mixed economy (B)**

**River Meadow trial · 26 December 2026.** Shared trading alone gave Runa no independent earnings. Give her a separate purse for inn work, purchases and voluntary barter. Existing village trades keep their owner. See the [owner choices](openspec/changes/deepen-runas-life-at-the-inn/proposal.md) approved for P0 and P1 after #213.

Manage essential resources and infrastructure collectively. Inhabitants earn and spend personal money on services, possessions and luxuries. The first demo can exercise the shared economy alone.

Pooling essential supplies lets you plan a bridge without negotiating with every resident. Personal spending gives the baker a reason to care about her life after work. Compare a communal beam committed to the bridge with a coat bought by a household. You should be able to tell which stock or purse changed. [Custody](#who-can-use-a-load) alone does not grant ownership. The boundary between public provision and private purchase needs tuning.

<a id="decision-17"></a>

### 17 · Who decides where a load goes?

**Autonomous distribution (D)**

Route goods directly to consumers when practical, weighing demand, distance and capacity. Warehouses buffer surplus. Optional stock targets, filters, reserves and dedicated routes let the player handle exceptions.

Try a sawmill beside a working building site, then fill the site’s receiving space. Watch the next plank. A direct delivery saves handling when the customer can take it. A store protects production from a temporary lull. A policy can protect scarce inputs without ordering every trip. Exact weights and tie breaks are open. Compare [today’s priority switch](#play-today), which applies at assignment, with [who takes the job](#decision-19).

<a id="decision-18"></a>

### 18 · What do households need to thrive?

**Layered needs (C)**

**Owner trial · 26 December 2026.** The owner wants to see how exploration feels without personal upkeep. Pause [the previous energy rules](openspec/changes/unify-runa-energy/proposal.md) everywhere, including the gem mine. Keep health, voluntary meals, sleep, shift pay and household supper. Runa never uses supplies automatically for fatigue. See the [trial and checks](openspec/changes/pause-personal-energy/tasks.md).

Food, water and shelter sustain everyday life. Variety, clothing, healthcare, leisure and better homes improve wellbeing. Households obtain necessities automatically. Gradual shortages give players time to respond.

The first sign of a poor harvest might be a less varied meal long before anyone lacks bread. Follow a household to see what it can still obtain. Would a shorter route, extra storage or a new source help? A shortage should leave time for that judgment. [Winter](#decision-23) tests reserves and [migration](#decision-13) gives prolonged hardship consequences. The order and strength of penalties are unsettled.

## Labour, resources and infrastructure

A stopped workshop can be short of hands, tools, inputs or a way out. Looking at the building alone will rarely tell you which.

<a id="decision-19"></a>

### 19 · Who assigns a worker to a job?

**Automatic employment with one named forager per hut**

Available workers collect the tools needed for open jobs and change professions as demand shifts. They retain experience. Players influence the workforce by building workshops and supplying tools. Available villagers take turns gathering wild seed, planting, tending and harvesting. Each forager’s hut reserves one worker automatically. Players may choose a replacement there. Choose who orders construction before starting. The player can appoint a mayor or take charge at any time in Mayor. Existing jobs continue.

**Mayor discretion amendment · 21 December 2026.** The former council offered a forecast and expansion selector to coordinate construction, but the owner found the countdown distracting and wanted the mayor to make independent decisions. Under the [owner’s mayor decision](openspec/changes/grow-living-village/proposal.md#autonomous-mayor-amendment), one mayor runs the village. Open Mayor to appoint someone or take over. The mayor privately varies when to review needs within bounds. After the first two reviews, six shorter waits give builders and bakers time to supply the second supper. A blocked review still counts. A pause or reload preserves progress. This supersedes fast expansion under decision 28 and leaves workshop assignments independent.

**Village entry amendment · 27 December 2026.** The owner wants to see the village before deciding who plans it. [Choose responsibility in the world](openspec/changes/choose-mayor-on-entry/tasks.md) when starting with a village, entering Established village or welcoming the cart as Runa. Wait for a decision with time stopped. Keep the current role under [26](#decision-26) and [27](#decision-27). Only an unanswered question returns on restore.

**Mayor amendment · 21 December 2026.** The previous default delegated construction so the village could grow during personal play. It also made that decision for every new player. The [owner’s choice](openspec/changes/choose-village-mayor/design.md) requires an explicit appointment or personal control. Taking charge frees the mayor for other duties. The choice survives a change of view under [26](#decision-26) and a same-build restore.

Choose to expand a sawmill and make the right tools available. Watch for someone to collect one and start work. Then reduce demand and see where that person goes. The player's problem is creating useful opportunities and removing shortages. There is no routine roster to edit. [Site priority](#decision-12) names a destination, [distribution](#decision-17) directs a load and [hero orders](#decision-03) are an explicit exception to ordinary labour autonomy.

**Forager amendment · 21 December 2026.** Automatic jobs kept roster management light, but one familiar face did most garden work. The owner chose shared everyday work and one automatic, replaceable specialist per hut. The specialist tends berries for supper (18), carriers collect them (17) and personal plantings stay private (27). [Owner choices](openspec/changes/tend-forager-patches/design.md)

**One valley amendment · 20 December 2026.** Taking over planning protected a manual layout but interrupted growth on every visit. Keep automatic orders independent of the view and respect explicit pauses. [Owner direction](openspec/changes/guide-one-valley/proposal.md)

<a id="decision-20"></a>

### 20 · How complex do production chains become?

**Progressive production chains (C)**

Early recipes are short and useful throughout the game. Advanced workshops add ingredients, by-products where useful and specialist recipes. The bakery turns flour into bread for both supper and expeditions.

Work backwards from a hungry party. Is the oven busy, is the flour late or has the farm run short of grain? Each link gives you a different remedy. Add an expedition recipe and check that ordinary customers can still receive bread. A new process earns its complexity when it changes the choice at a familiar workshop. See [05](#decision-05) and [the trial quantities](#two-sets-of-numbers).

**Bakery amendment · 27 December 2026.** A second recipe once turned surplus loaves into expedition rations. The owner asked to remove biscuits because they felt out of place. The bakery now makes bread alone. Iron tor takes one loaf. The Great Stave Hall keeps its supper reserve without a separate ceremonial food cost. See [the change](openspec/changes/remove-biscuits/proposal.md).

**Village power amendment · 27 December 2026 (17, 19, 20, 22, 23).** The owner chose [one workshop that grows with the village](openspec/changes/automate-village-mills/design.md). Fit a motor to a staffed sawmill, then add a mechanical feeder to release its operator. Preserve physical delivery and collection. A four-log rack beside the saw and a separate stack of planks tell the player which part of the trip is waiting. The owner asked for connected battery blocks and a working [endgame grid](README.md#electric-city) to experiment with. Stacks show stored energy and join neighbours on their network. A protected quarter is available to feeders because staffed work can continue without power.

**Electromechanical amendment · 26 December 2026.** Short recipes previously led to specialist goods and better hand tools. To let Village players build machinery independently, the owner chose [progressive automation and five production rules](openspec/changes/electrify-village-workshops/proposal.md). Assign the quarry to copper and order smelting, gears and wire at the hall. A staffed engineering workshop makes parts faster. Place poles to connect nearby machinery automatically. Wind and batteries can run a staffed motor. When both fall short, a generator can burn only logs villagers explicitly deliver as fuel (17, 23). The original separate factory was replaced by the sawmill feeder on 27 December (19). The [Village supply trial](README.md#village-copper-and-parts) covers extraction and the hall bench. The [pole trial](README.md#power-poles) connects posts within eight tiles and completed sawmills within six. [Wind and sawmill motors](README.md#wind-power) drive staffed cuts when faster than existing equipment. The [equipment trial](README.md#powered-equipment) covers outdoor equipment with local storage, ordered fuel and physical plank collection.

**Copper amendment · 21 December 2026.** The original iron route gave every tool a single upgrade. The owner wanted exploration and peaceful trade to support both personal crafting and village work. [Copper](README.md#mine-and-refine) adds an optional pickaxe grade between basic and iron. A shared crafting book shows both smelting routes. A resident can hand the upgraded pickaxe to a quarry worker. Iron remains directly accessible. See [craft-copper-tools](openspec/changes/craft-copper-tools/design.md).

**Tool fittings amendment · 21 December 2026.** Copper and iron rewarded shorter work times. The owner asked for distinct uses for brass and gold in personal and village work. [Fittings](openspec/changes/forge-gold-brass/design.md) let a player choose between speed and yield. Brass shortens work and gold improves a pickaxe’s yield. A second quarry stone still needs carrying. Mining, trade and the forge remain available without combat.

<a id="decision-21"></a>

### 21 · Can I reshape the landscape?

**Modifiable terrain (C)**

Slope affects travel and construction. Labour, materials and engineering allow levelling, terracing, excavation, retaining walls, bridges, tunnels and waterworks. Players can eventually reshape routes around natural barriers.

A steep ridge should be a reason to compare a long cart road today with a costly cutting tomorrow. Preview the work under [11](#decision-11). Watch crews and materials arrive, then compare an actual journey across the changed ground. If a blocked slope still carries traffic as if it were flat, the change is cosmetic. Costs, slope thresholds and the behaviour of water remain open.

<a id="decision-22"></a>

### 22 · What runs out and what grows back?

**Configurable resources (Configurable A to C, default C)**

**Woodland amendment · 27 December 2026.** A woodcutter used to replace felled trees until a lodge took over. This kept timber flowing but hid the cost of renewal. In the approved [forestry plan](openspec/changes/sustain-managed-woodlands/tasks.md), only a forester plants for the village. A resident may still plant by hand. Decisions 15, 17, 19, 20, 22 and 27 connect the 30-point plan, staffing and mayor’s first timber reserve. The mayor must establish woodland before exhausting the initial stand.

**Wildlife amendment · 21 December 2026.** The owner [retired woodland visitors and the hill keeper](openspec/changes/remove-ambient-animals/tasks.md). Tended crops grow at their normal rate. Fishing and exploration remain playable.

Normal uses managed replanting and regenerating fish, managed soil and finite mineral deposits with deeper extraction opportunities. Casual favours generous regeneration and abundant minerals. The exact depletion rules remain open.

A player needs time to respond to a thinning wood or an exhausted seam. Compare the visible return of trees with the effort of extending a mine. Should you protect nearby supply, dig deeper or support a [distant camp](#decision-25)? The [mode comparison](#normal-and-casual) changes the pressure on that choice while keeping discovery worthwhile.

<a id="decision-23"></a>

### 23 · How should I prepare for winter?

**Seasonal economy (Normal C, Casual B)**

Normal rewards harvest planning, storage, heating and seasonal routes. Casual keeps seasonal changes gentle. Both offer changing scenery, festivities and opportunities such as a winter crossing to otherwise isolated ruins.

Watch where the last autumn cart unloads. A full barn across an impassable river may be less useful than a modest store beside the village. Compare the route in both [modes](#normal-and-casual). The same cold snap that lengthens one journey might invite another. Check that the player can anticipate the change and recognise when the opportunity will pass. Exact seasonal effects remain open.

<a id="decision-24"></a>

### 24 · How do I move goods over long distances?

**Discovery-driven transport (D built on B)**

Build on roads, carts, barges, canals, sailing ships and lifts. Cultural encounters can introduce specialised techniques. Any magical transport should remain rare and capacity-limited so roads and ports keep their value.

Choose the connection that suits the cargo. A barge can move timber in bulk, yet somebody must get it from the landing to the builder. Follow a load through that transfer and ask whether the quay or the final path limits throughput. A spectacular shortcut should still leave a reason to maintain the [ordinary carrier network](#decision-02). Specific vehicles and capacities are future choices.

### Normal and Casual

*Design intent · Normal is the default. Abundance is configurable along the original A–C range, from generous supply to the mixed limits of Normal. The letters identify options, not numerical rates.*

| Pressure | Normal | Casual |
| --- | --- | --- |
| Resources | Renewing woodland and fish, managed soil, finite deposits with opportunities to dig deeper | More abundant deposits and generous renewal. Whether any particular supply is inexhaustible is open. |
| Winter | Anticipate harvests, heating, stores and vulnerable routes | Gentler consequences and more room to recover while scenery and opportunities still change |
| Reasons to explore | Seasonal passages, festivals and discoveries can reward preparation | Keep those same reasons to explore even when survival pressure is low |

A peaceful player can choose either. [Danger](#decision-10) follows what you attempt. No separate combat difficulty or calendar length follows from this table.

## Territory, controls and the first session

As the town spreads, the player needs to move between a distant claim and a single missing load without losing track of either.

<a id="decision-25"></a>

### 25 · Can I settle beyond my borders?

**Layered territorial influence (D)**

Distinguish wilderness, frontier camps, settled and secured land, contested claims and foreign territory. Remote operations depend on supply and protection. Economic presence can expand influence peacefully. Borders use an optional overlay.

Sending a party beyond a border is different from keeping a workshop supplied there. Establish a camp, watch provisions arrive, then interrupt the route. The player should be able to distinguish a claim from a place the town can actually support. Compare [the winter outpost](#the-far-bank-in-winter). Exact rules for permission and disputes in foreign lands are open.

<a id="decision-26"></a>

### 26 · What changes as I zoom?

**Free rotation at a fixed isometric tilt (B, amended)**

Zoom smoothly and rotate continuously around the current centre. Hold the orthographic tilt and scale unless the player also zooms. Share buildings, characters, props and animations across scales. Guide Runa at garden scale. Keep the current controls at every scale. Open Actions → Build to plan while playing as Runa. For staffing tap the cottage icon and use the portrait in the same spot to return. Keep the person, job, cargo, clock and choice of who builds through both changes. A placement preview keeps its own tools.

Pick a porter beside a distinctive bend. Zoom until you can inspect the load, then pull back. Check that the name shortcut returns to the same person. The same porter should have moved just as far as the elapsed game time permits. Watch the feet, roof edge and tree canopy as you go. Turn twice to see the other bank and twice more to check the original view. The resident and job stay the same. [Engineering evidence](#engineering-direction) sets the limits of what has been tested.

**Camera amendment · 28 December 2026.** The owner chose continuous rotation so players can see between buildings and inspect furniture from any angle. Twist two fingers or hold Q/E outdoors and inside buildings. Release to hold the angle. Room rotation is independent. Retain the four reference views, quarter-turn shortcuts and [screen-relative walking](#decision-27). [Camera checks](openspec/changes/rotate-camera-freely/tasks.md)

**Camera amendment · 20 December 2026.** A single bearing protected orientation across scales. It hid the reverse faces of new models and made it hard to inspect work behind the hall. The owner selected “Rotate in 90° steps around the village while keeping the isometric tilt.” Keep the original opening view and [screen-relative personal control](#decision-27). [Four-view checks](openspec/changes/rotate-village/tasks.md) cover the change.

**Personal play amendment · 19 December 2026.** The first demo deferred direct control to focus on settlement management. The owner’s request to play as an inhabitant and subdivide building tiles brings a small part of that experience forward. Personal actions share the same supplies and clock. The exact subdivision count is tuning.

**Visual amendment · 19 December 2026.** The original provisional angle protected orientation and shared assets while the team tested feasibility. The [approved brief](art/references/nordic/00-Beyond-the-Hills-Art-Brief.md) now requires [symmetric isometric projection](art-direction.md#projection) so footprints and construction stages align. Keep smooth zoom. Exact zoom limits and implementation remain open.

**Control amendment · 19 December 2026.** Pulling back originally provided a shortcut to village commands. It also released a villager when the player was simply looking around on a phone. The owner requested manual dismissal during the phone zoom review. Zoom and pan now preserve control.

**Role and zoom amendment · 20 December 2026.** The player could still lose the stick and personal actions when pulling back because scale selected the interface. The owner chose the existing top Village switch. Keep stick, keyboard, tap walking and the personal interface at all scales. Zooming in while planning also keeps the current role. Preserve explicit Village actions under [decision 27](#decision-27). See [keep-character-zoom](openspec/changes/keep-character-zoom/tasks.md).

**Camera handoff amendment · 21 December 2026.** The previous switch restored a close view for Runa and a wider one for planning. This moved players away from their chosen scale. At the [owner’s request](openspec/changes/keep-character-zoom/design.md#role-handoff--21-december-2026), keep the same zoom range and current scale in both roles. Village keeps the current centre. Choosing Runa brings her back into view. The opening camera and explicit Home and Find me actions keep their own framing.

**One valley amendment · 20 December 2026.** Confirmation prevented accidental dismissal on phones. Preserve the job itself and remove the dismissal step when changing scale. [Owner direction](openspec/changes/guide-one-valley/proposal.md)

<a id="decision-27"></a>

### 27 · How do I know what is happening without opening a panel?

**Travel amendment · 27 December 2026.** The owner chose a [passive activity strip](openspec/changes/anchor-trail-feedback/tasks.md) attached to the pack toolbar. Keep commands separate and clear the message when the task ends.

**Fishing amendment · 27 December 2026.** The owner wants to [join an automatic cast](openspec/changes/join-automatic-fishing/tasks.md) while playing as Runa. Following her from Village lets the same fishing trip continue. Only Runa view offers the timing game. Landing a pull saves time without changing the order, catch or delivery. Cradle the fish close to her body on the walk home.

**Village interiors amendment · 27 December 2026.** The owner wants players to look inside and plan furniture without guiding Runa. Under decisions 11, 12, 13, 17 and 27, [Inside](openspec/changes/plan-village-interiors/proposal.md) opens a finished interior from Village. Leave personal interactions to the visitor. Any free villager may build a confirmed public chest for one spare plank or fit a bed for free. Keep the existing floor limits and household capacity. Preserve the six outdoor workplaces.

**Direct movement trial · 28 December 2026.** The owner wants Runa to stay put when the player taps or clicks empty ground. Steer with the stick, WASD or arrow keys outdoors and inside. Explicit interactions and named journeys remain available.

**Panoramic controls amendment · 30 December 2026.** The owner selected the [destination tab](openspec/changes/keep-runa-controls/design.md#destination-tab-amendment--decision-27) under the right end of the header in founded Meadows after trying it on the lower tray. Tap it, swipe it horizontally or press V to change role. Keep zoom, frame the destination and preserve the planner. On desktop attach the switch to navigation and group playback with time. On phones keep the stick at the lower left. Before founding the portrait still opens care.

**Earlier destination switch · 27 December 2026.** Placing Village view under Actions kept planning explicit but cost an extra tap. The owner [requested a reciprocal icon switch](openspec/changes/keep-runa-controls/proposal.md#destination-switch--27-december-2026). Show the village icon while guiding Runa and her portrait in the same position while managing the village. Keep the switch hidden until founding. The owner clarified that both views share one header. Keep the sky clock, journal with unread count and settings fixed. Use the clock menu for pause, speed and daily report. Reading a letter in Village leaves planning open. Choose Play as Runa for personal activities.

**Founding controls amendment · 27 December 2026.** The top switch separated personal movement from planning under [26](#decision-26). The owner found the automatic HUD change disorienting and [approved keeping Runa’s controls](openspec/changes/keep-runa-controls/proposal.md). Founding now changes who plans without replacing the personal interface. Keep Pack, Actions, the clock, portrait, journal and settings in place. Build, People and Overview gain village functions. Full Village view remains an explicit choice.

**Surface stone amendment · 27 December 2026.** The owner wants Runa to recover after spending the last stone. Give her a permanent flint pick and let her [break boulders](README.md#find-a-home-in-river-meadow) by hand. Inspection and walking leave the rock intact. A completed job pays into the personal pack under decision 16. The forged mining tool under decision 20 keeps its underground role. Try three candidate rocks per 20 by 20 cells and two stone per rock. These quantities are open to tuning.

**World drawers amendment · 26 December 2026.** The owner wants each button to explain its place. Keep single jobs on the [first page of Tools](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/Tools.png) and the sickle for recurring work. Group occasional controls one level down. [More](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/More.png) keeps research and the mayor within one step. See [the drawer design](openspec/changes/group-resident-tools/design.md).

**Threshold amendment · 1 January 2027.** Under decisions 18 and 27, [cross the closed door](openspec/changes/fit-hall-firewood/tasks.md) during a fade through black. Enter places Runa on the inside door tile. Exit returns her to the matching gate. Skip the fade with reduced motion. In the hall, stack outdoor fir between four posts on each side of the door. Keep both racks and the hearth clear of feet and furniture.

**Door controls amendment · 31 December 2026.** Under decisions 18 and 27, [Enter and Exit](openspec/changes/require-door-actions/tasks.md) share the same spot in Runa’s action dock. Steering through a door or tapping its floor never changes rooms. Keep Back for navigation. The hall displays shared timber. Runa’s pack and woodcutter supplies count separately.

**Boot pace amendment · 31 December 2026.** Under decisions 08 and 27, Runa starts walking. Double-tap the [painted Runa](openspec/changes/illustrate-pace-dial/tasks.md) within 350 ms to toggle outdoor running. Show the hint until first contact with the outdoor stick. Later single taps briefly show it again. Leave the picture alone at rest after first use. Reaching around a tree must never turn a walk into a run. A full pull alone stays at the chosen pace. Caps Lock toggles and Shift temporarily reverses it. Direct walking and running keep their pre-slowdown real-time speeds with footsteps following travel. Leave the 14-minute day, other residents and routed orders alone. This replaces the sustained pull and keyboard defaults below. See [boot pace](openspec/changes/restore-boot-pace/tasks.md).

**Touch steering amendment · 30 December 2026.** Under decisions 08 and 27, the owner wants ordinary drags to favour walking. Build speed from a walk and reserve running for a sustained stretch to the edge of the stick. Ease off to slow down and release to stop immediately. Keep full speed and keyboard behaviour. This revises the phone default in Personal travel below. See [touch pace](openspec/changes/ease-joystick-pace/tasks.md).

**Outdoor steering amendment · 26 December 2026.** Under decisions 08 and 27, the owner requested a 10% faster personal run. Release the stick to stop while keeping Runa framed. Leave deliberate panning and careful walking available. The energy trial has since removed the bar. See the [steering and energy trial](openspec/changes/tighten-runa-steering/tasks.md).

**Nearby actions and planning amendment · 26 December 2026.** The owner found energy and the hall action adrift on mobile. Keep the joystick anchored at the lower left. Pair places and people with a consistent named action. Let players compare building purposes and trace study dependencies before assigning anyone. Separate personal experience from school progress and show power for each connected line. Preserve decisions 08, 11–13, 15, 17, 19 and 20. See the [planning journeys](openspec/changes/organise-village-tools/design.md).

**World and journal amendment · 26 December 2026.** The owner found the opening buttons difficult to interpret. Separate actions on the world from optional stories and challenges. Try [illustrated choices](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Actions/Actions.png) with short consequences for camp and gathering. Keep local actions within reach. The book opens a named journal. Reading an invitation leaves the decision to the player. See the [interface review](interface-review.md).

**Player control amendment · 31 December 2026.** The previous fishing handoff left a second takeover step so players could watch an automatic job. The owner asked for control as soon as Runa is selected. Under [26](#decision-26) and 27, stop her automatic approach or unfinished cut on selection. A line already in the water passes directly to the player with Reel and Stop. Keep earned deliveries and deliberate repeat orders. See [Runa’s handoff](openspec/changes/keep-runa-player-led/proposal.md).

**Refreshed nostalgic interface (C with D)**

Use hand-drawn icons, forest green and ivory controls and compact contextual panels. Stacked goods, moving sails and worker behaviour communicate status. Select a building for exact numbers or enable logistics and territory overlays. Let players watch a resident, request a tended bed or move directly. When Runa is selected, wait for the player to choose her next job. Show intent and an explicit way to hand back control after steering.

**Personal travel · 26 December 2026.** Runa previously used the workers’ pace. The owner found crossing the meadow too slow and requested running by default on phones and faster desktop travel. Under [08](#decision-08) and 27, run to outdoor destinations and at full stick or keyboard input. Keep light stick input and Shift with movement keys for precision. Preserve work and autonomous travel speeds. [Timing checks](openspec/changes/run-as-runa/tasks.md).

**Resident inventory trial · 20 December 2026.** The owner requested 20–30 slots so residents could carry supplies and change tools. The previous six-item limit kept transfers simple but forced frequent trips home. Try [six quick slots](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuickSlots.png) over the existing contextual controls and a [24-slot pack](README.md#packs-and-tools). Keep personal ownership under [16](#decision-16). Slot density and stack limits await playtesting. Clothing is deferred.

Look away from the figures in the panel. Can you tell whether grain is arriving, the mill is working and flour is leaving? Then select the mill and reconcile that impression with its counts. If the sails turn through a shutdown or a painted heap always looks full, the picture can mislead. The [three district studies](#reading-the-valley) specify what to look for.

**Village inventory amendment · 26 December 2026.** Under decision 27 the owner chose to remove the Village stock strip. Use [Overview → Food → Goods](openspec/changes/show-village-inventory/design.md) for all shared supplies. Lead with village totals and show availability in the report. Keep personal packs separate. Show shortages in Overview without interrupting play.

**Interaction amendment · 19 December 2026.** The earlier stock strip and proposed minimap put information within reach but competed with watching the valley. The owner asked to hide resources until needed, remove the map and give the expanded panels the character of a classic strategy game with Scandinavian materials. Keep one badge visible at rest. Select a subject directly or open the [command panel](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Commands.png). Keep stock in Goods, hall inspection and construction planning. Navigation uses pan, zoom and Home.

**Personal controls amendment · 20 December 2026.** The owner asked to remove the floating jewel used to locate the selected resident and to make everyday actions available outside the full menu. The portrait and camera follow identify who is under control. Leave the space over their head clear. Keep the badge for planning and infrequent commands. Give routine work a direct route from the world so the player can keep watching the resident and the thing they are working on. This extends [08](#decision-08), [11](#decision-11) and [26](#decision-26) without changing jobs, ownership or movement.

**Role amendment · 20 December 2026.** The single badge kept the valley quiet but hid the distinction between personal work and planning. In the [owner’s role choices](openspec/changes/distinguish-play-modes/design.md#owner-direction), a fresh start offers Resident or Village. Give the resident one prominent contextual action and a tools drawer. Give Village direct access to construction and roads with planks, stone, bread and beds visible. The player chooses construction in Village until returning to a resident, when the appointed steward resumes. Preserve explicit changes of appointment, explicit role changes under [26](#decision-26) and the existing labour and stock rules of [19](#decision-19) and [20](#decision-20). Exact styling remains under review.

**Resident work amendment · 21 December 2026.** The owner wants jobs to repeat without a destination prompt. Tap [the sickle](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWork.png) for Garden, Harvest, Gather or Fish. Tap again to dismiss. Single actions remain in Tools. A meadow harvest travels to the hall or camp. Picking a wild patch supplies seed directly. Keep separate workplace pickup for trades with local stores. Hold and steering interrupt work without discarding a load.

**Proposed phone trial.** The exact control arrangement is open. Try one thumb-sized action beside the portrait. Name the verb and show its target. A tap on an object selects it. With the stick, suggest a nearby object in front of the resident. Keep an explicit selection stable when someone passes. Offer a small choice only when the outcome differs. Keep the same verbs available with mouse and keyboard.

| What Runa sees | What the player can do | What stays protected |
| --- | --- | --- |
| A path beside a fir | Tap the path to walk or steer past the tree | Crossing a square never cuts a tree. Felling requires an explicit order on that tree. |
| A wild seed patch | Select it and press **Gather** | Walk into reach before collecting. Steering away cancels the approach. |
| Clear soil with grain selected | Preview one square and press **Plant** for one seed or **Tend here** for the harvest too. | Ordinary ground taps leave Runa in place. Recheck the square and stock on arrival. A failed or cancelled order costs nothing. |
| Growing grain | Inspect growth. Offer **Harvest** once ripe. | A second tap cannot remove an immature plant. |
| Ripe grain | Press **Harvest** for one delivery or choose **Harvest** as an ongoing focus | Show where the load goes. One crop yields one load, even if another worker arrives. |
| A workshop | Inspect the building, then open its orders if desired | Keep production and staffing under the same village rules. |

If there is no useful action, leave the space empty. If a target is blocked, explain why at the target. A drag, pinch or release of the stick must never confirm an order. Keep the village running through every change of scale. In the mine, require an explicit action to break rock, extract a stone or climb.

**Trial to run.** With guidance off, walk through a busy yard, gather seeds, plant two adjacent squares, interrupt one approach, harvest and deliver to the hall without opening the full command panel. Repeat with a mouse. Check the seed count, cargo destination, target visibility under a thumb and absence of accidental orders. Compare against the current [guided route](README.md#find-seeds-and-grow-a-grove).

**Visual amendment · 19 December 2026.** The old medieval ornament aimed to keep information compact and the village visible. The [approved brief](art/references/nordic/00-Beyond-the-Hills-Art-Brief.md) replaces that styling and the subsequent contemporary direction with a [Nordic interface](art-direction.md#first-interaction). Retain legibility and direct control over site priority. In the target interaction, selecting a plot only inspects it. An explicit action changes the order. The proposed Suspend label describes the existing retention of installed material.

**One valley amendment · 20 December 2026.** Separate roles simplified the two sets of tools but added a handoff. Reveal them by scale, with a shortcut each way and a visible choice to resume gardening. [Owner direction](openspec/changes/guide-one-valley/proposal.md)

<a id="decision-28"></a>

### 28 · How does time pass and what can I do while paused?

**Configurable time (C, configurable)**

**Full day amendment · 31 December 2026.** The owner requested a full 14-minute day and a more substantial founding hall. At 1× each tick takes 175 milliseconds, so daylight, building, walking and deliveries stay in step. One borrowed hammer takes 63 seconds of work to build the hall. Keep fast-forward available. [Timing and construction](openspec/changes/lengthen-founding-day/design.md)

Days, nights, routines and seasons affect work. Keep essential services running through appropriate schedules. Allow orders while paused. Trial settings include 0.5× to 8× speed, 20-minute days and 12-day seasons. Tune through play.

You may want to hurry through a quiet night and inspect a dangerous crossing in detail. Pause while a porter and a hero are moving. Change a priority and give a movement order. Time should stand still for both while the orders are considered. Resume and check their effects. [Tactical pause](#decision-04) shares this clock. Exact schedules and speed presets need playtesting.

<a id="decision-29"></a>

### 29 · Can I build immediately or plan an entire district?

**Contextual building and planning (D)**

Start from terrain or a toolbar. Preview costs and access, drag roads and cancel plans. Support mouse-only play. Blueprint districts, repeat placement, copying layouts and undoing uncommitted edits support larger towns later.

Sketch a road from the quay toward the market. Pull the endpoint back and watch cost and access respond. Abandon the preview and verify that no worker sets out for a cancelled sketch. Once goods are actually moving, [physical construction](#decision-12) and [custody](#who-can-use-a-load) apply. This distinction makes it safe to experiment before committing a town’s supplies.

<a id="decision-30"></a>

### 30 · What should the first half hour feel like?

**An interconnected sandbox (D with C guidance)**

**River Meadow trial · 26 December 2026.** The Normal-only journey gave no gentle way to learn survival. Also offer Easy on foot with the same solo supplies. Winter crop growth remains faster on Easy. Neither difficulty requires managing personal energy during the trial. Ordinary starts remain available. See the [owner choices](openspec/changes/deepen-runas-life-at-the-inn/proposal.md) approved for P0 and P1 after #213.

Offer a handcrafted valley with optional guidance. Let players explore early, ignore objectives and keep playing after the first discovery transforms production. Aim for a satisfying complete loop in roughly 30 minutes. Start in the overview with free play. Both lessons remain optional in the valley.

The meaningful ending is another decision. After the party returns, let the player spend the next morning on village needs or prepare a longer trip. Can they explain why either choice is attractive? Test [both starting orders](#the-mill-beyond-the-bridge) with guidance dismissed. The half hour is a target for understanding the connection between home and expedition, never a clock that ends the settlement.
**One valley amendment · 20 December 2026.** The opening lesson choice helped newcomers but delayed exploration. Offer guidance in play and allow a full day at either scale. [Owner direction](openspec/changes/guide-one-valley/proposal.md)


## Reading the valley

The [Nordic art guide](art-direction.md) supersedes the earlier medieval and contemporary visual targets. The valley belongs to a timeless Scandinavian countryside. Daily work comes first. The previous illustration references are historical. See the [3D review](art-direction.md#reference-order).

The three earlier city-management studies below survive as **gameplay questions**. They test what a player can infer from a district. Their previous illustrations, colour schemes and camera angles no longer direct production. Compare the [current game](README.md#captures) with the [new visual target](art-direction.md#current-assessment) before changing any assets.

### Can you read the timber economy?

Select the riverside sawmill. Keep its forest suppliers, open cutting floor, input piles, outgoing boards and a consumer in the same frame. A round cut end should still read as a log among other workers hauling pale, square planks. The wheel, saw and changing stacks should reveal activity. A compact selection panel can confirm the recipe and progress. Try stopping supply. Can you tell the difference between no timber, an idle saw and no room for boards?

**Compare today.** Follow a [worker](Assets/World/Workers.cs) from the hall to a workshop. Each villager keeps a distinct appearance across jobs. Match their hair and clothing to the People list. Check the selected worker’s task to identify the journey.

### Does the building need those planks?

Frame an active neighbourhood with a market, workshops and the selected bakery. Let stonework, an open frame, scaffolding and a roof reveal progress without opening a menu. In the concept a materials panel distinguishes stone, boards and brick received from quantities still needed. A cart on the way must not fill that panel early. Check [the custody example](#who-can-use-a-load) against the moment the porter unloads.

**Compare today.** Inspect a windmill or bakery while it waits for stone. [Construction progress](Assets/Simulation/Town.cs) separates staged materials from finished work.

### Does a new road change the town?

Preview a shortcut between a quay and market. Keep the proposed line, length and confirmation legible among moving carts and pedestrians. The bridge, barge and port establish the ambition. They are optional scenery for a route test. Compare the same origin, load, destination and demand before and after commitment. Watch the route actually taken, elapsed delivery time and goods delivered over equal intervals. If the mill is the bottleneck, the shortcut need not raise output.

**Measured crossing.** The [second bridge comparison](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#shortcut-comparison-within-3223) follows decisions 02, 11, 12, 17, 20, 24 and 27. It compares an actual loaded trip with the first matching receipt after the deck opens. The walking estimate remains separate from the observed delivery and its route.

**Compare today.** The [preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GateRoad.png) estimates one journey between gates. In the [plank test](Tests/Program.cs), the same load reached its site in 45 ticks on either surface after the decision. A sawmill waiting for logs can still stand idle. A [second route](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SingleRoad.png) between connected points is blocked. The owner chose decorative roads for now. Paving leaves walking speeds, routes and uphill costs unchanged. Dedicated road crews remain a design goal.

## Engineering direction

This is a desktop-first hobby project with commercial potential. Windows and macOS are targets. Small milestones should extend the same game a player can launch on a device. Keep the observation loop short enough for the owner to direct the art.

| Stage | What it establishes |
| --- | --- |
| Original hypothesis | Try Godot 4 with C#, hybrid 2.5D and a fixed orthographic view. Establish whether a shared scene can carry a legible load across zoom levels. |
| [Retired Canvas study](prototype.md) | A scripted trip tested presentation. Its painted slope and time-derived inventory could not validate changing terrain or orders. The visual treatment was rejected. |
| [Current stack](README.md#build-and-check) | Unity with an [orthographic camera](Assets/World/ValleyWorld.cs), [mixed resident rendering](Assets/World/Workers.cs), [terrain](Assets/World/Landscape.cs) and an independent [C# simulation](Assets/Simulation). |

The Unity camera looks along (1, −1, 1). Repeat the [ground-axis check](art-direction.md#what-the-camera-test-showed) in each target build. Keep inventory, assignments and transfers independent of the window. Render their consequences from the same state that the tests inspect. A picture of a pile cannot settle a dispute about inventory. Keep reusable, original source sheets, seeds, import settings and placement inputs. Automate regeneration and alignment where practical. The owner judges the in-game composition. See [asset inputs](Assets/Resources) and [verification conditions](README.md#captures).

**Evidence still needed.** Check a slope behind both a tree and a roof, including foot contact, occlusion and picking. Compare shimmer and silhouette at the same three scales while several carriers overlap. Measure simulation and drawing separately as population grows. Verify Windows and other target hardware independently.

## Roadmap

[About & roadmap](Assets/Resources/Roadmap.txt) is the player roadmap shown in the game. It separates playable features from ideas under consideration and the longer-term vision.

Follow the [village economy and expansion roadmap](openspec/village-economy-roadmap.md) for milestones, acceptance checks and current progress.

Read [Finding a home beyond the hills](finding-a-home.md) for the proposed journey from a night on the road to a village you can leave in trusted hands.

Track the current combination of personal play and settlement work in [A life in the valley](valley-epic.md).

The order below explains the design dependencies. It assigns no tasks.

1. **Current foundation.** [Competing orders](#play-today) test how the town allocates scarce goods.
2. **Current connection.** [Test a shortcut](#does-a-new-road-change-the-town), then follow the bread supply from the bakery to the hall.
3. **Deferred expedition.** [The mill beyond the bridge](#the-mill-beyond-the-bridge) tests whether an outward trip changes the settlement. Stop expanding the demo when that decision is satisfying.
4. **Later ambition.** [The far bank in winter](#the-far-bank-in-winter) tests how the same economy supports a larger world. [Personal play](#one-world-at-two-scales) depends on shared custody and persistent people.

## The mill beyond the bridge

*Deferred expedition proposal · first 30 minutes · one possible playthrough. The agreed format is an open sandbox. These windows illustrate pacing, with no deadline, required build order or forced tutorial.*

| Trial window | What the player might try | What should become apparent |
| --- | --- | --- |
| 0–5 minutes | Settlement first? Commission a woodcutter by the forest, then send the founding hero toward smoke. Hero first? Dispatch the scout straight away and plan the timber yard while the mist clears. | The same initial crew and stores support either opening. Scouting can begin before the first loaf exists. |
| 5–10 | Add a sawmill and quarry. Inspect where free walkers converge. Drag a road along a busy path. | Logs become building supplies. A dedicated carrier and comparable journey times show what the road bought. |
| 10–15 | Supply a farm, windmill and bakery. Select the hero to locate available food and watch the expedition receive provisions. | Both openings now depend on grain becoming flour and flour becoming bread. The guard blocks the crossing, not early exploration. |
| 15–20 | Offer food to the hungry guardian or lead the party through a short encounter. Pause, reposition, attack or retreat. | Peaceful passage has a real supply cost. If the attempt fails, recover at home and try another approach. The village can continue working during an encounter except during a shared pause. |
| 20–25 | Search the old mill beyond the bridge and take a manuscript home. | Finding it and delivering it are distinct events. |
| 25–30 | Ask the scholar about the manuscript and provision another expedition. | An expedition competes with supper for the same loaves. |

Select and inspect goods and destinations, pan, zoom, place and cancel, draw a road, pause and change speed. Try moving the hero directly and delegating a return journey. Guidance should be dismissible, including a hint naming a stalled bakery’s missing input.

### Two sets of numbers

**The current and proposed settings serve different tests.** None of the demo costs, timings, yields, unit counts or encounter prices are commitments.

| Item | [Current implementation](Assets/Simulation/Town.cs) | Proposed demo experiment |
| --- | --- | --- |
| Opening | A completed hall or Runa alone. Both routes leave four planks, three stone and two loaves after funding the hall. Protect four planks and one stone for timber. | Headquarters houses the crew and stores goods. Start with 12 workers, three planks and two stone. Protect two planks for the woodcutter and sawmill. |
| Construction | One plank for a basic workshop or two-bed turf cottage. The four-bed family cottage takes two planks and one stone. Sawmill costs three planks and one stone. Warehouse costs four planks and two stone. Windmill and bakery each require two additional stone. | Six workshops. Each costs one plank. Windmill and bakery each need two stone as well. The starting stone covers only one of them. The quarry supplies the shortfall. |
| Timber | One log yields two planks. | A woodcutter stores up to 18 logs. One hauler by default supplies sawmills on demand. A sawmill yields two planks per log. |
| Food | One grain yields one flour, then two loaves. | Farm supplies grain. Windmill converts one grain into one flour. Bakery turns one flour into two loaves, with a third every second batch after Batch baking. |
| Travel food | One loaf provisions a trip to the grove or tor. | Reserve two loaves for the trip and two more to negotiate passage. |

The old short scenario is superseded. The roughly 30-minute session is the target for testing [30](#decision-30). It is not a description of today's play time.

### Recovery and validation

- Spend the unprotected plank first. Can you still start timber production? Change the build order, interrupt construction and check for stranded stock. Keep hauling possible through job changes without assigning a named carrier.
- **Proposed cancellation.** Release unused reservations and have a carrier return delivered but unused material. In-flight goods must remain accounted for. The [current recovery rules](README.md#demolish-a-building) return all paid planks and stone, public stock and reusable furniture at the gate.
- Ask an uncoached player to [follow a loaf](#who-can-use-a-load) during a road change and try each crossing. Can they retreat, recover and continue without accepting guidance?
- After the return, ask what changed, where the party can now go and why someone might still choose bread. If the answer is only “the quest is complete”, revisit the reward.

Use River Meadow and its standard supplies for this comparison. Defer world generation, household simulation, wages, full seasons, scarcity settings, advanced construction, other cultures, generational play and personal progression.

## The far bank in winter

*Later ambition · one possible consequence of [07](#decision-07), [23](#decision-23), [24](#decision-24) and [25](#decision-25).*

A frozen channel opens a short route to ruins. A visiting craftsperson knows how to move timber over the ice. A player who sends crews across must decide where to store food before the thaw. If the landing becomes a permanent outpost, the winter saving may justify a barge service in spring. Watch what that commitment does to the supply of boards at home.

A peaceful player could trade for the knowledge, bring the party back before the thaw and leave the far bank unsettled. The winter trip has still changed what the town knows. Over generations a local apprentice might pass the technique on. No particular encounter, profession or transport bonus is fixed by this example.

### One world at two scales

The [first trial](openspec/changes/guide-one-valley/tasks.md) of [One valley, two scales](valley-epic.md#one-valley-two-scales) builds on `5c411b8`. Distinct personal interests and longer plans remain open.

Runa can walk, choose repeating work or tend a garden while villagers keep their jobs. Use the stick, WASD or arrow keys for continuous movement at any bearing. Stick displacement controls speed. Steering takes over from an active route, stops on release and follows the camera axes at every zoom. The next routed order rejoins the grid from the saved position. Grid diagonals project straight across the screen. Keep built roads on the two isometric axes. Walking leaves the ground and its details intact. Villagers anticipate passing traffic and step sideways, including around the controlled resident. The camera and walking poses follow the same interpolated foot positions between simulation ticks. The [walking rig](Assets/World/WalkingRig.cs) alternates support and swing with a continuous cycle of about 1.6 steps per second on visits and up to 1.9 on errands. Local spacing leaves delivery times and custody unchanged. A dense crowd can still overlap. If carrying cargo, the worker returns it first. Each building yard covers three walking steps in each direction. Divide each step in two for 36 garden squares in the same area. Select a single square on the ground and confirm placement. Building anchors can shift by a full step. Every square under their yard must be clear of planting. Roads reserve one step of width for access and may follow the front strip of a building yard. Trees and wildflowers yield to occupied ground. The [grid](Assets/Simulation/GridFootprint.cs) defines the bounds for building previews, worker routes, planting and scenery. Decorate lets players place flowers, fences and stones directly without assigning a worker. Its Clear tool protects grain. Planting grain costs one seed. Growth takes 30 simulation seconds. Harvest into a personal pack or carry the grain home. Switching views leaves the current order intact.

Later you might follow a daily routine, learn a profession, form relationships or help at a workshop. Returning to strategy leaves the same settlement running. Use the same people, terrain, assets, work orders and stocks. No separate personal game or art set is planned for the first demo.

Once players understand the first expedition, a useful later test is to take control at the bakery. Collect one available loaf in person. The communal count must fall by one and the next porter cannot collect that loaf again. Compare [08](#decision-08), [26](#decision-26) and [27](#decision-27). The scope of direct workshop intervention remains open.

## Implementation index

[Player control of Runa](openspec/changes/keep-runa-player-led/tasks.md) · Decisions 26 and 27. Switch roles before reaching the bank, during a cast and after a catch to check the handoff.

[Developer village scenarios](README.md#developer-village-scenarios) · Decision 09. The [packaging change](openspec/changes/archive/2026-12-30-isolate-village-scenarios/tasks.md) revises the title Settings and test routes reviewed at `994ae407`.

[Settling together](README.md#leave-someone-in-charge) · Decisions 08, 11–13, 17–18, 27–28 and 30. The square identifies the shared cottage before admission. A planner follows the carpenter when the move-in walk starts. See [the family replay](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#verification-order-for-23).

[Household day](README.md#village-square) · Decisions 08, 13, 18, 19, 27, 28 and 30. Free neighbours seek friends, favour the Lantern in rain when time permits and return for supper. Follow [Olav’s household](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#verification-order-for-22) through a shift and a reload. At 20:00, [supper collection](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#supper-collection-checks-within-311) shows each diner’s recorded portion while work continues.

[Neighbour wishes](README.md#meet-your-neighbours) · Decisions 08, 13, 18, 19 and 27. Residents remember their first qualifying shared visit, batch or home build across job changes in a founded Meadow. See [the player replay](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#verification-order-for-21).

[River network](openspec/changes/rebuild-river-network/design.md) · Decisions 05, 06, 11, 12, 20 and 27. In both River Meadow starts the eastern river joins the northern river above the village. The bed determines wet cells, shore access and crossing sites. Scenario maps retain their authored geography.

[River and meadow reset](openspec/changes/shape-living-valley/tasks.md) · Decisions 05, 06, 11, 12, 20 and 27. Both starts use the earlier meadow and ordinary cabin. The hill baker and elevation tools are retired. [Fitted crossings](README.md#build-a-crossing) span the curved river. Bank access still requires a completed bridge.

[The bread-only bakery](openspec/changes/remove-biscuits/tasks.md) revises the production and expedition examples from `1475b14e`. A loaf provisions Iron tor. The civic opening retains the two-supper reserve.

[Village electricity](openspec/changes/electrify-village-workshops/tasks.md) under decisions 17, 19, 20, 22 and 23 starts with [Village copper and parts](README.md#village-copper-and-parts). The [personal route](README.md#mine-and-refine) remains available. See the [supply checks](Tests/CopperSupplyChecks.cs) and Mac scenarios `village-copper`, `power-poles` `wind-power` and `utility-yards`. See [connection checks](Tests/PoleChecks.cs) for the pole trial.

[Electric city](README.md#electric-city) extends the electricity trial under the same decisions. The temporary district tests a river generator, evening lamps, assisted food work and a separate chilled catch. [Trial checks](openspec/changes/trial-electric-district/tasks.md) track in-game verification and remaining balance questions.

[Personal health](README.md#runas-day) ([trial checks](openspec/changes/pause-personal-energy/tasks.md)) and [Lantern visits](README.md#work-and-company-at-the-lantern) exercise decisions 08, 16, 18, 19, 27, 28 and 30 in the Meadow journey. [Player and simulation evidence](openspec/changes/play-a-day-at-the-lantern/tasks.md) covers work, voluntary sharing, a mission and friendship. Village coins and personal earnings remain separate.

[Growing the village](README.md#growing-the-village) tests decisions 11–14, 16–18, 20, 23 and 27. The square supports 32 neighbours plus Runa. An optional bed goal guides delegated construction. The [dawn forecast](openspec/changes/forecast-dawn-visitors/tasks.md) accounts for supper before suggesting a bakery order review. [Guest supply](openspec/changes/follow-guest-supply/tasks.md) follows the shift through to an explicit welcome. [The comparison](openspec/changes/grow-square-households/tasks.md#village-economy-roadmap--3ci) uses ordinary supplies and individual invitations.

**Permanent homes amendment · 26 December 2026.** Under decisions 11, 12, 13 and 27 the owner retired the [carpenter’s bunk order](openspec/changes/archive/2026-12-27-upgrade-cottage-bunks/proposal.md). The [approved cottage plans](openspec/changes/fit-village-architecture/design.md) give each home a fixed capacity. Keep tables, private storage and household membership. Any future upgrade must change the architecture visibly.

[Household fittings](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#household-fittings-within-w3) tests decisions 11–13, 17 and 27. Both six-bed homes now show the same signs of occupancy as the cottages. All four household views lead to **Meals and homes**. Furnishing leaves capacity unchanged.

[Riverside visits](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#riverside-sauna-within-w3) test decision 18. During social time, up to two neighbours sit on the sauna jetty. The light, steam and first hiss follow their arrival.

[Household growth trial](README.md#family-growth) tests decisions 13, 16–18, 20, 23 and 27. The owner selected automatic household growth with secure beds and food on 21 December 2026. The [dawn forecast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FamilyDawn.png) protects a visitor’s place and separates diners from adults. The two-dawn threshold, spare bed and four fed nights are [trial values](openspec/changes/welcome-at-square/tasks.md#village-economy-roadmap--3b) pending playtest.

[Hall proportions and building portraits](openspec/changes/lengthen-village-hall/tasks.md) extend the single founding hall at `a6dcf00` for decisions 11, 12 and 27.

[Runa-only control](openspec/changes/guide-only-runa/tasks.md) updates decisions 01, 08, 14, 19 and 27 after `388a999`.

[Starting as Runa](openspec/changes/start-as-runa/tasks.md) updates the opening at `257070f` for decisions 01, 03, 14 and 26.

[Shared gardening and the forager’s hut](openspec/changes/tend-forager-patches/tasks.md) extend the scheduling policies at `22e555e` for decisions 17–20 and 27.

[Field orders](openspec/changes/lay-out-farmsteads/tasks.md) extend decisions 17, 19, 20 and 27. A player-built farmhouse starts empty. Choose wheat, barley, carrots, potatoes or [introduced turnips](README.md#ember-turnips) and paint reachable squares within a twelve-tile radius of the door. Farmers till the marked grass before sowing. The [open field](openspec/changes/soften-paths-open-farms/tasks.md) follows the painted squares without automatic fences. The River Meadow mayor leaves one tile between farm ground and neighbouring building yards. Nearby crews can help. Wheat trades a tending visit for faster growth. Barley takes twice as long without a care stop. Both draw on grain seeds and pass through the same gate. [Carrots and potatoes](openspec/changes/grow-root-crops/design.md) use the garden’s mixed seeds. Carrots grow sooner and feed two. Potatoes take longer and feed four. The [two-handed lift](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#root-crops-within-w3) replaces the plants during the last part of digging. The crew returns the seed and credits supper portions when the basket reaches the farm gate. Harvest leaves the ground ready to sow again.

[One loaf](openspec/changes/grow-living-village/tasks.md) connects decisions 17, 19, 20 and 27. Producers and post carriers can move grain and flour directly between gates. A harvest or finished batch waits at its source until pickup. Ingredients in transit or held at a workshop are counted once and cannot be spent from the hall. Only delivered loaves can feed the village. Compare the same trip over grass and a marked road at equal walking speed.

The [visible bread route](openspec/changes/grow-living-village/tasks.md) follows decisions 12, 16, 17, 19 and 20. A farmer [gathers and binds the grain](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#grain-binding-checks-within-311) before taking it to the farm gate. A sheaf, flour sack or loaf moves from a loading bench to the worker’s hands at pickup. After Handcarts, a [hauler](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#food-cart-checks-within-311) takes the same single unit by cart. Decisions 17, 20 and 24 retain the same batch sizes and travel times. The [millstone, sails and rolling pin](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#mill-and-oven-checks-within-311) follow the remaining work on the batch. The bakery keeps waiting flour on the side bench, rolls the dough at the front and displays the baked loaves there after the oven phase. Fire and chimney smoke signal active baking. Reduced motion keeps the fire and hides the smoke. The hall displays the first four available public loaves across two benches, without reserving them or changing capacity.

[Fuel racks](README.md#powered-equipment) use the hauler’s source rule for a shortage, crossed rails during suspension and a knock when a log reaches a boiler or generator (17, 19, 20, 23).

The [workplace comparison](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#busy-village-within-w4) follows decisions 17–20, 22–23 and 27. When several tools strike together the nearest of each kind shares a volume limit with the others.

[Power connections](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#power-connections-within-w3) test decisions 17, 19, 20, 22 and 23. The engine, dynamo and battery show supply loss separately from local suspension. The feeder reserve and energy priorities are unchanged.

[The winding bench](README.md#powered-equipment) shows the requested part and a supply or suspension rail. Work follows the engineer’s paid ticks, including hand operation when power runs short (17, 19, 20, 23).

[Rowan Pass](README.md#rowan-pass) connects decisions 07, 10, 12, 17, 24 and 27. After surveying the watchtower, Runa can mark the far end of the trail with one pack log. When the trail connects to the hall, new regional pickups take half the time. On a later visit, Runa can take a free neighbour away from village work to sign the marker together with a hall hammer (14, 19, 27).

[River harbour](README.md#river-harbour) connects decisions 03, 05, 11, 12, 17, 24 and 27. Runa can restore the Willows and Bend landings and send one personal log by skiff. The receiver still needs to walk to the bank. Runa can also send the skiff fishing or trade a loaded log for Yrsa’s planks. Both orders return to the dispatch bank for collection. The skiff carries no passengers.

[The orchard cousins](README.md#orchard-cousins) link decisions 03, 05, 08, 13, 16, 18 and 27. Runa can mend a cart with one personal log. The same carpenter and apprentice can then visit the square. Offering a home remains a separate choice.

[Ember turnips](README.md#ember-turnips) link decisions 05, 15, 16, 19, 20 and 27. In River Meadow, planting Mosgrim’s variety as Runa adds a lasting crop choice to village farms. The planner still chooses where and when to plant it.

[Sindre’s lesson](README.md#sindres-lesson) connects Runa’s visits with village work under decisions 03, 05, 08, 14–17, 19, 20 and 27. A resident taught at the hall keeps the technique across role changes. The lesson shortens their iron smelt and leaves research, orders and material costs intact.

[Mill rounds](README.md#the-millers-return) extend the repaired mill under decisions 03, 05, 08, 16, 17, 20 and 27. Runa can keep the next trip in her journal and exchange a sack for the next grain at the hall. She still orders every batch and carries both loads. Ending the rounds leaves the order and ownership intact.

[Nils’s bench](README.md#the-millers-return) follows decisions 8, 16, 20 and 27. The wheel signals a repaired mill. The runner and flour sacks show what Nils is working on and what Runa can take home.

[Carpentry, study and hospitality](README.md#watch-the-village-work) extend decisions 15, 17, 19, 20 and 27. The plane follows the joiner’s work, the study lamp follows attendance and the tavern chimney smokes while guests share a loaf. A crossed timber stand marks a suspended service.

[Visible trade deliveries](README.md#watch-the-village-work) extend decisions 12, 16, 17, 19, 20 and 27. Foragers and foresters reach toward the patch. Nearby players can hear a basket fill, a tree go in or a trout land. The fisher and quarry worker take their loads straight home. The hall displays up to four fresh fish. The sawmill draws the first log on its blade bed, spare logs to one side and ready planks on the other. Construction materials appear as they arrive and disappear as the foundation and frame take shape. The kiln log or smith’s charge moves from the hands to the workshop during firing. These displays grant no extra storage. The carrier’s loaf is 68% of its model size and the bench display keeps its original scale.

[Millers and bakers](openspec/changes/grow-living-village/tasks.md) extend decisions 17, 19, 20 and 27. Each windmill and bakery can keep one named worker or draw from the village automatically. The next order waits for a named worker to finish other duties or rest. A change of staff leaves the current delivery and batch intact. Only delivered flour can feed the oven.

[Supper and stewardship](openspec/changes/grow-living-village/tasks.md#52-evidence) connects decisions 17, 18, 19, 20 and 27. Pause planning keeps the mayor in office. Taking charge ends the appointment. Both leave Runa, current jobs and workshop orders alone. Yesterday’s bread report keeps the number of people fed by all foods beside the loaves used and the time lost at ovens. Compare late deliveries against meals served before changing priorities again.

[Delivery inspection](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#delivery-inspection-within-321) connects decisions 12, 17, 20 and 27. The carrier and visible load share a work view. The project subtracts dispatched materials from the amount still to send. Inspection leaves dispatch and control unchanged.

[Workshop orders](README.md#workshop-orders) extend decisions 17, 19, 20 and 27. [Nearby tool sounds](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#checks-within-313) follow the woodcutter’s axe, cutting timber and the quarry skip. [Furnace sounds](README.md#charcoal-and-iron) follow the log reaching the kiln and the hammer hitting iron. [Timber stands](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#workshop-stops-within-w3) show suspension and blocked work at eight workshops. One site can lead production and another can lead deliveries. A selected bakery can receive the next available flour even while a mill has the labour preference. No preference recalls a load or replaces a named worker. A local target checks available public goods or the woodcutter’s own rack and overrides the production preference. Count output when produced, including the last unit taken by the producer. Keep private holdings and goods on the road out of the stock figure. Clear the output count at dawn and retain the orders.

[Yard entrances](README.md#crews-and-storage) extend decisions 12, 17 and 27. Crossed rails mark a suspended project. One rail marks an unavailable or protected next material. A load on the road clears the supply rail until delivery. At a completed hall or warehouse, a single rail instead signals [no local public storage space](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#public-storage-within-w3). A carrier can still unload at the hall when another building has room under decision 20.

[Construction sounds](README.md#crews-and-storage) extend decisions 12, 19 and 27. The hammer, frame saw and plane follow the working stroke. The hammer also sounds at the gate during dismantling.

[Village builders](openspec/changes/grow-living-village/tasks.md) extend decisions 17, 19, 20 and 27. Camp and hall share one roster. Names express a preference and idle builders can help elsewhere. A village labour limit protects other trades while the crew setting controls how many hands can work at one site. Five priorities govern new orders. Keep materials, hammers and people on their existing journeys when orders change.

[Forestry appointments](openspec/changes/grow-living-village/tasks.md) extend decisions 17, 19, 20 and 27. Automatic staffing remains available. A full rack frees the cutter for other errands. The [woodland amendment](#decision-22) separates cutting from planting.

[Visible timber and direct delivery](openspec/changes/stack-woodcutter-logs/tasks.md) covers decisions 12, 16, 17, 19, 20, 22 and 27. [Follow a log](README.md#follow-a-log) in Village or Resident play.

[Optional tutorial checks](openspec/changes/offer-role-tutorials/tasks.md) extend the difficulty opening at `6657ebe` for decisions 01, 04, 08, 27 and 30.
[Warehouse construction](openspec/changes/fit-village-architecture/tasks.md) tests decisions 11, 12 and 27 with four plank deliveries, two stone and four units of building work.

[Construction crews and stores](openspec/changes/staff-construction-crews/tasks.md) extend the difficulty starts from `6657ebe`. See [player controls and current tuning](README.md#crews-and-storage). Decisions 11, 12, 17, 19 and 26 still apply. The crew limit influences automatic assignments. Warehouses currently extend shared capacity without individual routes or filters.

Coast and crossings checked against `c4fbb6f` on top of `238862c`. See the [build and route checks](openspec/changes/build-river-crossings/tasks.md).

The [expedition trial](openspec/changes/chart-valley-expeditions/tasks.md) builds on the merged role controls at `c826e53`. The [role trial](openspec/changes/distinguish-play-modes/tasks.md) integrates settlement farming at `b211cb8`.
The [hero and trading trial](openspec/changes/visit-trading-post/tasks.md) builds on `1b5e64d`. The [single road check](openspec/changes/plan-deliberate-roads/tasks.md) follows the owner’s review of `62e40df`. The [settlement farming trial](openspec/changes/tend-village-fields/tasks.md) builds on `90db508`. Camera and cast review covers the [quarter-turn build](openspec/changes/rotate-village/tasks.md) based on `2882c69`. Personal controls reviewed against `18ef768` with the selection marker removed in this revision. Broader Unity village scope reviewed against `1d18e98` with [the gameplay epic](valley-epic.md) and its guidance checks. The expedition prototype at `3dc60ee` is historical. Each ID links to its design decision. Compare [build checks](README.md#build-and-check) and [captures](README.md#captures) for runtime evidence. The linked sources show the scope of this implementation. A partial feature can still leave much of the intended decision open.

| Decision | Current implementation and limits |
| --- | --- |
| [01 · Opening](#decision-01) | [Two River Meadow starts](README.md#find-a-home-in-river-meadow) on Easy and Normal. [Start as Runa](Assets/Simulation/Founding.cs) or [begin with six neighbours](Assets/Simulation/InvitedParty.cs). [Choose who plans](Assets/Play/RoleHud.cs) after the village appears. |
| [02 · Paths](#decision-02) | Free walking, timed road previews and a single paved route between connected gates. No dedicated road carriers. [Routes](Assets/Simulation/Routes.cs) |
| [03 · Hero travel](#decision-03) | Choose Runa or one free villager on the [adventure map](README.md#paths-beyond-the-bridge). Follow or recall a round trip. Waypoint queues remain open. |
| [04 · Combat](#decision-04) | Deferred. The [gem mine](README.md#the-gem-mine) offers safe exploration and a permanent collection. [Checks](Tests/GemMineChecks.cs) |
| [05 · Discovery](#decision-05) | [Resident rumours](README.md#follow-a-rumour) lead to a [seasonal stone circle](README.md#the-seasonal-stone-circle), [Violet Wood](README.md#violet-wood), the [Reedbank fishers](README.md#reedbank), [Alder Ford](README.md#alder-ford), [Birch Abbey](README.md#birch-abbey), [Snowstead](README.md#snowstead), abandoned cabin, coffer and [ancient ruins](README.md#risk-the-ruins) on the near bank. Travel reveals the [valley](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Valley.png) permanently for the whole settlement. Wild seeds replenish planting supplies. Quarry trips fund tool upgrades. Three rumours lead to finite stone, mill magic and finite ore. [Town](Assets/Simulation/Town.cs) |
| [06 · Low fantasy](#decision-06) | The grove expedition improves three sawmill loads. No spell tree. |
| [07 · Culture](#decision-07) | One visual culture. No exchange. [Compare banks](README.md#fishing-for-supper) by the hall round trip before placing a fisher hut. [Landscape](Assets/World/Landscape.cs) |
| [08 · People](#decision-08) | [Friendships](Assets/Simulation/Friendships.cs) influence [shared walks](Assets/Simulation/NeighbourWalks.cs). [Edda](Assets/Simulation/InnEvening.cs) remembers visits to the inn. [Signe and Nils](Assets/Simulation/MillStory.cs) remember a repaired mill. Named workers with distinct clothing, portraits, [garden initiative](Assets/Simulation/ResidentRoutine.cs), inspection, jobs, cargo and practice in three tool trades plus [fishing](README.md#fishing-for-supper). [Marta](Assets/World/ResidentRig.cs) uses a provisional 3D model. Seven residents retain illustrated torsos. No relationships. [Town](Assets/Simulation/Town.cs) |
| [09 · World](#decision-09) | Four [starting maps](README.md#first-valley) from the [valley catalog](Maps/README.md), including a [highland coast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Coast.png), with a [3D starting hall](Assets/World/HallModel.cs) and player or mayor orders during personal play. [Landscape](Assets/World/Landscape.cs) |
| [10 · Risk](#decision-10) | No encounters or raids. |
| [11 · Placement](#decision-11) | Discover the whole yard before placing a workshop. Both Liv and manual plans must leave every site entrance connected to the hall on foot. [Rotate the plan](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OpenPassage.png) to open a passage. A [riverbank or inland sawmill](README.md#build-a-sawmill) previews its drive, base cutting time and distance to available logs. A waterwheel reduces base cutting time by a quarter. A woodcutter previews the distance to a known mature target. [Quarry plans](README.md#find-a-rich-stone-seam) show the round trip, including the proposed walls, and finite bonus cuts. [Food sites](README.md#the-first-sheaf) compare doors. River plots grow grain 25% faster per fertile bed outside winter. Road orders require a known route. Turn a [plan](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Rotation/Plan0.png) in quarter turns before confirming. Keep [two clear tiles](README.md#build-a-crossing) between the whole yard and both bridge ramps, sides and corners in either build order. [Compare crossings](README.md#build-a-crossing) by the largest saving on a far bank hall trip. [Town](Assets/Simulation/Town.cs) |
| [12 · Construction](#decision-12) | [Compare a met workshop target with a last-unit exchange](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OpeningChoice.png) when the hall lacks materials. [Compare merchant offers](README.md#great-stave-hall) against the next hall stage before committing a surplus. [Cottage previews](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingSite.png) budget beds and stored food at full occupancy. Deliver from camp or hall, borrow tools, request up to three workers and build in three [solid phases](Assets/World/Workshops.cs), suspend, resume and recover cancelled deliveries. [Staffed demolition](Assets/Simulation/Dismantling.cs) and [gate salvage](Assets/Simulation/Salvage.cs) protect private belongings and keep the mayor appointed. [Tests](Tests/SalvageChecks.cs) |
| [13 · Population](#decision-13) | [Families](README.md#family-growth) offers a temporary dawn playtest and identifies the next child who can work and warns of a missing bed or supper. Pairs share cottages. [Growth](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CottageSpace.png) can suggest a first bridge when the mayor cannot site a cottage. [Room visits](Assets/Play/Cottage.cs) support [nearby entry](openspec/changes/approach-village-buildings/tasks.md) for finished buildings with interiors, [up to nine furnishings per floor, including on the 17×16 hall floor and the 19×9 longhouse floor](README.md#go-inside), [permanent workplace equipment](art-direction.md#building-interiors), [on-site work and active hearths](openspec/changes/show-interior-work/tasks.md), [visible workplace supplies](openspec/changes/show-room-supplies/tasks.md), [personal rack transfers](openspec/changes/use-workplace-racks/tasks.md), starter furniture, public blue chests with 24 stack slots each backing the village supply, two permanent hall chests, private red chests with individual contents and confirmed sleep in cottage beds. Even an empty cottage houses two. After three warnings persistent hardship can lead to one departure per dawn. Guests can join by invitation. Births require an open square and an explicit choice. [Homes](Assets/Simulation/DailyLife.cs) |
| [14 · Hero histories](#decision-14) | [Runa](README.md#trade-timber-as-runa) starts beside the village. She keeps her own pack and skills, lodges at the post and gains reputation through [merchant deliveries](README.md#deliver-a-merchant-parcel). At three deliveries she can [find the missing surveyor](README.md#find-the-missing-surveyor). Other hero careers remain open. |
| [15 · Research](#decision-15) | [Book of Knowledge](README.md#village-knowledge) lets up to three scholars bank points and lets players buy twelve plans at [catalog prices](Economy/research.json). A staffed school earns points. Completed workshops gate [Joinery and Hospitality](README.md#four-village-trades). [River crafts](README.md#river-crafts) requires a far bank find. Players choose faster quarry or sawmill cuts and can reconsider from the next dawn. Adoption opens [regional trade](README.md#regional-offers). [Rules](Assets/Simulation/Knowledge.cs) and [verification](openspec/changes/bank-village-knowledge/tasks.md) against 0508fead. |
| [16 · Ownership](#decision-16) | [Posted prices and village coins](Assets/Simulation/TradingPost.cs), shared stores, [personal stacks and tools](Assets/Simulation/Backpack.cs) exchanged at the hall. No wages. [Equipment](Assets/Simulation/Equipment.cs) |
| [17 · Distribution](#decision-17) | Hall supplies jobs in priority order. A hauling post directs log deliveries. Each [hauling position](README.md#four-village-trades) can rotate automatically or wait for a named worker. A replacement takes over after the current trip. After Handcarts the [post](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#hauling-post-within-w3) shows an empty cart when a porter is ready. A carpenter [delivers furniture to a cottage or tavern](README.md#four-village-trades). [Tests](Tests/Program.cs) |
| [18 · Needs](#decision-18) | [Village Overview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortOverview.png) compares the last supper with the next meal from public stores. [Daily food changes](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WeekEntry.png) include cargo and can be inspected in Trends. Fresh fish, smoked portions, berries and roots feed one each. Bread feeds two per loaf. Hard skips the packed first supper. [Food options](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RescueChoices.png) links an uncovered meal to personal fishing or a village building step. A bed and supper each contribute 50 happiness. [Work time](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WorkTime.png) falls by 15% for happy residents. The Great Stave Hall adds 5 points or 10 on bell day. The [carpenter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OnePlank.png) compares eligible adults with two more beds. Before the hall upgrade, savings reach 35% with [varied and smoked meals](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SupperTable.png), a furnished home and a shared loaf. [Runa’s toast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HearthFestival.png) can defer a warning or departure for one dawn per hardship. The optional heating trial can pause this bonus. [Warnings and recovery](README.md#happiness-and-warnings). [Daily life](Assets/Simulation/DailyLife.cs) |
| [19 · Employment](#decision-19) | [Daily work](README.md#leave-someone-in-charge) continues with either planner. [Autonomy checks](Tests/AutonomyChecks.cs) cover [preparing the following supper](openspec/changes/prepare-next-supper/tasks.md), automatic carrier relief, replanting and berry reserves under both roles. Farm jobs rotate by default. [Workplace numbers](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SiteList.png) stay with sites through cancellation elsewhere and same-build recovery. With at most one supper left, Overview links a [stalled oven](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OvenFlour.png) to its current shift. Today’s bread chain links [missing flour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayNoFlour.png) to windmills and [missing labour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayNoWorker.png) to priority or staffing. [Staff](README.md#the-first-sheaf) can name a farmer to sow and tend, a harvester to cut and deliver, or both. Each current trip finishes before a replacement takes that job. Each [forager’s hut](Assets/Simulation/Forager.cs) and [fisher hut](Assets/Simulation/Fishing.cs) keeps one named worker. A fisherman can help elsewhere while supper is covered. Inspecting either worker keeps their appointment and current work intact. Choose who plans buildings on [village entry](README.md#find-a-home-in-river-meadow). An appointed [mayor](README.md#leave-someone-in-charge) can plan at both scales and explains each order. The [construction planner](Assets/Simulation/ConstructionPlanner.cs) searches possible building sequences for shelter and supply chains, with a saved seed to vary equivalent orders and sites. Tools and practice guide construction and forestry work. [Town](Assets/Simulation/Town.cs) |
| [20 · Production](#decision-20) | [Daily balances and the bread report](README.md#where-did-the-bread-go) show net change and bakery delays. Timber, stone, [two managed grain beds](Assets/Simulation/VillageFields.cs), bread, [staffed charcoal and iron batches](Assets/Simulation/Metalworking.cs) and [iron tools](Assets/Simulation/Mining.cs). [Town](Assets/Simulation/Town.cs) |
| [21 · Terrain](#decision-21) | [Height](Assets/Simulation/Terrain.cs) sets level yards and uphill travel costs. A climb costs five extra ticks per rise on both grass and paving. [Bridges](Assets/Simulation/Bridges.cs) require a plank and a worker. Earthworks remain open. [Routes](Assets/Simulation/Routes.cs) |
| [22 · Resources](#decision-22) | [Independent foresters](Assets/Simulation/Groves.cs), [solid managed firs and birches](Assets/World/FirModel.cs), renewing [wild seed patches](Assets/Simulation/Foraging.cs) and seed-funded planting. Three finite ore seams support full and single-piece hauls. Ordinary stone remains unlimited. Two [shared surface seams](README.md#find-a-rich-stone-seam) each grant eight bonus stones. [Meadow](Assets/Simulation/Meadow.cs) |
| [23 · Seasons](#decision-23) | [Timber choices](README.md#timber-choices) compare orders, heat and a sale. [Four 14-day seasons](README.md#seasons-and-winter-stores) by default, optional seven-day seasons for year one, shifting daylight, rain, snow, slower winter crops, [shortage warnings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WinterWarning.png) in Village Overview, readiness and an opt-in heating trial with shelter and furniture reducing fuel use. [Compare the next three suppers](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/AutumnMeals.png) and [plan deliveries](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/LaterFires.png) before the reserve runs out in Winter fires. Readiness shows diners fed and fuel used after the final winter supper. After eight beds, the mayor considers shelter when siting more homes with winter fires on. Seasonal routes and tuning remain open. [Calendar](Assets/Simulation/Seasons.cs) |
| [24 · Transport](#decision-24) | Walking and individual loads. [Solid timber](Assets/World/Timber.cs) is in review. Other carried goods remain illustrated. No vehicles. [Workers](Assets/World/Workers.cs) |
| [25 · Territory](#decision-25) | Bounded settlement. No influence or territorial claims. [World](Assets/World/ValleyWorld.cs) |
| [26 · Camera](#decision-26) | Quarter turns, orthographic zoom and pan preserve [personal control](Assets/Simulation/Meadow.cs). [Zoom](Assets/Play/ValleyGame.cs) keeps the active role and tools. Crowding needs review. [World](Assets/World/ValleyWorld.cs) |
| [27 · Interface](#decision-27) | [Phone field navigation](openspec/changes/simplify-phone-field-navigation/tasks.md) keeps Pack and Build beside Overview or Ledger. [Founding checks](openspec/changes/keep-runa-controls/tasks.md) against `5d7a637` compare the [solo HUD](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Continuity/SoloRest.png) and [the village switch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Runa.png). [Runa’s portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Village.png) switches back. Actions opens personal and village controls. The journal holds invitations. Village view keeps staffing and Overview → Food → Goods shows public stock. [Interface](Assets/Play/Interface.cs) |
| [28 · Time](#decision-28) | The [sky clock and outdoor lighting](README.md#reading-the-sky-clock) follow the simulation. Days of 14 minutes at 1×, bounded variation in daylight planning, [goal-oriented action planning](Assets/Simulation/VisitPlanner.cs) for idle villagers choosing a visit, rest and return before supper, overnight rest and rotating shifts. [Clock](Assets/Simulation/DailyLife.cs) |
| [29 · Planning](#decision-29) | Preview and confirm placement and road endpoints. No district blueprints. [Interface](Assets/Play/Interface.cs) |
| [30 · Sandbox](#decision-30) | Free play opens above the village. [Optional role lessons](Assets/Play/Tutorials.cs) support skipping, dismissal and return. Residents can also follow the first harvest or iron upgrade. Recurring suppers create demand for bread. [Town](Assets/Simulation/Town.cs) |

## Open questions

- **Balance.** Try [the proposed quantities](#two-sets-of-numbers) with different starting orders. Which costs create a choice, and which strand a player? How should travel range, encounter costs, research delays and oven time interact?
- **People and places.** What thresholds govern migration, household hardship, teaching and risk? Which decisions can a delegate make alone? What protects a peaceful settlement on contested land?
- **Flow.** How should distance, demand, capacity and reserves break ties? What does a road carry? What can be recovered after installation?
- **Environment and time.** Measure depletion and renewal rates, slope limits, the effects of winter, shift patterns and [trial clock settings](#decision-28). The default mode is settled. Its rates are not.
- **Presentation and personal agency.** Which zoom limits work under crowding? Which jobs should a resident perform directly beyond gardening? See [one world at two scales](#one-world-at-two-scales).

## Glossary

| Term | Meaning in this manual |
| --- | --- |
| Inhabitant or settler | A resident with a continuing identity. A worker is a resident doing a job. |
| Porter or carrier | Someone transporting a load. A dedicated road carrier is one possible role. |
| Hero | An adventurer who can act independently or accept direct orders. |
| Expedition | A journey supported from home with a reason to return. |
| Order | Work requested for a place or a command to a hero. The context determines which. |
| Priority | A preference among eligible destinations. It does not name a worker. |
| Stock and custody | Stock is what a location holds. Custody identifies who physically holds an item. See [the load table](#who-can-use-a-load). |
| Recipe | A transformation of inputs into outputs that takes work or time. |
| Site | A construction destination. A plot is a location where such work can be ordered. |
| Path and road | A path records use. A road is an investment in transport. |
| Sandbox | A continuing settlement in which the player can ignore suggested goals. |

## Amending a decision

Keep the numbered anchor and question recognisable. For a proposed change, name the affected IDs, the existing reason, the observed problem and the alternative’s effect on players and connected decisions. Keep proposals separate until the owner agrees. An implementation shortcut or test value cannot amend intent.

When approved, revise the single answer here. Append a dated amendment under that decision recording the previous intent and rationale, the new choice, why it changed and the approval reference. Retain earlier amendments. Update linked examples, index evidence, reviewed revision and relevant onboarding in the same change. A change in implementation alone normally updates status and evidence, leaving the decision intact.

[Back to contents](#contents)
