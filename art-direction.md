# Beyond the Hills · Nordic art direction

**Owner-approved visual direction · 19 December 2026.** This is the visual authority for the game. It supersedes the earlier medieval and contemporary treatments. The [game manual](game-design.md) remains authoritative for mechanics. The [README](README.md#build-and-check) describes what players can do today.

A red mill turns beside a cold stream. Sunlight catches the white trim and the end of the log Marta carries. At district scale, you see where the timber is going. Lean closer and one of the mossy stones beside the bridge appears to be asleep.

That is the order of attention. **See the work first, recognise the people next, discover the folklore last.**

[Reference order](#reference-order) · [The valley](#the-valley) · [People](#people) · [Projection](#projection) · [First interaction](#first-interaction) · [Current assessment](#current-assessment) · [Proposed sequence](#proposed-sequence)

## Reference order

The [original brief](art/references/nordic/00-Beyond-the-Hills-Art-Brief.md) and its five PNGs are preserved as supplied in [the local reference folder](art/references/nordic/). The brief retains its Drive links for provenance. Use the local copies below when working offline. Every image here is concept art. [Game captures](README.md#captures) record the actual build.

| Reference | What to take from it | Where its authority ends |
| --- | --- | --- |
| [01 · Green Troll Menu](art/references/nordic/01-Green-Troll-Menu.png) | Sleeping troll identity for the village badge | The title treatment and background are retired. Follow the [fjord menu](#first-interaction). |
| [02 · Isometric Settlement](art/references/nordic/02-Isometric-Settlement.png) | Primary gameplay view. District composition, aligned footprints, scale relationships, transport and HUD | Derive angles from the camera. The painted population, quantities and buildings imply no new game state. |
| [03 · Valley Folk](art/references/nordic/03-Valley-Folk.png) | Silhouette, work clothes, expression, age and personality | Translate the portrait detail to the gameplay distance and camera. |
| [04 · Settings Layout](art/references/nordic/04-Settings-Layout.png) | Supporting sketch for spacing, grouping, hierarchy and a clear way back | Replace the orange accent. The example tabs and switches are not a feature list. |
| [05 · First Delivery Layout](art/references/nordic/05-First-Delivery-Layout.png) | Supporting sketch for the first tip, current activity and selected plot | Use 02 geometry and green highlights. Discard the instruction that simply selecting a plot reroutes goods. |

Retire the red-berry and orange-sun title variants. The three older images directly under [art/references](art/references/) remain historical evidence only. Existing game textures and screenshots also have no authority over the new look.

## The valley

![Gameplay concept 02. Timber mill and bridge, building frame and working paths in a Scandinavian valley](art/references/nordic/02-Isometric-Settlement.png)

**Place.** A timeless Scandinavian working landscape. Use red and ochre painted boards, white corner trim, mossy shingles, restrained carved details and open work bays. Give a sawmill a waterwheel and visible cutting floor. Let an oven, a striped awning and a stack of flour sacks identify a bakery. Avoid castle-town silhouettes, conspicuously modern machinery and ornamental clutter that hides entrances.

**Landscape.** Mix bright birch trunks with dark spruce, pasture, stone, water, moss and patches of wildflowers. Leave quiet ground beneath busy traffic. Preserve broken banks and worn, curving paths where they meet aligned structures. A handcart, fence opening or worn threshold can explain a delivery route. Follow the eye from source to worker to consumer before adding another building.

**Woodland visitors.** Paint [animals](Assets/Resources/Visitors.png) and the [stone troll](Assets/Resources/StoneTroll.png) from the same elevated three-quarter viewpoint as villagers. Keep the feet on the terrain, with movement following the grid axes or their diagonals. The stone troll is an old, weathered boulder with amber eyes. Keep the friendly green sleeping troll for the identity and opening artwork. One sighting at a time leaves room for work in the foreground.

**Light and scale.** Use warm daylight, consistent shadow direction and contact shadows where feet, stacks and foundations touch the ground. Use doors, a worker, a board and a cart as shared scale references. At settlement zoom a load must read against the road. At neighbourhood zoom the destination and work area should be apparent. Close up, reveal joinery, stitching and grain without replacing the scene.

**Folklore.** Keep Nordic mythology playful and easy to overlook. The rock troll beside the water in 02, the nisse at the fence in 01 and the quiet carved stone in 05 suggest how to do it. Keep these out of the way of routes, selection marks and stock. A sleeping stone need not promise a quest. [Decision 06](game-design.md#decision-06) governs when the extraordinary changes everyday work.

**The edge of discovery.** Keep the [unexplored valley](captures/Habitats.png) quiet. Fade pine green to pure black eight walking steps beyond the known edge. Let a narrow band of pale, slowly moving vapour trace the [routes people have opened](captures/Valley.png). Low plants disappear into the mist. Judge a tree by where its trunk meets the ground so the crown stays whole. Preserve the same boundary at every zoom.

## People

![Wardrobe concept 03. Six valley residents in practical knitwear, overalls, aprons and outdoor layers](art/references/nordic/03-Valley-Folk.png)

Combine heritage knits and embroidery with familiar work jackets, dungarees, rolled cuffs, aprons and sturdy boots. Distinguish residents by posture, build, hair and work gear before relying on fine patterns. Preserve variety of age, skin tone and expression. A saw, basket or pack should help identify work without becoming a permanent substitute for an actual load.

**Marta** is the first test. Keep her braid, red knitted cap, patterned sweater, blue work dungarees and boots readable. Simplify the sweater to a few light and dark shapes at distance. Keep the hands and carried goods separate in silhouette. Show the bark and round cut end of a log against the pale, straight edge of a sawn plank. Check both loads from the front and back and through the turn. Her facing must agree with the route on screen, even on a slope.

### Current cast

Give adults distinct ages, smaller eyes and sturdy working proportions. Keep the warmth in the fabrics and expressions. For wildlife, use field-guide proportions and alert, understated gestures.

Match [the eight villagers at the hall](captures/Folk.png) to their [People portraits](captures/People.png). [Sheet A](Assets/Resources/VillagersA.png) contains Marta in a red cap, Liv with a silver bun and embroidered dress, Erik in a blue work jacket and flat cap, and Signe in a green coat with natural curls. [Sheet B](Assets/Resources/VillagersB.png) contains Nils in spectacles and ochre knitwear, Ida with a blonde ponytail and floral hem, Oskar with a copper beard and leather apron, and Freja in a red scarf and rust jacket. Keep the roster order stable. Each row has three poses facing down-right and three facing up-right. Use the middle pose in each view as the neutral stance for the [walking rig](Assets/World/WalkingRig.cs). Keep the painted face and upper body. Model each thigh, shin, cuff and boot in 3D and sample its fabric and leather from the same resident’s sheet. Turn the legs along the projected route. After heel contact the hips settle over the supporting boot, then rise as the other knee passes. Let the trailing heel lift while the toe still supports the foot. A porter bends a little deeper under a load. Check the [morning walk](captures/CasualWalk.gif) for weight transfer and the [group](captures/Folk.png) for boots under long hems. Let arms counter the leg swing and limit that movement when carrying goods. Mirror for leftward travel. Draw goods separately so the courier keeps the same clothes throughout a delivery.

## Projection

The title vista may have a horizon and painterly perspective. **Gameplay is strictly isometric.** Use a fixed orthographic camera with no perspective convergence. Start with 45° yaw and approximately 35.264° downward elevation. The acceptance test is symmetric projection of equal ground axes, not a match to a painted roof or a particular editor field.

1. On a flat patch project an origin, a unit step along X and a unit step along Z. The screen vectors must have equal length and mirror one another at approximately 30° to horizontal. World up projects vertically. Complete a unit square and check that its diamond has equal edges. Test far, middle and near zoom.
2. Use a hidden grid for footprints, door thresholds, roof ridges, timber stacks and construction phases. Keep one ground pivot per placement. The plot, masonry, frame and finished bakery must occupy the same footprint and meet the same gate. Preserve organic roads, river bends and real elevation. The flat-axis test does not require every trail to run diagonally.
3. Keep the same world units, assets, pose anchors and animation phase throughout zoom. Test a live delivery behind a tree and a roof, at a bank and across a slope. Check boots, hidden parts of the load, emergence, selection, panning, follow and centre. A change in height alone must not reverse the walk.
4. Use original reusable components. Save source sheets or meshes, scale, facing, pivots, import settings and placement inputs. Automate repeatable extraction and alignment. Regenerate and place one variant without asking the owner to mask or reposition it. Review it in the game. Never use a flattened concept as terrain or a menu with invisible click targets.

## First interaction

Keep a controlled resident’s silhouette clear at every zoom. Use the portrait and camera follow for identity. Place temporary feedback on the seed patch, crop or single square being acted on. See [personal controls and the proposed phone trial](game-design.md#decision-27).

![Main menu at dusk beside the fjord](captures/Title.png)

**Loading.** The sleeping troll forms a mountain above a lantern bearer and the village under the northern lights. Show real loading progress over the dark foreground. Use the portrait or wide painting to keep both figures in frame. Let the northern lights shift very slightly in the sky. Keep the horizon still. Respect the device’s reduced-motion preference.

**Main menu amendment · 20 December 2026.** The owner retired the bright morning landscape and oversized green logo. Use the [fjord at dusk](Assets/Resources/Fjord.png) in both orientations. Preserve the warm windows against the cool lake. Set the title in quiet ivory type like the loader. Leave the picture edge to edge, with the controls inside the safe area. Check [portrait](captures/PortraitTitle.png) separately. Keep the sleeping troll in the loading scene and village badge.

**Shared interface.** Use the owner’s latest direction for [decision 27](game-design.md#decision-27). Keep the resting map quiet. The troll is the entry point. Give expanded controls the tactile character of a classic strategy game through Nordic materials. Cut spirals into granite, let moss and small flowers grow along the rim, and use timber over dark soil behind ivory lettering. Reserve warm gold for emphasis and forest green for controls. Keep the art original. Let the same materials frame the title, settings and selection panels.

**Valley.** Use [02](art/references/nordic/02-Isometric-Settlement.png) for the visual language. The earlier permanent HUD distribution in 05 is superseded.

| State | What to show |
| --- | --- |
| [Rest](captures/PortraitOpening.png) | One sleeping troll. No minimap, goal banner or stock strip. |
| [Commands](captures/Council.png) | Group the portrait, relevant status and illustrated actions. Expose time and settings here. Keep Resume reachable during pause. |
| [Inspection](captures/Workshop.png) | Selected subject, job, progress and relevant actions. For construction, show installed materials. |
| [Personal play](captures/Tools.png) | The villager portrait or active tool replaces the troll. Preview one square at a time. |
| Inventory | Keep goods in transit separate from free stock at the hall. Show building costs during planning. |

**Tip guidance.** “Select a workshop to inspect it. Choose Prioritise to give it first call on the next available worker.” Selecting alone must leave the order untouched. Keep placement explicit. Distinguish pausing work from removing a site. Preserve access to logging through the woodcutter, follow, centre and reset. Protect progress on reset and quit, including keyboard and window close paths.

The [Unity interface](Assets/Play/Interface.cs) separates inspection, placement and orders. [Priority](Assets/Simulation/Town.cs) affects new assignments. Suspend recalls assigned workers and retains staged materials. Cancel construction removes an unfinished site and leaves staged goods for pickup. Compare the [worked example](game-design.md#play-today).

## Current assessment

Compare the [captures](README.md#captures) with the ranked references. The following points describe the Unity sources. The projection checks below include the Unity player and the earlier Godot comparison.

| Area | Unity implementation | What to check in motion |
| --- | --- | --- |
| First impression | [Fjord painting](Assets/Resources/Fjord.png) and [game controls](Assets/Play) | Check smaller displays, focus and keyboard navigation. |
| District | [Narrower roads through varied meadow](Assets/World/Landscape.cs) | Follow a load past wildflowers and behind a roof. Check that the road stays distinct from a worn path at district scale. |
| Projection | [Orthographic camera](Assets/World/ValleyWorld.cs) looking along (1, −1, 1) | Measure ground axes at three scales. Check picking and placement on a slope. |
| People | [Eight individually illustrated workers](Assets/World/Workers.cs). | Compare clothing with 03. Check cargo recognition and overlapping figures at the hall. |
| Interface | [Site actions, goods and production](Assets/Play/Interface.cs) | Check whether a player can spot four loaves at the hall and find the biscuit switch at the bakery. |

### Reusing the illustrations

The [building stages](Assets/Resources/Frames.png) use three consecutive cells per buildable kind in reading order, wrapping at five columns. Rebuild the atlas with `swift Tools/frames.swift` on macOS. Compare [the cottage sequence](README.md#captures) with reference 02. Keep people and delivered goods separate from the timberwork.

The [Harvest atlas](Assets/Resources/Harvest.png) has four rows of four images. Its first seven tiles follow the inventory order from logs through biscuits. The saw and hammer identify construction. [The remaining tiles](Assets/World/Details.cs) provide wildflowers, stones, fencing, produce, signage and a handcart. The [build menu](Assets/Play) uses the same cottage variants as the settlement. The windmill button retains a compact painted silhouette for recognition. Repeat the test at a small size and at close zoom. Pay particular attention to bright foliage behind workers, texture edges on the goods and the contact between the waterwheel and its pool.

The [riverside sheet](Assets/Resources/Riverside.png) pairs red and blue cottages with the timber crossing and granite outcrops. Keep both stone landings on the bridge path. The feet of a [traveller crossing](captures/BridgeWalk.png) should follow the deck. Carry diagonal paths through corners and leave strips of grass between separate routes.

The [sawmill wheel](captures/Waterwheel.gif) turns with the water between orders. The blade follows the rail only while someone cuts planks. The [illustration shader](Assets/World/Resources/Illustration.shader) uses the 537 × 470 Nordic crop before the building is fitted to the ground. Keep the hub at (91, 326) and check the bucket lip against the falling water in [portrait](captures/PortraitWheel.png). Keep oven light local to the bread and stone arch.

The [mill sheet](Assets/Resources/HarvestMill.png) separates the tower, sail assembly, wood cart and drying rack. Keep the hub on the tower axle. Turn the sails during flour production and hold them still with reduced motion. Check the [working mill](captures/Milling.png) at walking and village scale. Compare [evening windows](captures/Night.png) with daylight. Keep cottage gardens and stored goods clear of the entrance.

### What the camera test showed

The [shared grid](Assets/Simulation/GridFootprint.cs) defines every playable footprint. Snap trunks and flower clusters to cell centres, reserve ground for the trunk and leave space for the crown near a busy path. Trees can meet in woodland. The [placement preview](captures/Preview.png) uses the finished workshop and the same bounds as construction, including the entrance strip. Keep the walking route clear of yard props.

In [portrait](captures/PortraitOpening.png), keep the badge within thumb reach. Open a two-row command panel above the bottom edge. Leave the world visible above compact [planting controls](captures/PortraitPlanting.png). Preserve corner proportions and mirror short sections of stone and timber to extend a frame. Preserve the camera bearing in either orientation.

In [garden view](captures/Planting.png), one [building yard](captures/Scale.png) spans three walking steps or six garden squares per side. The hall fills most of the projected diagonal. The woodcutter’s shed leaves more open yard. All construction stages use the width of the planned workshop. Show only the selected square with a faint outline on the terrain. Preview the actual [decoration](captures/Decorate.png) at its final scale. Mark the controlled worker in gold and leave the bed visible below their feet.

The wider valley uses the same camera at sizes 2.4, 7.5, 16 and 24. On level ground, the two road axes pitch 30° in opposite directions from the horizontal. Outside the central meadow routes follow the contours. The [foundation mesh](Assets/World/Foundations.cs) fits two measured edges on each rectangular workshop illustration to those axes. The [farm](captures/Farm.png), [sawmill](captures/Mill.png) and [bakery](captures/Bakery.png) use independent eave measurements. Centre their measured floors over the working area and reserve space at the front for deliveries. The Mac player verifies 12 selected foundation edges and three long eaves at all four sizes. This includes the farm fence and quarry loading platform. The round windmill has no rectangular sill to calibrate. Check the [road](captures/Road.png) and [full valley](captures/Valley.png) visually as well. Measurements apply to the selected anchors, not every painted line.


In the Unity Mac player at `3dc60ee` the [projection check](Assets/Play/PlayerProof.cs) measured 30.00002°, 30.00002° and 29.99988° from screen horizontal at orthographic sizes 2.4, 7.5 and 16. The opposite ground axis mirrored each angle. Projecting terrain point (5, −3) and picking it again returned the same point within 0.01 units at all three scales. These checks cover geometry. Compare [the latest captures](README.md#captures) separately for illustrated proportions and occlusion.

A historical Godot 4.5.1 headless check used a 1280 × 720 SubViewport, an orthographic Camera3D, the original focus and distance, and camera sizes 16, 13.5 and 5. Subtract the projected origin from each projected unit endpoint using `UnprojectPosition`. These are projection measurements. They do not measure asset fit, performance or playability.

| Ground unit at size 13.5 | X length | Z length | Screen angles from right, positive down |
| --- | ---: | ---: | --- |
| Original · yaw 0°, elevation 36° | 53.33 px | 31.35 px | 0°, 90° |
| Adopted · yaw 45°, elevation 35.26439° | 43.55 px | 43.55 px | 30°, 150° |

The candidate retained equal lengths at sizes 16 and 5 (36.74 and 117.58 px respectively). The original camera retained a Z to X ratio of 0.588. Its angle of elevation is close. The missing yaw accounts for the large difference in the ground view.

**A route catches a problem the diamond cannot.** In the earlier scene, the mill at (0, 1) served two fixed gates. From mill to site 1 the screen bearing changes from −12.93° to +14.23°. Site 2 changes from +20.46° to +67.23°. Both go down the screen with the adopted camera. A rule based only on the sign of world Z will face the wrong way on one leg. Evaluate facing from the camera-relative ground tangent, excluding vertical bob. Check whether four views still suffice. Preserve simulation distances and order timing.

## Proposed sequence

Keep the working projection and economy. Review the [title and delivery](README.md#captures) at three scales before extending the kit. Next check foot contact and grip on each load, then moving machinery and a quiet folklore detail. Inspect tall-object occlusion in motion before choosing between layered illustrations and a shallow mesh. Keep input, scene and simulation tests together.

**Evidence for approval.** Run the [headless and windowed checks](README.md#build-and-check). Keep the [economic tests](Tests/Program.cs) for priority, interruption, recovery, cancellation and conservation. Verify inspection alone makes no order, priority leaves dispatched goods in transit and suspension recalls the worker without losing staged supplies. Test keyboard and mouse, persisted preferences, focus return, both pause states, reset and quit cancellation, and a small window. Capture title, settings, opening view and a busy delivery at far, middle and near zoom from the packaged game. Record device, resolution, timings, placeholders, untested paths and the largest remaining mismatch. Compare with 01–03 and the current baseline before scaling production.
