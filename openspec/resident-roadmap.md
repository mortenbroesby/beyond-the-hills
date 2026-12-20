# A week as a resident

**Suggested order · 20 December 2026.** Start by giving Marta a place to leave things. Then help her decide what to make. By the end of the week she should be able to recognise a change in the village that she helped bring about.

[Design decisions](../game-design.md#contents) govern the game. This plan continues [A life in the valley](../valley-epic.md) alongside the [3D migration](roadmap.md). R0 has landed. R1 and R2 are in [implementation review](https://github.com/mortenbroesby/beyond-the-hills/pull/21). Later rows describe candidates for separate changes. No dates, costs or capacity increases are agreed.

## Playable milestones

| Stage | What changes for the player | Evidence needed to close it |
| --- | --- | --- |
| [x] R0 · Carry | [Backpacks](changes/equip-resident-backpacks/tasks.md) landed in [#17](https://github.com/mortenbroesby/beyond-the-hills/pull/17). Each resident has 24 slots, six shortcuts, stacks and individual tools. | Split logs, equip an axe and pack grain. Mouse and touch emulation passed. Owner review of density and balance remains open. |
| [ ] R1 · Store | [Personal chests](changes/store-personal-belongings/tasks.md) at camp and hall. Leave a pickaxe and fresh grain for tomorrow without donating them. | Switch people, finish the hall and reload. Only the original resident can retrieve the same items. |
| [ ] R2 · Make | [Crafting interface](changes/browse-resident-recipes/tasks.md) from Pack. Browse away from home, compare costs and make tools at the forge. | Explain a missing plank, fetch supplies from the chest and make a pickaxe once. See it equipped and the cost reflected in stock. |
| [ ] R3 · Trade and mine | [Village trade and hero recruitment](changes/visit-trading-post/tasks.md) use shared stores. Personal recovery still needs the [independent shop and public mine](changes/sustain-valley-resources/tasks.md) in every valley. Sell a harvest, replace a lost tool and work for ore after the rich seams run dry. | Start with no money or pickaxe. Earn enough to mine, bring back ore and smelt iron. Repeat after restoring the valley. |
| [ ] R4 · Prepare | Connect existing [gardening](changes/grow-resident-garden/tasks.md), [forestry](changes/grow-and-fell-firs/tasks.md), [fishing](changes/fish-from-shore/tasks.md) and [mining](../README.md#mine-and-refine) to a reason to prepare for tomorrow. Start with one useful recipe earned through practice. | A player can name the next ingredient, gather it, return and use the result on a second outing. Test one recipe before adding a catalogue. |
| [ ] R5 · Help a neighbour | Show one optional, real village shortage and who needs it. Deliver personally or let the village solve it. | A delivered tool or supply changes visible work. A request clears if a worker solves it first. Switching roles never pays twice. |
| [ ] R6 · Make a home | Try a chosen home, labelled storage and one visible piece of furniture. Then explore clothing slots, fit and sizes with the owner. | Moving home preserves belongings. Check clothing on the shared rig while walking and carrying from four bearings before expanding the wardrobe. |
| [ ] R7 · Explore and return | [Seeded detours](changes/discover-valley-secrets/tasks.md) start the [exploration track](adventure-roadmap.md). Connect a resident discovery to the existing [expeditions](changes/chart-valley-expeditions/tasks.md) and a useful village improvement. | Compare two starting roles over seven game days. Each can reach the same improvement without following a mandatory lesson. |
| [ ] R8 · Accept the week | Tune capacity, walking, pacing, hints and feedback from full playthroughs. | Record first craft, unwanted trips home, unclear debits and lost-item reports. Repeat on physical phone and desktop, both orientations where supported, with hints off and on. |

## First ten minutes to test after R2

1. Start Pine Steps on Easy as Marta. Take three logs and store one. Compare **Store** with **Give to hall**. The first leaves it private.
2. Browse the pickaxe. Check how much of the plank and stone cost comes from the pack and how much from the hall. Craft once. Store the pickaxe, switch to Village and inspect the shared stock.
3. Play another resident. Their chest should be their own. Return as Marta, retrieve the pickaxe and head for a quarry when one is operating.
4. Repeat on Normal before the hall is built. Private storage should work from the start. The recipe should explain protected timber and let the player leave without spending.

## Parallel work and decisions

- **Enterable buildings.** A separate session owns the blank interior trial. Build an empty shell, step inside, place and remove an object and return outside. Let furnishings determine the use. A storage room is the first example. Keep the placeable chest recipe, safe relocation and protection against losing contents here. Existing cottages retain beds until a housing change is agreed. The shop and mine can start with exterior interactions.

- **Village.** Continue construction, staffing, [deliberate roads](changes/plan-deliberate-roads/tasks.md), fields and shared storage independently. Coordinate with [crew and warehouse work](https://github.com/mortenbroesby/beyond-the-hills/pull/18). Shared hammers, job cargo and village goods stay out of personal chests unless an explicit legal transfer has happened.
- **World and release.** Keep the [3D gates](roadmap.md#progress), terrain, character and menu reviews, performance budgets and [CI delivery](changes/build-webgl-in-actions/tasks.md) visible. Test interactions on all three maps, including a crowded hall. A feature landing does not close an art or device review.
- **Decisions before expansion.** Try one free 24-slot chest per resident at a shared physical access point first. Review whether it makes carrying limits meaningless before pricing additional chests. Start with manual withdrawal. Consider optional nearby chest crafting only if trips feel repetitive. Agree footprint, costs and removal rules before placeable storage. Review new recipes, rewards and clothing separately.
- **Longer horizon.** Keep winter, migration, long-distance trade, magic and combat in the [manual](../game-design.md#roadmap). They are independent of this first week.

For each milestone, link the OpenSpec tasks before implementation. Attach the merged PR, playable build and proof when it lands. Record pending owner reviews separately. Reorder future rows when a playtest shows a stronger need.
