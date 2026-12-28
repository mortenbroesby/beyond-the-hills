# Village cast

Use [the roster](../../openspec/changes/renew-village-cast/design.md) for identity and body shape. The sheets below are modelling references. They are outside the player. They were generated from the existing Mac population proof portraits with [Runa’s T-pose](../runa-study/Runa-reference.png) as a pose and rendering guide.

| Sheet | Fit from the front | Check in profile |
| --- | --- | --- |
| [Marta](Marta.png) | Compact frame, copper plait on her right, pouch at her left hip, cream shirt gathering into the belt | Keep the scarf ties behind the neck and the plait over the chest. The braid and pouch are on opposite sides in the front drawing, which takes precedence over the profile for placement. |
| [Erik](Erik.png) | Broad shoulders, heavy forearms, split neckline, chestnut beard, deep blue overshirt | Match the rolled cap, projecting beard, chest depth, loose knees and boot toes. |

Each sheet fits the subject to the page. Restore their different heights in the game. Compare crown, elbow, belt, knees and soles across both drawings. The near hand is seen end-on in profile. Check fingers against the open hand on the rig before posing them around tools.

## Rigged masters

[Marta](Marta.glb) has 9,967 vertices and [Erik](Erik.glb) has 8,900. Edit the GLBs directly. Each includes a 512 × 512 colour map and tangent-space normal map. Both retain Runa’s 46 joints in order and her Idle, Walk, Run and Wave tracks. Keep the individual bind positions. Erik’s broader shoulders and forearms lead into cupped palms with a lower little finger and an opposed thumb.

From Tools/Runa run `npm ci --ignore-scripts` and `node check-cast.mjs`. Inspect the T-pose edge-on, the relaxed hand beside the thigh, the open wave and closed running fingers. Recheck both grips with the actual props during player integration.
