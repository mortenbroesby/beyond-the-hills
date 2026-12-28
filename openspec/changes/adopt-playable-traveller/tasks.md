## 1. Make Runa playable

- [x] 1.1 Replace the old recipe with a repeatable bake of the approved lightweight master and verify the budget and outputs.
- [x] 1.2 Use both locomotion clips with the work rig, equipment and updated material sampling. Check contacts and tool handling.
- [x] 1.3 Inspect Mac player captures at gameplay scale and record verification and remaining limitations.

## Verification

- From Tools/Runa ran npm ci --ignore-scripts, node check-study.mjs and npm run build. A repeated bake matched all three SHA-256 digests. The game uses 11,403 vertices and 19,668 triangles.
- Unity 6000.3.31f1 ValleyBuild.ProofMac. At 480 × 852, runa-stride and carry-fish passed. The first fishing-hands and troll-cave runs caught a wrist offset. Moved the handle anchor closer to the wrist. Rebuilt and passed fishing-hands, troll-cave and carry-fish. At 1280 × 800, population and runa-pace passed. Inspected Cast-Runa, Run, Stride, Trout, Cast, pick, rod, guard and spear thrust frames.
- Same controls, resource names and dialogue art. The three source files for the Unity player grew from 4.9 to 11.6 MB before platform compression. Web bundles, physical phones and the full proof suite were not measured. The still idle, walk and run are in game. The blink animation and Wave stay in the master.
