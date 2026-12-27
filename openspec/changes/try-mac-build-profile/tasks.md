## Trial
- [x] 1. Establish the packaged Mac proof baseline.
- [x] 2. Create and run the profile. Compare identity, scene and recovery.
- [x] 3. Check ordinary build isolation and document the adoption decision and limits.
- [x] 4. Verify the three explicit Mac configurations with a different profile selected, including performance startup and an ordinary release build.

## Decision and evidence

Keep three explicitly selected Mac assets and the existing [packaging commands](../../../README.md#packaged-players). Unity owns the Mac target, architecture, development flag and variant symbols. The common builder owns scene preparation, output paths, shader checks and release numbering. Web still needs its template and post-build files. No trial script or CI changes.

On e50500af with Unity 6000.3.31f1, the original and profile-based ProofMac players both passed `-valleyScenario recovery` at 1280×720. Both rejected a foreign build and restored a current save. Of 83 captures, 82 matched byte for byte. The Settings views appeared equivalent on inspection.

A negative control selected Mac Proof with `-activeBuildProfile` and invoked the old target-only ordinary build. It included StartProofIfRequested and ProofStep. Explicitly passing [BuildPlayerWithProfileOptions](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/BuildPlayerWithProfileOptions.html) fixed that leak. Reproduce from the repository root with the Editor closed and U set as in the README. Repeat with each row below.

```sh
selected='Mac Proof'
method=Mac
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" \
  -activeBuildProfile "Assets/Settings/Build Profiles/$selected.asset" \
  -executeMethod "ValleyBuild.$method" -logFile "/tmp/hills-$method.log"
```

| Selected | Method | Result |
| --- | --- | --- |
| Mac Proof | Mac | Neither runner in Assembly-CSharp.dll |
| Mac Proof | ProfileMac | Only measurement code. The packaged `-refreshSample` completed 300 frames with 32 residents |
| Mac Performance | ProofMac | Only proof code. Recovery passed again |

Inspected the managed assemblies for StartProofIfRequested, ProofStep and AllocationControl. All three Info.plists identified Beyond the Hills, dk.broesby.beyondthehills, version 1.0. All executables included x86_64 and arm64. Tested on Intel only. No signing, release number override or publication.

Unity CLI 1.0.1 listed the three assets. Its create-profile command stalled with the authentication broker before the Editor launched. Stopped the attempt and derived the assets from the pinned Editor's Mac platform settings. Verified builds through the Editor API. Direct CLI builds and interactive Play mode with a selected profile remain unverified. Measurement callbacks are excluded from Editor compilation.

On d48e7279 with these changes, rebuilt via the existing OSXUniversal command. Recovery passed at 844×390 and 390×844. A standalone WebGL target build after Mac selection completed with the expected log marker, HTML, manifest, icon, both loading images, data, loader, framework and WASM files. Checked file presence and size. No browser playthrough or Web profile migration.

After integration with efdf3636, the Mac proof player passed recovery at 1280×720. The additional noninteractive `unity build --profile "Mac Proof"` attempt also waited on the CLI authentication broker with no Editor log. Stopped it after 40 seconds. Retain the proven Editor API route for unattended builds.
