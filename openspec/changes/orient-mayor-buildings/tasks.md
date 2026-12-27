## 1. Orient planned sites
- [ ] 1.1 Test direction, streets, fallback, access and repeatability.
- [ ] 1.2 Select the orientation during planning and use it in placement.
- [ ] 1.3 Verify the simulation and inspect actual village growth.
- [ ] 1.4 Compare real settlement layouts and test neighbourhood preferences and constrained alternatives.

## Evidence and limits

- Decisions 08, 18 and 19. Existing economic scoring still ranks sites. A neighbourhood preference can compensate for up to three points of yard cost, less than the winter shelter penalty. Established roads influence siting and facing. The mayor does not lay roads, move old sites or override hand placement.
- Compared e35897d8 and this change using InhabitedVillage and NewVillage with a mayor, seeds 7, 9, 17 and 31 on Normal and Easy. Tick each five times for 240 seconds. Measure sites added after opening, including projects. Previously the 16 runs averaged 1.75 directions. Now 14 use four directions, two use three, and every new gate has a route from the hall. Mean Manhattan separation from the woodcutter gate to the sawmill gate fell from 11.125 to 7.8125 tiles. Farm to mill fell from 10.625 to 9.6875. These are geometric comparisons, not measured travel times. A constrained farm and mill can still end up far apart.
- Targeted SettlementChecks, VillageHelpChecks, RiverCraftChecks and WinterChecks.SpaceTrial passed. A rotated cottage fit the last side garden in the bridge exercise. Retaining a fir on that exercise lot restored the full bank and allowed expansion to 22 beds 68 seconds after ordering the bridge. The timber test now measures Runa's own pickup tick because another cutter sometimes finishes first.
- Mac ProofMac mayor passed at 1280×720, 390×844 and 844×390. Compared MayorStart and MayorStreets after three days and a same-build restore. The square faces open space with workshops around it and different roof lines. The map header and bottom dock remain anchored. No control changes. Web and physical devices were not tested.
- [ ] 1.5 Verify wall clearance through dawn and restored timber work with the rotated gate.
