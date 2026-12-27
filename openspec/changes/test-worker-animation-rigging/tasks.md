- [x] 1. Trace the model paths, confirm package support and preserve the baseline.
- [x] 2. Test the one-worker rig with matched motion, contact, gaze and timing checks.
- [x] 3. Inspect captures and record the model recipe, evidence, limitations and recommendation.
- [x] 4. Check normal player recovery, strict specs and coverage. Keep the candidate isolated pending visual review.
- [x] 5. Compare a repeatable Runa face-detail pass at close and play scales and request owner review.
- [x] 6. Author separate colour and height sources, generate a linear normal map and verify placement on the moving model.
- [x] 7. Check open model rights and render clothed female and male candidates with interchangeable garments.
- [x] 8. Replace stock faces in the comparison, inspect the posed variants and map the full migration surface before review.
- [x] 9. Show warm grounded, weathered realistic and soft expressive heads at close and gameplay scale for owner selection.

## Evidence and decision

Decision 27. See the [reproduction steps](../../../Tools/Marta/Study/README.md). The owner has the three-way comparison for selection. The new heads have no approval for gameplay yet.

* Built ValleyBuild.ProofMac on 94e72eb9 with Animation Rigging 1.4.1 and the temporary study component. Inspected matched views, carry, both gaze directions and 120 motion frames as a sequence. Both Mac recovery runs (390×844 and 844×390) rejected a different build and restored the current save. Removed the study copies and package changes.
* Seven alternating batches per path, 300 poses each after 120 warmups. Two runs gave median WalkingRig with ResidentSkin submission costs of 18.391 and 19.022 µs. Adding Animator, four two-bone constraints, head aim and corrected submission took the totals to 227.878 and 237.941 µs. Extra setup including first use took 221.010 and 210.699 ms. No managed allocations observed on the submitting thread in the timed batches. Concurrent work caused wide variation. These are isolated submission measurements. Rendering, Web performance and population scaling remain unmeasured.
* Maximum palm target error was 0.000001 world units in stride and below displayed precision with timber. Ankle error reached 0.000002 including a synthetic 0.02 step. Head error rounded to 0.000 degrees at ±26 degrees. These compare joint targets. Mesh contact, sliding and terrain collision need separate tests. Keep current walking and skinning. Revisit constraints for directed contacts. No clip blending limit emerged to warrant testing Animancer.
* Runa’s original animated head with colour and height layers served as a control. The five generated PNGs reproduced byte for byte. The owner wants more change than this material pass provides. Rebuilding Marta and Erik after exposing the sculpt function reproduced their shipped mesh bytes.
* Rendered original warm, weathered and soft heads in the same ranger outfit close up, full length and at isometric play scale in Three.js. The mantle and braid read most clearly from above. Compared two identities in two outfits. Both Standard licenses are CC0. The legacy garment set gave the closer joint match. The female rig matched at reported precision, the male maximum offset was 0.0341 model units. Check wrist, hair and collar seams, weight the braid and reduce the 150,822 visible triangles in the ranger study before a Unity candidate.
* Following owner selection, verify Runa and workers outdoors (Workers), homes and guests (CottageView), work interiors (InteriorWork), the host (Secrets), arrivals (Details) and Runa underground (CaveView). Match portraits, age, gait, held tools and loads across views. Verify identity at camera distance in actual players before replacing the cast.
