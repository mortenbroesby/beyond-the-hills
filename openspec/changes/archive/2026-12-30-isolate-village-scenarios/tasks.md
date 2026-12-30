## 1. Separate development fixtures

- [x] 1.1 Assert an ordinary Settings page and move temporary openings into proof. Inspect layout and return paths at all three sizes.
- [x] 1.2 Exclude test settlement constructors and launchers from normal builds. Measure the package and run the headless and packaged developer checks.
- [x] 1.3 Update decision 09, player guidance and developer commands. Record evidence and limitations.

## Evidence

Matched Unity 6000.3.31f1 ValleyBuild.Mac builds from da6967ba with and without this change. Assembly-CSharp.dll went from 1,085,952 to 1,081,856 bytes and Hills.Simulation.dll from 438,272 to 425,984. The scenario methods and LoadCrowd disappeared from normal managed assemblies. RiverMeadow remained. resources.assets.resS stayed at 345,971,152 bytes. Textures remained 333.6 MB, 94.8% of user assets. Removing the picker saves 16 KiB of code and no art. Both builds report 454.0 MB.

Release Tests --scenarios passed and --crowd-profile matched all three prior state digests. Build ValleyBuild.ProofMac with -activeBuildProfile "Assets/Settings/Build Profiles/Mac Proof.asset" so Editor and player agree on the proof audio counters. Run -valleyScenario scenarios at 390×844, 844×390 and 1280×720. All passed. Settings.png shows the switches and footer inside one frame with no vacant row, Back returns to title and each of the four developer settlements preserves the ordinary checkpoint after retry and exit. BuildingrushRuna.png shows the joystick on the lower-left control row on phone. The separate crowd proof passed at 1280×720. No joystick changes or physical device test. Browser Settings coordinates follow the new heights. The Web export subsequently passed Tools/settings-web.cjs on desktop and phone in the [demand-loading checks](../2026-12-30-load-workshop-assets-on-demand/tasks.md).
