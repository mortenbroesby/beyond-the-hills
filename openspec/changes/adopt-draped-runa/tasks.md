- [x] 1. Preserve the selected source and licence, document editable settings and test a change and rebuild.
- [x] 2. Integrate the dressed hero and materials across views, preserving work, grip and cloth.
- [x] 3. Check bounds, pose and player captures, validate coverage and record limitations.
- [ ] 4. Owner reviews the delivered traveller on a physical phone.

## Player and source evidence

- From Tools/Runa, ran `npm ci --ignore-scripts` and `npm run dress`. Changed hair and cape in a separate copy. Both the mesh and colour map changed. Restoring wardrobe.json and rebuilding reproduced Runa.glb and all three Unity files byte for byte. See the [editing guide](../../../Tools/Runa/README.md).
- Unity 6000.3.31f1, ValleyBuild.Mac, `-valleyScenario population` passed mesh bounds, cloak fit, stride, settling, cargo, tool and tending checks. The baked mesh has 9,803 vertices and 16,080 triangles. [Player views](../../../art-direction.md) include all four bearings.
- The model uses a sampled walk and procedural work reaches. The phone review should check cloth and hands in motion. WebGL performance and physical devices remain unverified.

- [ ] 5. Compare the running arm reach with the source and check both sides of the stride.
- [ ] 6. Soften the running motion and verify walk, stop and work poses in the Mac player.
