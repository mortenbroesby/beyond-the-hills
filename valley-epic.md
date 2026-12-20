# A life in the valley

A player should be able to spend a week as one villager, come home to a settlement that has changed, and recognise how their own discoveries, tools and decisions helped. Starting as a builder should lead to the same opportunities. Neither route requires following a tutorial.

This is the delivery checklist for the [game manual](game-design.md). The numbered decisions remain the design authority. Values such as training thresholds and patch frequency are tuning for this playable slice. Combat, migration and winter remain outside this epic.

[Next resident milestones](openspec/resident-roadmap.md) cover personal storage, crafting and the first week.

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

- [x] See the next project, what is holding it up and how to help. Inspect a blocked site without dismissing the controlled villager. Resolve a shortage or resume work and see planning continue.
- [x] Verify night, a suspended workshop, protected timber, full housing and both council handoffs. Opening the council must never spend resources or place an order.
- [x] Plan shelter alongside timber, choose among viable construction sequences and yards, and let the player [change the pace](README.md#leave-someone-in-charge). Replay eight seeded starts through the second supper, including a separate check for blocked manual orders. See `895d1ab` and [simulation tests](Tests/Program.cs).
- [x] Check [casual walks](captures/CasualWalk.gif), short and long rests, and a return before supper in [outing tests](Tests/PlannerTests.cs). See `85bbb43` and `60c2d11`.
- [x] Vary yard setbacks and project preferences after each order. Check that viewing the plan and loading the same checkpoint preserve the choice.
- [x] Tie [population](game-design.md#decision-13) to [household needs](game-design.md#decision-18). Test a productivity bonus, [three warnings](captures/Warnings.png), recovery, a [departure](captures/Departure.png) and the return of goods without losing control. See `0235a84`.
- [x] Sample 32 distinct foot positions with continuous support in the [Mac proof](Assets/Play/PlayerProof.cs). Inspect the [recorded stride](captures/CasualWalk.gif).

The [council](captures/Plan.png) reads the same [next order](Assets/Simulation/ConstructionPlanner.cs) that Liv executes. Show site leaves the character selected. Resume work removes a suspension.

### 3. Train and equip neighbours

[08 · Residents](game-design.md#decision-08), [16 · Ownership](game-design.md#decision-16) and [19 · Automatic employment](game-design.md#decision-19)

- [x] Let named people gain experience from completed work. See the benefit after changing jobs, switching characters and restoring. Interrupted work earns nothing. Keep job assignment automatic.
- [x] Exchange an equipped tool with an available neighbour at the hall, including an iron upgrade. Inspect who holds it and measure its effect on work. Reject remote transfers and preserve packed supplies.

Three completed jobs earn [skill in that trade](captures/Practice.png). A [tool handoff](captures/Exchange.png) transfers iron with the tool. Packs and experience stay with the owner.

### 4. Make a deeper trip worthwhile

[05 · Exploration](game-design.md#decision-05), [20 · Production](game-design.md#decision-20) and [22 · Resources](game-design.md#decision-22)

- [x] Choose between hauling quickly and carefully extracting a smaller quantity when space is tight. Finish a seam without losing ore. Retain the pickaxe, brace, capacity and fuel requirements.
- [x] Restore and cancel mid-swing without duplicating ore. Turn a deep haul into iron and use the upgraded tool in village work.

A full swing at depth three extracts three ore. If that much will not fit, [chip one ore](captures/Chip.png) for the same time. The [player check](Assets/Play/PlayerProof.cs) saves during this swing, restores it, smelts the ore and gives away an upgraded hammer.

### 5. Learn by playing

[26 · Camera](game-design.md#decision-26), [28 · Time](game-design.md#decision-28) and [30 · Sandbox](game-design.md#decision-30)

- [x] Teach the [first harvest](README.md#your-first-supper) through walking, a real wild patch, a [suggested plot](captures/FirstSoil.png), harvest and delivery. Keep confirmation and the option to choose a different plot.
- [x] Steer continuously across the meadow without a destination dot. Verify changes of direction, letting go, crossing the bridge, restoring between cells and returning to a tapped route in the [simulation](Tests/Program.cs) and [player](Assets/Play/PlayerProof.cs).
- [x] Offer optional, state-aware help beyond the first harvest. Point to a real action, let the player perform it, and stop showing completed advice. Hide and resume help without losing progress.
- [x] Replay personal-first and settlement-first routes with guidance on and off. Verify the same economy, movement, supper, camera and explicit dismissal across both routes.

Select [Iron tips](captures/IronLesson.png) or Crop tips in the day report. Prompts read the current pack, hall and mine. The [journey tests](Tests/Program.cs) repeat both openings with tips visible and hidden, then check whether the recipient actually uses the hammer.

## Verification and handoff

For each milestone, update its checkboxes and link the relevant code or captures. Use the [build instructions](README.md#build-and-check) and [simulation suite](Tests/Program.cs). Check conservation, same-build restore, foreign-build rejection and both portrait and landscape player runs. Distinguish emulated touch from physical phone testing. Confirm all delivered commits are ancestors of main and check GitHub’s simulation run.

The [simulation suite](Tests/Program.cs) and the [Unity player](Assets/Play/PlayerProof.cs) passed with both 1280 × 720 and 390 × 844 Mac captures. A separate Chrome touch trial on the web build of `a13b132` checked pinch, cancel and dismissal. Physical iPhone performance remains untested. The next playtest question is whether players can tell when to keep an iron tool and when a neighbour could use it more.
