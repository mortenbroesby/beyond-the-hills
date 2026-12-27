- [x] 1. Preserve the selected source and licence, document editable settings and test a change and rebuild.
- [x] 2. Integrate the dressed hero and materials across views, preserving work, grip and cloth.
- [x] 3. Check bounds, pose and player captures, validate coverage and record limitations.
- [ ] 4. Owner reviews the delivered traveller on a physical phone.

## Player and source evidence

- From Tools/Runa, ran `npm ci --ignore-scripts` and `npm run dress`. Changed hair and cape in a separate copy. Both the mesh and colour map changed. Restoring wardrobe.json and rebuilding reproduced Runa.glb and all three Unity files byte for byte. See the [editing guide](../../../Tools/Runa/README.md).
- Unity 6000.3.31f1, ValleyBuild.Mac, `-valleyScenario population` passed mesh bounds, cloak fit, stride, settling, cargo, tool and tending checks. The baked mesh has 9,803 vertices and 16,080 triangles. [Player views](../../../art-direction.md) include all four bearings.
- The model uses a sampled walk and procedural work reaches. The phone review should check cloth and hands in motion. WebGL performance and physical devices remain unverified.

- [x] 5. Compare the running arm reach with the source and check both sides of the stride.
- [x] 6. Soften the running motion and verify walk, stop and work poses in the Mac player.

## Running arm comparison · 26 December 2026

Decision 27. The previous run replaced the baked swing with generic arm lengths. The first failing sample measured 1.337 times the walking upper arm span. The new pose flexes around each sampled elbow, easing the fingers toward the palm. Compare [before](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Run.png), [after](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Relaxed.png) and the [half-speed transition](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Stride/Swing.mp4).

Unity 6000.3.31f1, ValleyBuild.Mac. The population scenario at 844 × 390 passed both arms at eight phases with less than 5% change in upper arm span and at least 20 degrees more elbow bend than walking. Cargo, tools, tending, cloak and return to idle passed. At 390 × 844, runa-pace passed and runa-stride captured 32 consecutive samples at 20 per simulation second. Encoded at 10 fps and checked all frames decode. Physical phone and WebGL remain unverified.

- [x] 7. Check the owner’s 10% forearm adjustment, hand size and grip alignment. Refresh player evidence.

Repeated all three Mac scenarios after the 10% adjustment. Both elbow-to-wrist spans measured 90% of the pre-adjustment pose within 0.1 percentage points while idle, across eight walking and running phases, with a log and at the tool strike. All hand vertices beyond the wrist receive the same translation, which preserves their spacing. Work grips keep their original position. Refreshed the still and clip above.
