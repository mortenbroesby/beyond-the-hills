## 1. Scene trial

- [x] 1.1 Model the hall, clear the approach and use actual depth.
- [x] 1.2 Model shared firs and integrate them with growth, harvesting and nearby woodland.
- [x] 1.3 Verify geometry, route clearance, forestry, simulation and packaged Mac captures.
- [x] 1.4 Build WebGL, check portrait and landscape, share the live scene.
- [ ] 1.5 Review the combined scene with the owner before broader conversion.

## Mac evidence · 20 December 2026

Renderer 355f7a9. Decisions 08, 11, 22 and 26. The [starting hall](../../../Assets/World/HallModel.cs) uses a single generated mesh with red vertical siding, a stone base, mullioned windows and individual shingles. Three seeded [fir meshes](../../../Assets/World/FirModel.cs) serve managed firs and nearby background spruces within 12 walking units of the hall. Trees farther away and birches remain painted. The day clock drives the projected shadows and lit windows. Shadows use the ground height at the model pivot, which approximates sloping land.

- `dotnet run --project Tests -c Release` passed using .NET 8.0.416. The simulation did not change.
- Ran `ValleyBuild.Mac` and the [packaged proof](../../../README.md#build-and-check) via the audio wrapper, Unity 6000.3.31f1, Intel Mac, 1280 × 720, v1.0. The first shader import failed. Renamed a reserved shader identifier and rebuilt successfully. Final exit 0 with VALLEY PASS including projection, delivery restore, rejection of a different build, felling and regrowth.
- [Combined opening scene](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallGrove.png) and [Marta chopping](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirWork.png). The proof checks model identity and ground position at the start, after log delivery, during sapling growth and after maturity.
- Staged a carrier [at the gate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallGate.png), [behind the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallBehind.png) and [beside it](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallSide.png). The proof checks the old wall offset is absent. Visual inspection confirmed both carrier and load disappear behind the wall and reappear beside it.

## Owner review

Compare the [quieter crossing](../../../art/references/3d/quiet-crossing.png) with the combined scene. Judge whether the doorway, residents, timber and trunks fit one scale. The silhouettes are more angular than the reference. Foliage can cover hands during chopping. The solid hall completely hides a resident directly behind it. The review does not imply approval of the remaining cast, workshop catalogue, water simulation or interface.

## WebGL evidence · 20 December 2026

`ValleyBuild.Web` passed. Chrome with software WebGL showed v1.0 on both loaders, 390 × 844 and 844 × 390. Tapped Play in portrait, [zoomed out](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallPortrait.png), changed to 980 × 590 and [walked Marta past the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallWalk.png). First harvest advanced to 1/5. Headless Chrome reported an AudioContext device or renderer error. Web audio, physical phone performance and Windows remain unverified.
