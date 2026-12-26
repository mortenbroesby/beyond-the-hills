## 1. Foundations
- [x] 1.1 Verify multi-load dispatch, staging, labour, costs and Liv affordability using the warehouse.
- [x] 1.2 Verify rotated dimensions, terrain, roads, workers, access, preview and restore.
- [x] 1.3 Verify partial timber and stone reserves, competing spending, supplier reserves, construction stages and Liv opening under approved costs.
## 2. Cottages
- [x] 2.0 Verify permanent capacity, placement, construction bills, furniture orders and family growth for both cottage plans.
- [x] 2.1 Deliver low grass roof, red timber and stone chimney plus pitched family roof, dormers and entrance. Retire bunks and verify households, furnishings, storage and interiors.
- [x] 2.2 Verify simulation and Mac player, both phone layouts, four bearings and two scales. Present captures.
- [x] 2.2a Verify both live cottage meshes against each construction stage in the Mac player.
- [x] 2.3 Owner explicitly approved both cottage visuals after reviewing milestone 2.
## 3. Larger homes
- [x] 3.0 Verify rotated access, six residents per plan, scaled interiors, both bills, furniture and restore.
- [x] 3.1 Verify long veranda and multiple entrances, blue-green loft and exterior stair.
## 4. Industry
- [x] 4.0 Verify rotated setbacks, player access, job routing and production with the wider sawmill and both resized rooms.
- [x] 4.1 Verify open saw, delivered stock, wheel and treadle, square stone-based store with loading doors and actual inventory.
## 5. Village
- [x] 5.0 Verify visible arrival and shelter clearance after running back from the trading post.
- [ ] 5.1 Review integrated village, phone controls, checkpoints and acceptance with owner.

### 1.1 evidence

The new warehouse price assertion failed before implementation. `dotnet run --project Tests -c Release` passed including Liv redirecting a short warehouse to timber, six deliveries, tool loans and crew handoff. Locked restore and `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed 680 checks. Production generation check and four catalog tests passed.

Unity 6000.3.31f1 ValleyBuild.Mac and `-valleyScenario crew` passed at 390×844 and 844×390. BuildOrder shows 0/4 and 0/2. The scenario saves and restores a job longer than 360 ticks and finishes with 288 slots. The editor reported an existing TagManager parse warning. Full player integration and physical phone tests remain open. Next verify actual ground and clearance.

### 1.2 evidence

The old yard accepted an overlapping road. Release Tests now cover four turns of a 4×4 warehouse, a slope and a worker in the fourth row, road clearance and neighbour collision. All 680 generated checks passed. Unity Mac `orientation` and `crew` passed at 390×844 and 844×390. Reviewed WarehousePlan captures for the rim, gate, costs and controls. A tap on the rotated far corner resolves to the saved entrance. The warehouse still uses its earlier model pending milestone 4. Next check the timber opening before increasing the supplier bill.

### 1.3 evidence

Release Tests passed including delayed and delegated founding, a distant hall, two competing mills, protected stock, cancellation, stage timing, handoffs and second supper. The first reserve test exposed a disagreement about outbound loads. Both mill selection and dispatch now credit them. SimulationProperties passed 680 checks, Village Lab five and test_production four. Unity Mac meadow, crew and mayor passed at 390×844 and 844×390. Reviewed the cart offer in both layouts. The sawmill shape is deferred to milestone 4. Next deliver both cottages and stop for visual review.

### 2.0–2.2 evidence

Release Tests and `--family-growth` passed, including occupied homes, delivery over reload, dismantling and eight growth comparisons. The comparison seats existing couples in constructed family cottages before removing the old homes. No automatic relocation was added. Liv still chooses the affordable two-bed plan. The four-bed plan is available in Build. SimulationProperties passed 680 checks, Village Lab five and test_production four including invalid cottage prices.

After integrating #222, the Mac player passed `homes`, `access`, `joinery`, `families`, `orientation` and `interiors` at 390×844 and 844×390. Reviewed [all 28 gameplay, close and room captures](../../../captures/Architecture/README.md). The larger home has one navigable 13×9 room under its dormers. Physical phones remain untested. Stop here for the owner’s visual decision.

PR #227 review caught a mismatch with VerifyStage. The homes scenario now checks the live mesh of each cottage at all four building stages against the same contract as the long player proof. Both layouts passed with sufficient spare timber and all 28 gallery files matched byte for byte. The full campaign proof was not run.

### 3.0–3.1 evidence

Release Tests passed including all four rotations, delivery of both bills, six residents per plan, a table delivered to each occupied home and independent chest inventories on all three levels after restore. The loft stairs cycle through two beds per floor. The longhouse uses the closest veranda mat for Runa and keeps the centre for deliveries. Liv keeps planning turf cottages. SimulationProperties passed 680 checks, Village Lab five and catalog tests four. Mac player large-homes, interiors and orientation passed in 390×844 and 844×390. Reviewed [the pair, exterior stairs, veranda and rooms](../../../captures/Architecture/README.md#six-person-homes). These are Mac windows. Physical phones remain untested. Next verify industrial sites.

### 4.0–5.0 evidence and village review

Release Tests passed. Equal routes delivered boards at tick 203 with water and 223 dry. The nearer treadle delivered at 171. Rotations, gate access, first cottages by dawn and supper deadlines passed across the tested starts. Runa’s return from Signe initially left her visible feet in the proposed yard. The new regression failed before correcting the running step and passed afterwards. SimulationProperties passed 680 checks, Village Lab five and catalog tests four.

The Mac player passed architecture, wind-power, power-poles, room-supplies, interior-work, interiors, access, orientation, timber, goods, crew, mayor and large-homes at 390×844 and 844×390. Meadow and runa-pace passed both sizes after the arrival correction. Reviewed [the village after reload and both workplaces](../../../captures/Architecture/README.md#working-village). Public stock changes and removal update the loading platforms. The warehouse displays at most 24 samples. The numerical report stays under Overview → Goods. These are Mac windows with prepared test stock. Physical phones, browser and full campaign remain untested. Next ask the owner to review the village.
