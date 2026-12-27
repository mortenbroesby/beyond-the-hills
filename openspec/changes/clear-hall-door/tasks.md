- [x] 1. Check exterior appearance, picking and retained storage access.
- [x] 2. Remove only the exterior chest and its tap target and update guidance.
- [x] 3. Check both player layouts, OpenSpec and simulation. Record evidence.

## Evidence

At c4efa09 the packaged Mac player (`Tools/unity-batch.sh`, `ValleyBuild.Mac`, `-valleyProof`) logged VALLEY PASS at [390 × 844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallDoorPhone.png) and [844 × 390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChestGate.png). The proof checked camp and all four hall bearings, the former tap point, restored private contents, transfers and room furniture. The storage panel is opened programmatically. Physical device taps and WebGL rendering were not exercised.

All 48 Release simulation checks passed. Integrated the subsequent ruins change from main after building these captures. Rechecked OpenSpec strict validation and cumulative coverage on the merged branch.
