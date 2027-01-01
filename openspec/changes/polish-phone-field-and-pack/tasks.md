## 1. Phone presentation
- [x] 1.1 Finish the shortcut row and planning pages using existing painted art.
- [x] 1.2 Separate occupied, empty and selected positions in the pack.
- [x] 1.3 Compare packaged captures, check return paths and record limitations.
- [x] 1.4 Frame the resident in the actions proof and repeat both visibility assertions.

## Evidence

Built with `ValleyBuild.ProofMac` from the navigation baseline 7fe1c37d plus this change. Fresh River Meadow start and staged village scenarios, with simulated insets on touch layouts. Run via `-valleyScenario`.

- `phone` passed at 320×568, 390×844, 844×390 and 1280×720. The lower-right [field keys](../../../captures/FieldFinish/Field.png) sit opposite the lower-left dial with [harvest above them](../../../captures/FieldFinish/Wide.png). Desktop keeps Actions.
- `actions` and `dock` passed at 390×844 and 844×390. The dial base stays at the safe edge during drag and release. The initial portrait failure was a fixed camera coordinate. Framing the actual resident retained both checks. [Overview](../../../captures/FieldFinish/Overview.png) opens from the field. `drawers` passed at 390×844 including [Ledger](../../../captures/FieldFinish/Ledger.png) and Tools.
- `smith-order` passed at 390×844, 844×390 and 1280×720 on the first build. [Pack](../../../captures/FieldFinish/Pack.png) remained unchanged during the subsequent field icon inset and proof adjustment.
- `dotnet run --project Tests -c Release` and `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed. No physical iPhone test or new local WebGL build. Check small labels and the empty slot contrast on device.
