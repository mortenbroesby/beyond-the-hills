## 1. Village
- [x] 1.1 Check geometry, both banks, entrance clearance and machine controls in player proof.
- [x] 1.2 Model the riverside sawmill and working machinery.
- [x] 1.3 Finish every building and its construction stages, including previews and roof details.
- [x] 1.4 Compare all bearings, run tests and record captures and limitations.
- [ ] 1.5 Owner visual review and acceptance. Keep broader migration checks open.

## Evidence

- Unity 6000.3.31f1 on macOS, `ValleyBuild.Mac`, then `-valleyProof` at 1280 × 720 and 390 × 844. Both reached `VALLEY PASS`. Before modelling, the same riverside order failed with `No solid wheel beside river`. The updated proof checks the wheel on both banks, bridge exclusion, an operating inland lever and blade, pause, suspension, reduced motion and active cottage meshes. The carrier and cargo check now uses wall coordinates without the old depth shift.
- [Waterwheel at 20 fps](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Waterwheel.gif), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitWheel.png), [four views at 3.55](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillBearings.gif) and [all buildings](../../../README.md#captures). The default 3D workshop checks also run at sizes 2.4, 7.5, 16 and 24. The 390 × 844 run uses a Mac window.
- `dotnet run --project Tests -c Release` passed all 24 groups. No changes to the independent simulation. Confirm whether the two drives are clear at normal play zoom. Physical phone performance and full world conversion remain open.
