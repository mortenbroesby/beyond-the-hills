# Living by the bend in the river

## One possible week

**First morning.** Runa skips the fire. She spends her log on a shelter and cuts another fir for a small food chest. She grills a fish, puts one portion away and takes another with her. The chest is a useful first craft. The shelter is already enough to invite people.

**Second morning.** She sends the letter. At the cart she can see what is for supper and what is set aside for building. She asks Erik for a log and Marta for porridge. Erik has to reach a tree and bring the log back. Runa can join in, fish or visit Signe. That evening the three eat what they have. Tomorrow the grain store will be lighter.

**Third morning.** Runa sees the empty grain bin and the log by the shelter. She can fish, take over supper herself or leave the request waiting. With that log she adds a dry place to sit outside. She can see what changed while she was away. There is no countdown to a hall.

**Later.** Smoke across the water leads to another home. A favour opens a conversation about sharing a landing. The families agree on a delivery and meet at Edda’s table. The other family keeps its own door, supplies and right to decline. The player can stop here or raise a hall.

These examples propose a chest, bench and shared landing. Costs, recipes, names, routines and the second household need review. The acceptance scenarios describe the behaviour to preserve.

## Decisions for the implementation

- **Home and land** (09, 11, 12, 21, 27). Try a portable chest first, then a useful, furnished home improvement. Show footprint, effect and cost before spending. Protect the future hall gate, cart approach and independent yards. Before invitation, packing returns contents and recoverable parts once or explains the capacity shortfall. No silent loss. Sending still fixes the site. Keep a personal hearth or equivalent at the chosen home when the shelter becomes a hall. Show where belongings will go before conversion.
- **People and work** (08, 12, 13, 19, 27). Reuse the same named residents through arrival, chores and construction. The player can ask, pause, reassign or take over. Default to unloading and harmless tending. Require an explicit order for cutting, spending or recurring work. Show target, return trip and why someone is waiting. A walk never issues work. Keep [resident motion](../../specs/resident-model/spec.md) consistent at every zoom.
- **Food and time** (18, 28). Separate Runa’s pack, shared provisions and construction stock. A reserved portion cannot be used twice. Try a missed shared meal and a visible request for help before adding any hunger penalty. No new death, eviction or forced founding. Keep replenishment possible with hand tools and fishing. Pause freezes work. Sleeping advances the valley under its existing time rules.
- **Neighbours** (11, 13, 18, 19). A hamlet means two distinct homes with a voluntary continuing arrangement. A short, passable walk makes service practical. Show access separately from trust and consent. A blocked crossing pauses a delivery. Reopening it resumes the same order. No automatic membership or transfer of land. Edda always owns the inn. Respect [Nils’s existing agreement](../../../README.md#the-millers-return).
- **Continuity** (01, 12, 19, 27, 30). Keep the direct builder path. Do not spend the cart’s three planks, two stone or two loaves on chores. On confirmation, finish or safely unwind outstanding work before transferring goods and people once. Preserve the two workshop planks after the hall uses one. Keep Runa playable with either planner. No mayor before the explicit hall order.

## Existing contracts and review

The [invitation](../found-a-home-with-runa/specs/founding-invitations/spec.md) owns the destination lock. The [community scenario](../raise-a-meadow-village/specs/meadow-community/spec.md) currently says nobody starts work when backing out of the hall preview. Before P0.2 amend it to prohibit village work while allowing separately authorised household chores to continue. Confirm the boundary with the owner under [amending a decision](../../../game-design.md#amending-a-decision). Do not reinterpret a cancelled preview as consent.

Keep pre-hall chores separate from automatic workshop dispatch, immigration and [village housing](../settle-households/proposal.md). Reuse current inventory, paths and clocks where possible. The existing [neighbour book](../../../README.md#meet-your-neighbours) begins after the hall. Review early conversations and visits before extending that boundary. Preserve identities and shared history on handover. Checkpoints belong to one build only.

## Questions to settle with the first slice

1. Which improvement makes the place feel like Runa’s home, and what remains visible beside the hall? Compare a chest and outdoor seat with a larger shelter before choosing new art.
2. Should an approved chore repeat until paused or finish after one trip? Start with one trip and offer explicit repetition.
3. How far would a neighbour reasonably walk? Compare a short path, a long detour and a blocked crossing before setting a distance. Leave the inn independent at every distance.
