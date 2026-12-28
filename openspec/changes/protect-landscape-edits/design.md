# Editing a lived-in hillside

## Context

### What Tiny Glade demonstrates

Pounce Light’s [Terrain & Stairs demonstration](https://store.steampowered.com/news/app/2198150/view/3651890488940565185) shows a hill drawn as a stroke. Height and steepness can change independently. Several hills can overlap and remain editable. A steep slope exposes more rock. A path meeting rock acquires steps. The developers show structures responding when the land changes and mention arches and pillars on steep slopes as tricky cases.

The [game description](https://store.steampowered.com/app/2198150/Tiny_Glade/) gives another example. Drawing a path into a structure can create an opening. It describes a diorama builder without management goals. The lesson for our game is immediate, local visual feedback. These sources do not specify which buildings move vertically, how foundations are calculated, or an algorithm for height storage. They establish no rule for saving a worker’s harvest, recalculating a delivery, or keeping a village supplied. This is a reading of published demonstrations, not a hands-on test of the current release.

## Goals / Non-Goals

Preserve the freedom to shape unused ground and the expectation that an established village will still work after an edit. Review the playable version before deciding whether players should ever move an occupied surface. Exclude economy design and underground excavation.

## Decisions

### First playable policy

A player chooses a tool, taps the ground, sees the selection and confirms. Recheck the whole footprint at confirmation, since a worker or building order could have changed the situation. Reject the entire stroke if one protected cell intersects it. A rejected edit changes no elevation, access, reservation, crop, inventory or route revision. Rejecting a stroke is preferable to silently cutting a different shape. The player can reposition it.

| Existing use | Trial behavior | Later experiment requiring review |
| --- | --- | --- |
| Empty hillside | Permit bounded edits. Refit the visible ground and refresh travel costs. | Persistent editable hills with independent height and steepness |
| New house | Fit a level floor and stone base on moderate grades. Fit the rear of a family home into a rising bank. | Offer a choice of cellar or terrace |
| Planned, partly built or occupied building | Protect its yard and entrance. A neighboring change may refit edge masonry without moving the building. | Pin the floor and gate in world space. Preview a supporting wall, stairs or a cut into the uphill side. Reject exposed interiors or blocked entrances. |
| Farm and assigned field | Protect every claimed square from assignment through harvest, even when bare or spent. Keep orders and crop progress. | Let the owner explicitly release fallow squares first. Test terracing between rows while preserving worker access. |
| Road, stairs, bridge or utility | Preserve the route and endpoints. Existing slopes already generate steps. | Regrade a connected section only after checking both ends, grade, bridges and a loaded carrier’s return journey. |
| Paths across unoccupied grass | Preserve walkability, invalidate stale travel costs and keep the actor on the surface. | Test changing ground beneath a moving worker in slow motion. |
| Water, banks, working trees and resource sites | Preserve their existing reservations. No implied clearing or diversion. | Resolve flow, harvesting and ownership separately. |

### A worked example

A level brush covers nine squares. Eight are empty and the ninth contains barley. The preview identifies the field. Apply cannot flatten the other eight. Moving the brush clear allows the terrace. The crop keeps its growth and claim. In a separate adaptive trial, drawing the same terrace beside a cottage could extend stone below its sill while leaving the door and floor fixed.

## Risks / Trade-offs

The simulation samples heights on a grid but the surface interpolates between them. Also check the neighboring triangles at a retained edge, the gate from both directions and the view after rotation. A visible staircase does not prove that a hauler can deliver. Check the same-build checkpoint during active work. A continuous hillside cannot represent independent floors above and below a true tunnel.

## Open Questions

1. After viewing both, should occupied buildings keep a fixed floor or travel vertically with the hill? Prefer a fixed floor, with automatic foundations where safe.
2. Should an obstruction block a whole stroke or let the player explicitly accept a cropped outline? Prefer the whole stroke until we can preview the exact result.
3. Should an assigned field ever be reshaped while planted? Prefer protecting it until release. Preserve current harvest and delivery orders.
