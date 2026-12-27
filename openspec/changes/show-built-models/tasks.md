- [x] 1. Check model coverage and reuse in the player proof.
- [x] 2. Render completed models and match selected placement variants.
- [x] 3. Inspect both layouts and check Build scrolling and placement.
- [x] 4. Check greyscale locked choices, taps and return to colour after research.

## Evidence

- `ValleyBuild.Mac` and `-valleyProof` checked picture reuse, cottage and mill variants, scroll gestures, locked warehouse navigation and both phone orientations. The 3D menu at e174fd5 passed both orientations. The subsequent greyscale treatment at e4778ae adds separate checks for the locked and learned textures.
- Compare [Build](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Build.png), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuild.png), [locked studies](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LockedStudies.png), [locked projects](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuildEnd.png) and [the fisher hut after Workshop practice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/StudyUnlock.png). Materials alone do not turn an order grey.
- The 48 Release simulation checks, OpenSpec strict validation and cumulative scope check passed. Verify final WebGL rendering against the live release after merge. Physical-device touch and owner review remain open.
