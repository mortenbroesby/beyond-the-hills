## Roadmap

- [x] 0.1 Record the owner's 26 December choices and trace the existing quarry, refining and sawmill paths at 1b7f8a8 in [design](design.md).
- [x] 1.1 Village copper. Add quarry product choice and hall smelting. Test shared depletion, storage, switching mid-load, saved orders and simultaneous personal use.
- [x] 1.2a Produce wire and wooden gears by hand on every starting map in Easy Village without Runa, electricity or advanced metals.
- [x] 1.2b Review trial yields and verify the eventual first circuit costs against available copper.
- [x] 2.1 Pole placement. Preview cost and automatic links. Exercise equal distances, isolated grids, removal, reconnection and save recovery.
- [x] 2.2 First working circuit. Connect wind to a visible staffed sawmill motor. Compare calm, wind, treadle and river operation with and without Millwrights. Capture the phone inspector.
- [x] 3.1 Engineering workshop. Compare identical batches at hall and workshop, including labour, delivery time and blocked output.
- [x] 4.1 Storage. Test the six-hour example, rate limits, split grids and time estimates through pause, time acceleration and reload.
- [x] 5.1 Log generation. Test explicit delivery, reserve competition, cancellation, partial fuel, demolition and a calm night with no deliveries.
- [x] 6.1 Factory. Review product, costs, footprint and advanced components. Prove unattended production still needs delivered inputs, power and output collection.
- [ ] 7.1 Evaluate hydroelectric generation, pumps and lighting with the owner before extending scope.

## Evidence per playable slice

- [ ] Record approved tuning and rendering decisions before coding the relevant slice. Extend scenarios first. Link each PR and its simulation tests here.
- [x] Verify same-build recovery and foreign-build rejection, both player orientations and four bearings. Record physical phone acceptance separately.
- [ ] Update player guidance and the implementation index as each feature lands. Archive only after delivery and acceptance.

## Supply trial evidence

- [x] 1.3 Exercise haul demand, waiting, cancellation, recovery, exhausted seams and public stock through the hall and quarry controls.
- [x] 1.4 Verify copper cargo and tool visibility on the worker from four bearings.
- [x] 1.5 Inspect material models, live hall shelf, high-density portraits and compact orders. Exercise both orientations and the River Meadow founding route.
- [x] 1.6 Verify all four enlarged views and return to the same bench without ordering.

[Supply trial #222](https://github.com/mortenbroesby/beyond-the-hills/pull/222) · `dotnet run --project Tests -c Release` and `-- --village-copper` cover four Easy starts and the two founders after River Meadow arrival. The Mac `village-copper` proof checks four bearings, same-build smelting recovery, foreign build rejection and browsing without spending. Captured at 390×844, 844×390 and 1170×1694. [Bench](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Parts.png) · [ore](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Ore.png) · [ingot](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Ingot.png) · [wire](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Wire.png) · [gear](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Gear.png) · [delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/CopperCarry.png) · [shelf](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Shelf.png). The shelf fixture adds an ore and an ingot after verifying the two products alone. Physical phone, browser, owner art review and final yields remain open.

- [x] 1.7 Verify flat rows, stock, costs, inspection, ordering and active work at phone sizes and high density.

The Mac `village-copper` proof submitted the ore and production rows at 390×844, 844×390 and 1170×1694. [Idle](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Parts.png) · [active](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Smelting.png) · [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Landscape.png). Physical touch and owner review remain open.

## Pole trial evidence
- [x] 2.1a Implement reversible public costs, occupancy, range and deterministic network tests.
- [x] 2.1b Verify native Village placement and removal previews, timber posts, visible leads, four bearings and same-build recovery.
- [x] 2.1c Record player evidence in both orientations and keep physical phone and owner art review open.

[Build](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Poles/BuildPoles.png) · [preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Poles/SpanPreview.png) · [turn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Poles/PoleView2.png) · [recovery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Poles/RecoverPole.png). Release simulation and focused `--poles` check four Easy map fixtures, ties, splitting, nearest service, protected supplies, storage and refunds. Mac `power-poles` at 390×844 and 844×390 mines ore and makes wire, confirms and cancels previews, rejects a foreign build and duplicate posts, restores a network and verifies removal and reconnection at four bearings. Physical phone, browser and owner art acceptance remain open. Next review the circuit budget (1.2b) before generation and motor work (2.2).

## Wind circuit evidence
- [x] 2.2a Validate costs, placement conflicts, one lead per device, deterministic wind and local power balance.
- [x] 2.2b Compare equal cuts with the existing river and craft bonuses and mid-cut outages. Cover insufficient stock, idle demand, recovery and invalid saves.
- [x] 2.2c Inspect turbine, moving drive and power readout in the player in both orientations and four bearings.

[Wind installation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Wind/WindPreview.png) · [tower](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Wind/Turbine.png) · [drive](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Wind/Motor4.png) · [powered](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Wind/PoweredCut.png) · [fallback](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Wind/Fallback.png). Release simulation and focused `--wind` compare 80 inland / 60 river ticks against 40 powered and 40 / 30 Millwrights. The Mac `wind-power` trial at 390×844 and 844×390 builds from one real smelt, checks local supply, save recovery during cutting, four camera angles and mid-cut turbine removal. Owner art review and physical phone acceptance remain open.

## Utility yard evidence
- [x] 3.1a Check workshop travel, staffing, matching costs and yields, interruption and powered versus hand processing.
- [x] 4.1a Check bank charge, split, reconnect, six-hour deficit, rate caps, accelerated time, pause, recovery and local inspector.
- [x] 5.1a Check explicit reservations, hauler assignment, cancellation, delivery, storage, backup consumption and safe removal.
- [x] 6.1a Check larger automated footprint, brass cost, operator-free cuts, no-power hold and delivery backpressure.
- [x] 6.1b Inspect all models at four bearings and test the full player controls in both orientations. Record acceptance gaps separately.


The [pole trial #228](https://github.com/mortenbroesby/beyond-the-hills/pull/228) and [wind circuit #233](https://github.com/mortenbroesby/beyond-the-hills/pull/233) feed these [outdoor work areas](../../../README.md#powered-equipment). [Yard checks](../../../Tests/YardChecks.cs) cover physical trips, the 40/20 tick comparison with the 80 tick hall, input costs, cancellation, refunds and blocked board collection. Wire and gears use shared counters with no output slots. [Energy checks](../../../Tests/EnergyChecks.cs) meter a six-hour deficit, unequal batteries, time batching, disconnected storage and a calm 03:00 start without fuel orders.

Ran `dotnet run --project Tests -c Release` (121 groups) and focused `--energy`. The integrated Mac player at 390×844 and 844×390 runs `village-copper` including foreign-build rejection, `power-poles`, `wind-power` and `utility-yards`. The last scenario seeds materials to isolate the machinery loop, restores during engineering, a fuel delivery and a backup-powered cut, then checks two delivered boards and exactly 18 power-hours left in the current log.

[Build menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Machines.png) · [Engineer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Engineer.png) · [Bank](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Bank.png) · [Delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Rack.png) · [Backup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Backup.png) · [Factory](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/FactoryCut.png) · Bearings [1](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Yards1.png) [2](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Yards2.png) [3](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Yards3.png) [4](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Power/Yards4.png). Nearby roofs can obscure machinery. Owner visual review, browser and physical phone acceptance remain open.

Leave 7.1 for owner choice. Hydro could share an existing river drive across a grid and needs an explicit rule against using the same wheel twice. Lighting introduces night demand. Pumps need an agreed water use first.
