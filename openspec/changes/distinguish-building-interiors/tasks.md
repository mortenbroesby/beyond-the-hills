## 1. Room scale and identity

- [x] 1.1 Test and implement footprint-aware movement, layout validity and storage.
- [x] 1.2 Build distinctive cutaways and furnishings for all 18 village buildings and two landmarks.
- [x] 1.3 Match projection, preview and camera to each room and inspect four bearings.
- [x] 1.4 Verify simulation, both player layouts, OpenSpec and record player guidance and evidence.
- [x] 1.5 Verify permanent workstation footprints, routing, invalid overlap rejection and visibility across bearings.

## Verification

Decisions 13, 17 and 27. The [player gallery](../../../art-direction.md#building-interiors) covers 18 finished village building types, the merchant and the lost cabin. Compare [a fishing hut](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/HutPortrait.png) and [the hall’s fixed table](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/Placement.png).

On fc015d0, `dotnet run --project Tests -c Release` passed 69 groups. Walked to every open tile, checked the six cells occupied by each work area and rejected invalid saved furniture in and beyond the layout. Checked original stock, storage, sleep, two housing places and personal chest behaviour.

Built with Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `-executeMethod ValleyBuild.Mac`. At both 390×844 and 844×390 the full `-valleyProof` passed. The focused `-valleyScenario interiors` also passed at both sizes. It projects each floor centre and picks it back at four bearings for each room. In the hall the preview rejects a chest across the table. Checked captures for cutaway walls, equipment, Runa and merchant visibility. The merchant stands beside the counter to stay clear of the sill.

`openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. Physical phone comfort and deployed WebGL remain unverified. Next owner check is whether the smallest rooms leave enough working space for preferred storage layouts.
