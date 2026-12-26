## Context

Decisions [15](../../../game-design.md#decision-15), [17](../../../game-design.md#decision-17), [19](../../../game-design.md#decision-19), [20](../../../game-design.md#decision-20), [22](../../../game-design.md#decision-22) and [23](../../../game-design.md#decision-23) connect discovery, distribution, jobs, recipes, depletion and winter. At 1b7f8a8 see WorkDispatch.cs for stone capacity, Town.cs for quarry yield and mill timing, Mining.cs for seams and refining, and TradingPost.cs for in-person exchange. The [existing copper route](../craft-copper-tools/design.md) stays available.

## First circuit

In Village, select Copper at the quarry. Follow the ore into public stores. Order a copper ingot at the hall using the existing two ore and one log recipe. Order wire from copper and gears from planks. Show missing inputs, reserved stock, worker and output destination. Use the existing jobs and stores. Never debit a private pack. Keep stone as the default. Snapshot each started batch so switching products cannot transform cargo. Share extraction accounting with the mine and respect exhaustion.

Place a wind generator and a pole near an inland sawmill. Preview connections before spending. Fit the staffed mill with a visible motor. Watch the blades, belt and saw while comparing the same cut in calm weather. Hand work remains available. Keep the grain windmill separate. Compare against the river wheel and Millwrights before approving speeds to prevent accidental bonus stacking.

## Network and storage

Compute connections from completed sites and range. Preview and simulation use the same rule. Prefer short links with stable site tie breaks, one span per pair and one service connection per building. Rebuild on placement and removal. A workshop cannot bridge two grids. Show detached loads in the preview. Keep network identity independent of camera bearing.

Use reproducible valley wind and account for each connected group separately. Serve active demand, store surplus up to charge and intake limits, then curtail excess. On a deficit discharge up to available charge and output limits before using delivered fuel. Keep charge with each bank on a split. Persist wind state, charge, fuel remainder, orders and partial work. Only simulation time advances them.

Example for tests only. Two running loads of 10 each can share a bank with 120 energy and output 20 for six game hours in calm weather. With one idle, the same full bank lasts twelve. A disconnected bank helps neither. Show generation, active demand, charge and estimated time at current deficit. Distinguish no connection, calm, empty battery, missing fuel, missing inputs and blocked output.

## Timber is a delivery decision

Proposed first control is a finite order such as “Deliver 2 logs”, initially zero. Reserve eligible public timber once, honour heating and existing commitments, and show ordered, travelling and racked counts separately. Only delivery makes a log burnable. Consume local fuel on demand, retaining unused energy when demand stops. No automatic replenishment. Cancellation releases uncollected reservations and returns travelling logs through ordinary storage. Already delivered logs remain dedicated. Suspension stops burning. Recover unburnt stock once on removal.

## Labour and land

| Choice | Labour | What the player sees |
| --- | --- | --- |
| Hall bench | Villager, no power | Short batches of gears and wire |
| Engineering workshop | Staffed, higher throughput | Bench machinery, visible drive when motorised |
| Motorised mill | Operator and deliveries | Turning belt during a powered cut, hand work available in calm |
| Automated factory | Deliveries and collection, no operator | Larger placement outline, distinct machinery, stopped line when disconnected |

No conversion of a small workshop into an unattended factory. Hold inputs and progress during outages. Let full output storage stop work. Keep controls contextual on phones and verify silhouettes, wire endpoints and racks from all four bearings.

## Decisions still open

Review costs, range, throughput, fallback controls and wind intervals before their slices. Test access on every starting map. Consider zinc for batteries, brass for durable drives and gold for precision controls. Keep advanced metals out of the first circuit. Review research requirements, factory product and exact footprint separately. Dedicated hydroelectric generation, pumps and lighting remain candidates. Seek owner review of player captures and substantial economic choices before adoption.

## Village supply trial

Select copper on a finished quarry. Start with a two-ore public stock target to avoid silently emptying the shared six-unit first level. Preserve the stone target separately. Finish existing loads first. Debit a seam unit at extraction and respect an active personal swing. Carry one copper home. Neither rich stone bonuses nor discovery of a new quarry refills copper.

Use the hall bench for one explicit order at a time. Reuse the personal recipe (two copper ore and one log). When ore is available but fuel is missing, let a normal hauler fetch a hall log from a rack. Protect heat and construction reserves. Wait for an available villager, allow cancellation while waiting and commit public inputs once when work starts. A paid batch stays at the hall through staffing interruptions. Use existing metal-style public counts for finished parts. Trial yields are four wire per ingot and one wooden gear per spare plank. Leave permanent balance and uses to the first circuit review.

## Material study

Owner feedback on 26 December calls for higher resolution copper, gear and wire at the hall. Model faceted ore with mineral inclusions, a bevelled copper bar, a wound copper reel and a toothed timber gear with a bored hub. Use the same geometry for close inspection and a sample shelf over the existing chart table. Preserve floor occupancy, camera, shield and trade-post interior. Render transparent, supersampled product portraits in isolation, cache them per world and retain ordinary screen density elsewhere. No new recipe or construction costs.

## Flat order list
Use one shared panel with four rows. Pair each material with its name or batch yield, secondary source or cost, and a right-aligned public count. Give native controls the full row, gentle hover and focus feedback. Keep inspection, dismissal and cancellation separate. No changes to other screens or production.

## Pole trial
One spare public plank and one wire buy a removable timber pole. Confirm each change. Return both on removal or leave everything intact if public storage cannot receive the plank. Four poles per ingot allow a four-pole layout from two ore. Check costs again with the generator and motor before settling yields.

Poles occupy one explored dry tile, keeping yards, roads, growing plots and landmarks clear. They allow walking. Persist only positions. Use a minimum spanning forest ordered by squared distance then stable coordinates. A completed sawmill takes one nearest lead measured from its centre, breaking ties by pole coordinates. Recalculate on changes including sawmill completion and removal. Show the candidate layout with the same algorithm, including isolated poles, detached mills and changed groups. Render timber posts with crossarms, insulators and sagging wire at terrain height in the existing isometric world. Keep controls within the map and build menu. No generation or production bonus in this trial.

The owner chose eight tiles between poles and six from pole to sawmill centre, inclusive.

## Wind circuit trial
Owner choice on 26 December. A braced timber tower with three slim blades and a copper generator takes three spare planks, one gear and two wire. A motor takes one gear and one wire. With one pole the first circuit totals four wire and six spare planks including both gear blanks. One smelt supplies four wire, leaving four ore on level one. Keep hand batches as tested. Install reversible equipment immediately like a pole, with a clear tile for the tower and an existing sawmill for the motor. Remove the motor before demolition.

Give each device a single nearest pole service in the existing forest. At each simulation tick, use a repeatable schedule with calm and wind periods and allocate local output in stable site order. Trial wind levels 0, 10 or 20 power per generator and active demand 10 per motor. Show available and used output, calm, off-grid and fallback explicitly. A motor only draws when it improves a staffed cut. Preserve ordinary work modifiers. Advance the same remaining timer at the faster of ordinary drive and twice hand speed, retaining fractional work on river mills. Stop boosting immediately on loss of supply. Keep time and progress in the same build. Use a belt and drive mounted on the existing sawmill and animate the rotor independently of consumption.

A rotor spans 2.3 tiles. Require three tiles from another mast in the same row. The Village Build menu opens a power palette with installation and recovery actions. Read local flow from a turbine or the sawmill drive.

## Later equipment choices confirmed on 26 December
The staffed workshop makes wire and wooden gears. Use a zinc bank holding 120 units, then explicitly delivered backup logs. The larger brass-equipped factory produces planks with physical inbound and outbound haulage. Trial costs may use timber, stone, wire and gears. Keep zinc for storage and brass for the factory. Check actual availability through mining and trade before fixing these later budgets.

## Utility yards and the complete supply loop
Use outdoor work pads with exposed equipment, so the operator and carriers remain visible. Each uses one nearest pole lead, with no spanning between groups. Reserve the entire footprint on clear flat land. Tap an existing pad to inspect it. Install and recover like turbines, returning components when there is space. Keep loaded or occupied pads until the work is finished and racks cleared. Use the same public supply rules as the first circuit.

| Pad | Footprint | Reversible trial cost | Work |
| --- | --- | --- | --- |
| Engineering workshop | 2×2 | 3 spare planks, 1 gear, 1 wire | One villager works a batch of wire or gears in 40 ticks by hand, 20 at 10 power, against 80 at the hall. Show travel separately. |
| Battery | 1×1 | 1 spare plank, 1 zinc ore, 1 wire | Hold 120 power-hours. Limit charge and discharge to 20 power. |
| Log generator | 2×2 | 2 spare planks, 1 gear, 1 wire | Receive only explicitly ordered logs, two at a time. One log yields 20 power-hours at up to 20 power. |
| Plank factory | 3×3 | 4 spare planks, 2 gears, 1 brass ingot, 1 wire | Consume a delivered log for the ordinary plank yield in 40 powered ticks at 10 power. Stop until output is carried away. |

With a one-pole starter circuit (4 wire), these pads consume another 4 wire. Two copper ingots make all eight wire. The third goes into brass. Use zinc from the mine or trading post. Additional pole spans need additional traded or mined copper, or equipment recovery. The hand bench and regular staffed sawmill remain viable.

Use integer energy units across the 200 simulation ticks per game hour. Allocate complete 10-power loads locally to staffed sawmills, engineers and finally factories in stable order. Store only excess wind, discharge batteries before burning fuel, never charge from the generator. Commit once per tick. Inspector reads and previews never advance time or spend fuel. For a sustained deficit, estimate remaining hours only at a rate the group can actually supply. Never average across disconnected groups.

Give carriers physical trips from public stores or shed to racks and from factory output to storage. Respect heating, current commitments, named hauler eligibility, blocked outputs and safe interruption. Orders never pull from private packs. Uncollected reservations can be cancelled. Delivered generator logs remain fuel until used or reclaimed on demolition. Keep fractions, batches, staffing and cargo in same-build saves.
