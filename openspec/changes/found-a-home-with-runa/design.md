# The first journey

## What runs today

At `3a9faed`, [CreateValley](../../../Assets/Simulation/Equipment.cs) starts with workers, adds Runa near the origin and opens the day. Easy retains the hall and crossing. Normal and Hard suspend the hall at site zero. FoundHall releases that same site. The [planner](../../../Assets/Simulation/ConstructionPlanner.cs) can release it for the player. [Town](../../../Assets/Simulation/Town.cs) also uses its gate for routes. Hiding the hall model would leave a functioning village behind the scenery.

[Map authoring](../../../Maps/README.md) describes the crossing relative to the hall at the origin. Keep terrain coordinates stable. Choosing home changes the destination of a journey, never the valley around it. Compare the same river bend, tree and rock before and after a move.

## Proposed trial

Use a clearly labelled alpha entry in the existing game before the builder choice. Keep [ordinary starts](../../../README.md#free-play-and-tutorials) intact for comparison. Propose Normal for the first trial. Do not silently reinterpret Easy, Hard or mayor selection. Retire the trial entry when the owner selects the eventual default.

Keep the journey in the independent simulation. Reuse Runa's movement, pack, terrain queries, camera and clock. Make the absence of a settlement explicit. Audit site-zero access in routing, work assignment, stock, food, overnight activity, panels and restore. Do not create a hidden settlement to run those systems. Keep existing village fixtures exercising their own assumptions.

| Current state | Explicit action | Visible result |
| --- | --- | --- |
| Travelling | Stop for the night | A temporary fire built by hand. No claim or forced tutorial. |
| Temporary stop | Rest and pack, or pack immediately | The fire is out. Runa can move on with the remaining load. |
| Travelling | Preview and confirm home | Runa builds a shelter by hand and stores the remaining food at home. |
| Founded | Walk away | The camp stays put. Returning does not require another placement. |
| Founded before sending | Pack up | Check that the load fits and the departure is clear. On failure keep everything in place and explain why. On success remove the camp and resume travel. |

Use the same placement rules for preview and confirmation. Check footprint, slope, water, reachability and access. Keep poor resource proximity advisory. Allow reconsideration without spending, clearing or teleporting. Show guidance at the site, with no persistent mark on Runa. Preserve four bearings and the fixed tilt. Review a proposed horse, cart and shelter against [art direction](../../../art-direction.md#reference-order) with the owner before substantial rendering work.

Keep Runa's personal pack distinct from camp provisions. Move each load once on confirmation. Recheck availability before transfer and reject repeated input. A checkpoint must describe one coherent stage and its cargo. Test at dusk and on waking, including an attempted move that fails. No old-build reader.

## Life before settlement

Keep the first playtest small by proving the move and overnight stay before adding the other activities. Both are required for solo alpha acceptance. Reuse [shore fishing](../../../README.md#fishing-for-supper), gathering and the personal pack. Prove one simple fire recipe with one edible input. Use a personal portion, never a delivery to an absent hall. A failed recipe leaves the pack intact. Travel and founding remain available without a meal.

Place a single independent property beside the clearing, outside its usable centre. Propose a roadside inn and a keeper named Signe for the trial. In this trial Signe at the trading post needs a grilled fish. Bring one back and see the table set for a traveller. Remember the outcome across a reload. Protect the entrance and property from camp placement. Test the smallest useful buffer in play before agreeing a radius. No quest framework, relationship meter or second settlement is needed.

## P1 handoff

The pitched shelter qualifies as the required building. A temporary stop never does. Let Runa read the letter and return later. If packed before sending, disable sending until a shelter stands again. Confirm the destination before sending. Keep the [square invitation](../welcome-at-square/proposal.md) for a later resident distinct from this first arrival. Only later does P1.2 turn the chosen home into a permanent hall.

## Evaluation and rollback

Compare two hint-free runs on the same terrain. In one, choose the first suitable ground. In the other, pass it, meet the neighbour, complete the favour, cook, sleep, find an alternative, then relocate. Ask the player to point out what made them stay and what they expect to find on returning. Record where they mistook a stop for a commitment or felt pushed to start a village.

If the trial breaks ordinary play, withdraw its entry and revert the affected slice. Preserve the baseline checks and same-build recovery policy. Leave this change active through owner playtest. After P1.1 acceptance archive the delivered scope and link any follow-up changes from the roadmap.

## First implementation slice · 26 December 2026

The owner prioritised larger maps and starting without a settled camp. Keep the River Meadow first trial from the earlier prioritisation. Expand its playable square from 690 to 770 cells per side (a trial value). Keep the other presets at 690 and preserve ordinary starting landmarks. Test storage stride, paths, discovery, camera edges and same-build recovery. Open a broad west-bank clearing for the solo start, keeping scenery consistent with traversable land. No new visual identity.

Offer an explicit River Meadow Normal alpha before choosing who builds. Start on foot, with Runa alone. Preview a nearby site, reject unsuitable land, confirm or cancel, leave and return. Reuse existing camp art. Keep the village planner and orders out of this journey. Save and restore both before and after placement. This is an early test of space and consent. The travelling horse and cart, full resource observations, temporary fire, cooking, neighbours and invitation remain open. No invitation or permanent hall can follow from choosing a site in this slice.

## The road and the hearth · 26 December 2026

The [first on-foot trial](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Founding/MeadowHome.jpg) proved relocation but shows only crates. Following the owner's campsite and broader overhaul request, bring P0.1–5 together in one journey. Preserve the current projection, art identity, resident controls and other openings. Runa arrives on foot alone, with an axe, one log and a little grain. No horse, cart, prebuilt campsite or automatic assistants accompany her. Reuse solid geometry for a fire ring, visible hand construction and pitched shelter.

Choose a temporary cooking stop or a founding home on nearby ground. Reuse the footprint and require confirmation. Only one can be unpacked at once. Both offer a fire, food and rest. A fire alone never claims a home. Carry personal fish from shore without a hall. Cook grilled fish or porridge from a small trial grain ration, eat a serving or share a grilled fish. Use the existing morning rule. No mandatory needs or economy rebalance.

Use the existing protected trading post west of the start for the first independent neighbour. Signe asks for supper for a traveller. Make sharing explicit and remember it at the post. Show observations from terrain at potential home sites. Keep all of this optional. The permanent hall, mayor and full village economy stay outside this increment. Recover stable stop, load, meal and favour state in same-build saves only. Withdraw the solo entry if the slice breaks ordinary starts.

## Building by hand · owner clarification, 26 December 2026

This replaces the initial travelling-cart concept and the earlier proposed invitation sequence. Only Runa travels to the valley. The cart belongs to the arriving settlers. Give Runa enough timber for her first stop or home. Try one log for a fire and one for the recoverable shelter. Burning fuel consumes it. Pack a shelter to reclaim its frame. Let Runa deliberately choose and fell a real fir to replace a log. Chopping, fishing, cooking and building are personal orders. A valid preview is free. Confirming starts timed work, with materials charged once on completion. Cancel without losing the log.

Offer a letter only at the completed home. Leaving it unanswered keeps Runa alone. Explain that sending commits this camp to the arriving party for this trial. Send once, show the approach, unload supplies, then show useful activity. Model the guests separately from the later town workforce so no implicit hall or mayor is created. Test the commitment boundary before any permanent hall work. This supersedes the earlier suggestion of moving the camp in transit for the first trial.

## Direct founding amendment
Play offers Start with a village and Start as Runa at the same difficulty choices. The first uses River Meadow at 09:00 with a completed hall, the ordinary founding party, manual planning and the same grant less the hall plank. The second keeps optional camping. Actions → Found village opens an adjustable full hall preview on known accessible land. Show the gate, cost and camp consequence. Confirmation leads to Manage the village or Continue as Runa with Marta. Back returns to placement without a spend. Choosing a role fixes the site and calls the cart. Replace any prior stop, retain supplies and return a portable shelter log. Resume the chosen handoff after save. The arrival orders construction once without another command. Show travel, unloading and the start of work. Keep role switching available. Check the safe-edge anchors on portrait, short landscape and desktop.
