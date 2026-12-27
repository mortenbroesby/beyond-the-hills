- [x] 1. Supply FisherHutModel.Build() and the staged overload.
- [x] 2. Verify mesh bounds, stage progression and standalone views.
- [ ] 3. Owner review of silhouette and materials.

[Four bearings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FisherHut.jpg) from Unity 6000.3.31f1 on Mac. Run Unity with `-batchmode -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod FisherHutProof.Capture` with graphics enabled. Checked all five mesh states for vertex colours, growing geometry and parcel bounds. The original step crossed the front edge, so the final hut is shallower. The sign now clears the loft window. The completed model has 17,712 vertices. Placement, lighting in play, fishing and phone testing belong to the separate gameplay integration.
