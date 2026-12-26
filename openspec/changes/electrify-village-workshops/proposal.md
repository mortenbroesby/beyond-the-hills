## Why

Can a player stay in Village, make copper wire and see a wind turbine drive a saw? Before this change [Runa could mine, trade and refine](../../../README.md#mine-and-refine), but village quarry orders produced only stone. The first circuit should be possible before any machine has power. Later, the player should weigh labour against land and fuel against timber for construction or heat.

## What Changes

The owner selected progressive automation and five design decisions on 26 December 2026.

- Assign an existing quarry to copper and order smelting at the hall.
- Handcraft wooden gears and copper wire at the hall before building a faster engineering workshop.
- Place poles. Nearby poles and buildings connect automatically.
- Authorise fuel deliveries. Villagers must physically put logs in the generator for burning.
- Construct a larger dedicated factory to free the operator. Hauling remains physical.

[Design and worked examples](design.md) · [Ordered milestones](tasks.md) · [Acceptance scenarios](specs/village-electricity/spec.md)

## Capabilities

### New Capabilities

- village-electricity: Village production orders, local power networks, storage, fuel logistics and labour choices.

## Impact

The original roadmap in #218 covered design only. Future slices affect production data, dispatch, reservations, building placement, simulation, saves, rendering and inspectors. Preserve personal recipes, basic production, local waterwheels and existing homes. No release, new research gate or final balance numbers here.

## First playable slice · Village parts

The owner selected the complete Village supply chain before wind testing on 26 December. Implement tasks 1.1 and 1.2a in production, transport, worker scheduling, controls, saves and tests. No loan kit, electricity or factory yet. Preserve the personal route.

## Bench readability
Simplify the hall order list after the owner found the nested recipe controls visually heavy. Keep consumption and confirmation behaviour intact.

## Next playable slice · poles
Implement 2.1 under decisions 15, 17, 20 and 22. Let a player wire completed sawmills from Village, see proposed spans and undo a layout. Test connectivity separately from generation. Leave mill speed and grain windmills unchanged.

## Working circuit and subsequent machinery
Complete the approved roadmap in verified slices. Start with 1.2b and 2.2 under decisions 17, 19, 20, 22 and 23. Let Village players spend real parts, place a wind generator and fit a staffed sawmill. Account for each independent network and show what is available, consumed and idle. Retain the hand bench, existing mills and reversible pole controls.

## Utility yards
Build the remaining owner-approved equipment as distinct outdoor work areas with exposed machines and racks. Implement 3.1 through 6.1, under decisions 17, 19, 20, 22 and 23. Keep fuel authorisation, staffing and hauling visible. Evaluate the optional 7.1 scope separately with the owner.
