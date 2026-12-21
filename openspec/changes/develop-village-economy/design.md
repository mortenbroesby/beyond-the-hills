## Starting point

On main at ce6a861, [Goods](../../../Assets/Play/Dialogs.cs) reports stock, carried and held quantities. [Town](../../../Assets/Simulation/Town.cs) has seven shared goods plus separate supplies. A warehouse increases shared capacity. [Study](../../../Assets/Simulation/Knowledge.cs) needs a present scholar and has three topics. [Trade](../../../Assets/Simulation/TradingPost.cs) uses a shared purse and fixed prices. [Liv](../../../Assets/Simulation/ConstructionPlanner.cs) chooses building sites. Preserve [current play](../../../README.md#first-valley), including free exploration, automatic building by default, manual orders, pause and the slower opening.

## A first playable experiment

Start two identical settlements at dawn. Both have flour at the mill and an idle bakery. In one, delay delivery. In the other, leave the oven without a baker. Tap bread, see yesterday’s production and consumption, inspect the largest delay and follow it to the relevant worker or building. Pave the busy route in the first case. Release a worker in the second. Compare equal daylight intervals and show actual results even if another constraint takes over.

Now try a third settlement short of grain. Compare Improved milling with Efficient sawing. Show the grain saved against time taken from another job. While Liv manages the village, take Marta fishing. On return inspect the day's decisions, deliveries and meals. No prompt needs answering. This experiment should expose a wrong recommendation as readily as a good one.

## Reading the village on a phone

Try a compact resource strip and five destinations for Build, People, Economy, Knowledge and Map. Keep the guided resident's quick actions available. Tapping food opens a dismissible sheet with the balance, then the chain, then Show or Follow. Show village and personal balances separately. Put the market on the map with a signpost at the path and an explicit Visit action. Honour fog for undiscovered secrets. Add optional fertility, traffic, delivery and productivity overlays as their data becomes available. Every warning needs text and a destination. Avoid permanent markers on people. Test the smallest portrait layout, landscape and mouse before adopting any new navigation.

## Research worth pursuing

Keep staffed time as the initial cost. A generic currency would hide which resident left another job. Use a scrollable branch view with a short queue, visible prerequisites, preserved partial progress and examples of changed recipes. The following twelve topics include the current three. Introduce each when its effect works. Arrows indicate dependencies within a row. Workshop practice opens the other branches.

| Branch | Candidate sequence | Visible consequence |
| --- | --- | --- |
| Craft and learning | Workshop practice → Apprenticeship → Library studies | Fisher hut, skill sharing, then a second queued study |
| Food | Improved milling → Fish smoking → Crop rotation | Extra flour, preserved fish, then soil recovery |
| Forestry | Efficient sawing → Forestry | Extra planks and warehouse, then planned replacement stands |
| Engineering | Handcarts → Water power | Larger loads, then river machinery |
| Commerce | Market records → Caravan planning | Standing orders, then regional routes |

Trial a smokehouse, forester’s lodge and hauling post as the first new buildings. Keep ordinary fishing, planting, inland milling and the four-loaf biscuit unlock accessible under their existing rules. A coastal find, an experienced fisher, a visiting craftsperson or a purchased manuscript may reveal smoking early. Study alone must suffice inland. Show who taught whom. Consider 40–60 topics only if trials show distinct choices, including later medicine, irrigation, livestock, advanced joinery and navigation.

## Following a load

Record changes at authoritative simulation events, never by polling the visible HUD. Keep today's counters, a bounded daily history and a short list of causes. For each good reconcile opening village inventory plus production and imports less consumption, exports and losses to closing inventory. Include goods in transit once. Reservations reduce free stock. Household or personal transfers cross the ownership boundary explicitly. Count workshop time once per tick with a defined reason for inactivity. Separate travel delay from missing input when a load is already assigned.

Move gradually from shared capacity to real inventories at gates. Prefer a reachable consumer with capacity, then a suitable store. Reserve source and destination once. On closure, reroute the load or place it in a recoverable crate. Use stable tie breaks and invalidate routes when roads or crossings change. Porters take jobs automatically. A cart increases batch size but may wait for a passable road. A warehouse across a frozen crossing cannot feed a household until goods arrive.

## A village with a purpose

Keep bread and basic shelter useful. Split logs between planks, fuel and charcoal for the forge. Planks compete between homes, carts and furniture. Trial smoked fish alongside bread, then cheese, preserves, stew, cider and ale as variety and trade goods. Necessities come first. Residents can later buy comforts from personal earnings under decision 16. Never spend a personal balance on village orders.

Let Liv balance food, housing, research, trade and expansion. Offer farming, fishing, forestry, trading and industrial presets plus a balanced default. Show a short reason, expected cost and the condition for reconsidering. Manual priorities take precedence. Keep spending authority separate from building authority. Use a market quote fixed for the displayed interval, with bounded prices, limited supply, a buy/sell spread and a daily budget. Protect starter planks, promised cargo and minimum reserves before sale. Avoid repeated purchases and sales of the same stock.

## Geography and time

Meadows favour crops, woods favour timber, highlands offer stone and ore with expensive travel. Lakes favour fishing and irrigation, flowing rivers can drive saws, and coasts support salt, harbours and overseas exchange. Combine these in one valley. Compare cheap inland production with a more expensive waterside mill that saves labour. Trial nearby mechanical workshops only after proving one wheel changes a real delivery. No river requirement for the starting sawmill.

Spring brings thaw and planting, summer building and travel, autumn harvest and preservation, winter heating, crafts and study. Forecast weather and reachable stores, including loss of seasonal routes. Trial gentle Easy, preparation on Normal and stronger pressure on Hard. The manual's Casual language predates the current difficulty selector. Confirm the mapping and shortage consequences before tuning. Later test caravans before ships, then invitations to new households with skills, cultural traditions and visible effects on local workshops.

## Integration and limits

Keep deterministic state in Town, views in Unity and changes to controls reversible before acceptance. Save counters, active orders, study, weather and cargo at the same tick. Restore within a build only. Bound path searches and measure a busy settlement against the existing replay before adding more agents. Roll back an unsuccessful slice by reverting its scoped commit and starting a fresh build. Keep earlier working slices independently playable.

Before changing an agreed rule use the [amendment process](../../../game-design.md#amending-a-decision). Before major rendering changes present captures and a plan for owner review. Open questions include how much discretion Liv should have over research, when to introduce spoilage, and what winter should cost a household that runs out of fuel.

## First three practical studies

Under decisions 15–20, 22 and 24, extend the staffed school, keep the first illustrated chapter, and add a second chapter using existing workplace pictures. This slice teaches techniques at current workplaces. Separate smokehouse, nursery and cart workshop buildings, automatic trade, expedition finds and seasonal spoilage remain future work.

- After Improved milling, Fish smoking allows an explicit order in a separate preparation panel reached from the fisher hut or the learned study. Two village fish and one free hall log make three stored portions. Fresh fish feed people first, then smoked portions, then bread. Neither packed supper nor research spends supplies. Smoke is possible with a personal catch and no fisher hut.
- After Efficient sawing, Tree nursery raises the shared forester target from three to six living firs. Existing seed, ground, distance and claim checks still apply. The Forester switch controls planting. Personal planting has no new limit.
- After Workshop practice, Handcarts can take two logs on the direct shed to sawmill trip. Leave a log for each other booked pickup. Use the same accessible paths as ordinary haulers for this first small cart. Persist the extra cargo through interruption and return both logs to the hall if delivery is cancelled.

Validate prerequisites for the selected, queued and completed studies. Allow one follow-up when the current study will satisfy its prerequisite. Keep all six costs and yields visible and verify real carry, supper, planting and save behaviour. Revert this slice as one unit if the new choices prove unhelpful.

## Five workplaces

**First delivery, decisions 11–12, 15–20, 24 and 27–29.** The current [hall forge](../../../Assets/Simulation/Mining.cs) turns two ore and a log into one iron, which upgrades a resident’s tool. Keep that short route. A staffed Metalworking study after Workshop practice unlocks both the charcoal kiln and blacksmith. One kiln firing turns a shared log into two charcoal. At the smithy one charcoal and two shared ore make one iron. Four ore yield two iron with one log instead of two. The price is two buildings, worker time and three round trips. Ore remains a reason to mine. Visitors can use the existing trading post to buy fuel.

Use the current production catalog for names, jobs and construction stone. Keep charcoal beside ore and iron as a shared forge supply. It never occupies a private pack. Require a deliberate batch order in the workplace inspector. Show available inputs and an exact shortage. A queued order waits for one eligible villager. Charge once on dispatch, time work at the gate and credit the hall only on return. Cancelling an unstarted batch costs nothing. Interruption before conversion returns the input and after conversion returns the output. Recheck overlapping orders, cancellation, suspension, demolition, takeover and same-build recovery. A workshop cannot spend private or protected inputs.

Use the existing staged Nordic timber frame, stone sill, shingle roof and Build portraits. Differentiate a low smoke-dark kiln with brick firebox, stacked roundwood and charcoal from an open red smithy with tall stone chimney, anvil and iron bars. Route a locked card to the study. Keep cooking and smelting out of the day report. This trial uses the existing paths via the hall. Direct kiln-to-smithy dispatch is a later logistics comparison. Revert the pair together if the second route displaces the basic forge.

## Four village trades
This replaces the standalone nursery proposal. Under decisions 11–12, 15–20, 22, 24 and 27, reuse normal research, delivery gates, construction and Nordic timber models. Retain the current study that increases basic planting and extend it with a lodge. Add Joinery after sawing and Hospitality after Joinery. Link the hauling post to Handcarts. Keep private belongings out of every production order.

1. Choose a completed cottage or tavern for a carpenter. Dispatch one spare plank, work at the bench, carry a table and seating set to that specific destination and show the furnishing. Recover the material if interrupted. Count furnished homes separately.
2. Use a staffed hauling post to assign the existing dedicated crew, choose between mill deliveries and stocking the hall from racks and see their work. Hall deliveries supply building, crafting and fuel. Respect capacity, competing claims and interrupted trips.
3. A furnished tavern may host a pair of free villagers. They walk there, share a surplus serving and return. Reserve household supper at service time. Count gatherings. No forced spending or mandatory attendance.
4. Choose a managed planting area near a lodge and fir or birch. Reuse shared forest seed, visible growth stages and actual woodcutters. Birch grows faster with lower timber yield than fir. A worker must reach free ground and replant harvested plots. Protect existing plots and leave personal planting intact.

Use the current palette and staged construction, workshop props, visible furniture loads and light birch foliage. Inspect phone and wide captures. No change of visual identity, new currencies, alcohol, standalone nursery or resin.

## Next supper · roadmap 1a

Decisions 13, 16, 17, 18, 23 and 27. Use the existing Village toolbar and framed reports. Open Overview in the fourth slot. Keep G, the plank and stone counters for Goods and the bread counter for the chain. Retain the four existing counters. Runa keeps her own controls. No simulation time advances in the report.

Read the same SupperPlan the village will serve and the existing FullSuppers reserve. Packed food covers a complete meal and leaves stocks intact. Count eligible public bread, fish, smoked fish, berries and roots. Carried loaves can explain a shortfall but cannot feed anyone before arriving. Show the previous result separately, including straight after supper. Read directly from the restored town with no duplicate counters or save changes. Use the existing art, colours, controls and screen sizes.

## Daily flows · roadmap 1b

Decisions 16–18, 20, 23 and 28. Extend EconomyDay with small per-resource counters. Retain yesterday and up to six earlier complete ledgers at dawn. The next opening is the previous close. Show today separately and mark it partial. Never fabricate missing days. Use stock, workplace and recoverable goods and cargo as the shared inventory boundary. Crossings of the private pack boundary are personal transfers. Show trade separately and leave any remaining difference visible as other gains or losses. Keep control of private goods with the player.

Use edible portions for the food trend. Each loaf counts twice, including the half left by an odd number of diners. Count packed supper separately from ordinary stores. Record roots and catches when added to public food, bread at the bakery and material batches when made. Count processing inputs, construction and service at consumption. Smoking converts two fresh fish into three portions. The food trend includes carried loaves. The supper preview uses only food available now.

Use the current report frame with touch controls, a seven-day table and a selected day's reconciliation. Compare the completed period separately from today. Keep Runa's controls, existing Goods and Bread links and daily stock reports. No simulation step, balance or version policy changes.

## 1c · Before ordering another building

Decisions 11, 12, 16–18 and 27. Derive a read-only projection from shared stock, the existing supplier safeguard, unfinished sites and outbound building cargo. Count staged and travelling units once. A supplier waiting for its own plank uses its protection rather than adding a second commitment. Show the remaining safeguard separately. Count paused sites in the project browser, excluding their outstanding costs from active demand. The unstarted supply camp is not an order. A bridge plank is withdrawn on dispatch and has no competing unpaid demand. Keep it separate from building loads.

Offer Projects from Village Overview and the placement preview. Show hall or camp stock, delivered, on the way, still to send, protection and surplus or shortage. Inspect individual project costs and open their existing site controls. A preview includes its incremental cost without placing a site. Closing returns to the caller with rotation and target intact. No new queue, simulation or saved state. Do not promise dispatch order or timing.

## 2a · Show where the chain stopped

Decisions 16–18, 20, 23 and 28. Instrument the existing dispatcher. Capture one state per completed food workplace per simulation tick, after named and general assignment passes, including paused sites, blocked routes and finished output awaiting pickup. A fetch or delivery can occupy both ends. Measure elapsed time at each site, never sum the two as worker hours. Distinguish travel to a job, actual production, growth, absent inputs, lack of labour, missing collection capacity, full storage, stock limits and pauses. Keep Village Lab's aggregate oven keys and extend the same counters to cover previously omitted time. Use the same-build checkpoint policy.

Retain the current and previous day per existing site. The chain view shows the selected day's measurements with 1× durations and the most recent sampled cause. Keep live stock, held output, site navigation and supper coverage clearly separate from past activity. Keep direct farm, mill, bakery and study actions in Bread report. Inspect with hints off and no new orders. Targeting a specific shipment, staffing changes and the timber, stone and fuel chains follow in 2b.

## 2b.i · Check a decision after dawn

Decisions 16–18, 20, 23 and 27. Retain one more closed bread shift with the site's existing MadeToday count at dawn. Use the existing village history for diners. Keep missing observations distinct from zero production and partial coverage visible. Count grain, flour and loaves only, excluding biscuits. Show recorded time, productive work, missing ingredients, labour waits and deliveries side by side at 1×. Do not infer causation or forecast output.

Keep the selected site and relative day when toggling Compare. View site still opens the existing inspector. Use its explicit Orders or Staff controls rather than creating duplicate commands. No changes to Runa, dispatch, or previous-build compatibility.

## 2b.ii · Trace construction supplies and fuel

Decisions 11, 12, 16–18, 20, 23 and 27. Share the workplace clock, site selector and two closed days with bread. Observe dispatch without changing work, routes, orders or cargo. Keep bakery-only aggregates confined to the existing oven states. Count furnace output at batch completion separately from hall stock, including both charcoal pieces. Label site-local racks and mill logs separately from shared stock. A booked log route occupies its destination. Explain a full rack, absence of mature trees, missing inputs, deliberate limits, a pending worker and an idle furnace separately.

Open Supplies from Projects, including a read-only placement preview. Keep the project page and plan when returning. Only allow opening the actual workplace from management, to avoid discarding a placement. Existing inspector controls issue orders. Test a real hauling intervention with the same starting stock. No new resource, balance rule, migration or resident controls.
