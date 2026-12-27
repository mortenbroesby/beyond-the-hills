# Starting difficulty
- [x] 1. Test the three maps and modes, dry starts, interruption, first meals and checkpoint recovery.
- [x] 2. Add the choice, founding order and stages, protected resources and fishing camera.
- [ ] 3. Verify both roles, portrait and landscape, restoration, CI and browser where feasible.
- [ ] 4. Owner playtest of Hard first supper and opening tempo.

## Verification

- Decisions 01, 09, 11, 18, 19, 24 and 27. See the [player instructions](../../../README.md#difficulty) and [crossing checks](../build-river-crossings/tasks.md).
- `dotnet run --project Tests -c Release` exercises all maps with all three starts. It replaces a builder partway through the hall and checks exactly one plank was used. A Hard settlement with a woodcutter, sawmill and fisher hut served all eight on the first evening on each map. A separate 600-second run reached four bread and housing on 72 of 72 steward starts across Normal and Hard, seeds 0 through 11.
- `ValleyBuild.Mac` and packaged `-valleyProof` on b5b29e6 passed at 390 × 844 and 1280 × 720. [Choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseRole.png) · [Unbuilt camp](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NormalCamp.png) · [Halfway through construction](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RaisingHall.png) · [Fishing camera](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HardFishing.png) · [Easy](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/EasyStart.png). Both runs checked mid-build recovery, a fresh Easy bridge, a manual bridge and foreign checkpoint rejection.
- The previous web build v1.0.39 let the resident fish off camera. Keep the resident in view during the trip and check this on the next web release. Physical device performance and owner review remain open.
