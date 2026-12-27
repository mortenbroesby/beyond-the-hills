## 1. Delivery

- [x] 1.1 Implement shared timber meshes and connect the live carrier.
- [x] 1.2 Verify both shapes, handoff and restored cargo in the Mac proof. Run simulation checks.
- [ ] 1.3 Review near, middle and far motion with the owner and record phone and web evidence before expanding.
- [x] 1.4 Keep the full timber depth clear of painted walls and check the controlled carrier at pickup and handoff.

## Mac evidence · 20 December 2026

Unity 6000.3.31f1, Intel Mac, 1280 × 720, v1.0, integrated with ea1523f. Ran `dotnet run --project Tests -c Release`, `ValleyBuild.Mac` and the [packaged proof](../../../README.md#build-and-check) with the audio wrapper. Simulation passed. The first integrated proof still checked the hidden painted bundle. Testing all visible vertices exposed a grain carrier intersecting the cottage by 0.0039 world units. Increased sight-line clearance for legs and timber. Final run reached `VALLEY PASS` including both sides of the cottage with log, plank and grain, restored plank delivery, personal log pickup and handoff, same-build restore and foreign-build rejection.

[Log pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TimberLog.png) · Restored planks at [2.4](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TimberPlank23.png), [7.5](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TimberPlank24.png) and [16](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TimberPlank25.png).

Planks overlap as the group leaves the hall. At valley scale individual loads are hard to distinguish. Painted hands still lack depth. Review spacing, grip and motion before accepting the silhouette. No claim of production art approval or Windows or physical phone acceptance.

## Web evidence · 20 December 2026

`ValleyBuild.Web` passed. Chrome with touch emulation and software WebGL showed the version on the loader and title in portrait (390 × 844) and landscape (844 × 390). Tapping Play opened Marta’s first harvest. Headless Chrome reported an AudioContext device or renderer error. Web audio, physical phone performance and a web timber journey remain unverified.
