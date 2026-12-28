## 1. Playable trial
- [x] 1.1 Test and implement isolated highlands, adaptive placement, editing, routing and checkpoint recovery.
- [x] 1.2 Integrate sculpted terrain, level floors, stone bases, stairs, terraces and inset housing.
- [x] 1.3 Add scenario selection, landscape controls and player proofs.
- [x] 1.4 Exercise representative Unity terrain and mesh tooling, record tradeoffs and limits.
- [x] 1.5 Verify simulation, Mac and packaged Web, mobile controls and share a tunnel.
- [ ] 1.6 Owner plays the prototype before any adoption or economy design.
- [x] 1.7 Compare the new surface and original triangles in the same trial, including picking.
- [x] 1.8 Compare the calmer palette, ridge shapes, turf and approach details on the same cameras.
- [x] 1.9 Restore grass and clover detail and compare all three passes.
- [x] 1.10 Form rock faces and grassy shoulders at steep edges, verify raising and lowering.
- [x] 1.11 Inspect broken outcrops from the ridge and village after the owner rejected broad gray masses.
- [x] 1.12 Check that a raised two-step span rolls through its quarter points, then remove the forced ledge and slope granite.
- [x] 1.13 Compare matched player views, check lighting, ground picking, editing and restoration, and verify packaged Web.
- [ ] 1.14 Verify a downhill family cottage preview and finished bank fit. Remove stone overlays and stepped roads.
- [ ] 1.15 Check the approach, rear, manual placement and recovery in packaged players and show how to try the five parts.

## Playing the trial
From title Settings choose Scenarios → Hillside village. This temporary settlement starts with eight residents under player control. Pan toward the upper left to inspect the escarpment. Choose Land, tap a clear patch and Apply. Raise and Lower change one sample, the other tools affect three by three. Ramp turns in quarter turns. Try classic and Try sculpted compare the same edits and settlement. Done resumes normal inspection. Use Build to preview cottages at different bearings. The temporary checkpoint remembers the ground. Exiting the trial discards it.

## Evidence and limits
- Continuous meadow (1.12–1.13). The original player failed the new quarter-point test at drops of 0.00248 and 0.79752 on a 0.8-unit descent. ProofMac hillside now passes at all three sizes below. Matched Summit, Arrival, Raised and Highlands captures show grass across the grade, darker hollows, scattered stones and intact masonry. The hillside simulation check passed again. Packaged WebGL 1.0.863 in Chrome touch emulation raised 9 to 10 in portrait, rotated, lowered to 9 and closed Land in landscape without browser errors. Verified the temporary comparison and playable URLs. Physical phone and owner acceptance remain open.
- The full Release simulation suite passed. In packaged WebGL 1.0.862, Chrome touch emulation with safe insets opened the trial at 390×844, raised a point from 9 to 10 and switched to classic. At 844×390 the selection remained, switching back to sculpted and lowering restored 9. Done restored the village toolbar. Rotation back to portrait completed without reported browser or shader errors. Verified the temporary tunnel served the packaged index and WebAssembly response.
- Release simulation checks include `dotnet run --project Tests -c Release -- --hillside`. Checked loaded quarry deliveries, sloped cottage completion after recovery, all six brushes, gate rejection, route cost and invalid edits. [Occupied land cases](../protect-landscape-edits/tasks.md) use the same settlement.
- Unity ProofMac `-valleyScenario hillside` passed at 1280×720, 390×844 and 844×390. Reviewed Arrival, Base, Inset, Rear, Summit, Highlands, Ridge and Classic. Checked a camera turn and ground picking, raising and lowering at the shoulder, and restoration. Compared grass and clover against the broad painted wash and the first pass with the same cameras. The 1.11 ridge has short faces separated by turf. The 1.11 room used a fitted rock shell, without a diggable roof.
- The village toolbar contains Land. The landscape panel takes its place at the bottom. Resident mode clears the panel. Drag and Resident captures show the thumb moving within the anchored bottom-left ring and returning. The earlier scenario regression checks passed at both phone sizes, along with dock and recovery.
- [Disposable editor comparison](../../../Tools/Hillside/README.md) on Metal used the same settlement. The 65×65 Terrain read 4.800097 at the 4.8-unit crest. An opening covered two mask samples and left its neighbor solid. Writable MeshData generated 4,225 vertices and 8,192 triangles. The road spline departed by up to 0.03135 world units from the heightfield. Terrain Tools 5.3.4 terraced 111 samples. The native brush works in the editor. It has no awareness of crop reservations. Keep the simulation authoritative, fit steps to the actual mesh and reserve the native tools for experiments.
- This replaces the trial surface inside a bounded patch. The existing river, map representation and player navigation remain. It does not establish that a whole-map rewrite or volumetric excavation would improve play. No physical phone acceptance or economy decision yet.
