## 1. Quarter turns
- [x] 1.1 Complete all hall elevations and anchored bridge.
- [x] 1.2 Integrate camera, scenery, keyboard and touch interactions.
- [x] 1.3 Check projection, closure, movement and the four views in the packaged game.
- [x] 1.4 Verify browser controls and document limitations.
- [x] 1.5 Verify personal visibility behind the roof and close exposed hair seams.

## Mac player · 20 December 2026

Unity 6000.3.31f1, `ValleyBuild.Mac`, then `-valleyProof` passed. The [player check](../../../Assets/Play/PlayerProof.cs) rotates a controlled walker four times. Each step checks the tilt, equal axes, projected ground pick, centre, scale, screen-up stick direction, unchanged discovery and manual work. The fourth turn restores the initial rotation.

| Village management | Inspect |
| --- | --- |
| [Opening bearing](../../../captures/VillageTurn0.png) | Doorway, banner and front steps |
| [One turn](../../../captures/VillageTurn1.png) | Eaves and window frames |
| [Two turns](../../../captures/VillageTurn2.png) | Rear gable and chimney |
| [Three turns](../../../captures/VillageTurn3.png) | Return to the entrance |
| [Bridge from one bank](../../../captures/BridgeTurn1.png) and [the other](../../../captures/BridgeTurn2.png) | Continuous deck, posts and both banks |

In [personal play behind the hall](../../../captures/ReverseGate.png), the foreground opens around Marta. The same effect applies to solid firs. Management retains normal occlusion. Remaining illustrated workshops, birches, props and non-timber loads face the camera and still lack true reverse elevations. A fresh or restored game starts at the original bearing. A camera turn does not rotate a building or change its footprint.

## WebGL · 20 December 2026

`ValleyBuild.Web` passed on the code at `1729613`. Chrome with software WebGL showed v1.0 on both loaders, the menu and Settings. At 390 × 844, tapped Play, turned right four times, inspected the [opening through the roof](../../../captures/TurnPortrait.png), checked that the original gate returned, then turned left. Dismissed guidance and tapped to walk. At 980 × 590, E and Q changed and restored the bearing. [Clicked to walk toward the bridge](../../../captures/TurnMouse.png). Verified HTTP 200 on the LAN for the page and WebAssembly. Headless Chrome reported an AudioContext error. Web sound, the full hints-off harvest on both input types, hardware phone performance and Windows remain unverified.

## 2. Ground contact after the harvest playtest

- [ ] 2.1 Stage the personal gate at four bearings and check the return view.
- [ ] 2.2 Show ground under both boots through the foreground hall and compare packaged captures with the delivery trial.
