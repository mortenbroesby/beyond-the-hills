## 1. Quarter turns
- [x] 1.1 Complete all hall elevations and anchored bridge.
- [x] 1.2 Integrate camera, scenery, keyboard and touch interactions.
- [x] 1.3 Check projection, closure, movement and the four views in the packaged game.
- [x] 1.4 Verify browser controls and document limitations.
- [x] 1.5 Verify personal visibility behind the roof and close exposed hair seams.

## Mac player · 20 December 2026

Unity 6000.3.31f1, `ValleyBuild.Mac`, then `-valleyProof` passed. The [player check](../../../Assets/Play/Proof/PlayerProof.cs) rotates a controlled walker four times. Each step checks the tilt, equal axes, projected ground pick, centre, scale, screen-up stick direction, unchanged discovery and manual work. The fourth turn restores the initial rotation.

| Village management | Inspect |
| --- | --- |
| [Opening bearing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn0.png) | Doorway, banner and front steps |
| [One turn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn1.png) | Eaves and window frames |
| [Two turns](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn2.png) | Rear gable and chimney |
| [Three turns](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn3.png) | Return to the entrance |
| [Bridge from one bank](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgeTurn1.png) and [the other](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgeTurn2.png) | Continuous deck, posts and both banks |

In [personal play behind the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ReverseGate.png), the foreground opens around Marta. The same effect applies to solid firs. Management retains normal occlusion. Remaining illustrated workshops, birches, props and non-timber loads face the camera and still lack true reverse elevations. A fresh or restored game starts at the original bearing. A camera turn does not rotate a building or change its footprint.

## WebGL · 20 December 2026

`ValleyBuild.Web` passed on the code at `1729613`. Chrome with software WebGL showed v1.0 on both loaders, the menu and Settings. At 390 × 844, tapped Play, turned right four times, inspected the [opening through the roof](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TurnPortrait.png), checked that the original gate returned, then turned left. Dismissed guidance and tapped to walk. At 980 × 590, E and Q changed and restored the bearing. [Clicked to walk toward the bridge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TurnMouse.png). Verified HTTP 200 on the LAN for the page and WebAssembly. Headless Chrome reported an AudioContext error. Web sound, the full hints-off harvest on both input types, hardware phone performance and Windows remain unverified.

## 2. Ground contact after the harvest playtest

- [x] 2.1 Stage the personal gate at four bearings and check the return view.
- [x] 2.2 Show ground under both boots through the foreground hall and compare packaged captures with the delivery trial.

Unity 6000.3.31f1, `ValleyBuild.Mac` and the packaged `-valleyProof` passed after the main integration at `4a6906d`. Compared with the [delivery trial](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentHall.png), the wider opening shows grass beneath Marta from the [side](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalGate1.png) and [reverse](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalGate2.png). The [fourth turn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalGate4.png) restores the façade. The proof holds Marta at the gate and checks that no turn issues an order. All four harvest bearings and checkpoint checks passed again. The opening still cuts through the front wall and can expose a step at its edge. Review that transition while walking.

[Release 1.0.28](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50613510092) contains the combined harvest and camera controls. Verified the public commit, both loaders, title, Settings, selecting and cancelling a patch after turning in portrait, Q and mouse selection on desktop. That release predates this follow-up.

The follow-up passed a fresh `ValleyBuild.Web` export and Chrome smoke check at 390 × 844 and 980 × 590. [Portrait after one turn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalGatePortrait.png) shows the ground under the boots. Turning, selecting seeds and cancelling worked without console errors. Hardware iPhone and Windows remain untested.
