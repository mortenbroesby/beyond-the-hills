## Context

Decisions 26–28 protect camera, control and time. MapHud and JourneyHud have different layout paths. The current [conversation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Dialogue/VillageTale.png) and Settings use different controls. The owner selected the prototype’s dark translucent panels, brass frame and stronger faces.

## Goals / Non-Goals

One recognisable family across the game with room for conversation. Keep seasonal lighting, sky dial, phase, pause, recovery, version and accessible actions. Do not import the prototype story, static backgrounds, fake clock or menu switcher.

## Decisions

Use the existing shared drawing routines and stylesheet. Retain the hit layer, layout constraints and actual gameplay actions. Sample the live sky texture in solo play and preserve both role HUDs. Use the approved two portrait sheets for Runa, Edda, Signe and Marta. Render others from their own game models. Keep speakers and choices together with room for a second voice.

## Risks / Trade-offs

Check colour contrast, disabled states, portrait cropping, long labels and tap separation in real player captures. Compare the four bearings, day and night, both roles and narrow phone settings. Share early evidence while the epic remains open. Coordinate later location-specific changes with the other gameplay worktree.

## Solo trail revision

For decisions 26–28, replace the solo portrait shortcut with Find Runa in Tools. Keep the sky visible and put pause, resume and a remembered exact-time preference behind it. Put mail beside Settings. Keep health and energy on the right, clear of the lower dock with one contextual action and Tools. Keep warnings clear of movement. Preserve the existing work and confirmation routes, including cancel. Settlement HUD placement remains a separate review.

## Owner refinement

Use a drop for health and a lightning bolt for energy. Keep the names and totals in Runa’s day. See the [energy revision](../unify-runa-energy/design.md). Tools holds the existing Settle here preview and its confirmation. Show an extra action only when the surroundings or current work suggest one.

## Camera access

Move the two quarter turns into in-game Settings. Return to the current view after one turn. Keep Q and E, fixed tilt, room and exterior bearings, selected work and building orientation independent. A room must not add checkpoint actions that bypass the existing room flow. Fishing keeps its stop action alongside the gauges and warnings.

Use the existing village toolbar cog in the room and solo trail. Retain the Settings action name and keyboard focus. The main menu keeps its text entry.

## Shared Settings components
Reuse the satin menu generator for scalable midnight and honey buttons, a layered brass frame and tactile switches. Use UI Toolkit styles over the existing controls with the same focus, activation, dismissal and safe bounds. Keep warning dialogs distinct. Compare title and in-game Settings across narrow and wide layouts. This trial does not change the overall art direction.

## Settings hierarchy
Centre an ivory X on the raised face above its bottom shadow. Keep the existing named Close action with at least a 44 by 44 logical target. Use a quieter tertiary treatment for Scenarios in Settings. Keep the three scenario choices secondary and the return primary. Check the title, picker and in-game Settings with the native player.

Compare a single hairline around the Settings panel and controls in a local player capture. Keep this visual alternative out of the shipped styles until selected.

Use the shared Settings and Scenarios control generator for a one-pixel brass frame, shallow shadows and softly graded plates. Reserve eight extra logical units before a Settings action row following switches. Scenarios and rotation share this spacing in both single and two-column layouts. Resume remains primary, checkpoint actions secondary and rotation and exit tertiary. Preserve controls, confirmations and camera behaviour (04, 27).

Set SETTINGS in smaller capitals above the version. Retain the current Scenarios heading.

Generate a second midnight plate with a subdued blue edge for the in-play Settings action area. Use the existing tertiary tint for rotation and exit. Include the Scenarios entry in the same Settings action area. Leave the primary action, footer, close button, switch tracks, scenario picker, labels and focus indicator unchanged. Preserve camera and save behaviour (04, 27).

## Shared navigation before and after founding

Decision 27 keeps personal control separate from management. Reuse the founded Map, Journal and Settings positions and rim. Keep the existing village-only role tab and desktop playback controls conditional. Journal already reaches Runa’s day. Underground the gemstone page links to the read-only pack, with Back through gemstones. This replaces the portrait shortcut from the expedition header.
