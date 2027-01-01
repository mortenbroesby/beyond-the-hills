## Context

Decisions 08 and 26–29. I want to know whether I pressed Cook, opened a recipe, or spent ingredients. Keep those outcomes distinct. The touch dial and the field keys retain their safe-edge groups.

## Decisions

Compare documented tasks in five iPhone apps. This is a review of published interaction paths, without timing measurements or device trials.

| Source | Task | Application |
| --- | --- | --- |
| [Clock](https://support.apple.com/en-euro/guide/iphone/iph96b1e460/ios) | Start timing, record a lap, then stop | Change the action when the state changes. Keep the primary position stable. |
| [Google Maps](https://support.google.com/maps/answer/3273406?co=GENIE.Platform%3DiOS&hl=en-en) | Pick a destination, inspect directions, press Start | A preview must leave the final commitment explicit. |
| [Spotify](https://newsroom.spotify.com/2023-02-27/save-your-favorite-songs-podcasts-and-more-with-spotifys-plus-button/) | Save with Plus, see a check, tap again to choose a destination | Preserve selection after the initial response fades. |
| [Calculator](https://support.apple.com/en-au/guide/iphone/iph1ac0b5cc/27/ios/27) | Tap Delete to correct the last digit | Keep recovery local. Preserve Cancel during a stack move. |
| [Photos](https://support.apple.com/en-ae/121870) | Pin a collection for repeated use | Keep Pack and Build directly available. No extra menu for a frequent command. |

Follow [Apple’s button guidance](https://developer.apple.com/design/human-interface-guidelines/buttons) for visible press states and a general 44 pt hit region target. Unity units and simulated pixels cannot establish physical iPhone point sizes. Use native active state on the retained hit control, never poll the global mouse button for ownership. Keep pressed decoration separate from focus and the selected gold state. Use the existing arrival layer for a brief Pack fade with stationary list input.

## Risks

Check scroll capture, cancellation, stale feedback on replacement, no layout motion under a finger, quick dismissal and Reduce motion. Existing journal and settings flows keep their own presentation.

## Button review for the next screen

1. **At rest** — name the consequence. Give the main action visual priority, use quieter faces for alternate routes and leave recovery visible. Check the artwork at actual phone size.
2. **During a press** — keep the hit area still. Only the active control should react. A finger may hide the middle of a button, so inspect its edges too.
3. **After release** — display the actual result. A persistent selection border and the item name outlast any brief highlight. A preview must never imply that payment or production has started.
4. **When unavailable** — remove the raised face and keep the label readable. The shared disabled label (#abbec9) on ink (#0a1826) has a calculated 9.34:1 sRGB contrast. The calculation uses flat colours. Verify the rendering on a phone. Check that the player can find the requirement.
5. **During recovery** — try a drag off the key, another tap, Cancel, a return visit and Reduce motion. A release must never activate a replacement command.
