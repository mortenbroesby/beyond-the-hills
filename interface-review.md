# What can I do here?

## Phone review · 2 January 2027

[Issue #717](https://github.com/mortenbroesby/beyond-the-hills/issues/717) · Decisions 04, 08 and 26–29. This is a sample of playable routes against b2b9a45d with the Guide amendment. The earlier Ledger capture illustrates the destination. These observations come from packaged screens and handlers. They do not measure unaided discovery.

| Area and evidence | What a tap does and how to leave | Priority and next check |
|---|---|---|
| A · [River Meadow](captures/MeadowControls/MeadowArrival.png) | WalkControls moves the dial thumb. Release stops steering. Pack stays first. | Preserve the lower-left base. Compare rest, drag and release before and after founding. |
| B · [Bank](captures/MeadowControls/ReadyBank.png), [crop](captures/MeadowControls/ReadyCrop.png), [fir](captures/MeadowControls/ReadyFir.png) | FieldSelection separates walking and Cancel from work. WorkButton names the yield or destination. | Safety. Walk and cancel must leave the tree and crop intact. Check a target change during a press. |
| C · [Campfire](captures/MeadowControls/Recipes.png) | Cook opens recipes. Grill fish and Make porridge perform work. Back leaves the recipe list. Craft opens the forge from the village Pack. | Legibility. Keep ingredient counts and the reason a recipe is unavailable visible at the smallest size. |
| D · [Original Pack](captures/MeadowControls/BeforePack.png) | Backpack sends both × and Done to ReturnToWalk. PickPackSlot uses a second tap for Move and Split. Cancel clears the operation. | High friction. Gold Done outranks the stack. Compare one reachable exit, a teal equipment mark and a five-column grid. |
| E · [Mine](captures/MeadowControls/MineArrival.png) and [Guide](captures/MeadowControls/MineGuide.png) | The previous Actions key opened instructions. Guide describes that page. Chart opens directions directly. Back pops mineHistory. | Misleading label corrected. Keep a seam command independent of navigation. |
| F · [Workshop](captures/MeadowControls/Workshop.png) | Build opens plans. Demolish opens Panel.Remove. Go back cancels, while private belongings can require Visit chest. | Safety. Preserve the explicit confirmation and keep blocked demolition inert. |
| G · [Village Ledger](captures/MeadowControls/Ledger.png) | FieldShortcuts opens a hub labelled Ledger. Reports opens Panel.Ledger. Back exits a selected report before returning to walking. | Misleading destination. Test a direct report route without losing People, Supplies or Tools. |
| H · [Shop](captures/MeadowControls/Offer.png) | SeedDrawer previews. PurchasePanel charges only on Pay. Cancel returns to browsing. | Safety. Check price, quantity, insufficient coins and receipt. Preserve one charge per purchase. |
| I · [Neighbour](captures/MeadowControls/Picked.png) and [letter](captures/MeadowControls/ReadyBank.png) | View opens the resident, Cancel clears the pick. Later acknowledges mail. Today opens the journal through OpenToday. | Misleading label. Today can sound like accepting a task. Test a destination label. |
| J · [Gem journal](captures/MeadowControls/Gems.png) and [Settings](captures/MeadowControls/Settings.png) | Map opens the gallery. Journal opens discoveries, then Pack and Back retrace the route. Settings preserves the expedition. | Clutter. Check clock, pause and map controls together in short landscape. |

### Visual checks

Using the solid colours in Controls.cs and Interface.cs, relative luminance gives 10.55∶1 for cream on navy, 9.34∶1 for disabled button text on ink, 7.87∶1 for cream on warning red and 6.37∶1 for gold on selected blue. The muted Line colour on navy gives 3.07∶1. Avoid it for small explanatory text. These are colour pairs, not measurements of translucent overlays on scenery.

The [Pack study](Tools/PhoneStudy/index.html) runs locally in a browser from a checkout. Choose a density, Split, then a destination. Done previews shortcuts. Select Enter mine, Guide, Chart and Back. The study has no save access. The owner selected five columns with four on smaller screens.

### Follow-up on the lead choice

The first mill visit and Erik’s invitation each offered two simultaneous gold choices in the initial replay. [Updated player captures](art-direction.md) show one lead on each. Both routes remain available. On a small touch Pack, the active tab now uses an underline and Done is a neutral exit. A full-pack replay switches tabs and verifies the ten carried logs and three available logs stay where they were. An inactive Cook uses the shared disabled text colour.

The [field feedback study](Tools/PhoneStudy/motion.html) is a browser trial. Tap Gather stone, step away, step closer and repeat with motion off. The study caps the stack at twenty. An item travelling to the shortcut and a passing highlight are trial effects only. The visible receipt remains available without motion. The game retains its stationary inset and selected-item readout fade.

## Earlier review

A gameplay interface review of Beyond the Hills, 26 December 2026

**Drawer revision.** After founding, [Tools](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/Tools.png) keeps single actions and [More](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/More.png) keeps research and the mayor. The other destinations take one additional press. Test whether a first-time player can find the inn under Village life or the trading post under Explore and trade without prompting.

**Planning and proximity revision.** Compare [the door](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Door.png) and [the neighbour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Meet.png) at one spot. [Build](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Build.png) offers six groups. [Personal skills](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Skills.png) show practice. [School research](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Path.png) traces prerequisites. [Power](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Electricity.png) separates connections, machines and network status. The phone-sized Mac player proofs can draw the touch stick. They cannot establish comfort on a device.

**First revision.** [Arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Actions/MeadowArrival.png) · [Actions](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Actions/Actions.png) · [Journal](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Actions/Journal.png) · [Read a request](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Actions/Request.png) · [After founding](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Actions/NewVillage.png)

**Opening diagnosis before the revision.** Give Runa two recognisable ways into the game. The world answers “What can I do here?” The journal answers “What could I take on, and what did I promise?” Let the player ignore the second question indefinitely. An invitation is an opportunity, never the main objective.

The original start put a location name beside **Tools**. The first drawer mixes a character, two kinds of construction, immediate work and camera movement. Someone pressing **Signe** can start walking across the valley. The hardest part of that choice is predicting the result, regardless of how few buttons are on screen.

[Start choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/MeadowChoice.png) · [Trail](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Energy/Medium.png) · [Letters](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/Letters.png) · [After founding](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/RunaWork.png) · [Village services](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/VillageCommands.png)

## Two paths through the first five minutes

| Intent | Baseline | Proposed path and acceptance test |
|---|---|---|
| Keep exploring | River Meadow and Tools, two unread letters | Keep walking immediately available. Explain that letters are optional inside the journal. Ignoring them must never stop exploration. |
| Spend the first log | Tools → Campfire or Settle here → confirm | Actions → Camp → choose temporary fire or shelter → confirm. One extra tap buys a comparison of both uses before the site preview. Cancel must leave the log and site intact. |
| Make a meal | Tools → Fish, then Walk to camp → Cook | Group fishing with gathering. Explain that fishing starts a trip to a bank. Preserve one-tap Cook at the fire. Check the sequence with one log and no prepared meal. |
| Help someone | Tools → Signe starts travel. Inbox → Signe also leads there. | Journal → request → Walk to Signe. At the post, offer conversation directly. Reading should only mark the letter read. Check arrival, promise, delivery and the later mill story. |
| Start a village | A Letter key at the shelter and Marta's inbox entry both lead to an invitation | Keep the local shortcut and a journal route. Make the sequence legible. Reading, calling the cart and raising the hall are three distinct decisions. Back out at each step. |
| Find rest | A lightning bolt opens care, where Rumours can lead to the lamp job | Make the bolt safe to try, name the destination and preserve direct rest. Move the optional job into the journal. At zero energy help should point to recovery. |
| Manage the village | More contains eleven actions including zoom, tutorials, planning and a highlighted Trading post | Keep Build, People, Overview and More stable. Separate camera, settlement management and journeys in the next pass. Check repeated use before hiding any shortcut. |

## How to decide between icons and words

Try the picture at phone size with no tooltip. Ask “What will happen?” Then have the player come back after doing something else. Recognising a picture and predicting an action are separate tests. This is especially important for the sky dial, where the picture explains time but does little to explain pause.

- **Icon alone is a candidate** for settings, close, pause, zoom and a journal with a bookmark. Use an original silhouette, stable placement, focus feedback and a named destination. Keep the hit area even if the drawing is small.
- **Icon with a short name** suits Build, People, Overview and More during learning. A ledger and a journal need distinct shapes. Test the journal without explaining it. If people mistake it for inventory, add a visible name.
- **Words before commitment** for sending the cart, demolition, replacing a save, taking a job, spending supplies and entering combat. Use the actual quantity, consequence and cancellation route. A picture of a hammer cannot tell you whether it opens planning or spends the plank.
- **Descriptions at a fork** distinguish a temporary stop from a home. Repeat neither the entire tutorial nor an explanation of an obvious Back button.

## Comparable decisions

| Reference | What transfers | What to avoid |
|---|---|---|
| [Timberborn tool groups](https://timberborn.wiki.gg/wiki/Category%3AToolbar) and [visual tooltips](https://timberborn.wiki.gg/wiki/Functional_Update_History) | A known category opens nearby choices. Maintain an icon's location as the player learns it. | A desktop toolbar shrunk to fit a phone. A first tap should reveal the name without committing. |
| [Stardew Valley mobile](https://stardewvalleywiki.com/Mobile_Controls) | A selected object supplies context for a useful tool. At the fire, show Cook. | Automatically spending or cutting when the player was walking. |
| [Factorio's developers](https://www.factorio.com/blog/post/fff-361) | Attach the explanation to the action it explains and make more help retrievable. | Making the first step depend on discovering Tutorials under More. |

These are documented precedents. The conclusions for this game are design hypotheses. See the [skill's evidence notes](.agents/skills/game-ui-review/references/patterns.md) for navigation, disclosure, icon learning, legibility and touch guidance.

## Surface audit

This is the pre-change baseline at **7965fec**. The map below accounts for the 44 values of [Panel](Assets/Play/ValleyGame.cs), with flags and nested views listed where the enum misses them. Entries are grouped by player journey. The source of a route can be a fixture even when the resulting panel is public. Read the [dispatch code](Assets/Play/Dialogs.cs), [Back paths](Assets/Play/ValleyGame.cs) and linked handlers alongside the captures. “Next” is a recommendation, not a delivered change.

| Surface | Finding | Next check or correction |
|---|---|---|
| [Loading](Assets/WebGLTemplates/Valley/index.html), Title, Settings, Roadmap, Quit, StartOver | Play or Continue leads. About & roadmap also lives in Settings. New valley takes its place once there is a save. Quit is native. Wheel reversal has little value on a touch-only screen. | Keep version and Settings visible. Consider leaving About in Settings alone. Test New valley → Back without losing the save. On the web check cutouts, loading failure and retry. |
| [Journey](Assets/Play/RoleHud.cs), Maps, Setup | Normal still suggests shelter is necessary to stay healthy. Easy claims slower fatigue. The public route goes to River Meadow. Extra map and village setup screens exist in code. | Describe the actual low-energy consequences. Keep alternate setups out of Play and test links away from ordinary players. |
| [Map and solo trail](Assets/Play/TrailHud.cs) | Walk, Tools, Cook, Sleep, Letter, Neighbour, Found, Table and Mill share a controller. Location, care, promises and building replace one another in the same strip. | Separate physical verbs and quests. Keep the current task and Cancel visible. Test the action offered when two destinations overlap, and confirm the clock remains reachable. |
| [Lantern](Assets/Play/Lantern.cs) and [care](Assets/Play/LanternLife.cs) | Inbox and Read are good correspondence. Door, Bed, Table and Kitchen depend on place and time. Stones, Stories, Guest, Edda, Welcome and Beacon mix activities with invitations. Care contains a mission link. | Journal should explain availability, promises and rewards. Keep actual play, sleep and cooking in the world. Check the closed table, unpaid shift exit and lamp hand-in. |
| [Friends](Assets/Play/NeighbourBook.cs), PersonalMeals | A portrait, a partner and time away from work give Suggest a walk useful context. My supper competes with missions in Tools. | Keep meal ownership clear after founding. Clarify that Follow moves the camera and Walk over moves Runa. Check the unavailable partner state. |
| [Village HUD](Assets/Play/MapHud.cs), People, Buildings, Mayor | Four stable destinations and labelled portraits are readable. The name beside the clock and the Mayor row can look like two ways to switch control. | Keep the four destinations. Test “play as Runa” against “change planner”. Explain vacancy and return to the same person after inspection. |
| [More and personal orders](Assets/Play/Interface.cs), Tutorials | Village services gives Trading post gold emphasis even without a trade goal. Personal orders also mixes tools, lessons, the planner, zoom and journeys. | Group by purpose and use gold for a meaningful next step. Keep tutorials replayable. Compare the direct work picker with the long drawer for repeated planting. |
| [Construct](Assets/Play/Dialogs.cs), Power, placement, roads, Remove | Build rows combine model, purpose and cost well. Road and Power grid compete for header space. Demolition has a separate confirmation. | Retain Road under Build. Check the narrowest header, rotate, blocked entrances, material deficits and cancel. A blocked site should name the obstruction. |
| [Projects](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/ActiveProjects.png), Supplies, StaveHall | “1 active” and “1 of 2” can both be true. The monument and View site both look primary. | Name the denominator and paused count. Lead with the selected site's shortage and route. Test Supplies → Back restores the site. |
| [Overview, Goods](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/Stock.png), Trends, Food | Tonight's deficit is actionable. Trends and Food options both look primary. Road means carried and requires a legend. Goods shows owned and available separately. | Try “Moving” for Road. Keep the HUD free of partial totals. Confirm a player can distinguish reserved stock, available stock and personal food. |
| [Bread and Chain](Assets/Play/EconomyPanel.cs) | “Bakery · 0 Bread” shows available stock but is disabled for a missing site. The chain fixture enters from Overview. The Goods route was traced in code. | Show “No site” and keep an empty existing bakery selectable. Trace yesterday's mill to a missing delivery and back with day, selection and filter intact. |
| [Daily, Suppers, Families, Growth](Assets/Play/DailyLifePanel.cs), [Square](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Review/ShortWelcome.png) | Heating and readiness sit behind page changes. The square already previews the extra diner and explicitly asks for one more loaf. | Reuse that reason beside other disabled choices. Test blocked growth and return from planning a crossing without abandoning the family question. |
| [Pack](Assets/Play/Backpack.cs), Chest, Trades, Forge, [Room](Assets/Play/Cottage.cs) | Craft groups recipes well. The same close gesture may dismiss placement, a rack, a recipe or a room. A disabled “Need 1 plank” can hide the intended verb. | Pair the action with the missing ingredient. Name both ends of a transfer. Verify partial deposits, full packs, sleep cancellation, rack exit and Outside. |
| [Post](Assets/Play/TradingPost.cs), Knowledge, Smoking, Mine | Trading, unlocking, processing and descending use different contexts. A building name alone gives little clue about inspection versus travel. | Use Walk, Inspect and Trade consistently. Check full inventory, missing fuel, costs on locked recipes and a clear route back to the surface. |
| [Rumour](Assets/Play/Rumours.cs), [atlas](Assets/Play/Expeditions.cs), [Cave](Assets/Play/CaveControls.cs) | The atlas is a flag. Rumours can lead to travel or risk. Guard and Retreat must remain immediate. The combat cue is limited to cave encounters. | Keep challenges discoverable from the journal, separate from village planning. Keep entry and wagering explicit. Test leaving an unfinished challenge, quiet passage and active threat. |

## Evidence and remaining work

The Mac player ran 16 scenarios at both 390×844 and 844×390. They were opening, dialogs, meadow, lantern, toolbar, goods, work-menu, supplies, crew, projects, room-supplies, mayor, chain, copper, square and friends. The public journey is exercised by meadow. Opening is a fixture. The separate danger and troll-cave runs checked health and score. This is a source review across the interface with selected capture inspection and scripted journeys. No human usability results, physical phone measurements or current WebGL run are implied.

[Interface scaling](Assets/Play/Interface.cs) uses the smaller of usable width divided by 390 and height divided by 560. At 844×390 without insets a 44-unit row renders about 31 pixels tall. Check the input bounds and device scale before treating that as a physical measurement. Prioritise short landscape, text wrapping and keyboard focus. Never solve a fit issue by silently shrinking everything.

1. **Opening first.** Correct the difficulty description, split actions from journal and test both one-log choices. Verify cancellation, first meal, independent play, invitation and optional hall.
2. **Navigation next.** Test village services, personal orders and report return paths. Preserve the fast route for repeated tasks. Check the two meanings of gold, selected and recommended.
3. **Then conduct a blind playtest.** Ask a newcomer to make supper alone, find a favour, decline it, later start a village and explain a shortage. Record first tap, wrong turns, guessed costs and unwanted commitments. Repeat after a break. Do not name the intended buttons in the prompt.
