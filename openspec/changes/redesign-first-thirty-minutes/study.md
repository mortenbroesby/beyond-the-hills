# The first half hour on a phone

## Finding

The world already makes sense **after** a decision. A fir falls, a seedling stands in its place and the stack grows. Marta carries a plank to a real frame. Before that, a player has to guess which of several controls owns the decision. Put a small, reliable promise beside the player’s thumb and let the world show the payoff.

## Method and limits

- Hands-on expert walkthrough of the [public Web player](https://beyond-the-hills.vercel.app/), v1.0.499 (tag `valley-499-c3020d95`). Clean browser contexts, River Meadow, Normal, hints off. Chromium touch emulation 390×844, rotated to 844×390, and a separate mouse run at 1280×800. The working branch moved to dc60ea73, whose woodland change did not change these handlers. Use fresh seeds for new runs.
- The observed rows below come from actual input and captures. Remaining routes are handler traces or clock calculations. No participant study, physical-device certification, uninterrupted 30-minute playthrough or hands-on testing of other games is claimed. A screenshot cannot establish comprehension.
- Count deliberate activations, including opening a drawer, choosing a category and selecting a target. A drag is one gesture. Count travel time, waits and errors separately. Start work means an accepted order, not a successful catch or finished building. Do not compare a distant trip with an already highlighted tree.

## Benchmarks

Android store bands below are rounded download floors at review time. They justify studying reach, not causal claims about retention or ease. The comparisons use published mechanics and instructions. Differences in camera, economics and consequences matter.

| Game and reach | Documented decision | Useful adaptation | Where the analogy ends |
|---|---|---|---|
| Stardew Valley · [5M+](https://play.google.com/store/apps/details?id=com.chucklefish.stardewvalley) | The [iPhone listing](https://apps.apple.com/us/app/stardew-valley/id1406710800) describes automatic farming tool selection. The [developer’s Android notes](https://www.stardewvalley.net/android-version-coming-soon/) describe joystick, action button and adjustable controls. | Let the target supply the right tool after the player selects a verb. A fir should not demand an inventory lesson. | A personal pack and communal store can both exist here. Show the destination. Never infer combat or spending. |
| Minecraft · [100M+](https://play.google.com/store/apps/details?id=com.mojang.minecraftpe) | [Bedrock touch schemes](https://www.minecraft.net/en-us/article/1-19-50-update-available-bedrock) pair joystick movement with direct touch or crosshair aiming. The [controls guide](https://www.minecraft.net/en-us/article/minecraft-controls) distinguishes movement, use and sustained breaking. | Keep steering in a familiar place and let the player deliberately address an object. Keep the end of the action visible. | A finger obscures an isometric trunk. Continuous pressure adds fatigue. Do not require a hold or copy the crosshair. The release also included onboarding, so it cannot establish tutorial-free learning. |
| Animal Crossing Pocket Camp Complete · [500K+](https://play.google.com/store/apps/details?id=com.nintendo.zasa) | [Nintendo’s controls](https://faq.complete.ac-pocketcamp.com/hc/en-us/articles/37571573161881-How-do-you-move-the-player) use the scene for travel, conversation, picking up items and fishing. [Requests](https://www.nintendo.com/au/games/mobile/animal-crossing-pocket-camp-complete/) connect gathered goods to things the player can make and visitors. | A fish means more when a named person or a fire gives it a purpose. Let the player see the need and the destination together. | A tap on open terrain must leave Runa alone under decision 27. Object selection can never implicitly accept a request. |
| Hay Day · [100M+](https://play.google.com/store/apps/details?id=com.supercell.hayday) | [Supercell’s order board](https://support.supercell.com/hay-day/en/articles/truck-orders-2-2.html) distinguishes orders that are ready. [Shop placement](https://support.supercell.com/hay-day/en/articles/the-shop.html) connects the catalogue to land and shows unavailable items. | Show what can be done with stock already in hand. Let a player see a project on the ground early. | Here a builder must arrive with goods. Distinguish planned, clearing, supplied and finished. Preserve an explicit final cost and accessible placement without dragging. |

[Apple’s game design session](https://developer.apple.com/videos/play/wwdc2024/10085/) supports thumb reach, contextual glyphs and feedback visible beyond the finger. Use its 44-point target guidance and [Android’s 48 dp guidance](https://developer.android.com/guide/topics/ui/accessibility/views/apps-views) as native references. Measure the final projected hit areas in the Web player. Unity design units, display pixels, CSS pixels, points and dp are not interchangeable.

## What happened in Beyond the Hills

| Goal and visible clue | Predicted consequence to test | Actual effect and way back | Evidence |
|---|---|---|---|
| Start, from the fjord | Play brings me to a choice of lives | Play → River Meadow → role. Normal is selected. Village adds a paused planner choice. Back is available before starting. The first planner screen references Restorations under More before I have seen More. | Observed on phone, Runa also on desktop. 3 / 4 activations. |
| Find something useful on arrival | The bright gold Open button starts the main task | Two letters greet Runa, four greet Village. Open is mail. Later leaves it unread. The world already has a log or an unfinished house, neither is explained by that button. | Observed, [mail handler](../../../Assets/Play/JournalMail.cs). |
| Chop that fir | Tap the axe or tap the tree | Equipment slots equip. Tapping the trunk selects one fir, shows the yield and offers Cut tree, Walk here or Cancel. Cut tree approaches, cuts and raises logs from 1 to 2. First feedback was “Approaching plot”. | Observed 2 on touch, mouse preview confirmed. Actions → Gather → Cut fir is 3 and chooses by proximity. |
| Start fishing | The water or a rod tells me how | Actions → Gather → Fish took 3. While walking, Stop was usable and Reel and Long cast were already visible but disabled. The catch goes to the pack here. A cast and timing challenge follow. | Observed on phone. [Fishing rules](../../../Assets/Simulation/Fishing.cs) and [bank card](../../../Assets/Play/TrailHud.cs) show the alternative in 2 on dry ground. |
| Decide what to build | Build should tell me what the village needs | Homes opens first. Build → Materials → Woodcutter → Place building → land → Build here. “Planks 0 left” beside an enabled confirmation is the projected balance. The result “Marta bringing Plank” immediately explains the system. Cancel before paying, close the site afterwards. | Observed 6 including one land tap, no rotation. [Budget](../../../Assets/Play/VillageHud.cs) and [catalogue](../../../Assets/Play/BuilderBook.cs). |
| Walk as Runa after a village start | Portrait gives me control | One tap followed her automatic fishing trip. Take over and Reel appeared. While dragging, the stick stayed put and the knob moved. At rest Hall, Nearby and a sickle competed with tools, Pack and Actions. In short landscape the sickle looked detached and the quick slots were small. | Observed idle, drag, release and rotation on inhabited start. The cottage returns to Village. Solo-to-founded rotation still needs replay. |
| Resume | Continue restores my last activity | A fresh reload offered Continue. One tap restored the established world in Runa view, bringing fish home. This does not test losing the first unsaved minute. | Observed same-build reload. [Start and save](../../../Assets/Play/RoleHud.cs) and [autosave](../../../Assets/Play/ValleyGame.cs). |

### Less visible risks from source

- [Journey dock](../../../Assets/Play/QuickSlots.cs) and [Trail HUD](../../../Assets/Play/TrailHud.cs) have different jobs. A fresh solo traveller already owns an axe, one log and three grain. The conditional Cut fir shortcut generally needs zero logs. It chooses the nearest known mature tree. Current Fish nearby finds a shore within 14 tiles and can ignore the selected bank. A bank is dry land. A highlighted destination must survive the command.
- [Garden bar](../../../Assets/Play/GardenBar.cs) can show the same verb for picking a patch and committing work. [Role HUD](../../../Assets/Play/RoleHud.cs) takes a different path in seed mode. Reuse eligibility and ownership checks. Keep automatic harvest quiet.
- [World input](../../../Assets/Play/ValleyGame.cs) captures two touches for the camera. Some target picking resumes manual control before identifying the object. Passive selection encoded as a picked cell can reset the [idle help timer](../../../Assets/Simulation/VillageHelp.cs). The design must protect those interactions before it changes the layout.
- [Inhabited Village](../../../Assets/Simulation/InvitedParty.cs) supplies six neighbours and a partly built home. Runa’s later invitation brings a different settlement. A prompt written for either starting state will be wrong in the other.
- The current clock runs 240 simulated seconds per day at [5/6](../../../Assets/Simulation/SimulationClock.cs) normal rate. With a 09:00 opening at tick 1200, [supper](../../../Assets/Simulation/DailyLife.cs) is about 2m12s away, day two about 3m36s away, and [the roof request](../../../Assets/Simulation/VillageRequests.cs) can appear on days 4–5, roughly minutes 13–23 with an eligible hall. Sleep, pause, speed and performance change this. Drive guidance from state, never a wall-clock script.

## Design verdict

Keep the three-step opening and strong payoff in the world. Spend the redesign on the gap between them. The dock should answer one local question. The journal should remember one longer intention. The village should show why a person or building needs help. Compare [two ways of choosing the local target](design.md) with the same art, triggers, costs and outcomes before selecting a default.

## The decision in numbers

These are matched task hypotheses. Distinguish the existing shortest safe route from the more visible menu route. No benefit is counted for a button the player cannot find.

| From a free map, with one clear eligible subject | Current route | Ready action | Pick first |
|---|---|---|---|
| Start cutting a chosen fir | 2 with the trunk, 3 via solo Gather for a nearest fir | 1 | 2 |
| Start fishing | 2 with a dry bank, 3 via solo Gather | 1 | 2 |
| Start a ripe communal harvest in manual Runa view | 2 on a selectable patch, from source | 1 | 2 |
| Confirm a suggested woodcutter on a clear plot | 6 via catalogue | 3 | 3 |
| Open a free preview, then decide against building | No spend on Cancel | No spend | No spend |

Reducing a menu route from three presses to one only matters when the player trusts what will happen. In a crowded grove, one wrong cut is worse than a second press. At the river, teaching the player that the shore matters is more valuable than merely hiding Gather.

### Review record

An isolated tap comparison used the Web captures as scenery, with a steady left thumb area and a right action group. The study is a simulation of choice, not a Unity build. Chrome touch emulation exercised a ready cut in one press, object-first cut and fishing in two, a blocked pack and a three-press plan. Small portrait, short landscape and desktop layouts were inspected after fixing the landscape action area being below the fold. The comparison does not simulate routes, stock mutation, gestures, save writes or the fishing challenge. These remain implementation tests.

Reproduce the comparison with the same marked fir, reachable dry bank, packed inventory and suitable site. Use the same art, scale, captions and camera. Randomise the first variant across participants. Record whether the first touch was the tool, target, verb or menu, and whether a player can correct a mistaken selection before paying. The important comparison is time to the first intended result with zero accidental actions.
