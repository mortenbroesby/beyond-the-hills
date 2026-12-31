# A life in the valley

[Next epic · A day in River Meadow](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md) · [Smarter villages · simulation infrastructure](openspec/changes/archive/2026-12-30-build-village-simulation/tasks.md)

A player should be able to spend a week as one villager, come home to a settlement that has changed, and recognise how their own discoveries, tools and decisions helped. Starting as a builder should lead to the same opportunities. Neither route requires following a tutorial.

[Finding a home beyond the hills](finding-a-home.md) describes how Runa could choose where this village begins and when to welcome its first settlers.

[The Living Village](openspec/changes/grow-living-village/tasks.md) follows one seed to supper and keeps people in their professions through personal play.

This is the delivery checklist for the [game manual](game-design.md). The numbered decisions remain the design authority. Values such as training thresholds and patch frequency are tuning for this playable slice. Combat, migration and winter remain outside this epic.

[Next resident milestones](openspec/resident-roadmap.md) cover personal storage, crafting and the first week.

[Proposed village economy](openspec/changes/develop-village-economy/proposal.md) follows this epic, from understanding shortages and choosing research to winter and regional trade.

## One valley, two scales

*Owner-approved direction · 20 December 2026. The [first trial](openspec/changes/guide-one-valley/tasks.md) covers the village opening, zoom, automatic building and one shared garden routine. Distinct interests for each resident and longer personal plans remain ambitions. [Play today](game-design.md#play-today) describes the current build.*

**The valley should be interesting to watch, rewarding to guide and happy to carry on when you look away.** You decide how close to get and how involved to be. Those are two separate choices.

### One day with Marta

At dawn you arrive beside the supply camp. Liv has sent a builder to raise the hall. Marta has spotted a patch of wild grain. You lean in. Her portrait says “Gathering seeds for the garden.” You can already see where she’s walking.

You spend the morning with her. She gathers the seeds, finds a clear patch beside the path and starts a little field. You’d rather have the next row by the cottage. You pick the spot. She works out how to get there, plants what she has and heads back for more. You’ve shaped the garden without directing every footstep.

At midday a plank goes past. You pull back to see where it’s going. The sawmill has opened and the builder is taking the long way round the garden. You plan a shorter path. Marta keeps tending the grain. Liv continues planning the next home.

By evening you tap Marta’s portrait. She’s walking home with the harvest. You recognise the field you helped lay out and the path you put beside it. Both choices mattered to the same village.

Staying beside Marta until supper should be just as satisfying. So should spending the entire day laying out roads and workshops without ever following one person.

### What changes when you zoom

Start in the valley after choosing the map and difficulty. Drop the opening Resident or Village question. Tutorials remain optional and available whenever the player wants them.

| Where your attention goes | What comes within reach | What carries on |
| --- | --- | --- |
| Close to a resident | Follow their work, see their intention, suggest a task or choose a destination. | The steward plans and workers deliver supplies. |
| Across the village | Inspect stocks, plan buildings and roads, set priorities. | Residents pursue their own work and finish your requests. |
| Back to a familiar face | Return through the portrait and see what changed while you were away. | Existing orders, cargo, tools and progress stay with their owners. |

On a phone, try a pinch to reveal more of the village and a tap on the portrait to follow Marta again. With a mouse, try the wheel and the same portrait. Leave both sets of actions reachable near the middle distance. A player inspecting a roof should never accidentally select its occupant, cancel a cast, place a building or dismiss a steward. Keep the four camera bearings and the quiet world view.

### Who makes the decisions

**Choose who builds.** Appoint a mayor or choose **I’ll build** when starting a valley. The mayor commissions the hall when needed and expands as supplies, workers and sites allow. Your buildings count towards those needs.

Open **Mayor** to pause planning, resume or take charge. Existing crews finish their projects. Hauling, farming, production and personal routines continue. The choice stays with the valley through zoom and save or restore.

**Residents have plans of their own.** Following Marta should reveal her initiative. She still acts when watched. A keen gardener might seek seed, choose suitable ground, plant, return when the crop ripens and bring grain home. An experienced fisher might head to the bank when supper is short. Let practice, interests, unfinished work and local needs explain why two people choose differently. The camera grants no extra resources, speed or knowledge.

Make intent easy to read. A short line such as “Looking for seeds” can become “Planting beside the path” or “Waiting for clear soil.” Give the player a useful way to help when progress stalls. Avoid a stream of requests for permission.

### Guided control to try

The open design question is how much of a job the player wants to direct. Start by testing three levels of involvement within the same activity.

1. **Watch.** Marta chooses to grow grain and starts gathering seed. Following her leaves the job intact.
2. **Guide.** Ask her to grow grain by the cottage. She chooses a route and handles the ordinary steps. If the site is blocked, show why and offer another spot. A specific request takes priority over her preference.
3. **Step in.** Steer her around a bend or choose the exact square for the next seed. A deliberate stop must stick. She should never wrestle the controls back because you paused to think.

Try letting her choose the next job after completing a guided request. After direct steering, try a visible **Carry on** action while she waits. Compare that with resuming at the end of one clearly named task. Watch for a character walking away while the player is deciding, or standing idle all afternoon when the player expected initiative. Leave the exact gesture and handback rule open.

For the first trial, let residents use seed they gather themselves on clear, unclaimed garden ground. Keep private stores, reserved construction supplies and the player’s chosen plots protected. Walking alone never authorises cutting, clearing or spending. A worker already carrying a load needs to deliver it or put it somewhere safe before changing jobs.

### What would prove it works

- Spend a day beside Marta without issuing an order. See a complete seed-to-harvest cycle where conditions allow, a reason for her choices and real village construction in the background.
- Spend a day planning the village. Place a project while automatic planning is on. Confirm the steward accounts for it, Marta progresses independently and the same supplies are never promised twice.
- Turn automatic construction off before the first order on Normal or Hard. Build the hall yourself. Cross the valley, switch residents and restore a checkpoint. Only your orders should have started new sites. Turn planning back on and watch the steward pick up from the existing hall.
- During a delivery or a requested planting, repeatedly zoom, rotate and return through the portrait on a phone and with a mouse. The same person, task and load should survive. Following the steward must leave the appointment intact.
- Try both a player who wants precise movement all day and one who gives a single suggestion then looks away. Can each predict who acts next and explain how to change that?

### What changed

The owner chose to open on building tools every time. The [manual](game-design.md#decision-26) separates view from authority. This trial uses **Hold** and **Carry on gardening**, with an explicit **Tend here** choice for a guided bed. Test these gestures on a phone before settling the controls.

## Starting point

Verified on main at `f15b4d9`. [Play instructions](README.md#first-valley) and [implementation index](game-design.md#implementation-index) describe the controls.

- [x] Start as Marta with Liv planning. Change steward or take over temporarily or permanently. Keep personal control through zoom until explicit dismissal. See `93e3fad`, `8163ed5` and `a13b132`.
- [x] Gather seven wild seed patches, spend seeds on grain and firs, deliver harvests, maintain a grove, and exchange resources with the hall. See `2cdf534`.
- [x] Keep individual packs and tools. Enter the quarry with a pickaxe, spend braces to descend, smelt ore with logs and improve a tool. See `8163ed5`.
- [x] Share supper, build cottages, walk to work and visit neighbours, and learn through a first harvest. See `20b15ed`, `575f190`, `3b21380` and `f15b4d9`.

## Playable milestones

### 1. Find a way back from seed shortage

[05 · Exploration](game-design.md#decision-05) and [22 · Renewal](game-design.md#decision-22)

- [x] Gather every patch and exhaust both seed stocks. Planting remains blocked. At dawn discover a reachable new patch without a free inventory refill. Leave it unpicked for a day and check it does not multiply.
- [x] Restore before and after gathering. Check roads, buildings and occupied plots stay clear. Show where to look when a farm needs seed.

The [dawn search](Assets/Simulation/Foraging.cs) skips occupied ground and inaccessible cells. The [simulation checks](Tests/Program.cs) replay an empty evening, cover the next patch with a road and collect the replacement.

### 2. Understand the steward’s next order

[12 · Construction](game-design.md#decision-12), [17 · Allocation](game-design.md#decision-17) and [27 · Feedback](game-design.md#decision-27)

- [x] See commissioned projects, what is holding them up and how to help. Inspect a blocked site without dismissing the controlled villager. Resolve a shortage or resume work and see planning continue.
- [x] Verify night, a suspended workshop, protected timber, full housing and both mayor handoffs. Opening Mayor must never spend resources or place an order.
- [x] Plan shelter alongside timber, choose among viable construction sequences and yards, and let the [mayor](README.md#leave-someone-in-charge) set the pace. Replay eight seeded starts through the second supper, including a separate check for blocked manual orders. See `895d1ab` and [simulation tests](Tests/Program.cs).
- [x] Check [casual walks](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CasualWalk.gif), short and long rests, and a return before supper in [outing tests](Tests/PlannerTests.cs). See `85bbb43` and `60c2d11`.
- [x] Vary yard setbacks and project preferences after each order. Check that opening Mayor and loading the same checkpoint preserve the choice.
- [x] Tie [population](game-design.md#decision-13) to [household needs](game-design.md#decision-18). Test a productivity bonus, [three warnings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Warnings.png), recovery, a [departure](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Departure.png) and the return of goods without losing control. See `0235a84`.
- [x] Sample 32 distinct foot positions with continuous support in the [Mac proof](Assets/Play/Proof/PlayerProof.cs). Inspect the [recorded stride](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CasualWalk.gif).

The [mayor](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MayorProfile.png) decides independently. Inspect commissioned work on the map.

### 3. Train and equip neighbours

[08 · Residents](game-design.md#decision-08), [16 · Ownership](game-design.md#decision-16) and [19 · Automatic employment](game-design.md#decision-19)

- [x] Let named people gain experience from completed work. See the benefit after changing jobs, switching characters and restoring. Interrupted work earns nothing. Keep job assignment automatic.
- [x] Exchange an equipped tool with an available neighbour at the hall, including an iron upgrade. Inspect who holds it and measure its effect on work. Reject remote transfers and preserve packed supplies.

Three completed jobs earn [skill in that trade](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Practice.png). A [tool handoff](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Exchange.png) transfers iron with the tool. Packs and experience stay with the owner.

### 4. Make a deeper trip worthwhile

[05 · Exploration](game-design.md#decision-05), [20 · Production](game-design.md#decision-20) and [22 · Resources](game-design.md#decision-22)

- [x] Choose between hauling quickly and carefully extracting a smaller quantity when space is tight. Finish a seam without losing ore. Retain the pickaxe, brace, capacity and fuel requirements.
- [x] Restore and cancel mid-swing without duplicating ore. Turn a deep haul into iron and use the upgraded tool in village work.

A full swing at depth three extracts three ore. If that much will not fit, [chip one ore](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Chip.png) for the same time. The [player check](Assets/Play/Proof/PlayerProof.cs) saves during this swing, restores it, smelts the ore and gives away an upgraded hammer.

### 5. Learn by playing

[26 · Camera](game-design.md#decision-26), [28 · Time](game-design.md#decision-28) and [30 · Sandbox](game-design.md#decision-30)

- [x] Teach the [first harvest](README.md#your-first-supper) through walking, a real wild patch, a [suggested plot](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirstSoil.png), harvest and delivery. Keep confirmation and the option to choose a different plot.
- [x] Steer continuously across the meadow without a destination dot. Verify changes of direction, letting go, crossing the bridge, restoring between cells and returning to a tapped route in the [simulation](Tests/Program.cs) and [player](Assets/Play/Proof/PlayerProof.cs).
- [x] Offer optional, state-aware help beyond the first harvest. Point to a real action, let the player perform it, and stop showing completed advice. Hide and resume help without losing progress.
- [x] Replay personal-first and settlement-first routes with guidance on and off. Verify the same economy, movement, supper, camera and explicit dismissal across both routes.

Select [Iron tips](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/IronLesson.png) or Crop tips in the day report. Prompts read the current pack, hall and mine. The [journey tests](Tests/Program.cs) repeat both openings with tips visible and hidden, then check whether the recipient actually uses the hammer.

## Verification and handoff

For each milestone, update its checkboxes and link the relevant code or captures. Use the [build instructions](README.md#build-and-check) and [simulation suite](Tests/Program.cs). Check conservation, same-build restore, foreign-build rejection and both portrait and landscape player runs. Distinguish emulated touch from physical phone testing. Confirm all delivered commits are ancestors of main and check GitHub’s simulation run.

The [simulation suite](Tests/Program.cs) and the [Unity player](Assets/Play/Proof/PlayerProof.cs) passed with both 1280 × 720 and 390 × 844 Mac captures. A separate Chrome touch trial on the web build of `a13b132` checked pinch, cancel and dismissal. Physical iPhone performance remains untested. The next playtest question is whether players can tell when to keep an iron tool and when a neighbour could use it more.
