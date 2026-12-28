# Village cast

Use [the roster](../../openspec/changes/archive/2026-12-28-renew-village-cast/design.md) for identity and body shape. The sheets below are modelling references. They are outside the player. They were generated from the existing Mac population proof portraits with [Runa’s T-pose](../runa-study/Runa-reference.png) as a pose and rendering guide.

| Sheet | Fit from the front | Check in profile |
| --- | --- | --- |
| [Marta](Marta.png) | Compact frame, copper plait on her right, pouch at her left hip, cream shirt gathering into the belt | Keep the scarf ties behind the neck and the plait over the chest. The braid and pouch are on opposite sides in the front drawing, which takes precedence over the profile for placement. |
| [Erik](Erik.png) | Broad shoulders, heavy forearms, split neckline, chestnut beard, deep blue overshirt | Match the rolled cap, projecting beard, chest depth, loose knees and boot toes. |
| [Liv](Liv.png) | Freckles, golden bun, berry wrap blouse and high belt | Check the bun against the nape, the jaw seam and the rounded fingers. |
| [Nils](Nils.png) | Silver moustache, teal cap, mustard knit and toggles | Follow the cap over the temples and ears, then check the exposed jaw and collar. |
| [Signe](Signe.png) | Narrow shoulders, long face, dark bob, braided band and spruce tunic | Use one slit over each hip as shown in profile. Check the hem over each moving thigh and the braid above the ears. |
| [Ida](Ida.png) | Compact frame, russet curls, leaf jacket with three brass buttons and cinnamon trousers | Follow the curls down to the nape, the rolled cuffs, boot laces and the sole at toe-off. |
| [Oskar](Oskar.png) | Tall, narrow build, angular clean-shaven face and oatmeal knit | Fit the rolled cap over the temples and nape. Keep the stitched patches on the knees as they bend. |
| [Freja](Freja.png) | Broad shoulders, dark plait on her right, belted sea-green coat with toggles | Check the kerchief knot, hair above the ear and plait crossing the shoulder. Keep both coat panels outside the trousers. |
| [Astrid](Astrid.png) | Rounded cheeks, layered golden curls, full hips and patterned orange cuffs | Inspect the ribbed collar, belt, fabric over the hip and cuffs as her hands swing past. |
| [Ingrid](Ingrid.png) | Fine cheekbones, silver hair, high blue collar and brass fasteners | Check the low bun, hair over the ear, back of the collar and both long coat panels as the knees bend. |
| [Leif](Leif.png) | Sturdy frame, freckles, pointed auburn beard and moss pullover | Check the cap over the ears, jaw beneath the beard, nape and leather wraps at the wrist. |
| [Merchant](Merchant.png) | Full waist, curled moustache, wine coat and pouch on his right | Inspect the cap, clean chin, brass buttons, belt loop and pouch as the hand passes it. |
| [Alva](Alva.png) | Dark plait, fitted blue kerchief, ochre tunic and high waist | Check the crown through the kerchief and the plait over the right shoulder and beside the chin. |
| [Tor](Tor.png) | Broad shoulders, square jaw, navy cap and rust pullover | Keep the forelock beneath the folded brim and the cuffs clear of the upper arm. |
| [Birk](Birk.png) | Slighter frame, fair locks, freckles, red cap and short teal knit | Check the hair above the ears, through the nape and against the collar in motion. |
| [Rune](Rune.png) | Narrow face, dark moustache, brown cap, elbow patches and sea-green trousers | Follow the cheek to the upturned moustache and check the chin from both sides. |
| [Solveig](Solveig.png) | Loose dark bob, lighter forelock and short plum jacket with two buttons | Keep the curved hem outside the trousers and the ends of the bob above the shoulders. |
| [Surveyor](Surveyor.png) | Brown bun, slate coat and map pouch at her right hip | Check hand clearance at the folded map, coat opening and bun at the nape. |

Each sheet fits the subject to the page. Restore their different heights in the game. Compare crown, elbow, belt, knees and soles across both drawings. The near hand is seen end-on in profile. Check fingers against the open hand on the rig before posing them around tools.

## Rigged masters

[Marta](Marta.glb) has 9,967 vertices and [Erik](Erik.glb) has 11,426. [Liv](Liv.glb) has 9,404 and [Nils](Nils.glb) has 9,199. [Signe](Signe.glb) has 10,618 and [Ida](Ida.glb) has 10,280. [Oskar](Oskar.glb) has 10,084 and [Freja](Freja.glb) has 11,187. [Astrid](Astrid.glb) has 10,300 and [Ingrid](Ingrid.glb) has 10,190. [Leif](Leif.glb) has 11,685 and the [merchant](Merchant.glb) has 10,869. [Alva](Alva.glb) has 10,475 vertices, [Tor](Tor.glb) has 9,722 and [Birk](Birk.glb) has 9,892. [Rune](Rune.glb) has 10,482 vertices, [Solveig](Solveig.glb) has 9,153 and the [surveyor](Surveyor.glb) has 9,503. Edit the GLBs directly. Each includes a 512 × 512 colour map and tangent-space normal map. All retain Runa’s 46 joints in order and her Idle, Walk, Run and Wave tracks. Keep the individual bind positions. Erik’s broader shoulders and forearms lead into cupped palms with a lower little finger and an opposed thumb.

From Tools/Runa run `npm ci --ignore-scripts` and `node check-cast.mjs`. Inspect the T-pose edge-on, the relaxed hand beside the thigh, the open wave and closed running fingers. Use the [game importer](../../Tools/Runa/README.md) to reproduce the models, then run the population proof to see the hands on the hammer and beneath the log. Erik’s skin colour comes from the face texture alone. Check both profiles under the beard and behind the ears if changing the jaw.

## Review every character

Use these three passes for Runa and each villager. For a revision, start with the saved GLB in its rest pose and the matching sheet. For a new character, start with the brief below. The drawings guide the artist. The rigged GLB is the first point from which the build can reproduce the game assets exactly.

### Pass 1 — Draw the same person from three directions and block out the body

Pick the features that should survive a change of clothes or a distant camera. Use the roster above and an existing player view for returning characters. For example, preserve [Runa’s](../runa-study/README.md) closed mouth even though her early portrait smiles.

Use this brief for new concept art, filling in the individual details.

> Draw [name] in the style of the supplied village references. Preserve [build, face, hair, clothing and distinctive details]. Show one full standing T-pose in orthographic front, true side and directly overhead views at one scale. Both arms extend straight out at shoulder height in all three views. From the side we see the near hand end-on, hiding part of the shoulder. Keep finger spread, palm direction, stance and costume identical. Show the whole span from fingertip to fingertip. Use even light and a plain background.

The original sheets have front and side views only. For new work save the pair as `Name.png` and the overhead drawing as `Name-top.png` beside the master. Mark the nose direction and the wearer’s left and right on the working guides. Align the overhead span with the front and its depth with the profile. Check the back of the skull, plait, shoulder width and space for a cloak or pack. For older models render that view from the GLB and label it as a model check. It cannot independently confirm the original shape.

1. In orthographic views align the soles and crown. Draw shared guides through the eyes, chin, shoulders, elbows, chest, waist, pelvis and knees. Resolve mismatched drawings before shaping the mesh.
2. At each guide measure width from the front and the separate distances forward and back from a common vertical axis in profile. Make a ring through those limits, interpolate between rings and join them to form the torso and head. Sweep tapering sections along the limb axes. Fit the clothes over those volumes.
3. Overlay a plain shaded turnaround on the references. Check both profiles, back, overhead and three-quarter views. Stand the figure beside Runa on one floor with a fixed camera and zoom. Preserve individual heights and builds even when the drawings fill equal pages. Correct the silhouette before painting.

### Pass 2 — Shape the face and both hands, then fit and paint the clothes

- **Hands.** Start with a cupped palm that narrows into the wrist. Give it a thumb pad, an opposed thumb and an arch of knuckles descending towards the little finger. Sweep separate tapered fingers with bends at the joints. Compare hand length to the drawing and forearm. Inspect palm, back and edge-on views. A flat slab and a bulge on the little-finger edge can both hide in a front view. Check the relaxed curl, open wave and closed grip on each side.
- **Head.** Shape the eye sockets, lids, nose bridge, cheeks, jaw and chin in volume. Give ears a rim, fold and lobe. Follow the skull beneath the hat, checking for gaps above the ears and hair piercing the crown. Hide the beard and hair, then inspect the jaw and neck in light and shade. Remove stray paint or a second skin tint before restoring the sideburns, moustache and beard. Check the lips and beard outline together from both sides.
- **Clothing and surfaces.** Model the silhouette, real thickness at exposed edges and clearance at shoulders, belt and boots. Use colour for wear and subtle contact shadows and tangent-space normals for weave, stitching and fine folds. Check seams under moving light. Match skin colour and detail between face and fingers. Reduce geometry first on broad, quiet surfaces. Preserve finger silhouettes, eyelids and bending joints. Recheck the simplified model against pass 1.

### Pass 3 — Fit the rig and watch the character work

1. Use [playable Runa](../runa-study/Runa-low-rig.glb) as the motion template. Fit joint centres and bone lengths to the individual rest pose. Preserve the 46-joint hierarchy and order, including both wrist and finger chains. Keep the two strongest influences per vertex and normalise their weights. Test the shared Idle, Walk, Run and Wave clips. Check both wrists through a full stride and watch for a shoulder breaking through a sleeve.
2. Save the rigged game GLB with embedded colour and normal maps, its clips and at most 12,000 vertices. Run the [Node 22 checks and bake](../../Tools/Runa/README.md) and review the generated files. For an unchanged rebuild, `git diff --exit-code HEAD -- Assets/Resources` should be clean. The automated checks cannot judge whether a hand looks human.
3. Inspect the Unity **population** proof at desktop and phone sizes. Follow each hand through a walk, turn, log carry and complete hammer swing. Check palm contact, handle thickness and tool reach at rest, lift and impact. Watch planted feet, belt, boots, braid and cloak as the torso bends. For Runa also watch the loaded pack through walking, running and stopping. It should settle against her back without sliding, clipping or bouncing independently.
4. Record the character, views, defect, correction and remaining limitations in the active change. Repeat the affected views after each correction. For example, after reshaping a palm, compare the same edge-on close-up, then replay the wave, carry and strike to catch a newly floating grip. Check the [story portrait](#story-portraits) against the final face and outfit.

## Portrait sheet

After changing a rig, dye or model, rebuild the Mac proof player and run the [population scenario](../../README.md#build-and-check). It writes `FjordCast.png` in the proof output directory beside the full-body views. Compare the faces, hats and shoulders with those views. Copy the generated sheet to `Assets/Resources/FjordCast.png` and keep its existing metadata. Rebuild and check `crowd` (both ends of People), `childhood` (all variants), `lanternday` and `millstory` (local speakers). Check the new sheet against a second export on the same machine.

The sheet has ten columns and ten rows, indexed from the bottom left. Each model reserves five consecutive cells for wool variants. Runa’s three neighbouring cells hold the post, mill and inn speakers. Empty cells are intentional. The WebGL build ships a preview and requests the full sheet when a portrait first appears.

## Story portraits

The five original illustrated sheets follow the fitted cast and the [earlier Lantern Inn study](https://github.com/mortenbroesby/beyond-the-hills/blob/9d22fb85/Assets/Resources/FjordInn.png). Read each from the top left. The speaker’s template selects the painting in `StoryArt`. Edda keeps her own expression, blue kerchief and teal clothing even though she borrows Dagny’s model.

| Sheet | Top left | Top right | Bottom left | Bottom right |
| --- | --- | --- | --- | --- |
| [0](../../Assets/Resources/FjordStories0.jpg) | Runa | Edda | Signe | Nils |
| [1](../../Assets/Resources/FjordStories1.jpg) | Marta | Liv | Erik | Ida |
| [2](../../Assets/Resources/FjordStories2.jpg) | Oskar | Freja | Astrid | Ingrid |
| [3](../../Assets/Resources/FjordStories3.jpg) | Tor | Leif | Solveig | Rune |
| [4](../../Assets/Resources/FjordStories4.jpg) | Birk | Alva | Surveyor | Merchant |

Check the circular crops in the Mac player with `lantern`, `mail`, `friends` and `millstory`. Use `childhood` to verify every resident variant, then `crowd` to check the fitted portraits in People. WebGL starts with a 256-pixel preview of each sheet and requests the larger image when a speaker on that sheet first appears.
