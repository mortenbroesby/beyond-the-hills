## 1. Painted 3D scene

- [x] 1.1 Restore the hall's trim, light and Nordic materials.
- [x] 1.2 Enrich the spruce shapes and palette and bring back meadow colour.
- [x] 1.3 Replace the hybrid workers with a shared rig and individual clothing, faces and silhouettes.
- [x] 1.4 Run simulation and player checks and compare the old and new clearing.
- [x] 1.5 Verify WebGL at phone and desktop sizes and share the preview.
- [ ] 1.6 Review the group with the owner before expanding the workshop catalogue.

## Playable study · 20 December 2026

Compare the [illustrated group](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Folk.png) with the [solid cast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PaintedFolk.png) and [four bearings](../rotate-village/tasks.md). The group returns to warm painted trim, grouped green boughs, wool caps, aprons, braids and beards. Faces and clothing use stable resident identifiers. Original portraits remain in the interface. One tree can obscure a villager in the group view. Review silhouette, adult proportions and hand visibility before expanding the catalogue.

`dotnet run --project Tests -c Release` passed all 21 reported groups. The packaged Mac proof passed same-build recovery, foreign-build rejection, departure, harvest and replanting, construction, eight resident meshes, the walking cycle and loaded and empty turns. Inspect [the shared rig](../../../Assets/World/ResidentRig.cs) and [proof](../../../Assets/Play/Proof/PlayerProof.cs). Art acceptance and performance budgets stay open.

See the [WebGL controls and limits](../rotate-village/tasks.md#webgl--20-december-2026). The new models are simpler than the old illustration around the doorway and faces. Decide whether to deepen that detail before the sawmill.
