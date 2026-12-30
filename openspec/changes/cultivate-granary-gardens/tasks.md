## 1. Working garden
- [x] 1.1 Exercise a central granary, painted paths and surrounding crops in player proof.
- [x] 1.2 Implement farm tread, field meshes, free planting improvements and cut grain state.
- [x] 1.3 Check desktop and portrait, rotation, roads, recovery and harvest journeys. Record evidence and validate.
- [ ] 1.4 Owner visual acceptance.
- [x] 1.5 Verify planted foliage lighting, breeze, shadows and reduced motion.

## Verification · 30 December 2026

- Built with ValleyBuild.ProofMac. Before implementation, working-plots stopped at the missing tread at -6,-6. The completed player passed working-plots at 1280×800 and 390×844, including eight bearings, road preservation and removal. The study uses staged growth and ordinary painted fields and roads. Compare [desktop](../../../captures/Crops/Plots.jpg) and [portrait](../../../captures/Crops/Portrait.jpg).
- Packaged grain-bind checked the [cut row and load](../../../captures/Crops/Cut.jpg) and recovery. Also passed crops and roots. Earlier in the pass, fields, farm-staff and bread-shift passed before the foliage material change.
- In field-wind at 1000×680 the planted material bends both passes. Pixel checks on a fixed crop region showed motion during the breeze and zero changes above four green levels over ten consecutive reduced-motion comparisons. This is a visual check, not a timing benchmark.
- Phone dimensions simulated on Mac. Physical phones and this build's WebGL rendering remain untested. Owner review of shape, density and movement remains open.
