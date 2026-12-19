# Beyond the Hills · Nordic art direction

**Owner-approved visual direction · 19 December 2026.** This is the visual authority for the game. It supersedes the earlier medieval and contemporary treatments. The [game manual](game-design.md) remains authoritative for mechanics. The [README](README.md#play) describes what players can do today.

A red mill turns beside a cold stream. Sunlight catches the white trim and the end of the log Marta carries. At district scale, you see where the timber is going. Lean closer and one of the mossy stones beside the bridge appears to be asleep.

That is the order of attention. **See the work first, recognise the people next, discover the folklore last.**

[Reference order](#reference-order) · [The valley](#the-valley) · [People](#people) · [Projection](#projection) · [First interaction](#first-interaction) · [Current assessment](#current-assessment) · [Proposed sequence](#proposed-sequence)

## Reference order

The [original brief](art/references/nordic/00-Beyond-the-Hills-Art-Brief.md) and its five PNGs are preserved as supplied in [the local reference folder](art/references/nordic/). The brief retains its Drive links for provenance. Use the local copies below when working offline. Every image here is concept art. [Game captures](README.md#directional-porter-verification) record the actual build.

| Reference | What to take from it | Where its authority ends |
| --- | --- | --- |
| [01 · Green Troll Menu](art/references/nordic/01-Green-Troll-Menu.png) | Title lettering, sleeping troll, leaf details, welcoming landscape and main actions | The logo is embedded in the painting. No production logo file is supplied. Use 03 for villagers. |
| [02 · Isometric Settlement](art/references/nordic/02-Isometric-Settlement.png) | Primary gameplay view. District composition, aligned footprints, scale relationships, transport and HUD | Derive angles from the camera. The painted population, quantities and buildings imply no new game state. |
| [03 · Valley Folk](art/references/nordic/03-Valley-Folk.png) | Silhouette, work clothes, expression, age and personality | Translate the portrait detail to the gameplay distance and camera. |
| [04 · Settings Layout](art/references/nordic/04-Settings-Layout.png) | Supporting sketch for spacing, grouping, hierarchy and a clear way back | Replace the orange accent. The example tabs and switches are not a feature list. |
| [05 · First Delivery Layout](art/references/nordic/05-First-Delivery-Layout.png) | Supporting sketch for the first tip, current activity and selected plot | Use 02 geometry and green highlights. Discard the instruction that simply selecting a plot reroutes goods. |

Retire the red-berry and orange-sun title variants. The three older images directly under [art/references](art/references/) remain historical evidence only. Existing game textures and screenshots also have no authority over the new look.

## The valley

![Gameplay concept 02. Timber mill and bridge, building frame and working paths in a Scandinavian valley](art/references/nordic/02-Isometric-Settlement.png)

**Place.** A timeless Scandinavian working landscape. Use red and ochre painted boards, white corner trim, mossy shingles, restrained carved details and open work bays. Give a sawmill a waterwheel and visible cutting floor. Let an oven, a striped awning and a stack of flour sacks identify a bakery. Avoid castle-town silhouettes, conspicuously modern machinery and ornamental clutter that hides entrances.

**Landscape.** Mix bright birch trunks with dark spruce, pasture, stone, water, moss and patches of wildflowers. Leave quiet ground beneath busy traffic. Preserve broken banks and worn, curving paths where they meet aligned structures. A handcart, fence opening or worn threshold can explain a delivery route. Follow the eye from source to worker to consumer before adding another building.

**Light and scale.** Use warm daylight, consistent shadow direction and contact shadows where feet, stacks and foundations touch the ground. Use doors, a worker, a board and a cart as shared scale references. At settlement zoom a load must read against the road. At neighbourhood zoom the destination and work area should be apparent. Close up, reveal joinery, stitching and grain without replacing the scene.

**Folklore.** Keep Nordic mythology playful and easy to overlook. The rock troll beside the water in 02, the nisse at the fence in 01 and the quiet carved stone in 05 suggest how to do it. Keep these out of the way of routes, selection marks and stock. A sleeping stone need not promise a quest. [Decision 06](game-design.md#decision-06) governs when the extraordinary changes everyday work.

## People

![Wardrobe concept 03. Six valley residents in practical knitwear, overalls, aprons and outdoor layers](art/references/nordic/03-Valley-Folk.png)

Combine heritage knits and embroidery with familiar work jackets, dungarees, rolled cuffs, aprons and sturdy boots. Distinguish residents by posture, build, hair and work gear before relying on fine patterns. Preserve variety of age, skin tone and expression. A saw, basket or pack should help identify work without becoming a permanent substitute for an actual load.

**Marta** is the first test. Keep her braid, red knitted cap, patterned sweater, blue work dungarees and boots readable. Simplify the sweater to a few light and dark shapes at distance. Keep the hands and carried goods separate in silhouette. Show the bark and round cut end of a log against the pale, straight edge of a sawn plank. Check both loads from the front and back and through the turn. Her facing must agree with the route on screen, even on a slope.

## Projection

The title vista may have a horizon and painterly perspective. **Gameplay is strictly isometric.** Use a fixed orthographic camera with no perspective convergence. Start with 45° yaw and approximately 35.264° downward elevation. The acceptance test is symmetric projection of equal ground axes, not a match to a painted roof or a particular editor field.

1. On a flat patch project an origin, a unit step along X and a unit step along Z. The screen vectors must have equal length and mirror one another at approximately 30° to horizontal. World up projects vertically. Complete a unit square and check that its diamond has equal edges. Test far, middle and near zoom.
2. Use a hidden grid for footprints, door thresholds, roof ridges, timber stacks and construction phases. Keep one ground pivot per placement. The plot, masonry, frame and finished bakery must occupy the same footprint and meet the same gate. Preserve organic roads, river bends and real elevation. The flat-axis test does not require every trail to run diagonally.
3. Keep the same world units, assets, pose anchors and animation phase throughout zoom. Test a live delivery behind a tree and a roof, at a bank and across a slope. Check boots, hidden parts of the load, emergence, selection, panning, follow and centre. A change in height alone must not reverse the walk.
4. Use original reusable components. Save source sheets or meshes, scale, facing, pivots, import settings and placement inputs. Automate repeatable extraction and alignment. Regenerate and place one variant without asking the owner to mask or reposition it. Review it in the game. Never use a flattened concept as terrain or a menu with invisible click targets.

## First interaction

![Title concept 01. A sleeping moss-haired troll rests on the green wordmark beside an illustrated valley](art/references/nordic/01-Green-Troll-Menu.png)

**Title.** Let the troll’s hands rest on the green lettering. Keep its mossy hair, small leaves and sleeping expression legible when the window shrinks. Preserve a quiet ivory area behind the mark, the sweep of the river and the distant sleeping hill. Produce separate logo and backdrop assets. Use native Godot controls for **Play**, **Settings** and **Quit**. Play enters the real existing valley. Only show Continue if it can resume real saved state.

**Shared interface.** Forest green carries the wordmark, main actions, icons and emphasis. Ivory carries quiet panels, secondary buttons and reversed text. Reserve red and ochre for the world. The orange highlights in 04 and 05 are superseded. Establish one theme with readable labels, generous hit areas, clear focus outlines and distinct normal, hover, pressed and disabled states. Pair colour with shape, text or an icon. Keep the terrain visible between compact groups.

**Settings.** Use the [04 layout](art/references/nordic/04-Settings-Layout.png) for a calm panel with aligned labels, values and a clear close action. Offer only functional preferences. Persist them across restarts separately from game saves. Open from title or play, preserve the prior pause and speed state, and return focus to the invoking control on close. Test both a running valley and an already paused one.

**Valley.** Use [02](art/references/nordic/02-Isometric-Settlement.png) for the visual language and [05](art/references/nordic/05-First-Delivery-Layout.png) for the distribution of information.

| Position | Responsibility |
| --- | --- |
| Upper left | Live stock with distinct log and plank icons. A load in transit is unavailable at the mill. |
| Upper right | Pause, speed and Settings. Make the current state unmistakable. |
| Lower left | A dismissible first tip or Marta’s activity. Avoid covering the route. |
| Lower right | Selected plot, actual installed materials, progress and an explicit action appropriate to the order. |

**Proposed tip** “Select a bakery to inspect it. Choose Prioritise to send the next plank there.” Selecting alone must leave the order untouched. Keep an explicit Build action for an unopened site. Use **Suspend** and **Resume** for work that retains installed materials. Preserve access to logging, follow, centre and reset. Protect progress on reset and quit, including keyboard and window close paths.

These are future interaction requirements. [Today's controls](README.md#play) still place or prioritise on a plot click and call suspension Cancel. Keep [the existing transfer rules](game-design.md#play-today) intact. A choice made during delivery returns the plank to the mill before reassignment. Illustrate what actually happened, including when a site has no work.

## Current assessment

Reviewed against `f6a681d` on 19 December 2026. These are source observations and comparisons with repository captures. No new Nordic gameplay, menu or settings screen is shown here.

| Area | Evidence in the current game | Consequence |
| --- | --- | --- |
| First impression | [Startup](project.godot) opens [Valley](Valley.tscn) directly. [New valley](Hud.cs#L60-L66) resets immediately. [Escape](Valley.cs#L49-L59) quits. | The identity and safe entry flow are absent. A colour change alone cannot deliver them. |
| District | [Settlement](captures/Settlement.png) and [finished bakery](captures/Bakery.png) show readable work sites, green terrain and a stream. Tile roofs, dark framing and repeated trees dominate. | Preserve work areas and the river. Rebuild the mill and one bakery around painted boards, white trim, moss and a mix of birch and spruce before expanding the kit. |
| Geometry | [Camera](Valley.cs#L7-L14) is orthographic with zero yaw. [Landscape](Landscape.cs#L65-L86) gives flat building sheets a fixed tilt. [Terrain](Meadow.gdshader#L10-L24) draws paths from fixed waypoints. | Painted roof lines imply depth but cannot establish a common footprint. Changing yaw alone would turn those sheets obliquely to the camera. |
| People | [Marta](Porter.cs) already uses both bearings, mirroring, boot anchors and three cargo states. [Pickup](captures/Pickup.png), [turn](captures/Follow.png) and [plank](captures/Plank.png) show a braid and soft cap with older clothing. | Preserve the cargo and walking states. Recheck projected directions and update the outfit from 03 before producing more residents. |
| Interaction | [HUD](Hud.cs#L28-L100) uses fixed rectangles, brown and gold controls, disabled keyboard focus on buttons and two permanent order groups. [Picking](Valley.cs#L60-L86) calls Order directly. | Keep stock, activity and commands. Separate inspection from commitment and cover keyboard navigation, pause restoration and smaller windows. |
| State | [Economy](Simulation/Economy.cs) governs custody and demand. [Site stages](Landscape.cs#L114-L129) change with deliveries. Workshop figures, pictured heaps and the wheel are painted into the scene. | Preserve real stages and counters. Separate moving machinery and variable piles from backgrounds before suggesting activity or quantity. No extra production or residents just to fill the picture. |

### What the camera test showed

A separate Godot 4.5.1 headless check used a 1280 × 720 SubViewport, an orthographic Camera3D, the current focus and distance, and camera sizes 16, 13.5 and 5. Subtract the projected origin from each projected unit endpoint using `UnprojectPosition`. These are projection measurements. They do not measure asset fit, performance or playability.

| Ground unit at size 13.5 | X length | Z length | Screen angles from right, positive down |
| --- | ---: | ---: | --- |
| Current · yaw 0°, elevation 36° | 53.33 px | 31.35 px | 0°, 90° |
| Candidate · yaw 45°, elevation 35.26439° | 43.55 px | 43.55 px | 30°, 150° |

The candidate retained equal lengths at sizes 16 and 5 (36.74 and 117.58 px respectively). The present camera retained a Z to X ratio of 0.588. Its angle of elevation is close. The missing yaw accounts for the large difference in the ground view.

**A route catches a problem the diamond cannot.** Project the mill at (0, 1) and the two [gate coordinates](Landscape.cs#L8-L11) with the existing height function. From mill to site 1 the screen bearing changes from −12.93° to +14.23°. Site 2 changes from +20.46° to +67.23°. Both go down the screen with the candidate. A rule based only on the sign of world Z will face the wrong way on one leg. Evaluate facing from the camera-relative ground tangent, excluding vertical bob. Check whether four views still suffice. Preserve simulation distances and order timing.

## Proposed sequence

**Recommendation.** Keep Godot, C#, the height surface and the existing economy. First establish a common projection in the real valley. In parallel design the title and theme from 01. Defer bulk asset replacement until the owner can judge one representative route in motion. This is a plan for review, not an instruction to start a rewrite.

1. **Prove the view.** In the same game, project a diagnostic grid and the existing gates. Adjust camera-relative dragging, framing, hit testing, sprite orientation and facing together. Recheck both destinations. Compare anchored illustrated layers with a shallow mesh for one roof only if overlap fails. Keep the simplest option that passes. Review a live trip at three scales before committing to a production method.
2. **Make one journey representative.** Author one Nordic mill, the four stages of one bakery, a small vegetation set and Marta’s three load states from the approved wardrobe. Give the player a native title, shared theme and Play into this valley. Add one quiet folklore detail. Inspect the first minute on the laptop, including the gate, shadows and cargo through the bend.
3. **Complete the interaction.** Implement the shared Settings path, contextual plot panel, explicit orders and progress protection. Retain the same simulation operations. Update UI tests alongside the changed input contract. Only extend the kit after visual review.

**Evidence for approval.** Run the [headless and windowed checks](README.md#build-and-check). Keep the [economic tests](Tests/Program.cs) for priority diversion, interruption, recovery, cancellation and conservation. Verify inspection alone makes no order, an explicit switch returns the load and suspension retains installed planks. Test keyboard and mouse, persisted preferences, focus return, both pause states, reset and quit cancellation, and a small window. Capture title, settings, opening view and a busy delivery at far, middle and near zoom from the packaged game. Record device, resolution, timings, placeholders, untested paths and the largest remaining mismatch. Compare with 01–03 and the current baseline before scaling production.
