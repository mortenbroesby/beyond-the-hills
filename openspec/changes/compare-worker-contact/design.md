## Approach

Reuse the worker-motion journey. Mark the same job, actor, tick, render fraction, camera and load for each take. Capture the original before tuning. Identify the first visible separation or penetration on approach, pickup, turn, travel, delivery and a cancelled trip. Use visible palm and finger surfaces against independently transformed cargo faces, boot displacement during stance and working-end distance at impact. Retain frames around each extreme. Check gaze and wrist twist in motion.

ResidentRig supplies targets. Fitted world matrices feed ResidentSkin.MoveBones or CPU skinning. Compare one correction before skinning against one Animator graph with a compatible parent chain and bind pose. Verify hierarchy, axes and final writer first. Disable competing corrections for the same joint. If the graph cannot drive the rendered hierarchy directly, measure the adapter separately and report unsupported paths. Runa's sampled vertices require a separate regression check.

Solve each arm from load-local palm offsets and elbow hints, clamping unreachable targets without stretching. Test limited head aim independently. Ease weights at contact and clear stale targets on release, interruption and actor reuse. Check feet before introducing any leg solver. Freeze the pose on pause.

## Decision

Compare setup, inactive and moving costs, allocations, frame time including p95, cold import and build size on matched Mac and Web runs for one worker and a busy village. Record machine, revision, scenario, samples and repeats. Discard effects visible only in close-up or that change work outcomes. Keep baseline if quality or cost is inconclusive. Require owner review before rollout. Keep People UI and the parallel ECS experiment independent.

## Evaluate motion before choosing a solver

The current 24 fps proof switches from reaching for a hammer to full plank support at frames 14–15 and from carrying to hammer at 79–80. A smaller palm gap cannot fix abrupt staging. Compare whole actions with and without contact correction on the same timeline. Review the silhouette at gameplay scale and joints close up. Keep site stages and transfers authoritative. Anticipate contact with empty hands and follow through after release. Never invent a second load.

For building, inspect the approach, planting both boots, bracing the workpiece, driving through the peg, rebound, rest and switching tools. Hammer and saw currently share an 18-tick period. The saw applies the same strike input to arm travel and forward torso pitch. Compare a level push and return with the body leading the working stroke, against a hammer arc with delayed wrist acceleration. Look for outstretched frozen elbows, stiff knees and a free hand crossing the blade. Keep the hammer face on the peg and blade on its guide. Check the same gestures from behind. No camera-specific corrections.

Review the remaining action families for the same problems. Compare Runa and workers where actions overlap. Retain motions that work. Record replace, correct or retain per family with a concrete reason and capture. Extend coverage before changing any additional family.

## Reproducing the two-arm comparison

Use an isolated, disposable copy of Assets, Packages and ProjectSettings from the same commit, with its own Library and Builds. Copy [AnimationRiggingTake.cs](../../../Tools/WorkerMotion/AnimationRiggingTake.cs) into the copy's Assets/Play/Proof. In that copy only, add `com.unity.animation.rigging` 1.4.1 to manifest dependencies. This is the [released package for Unity 6000.3](https://docs.unity3d.com/6000.3/Documentation/Manual/com.unity.animation.rigging.html). Build ValleyBuild.ProofMac in the copy and run worker-contact as in [tasks](tasks.md). Use one fresh player process and output directory per take.

- Enable body, hands and gaze as in study 1. Leave VALLEY_WORK_REACH and VALLEY_WORK_GRAPH unset for the extending solver.
- Add VALLEY_WORK_GRAPH=1 alone for the original targets with package IK. Require ARM log rows to prove the package really ran. The regular project omits the optional partial method implementation and cannot provide this evidence.
- Add VALLEY_WORK_REACH=1 for revised targets, bounded shoulder motion and fixed arm lengths. Run twice with VALLEY_WORK_GRAPH set to 0 and 1. Only one solver writes the two arms. The parented proxy chain uses the fitted bind lengths. The worker's original sibling transforms receive the result, including residual wrist offset on the fingers. The graph lives under that renderer and uses manual evaluation. The original turn, load model, tool path and mesh skinning stay outside the graph.
- Use VALLEY_WORK_ERIK=1 to substitute the taller fitted mesh for face zero without changing the simulation actor, timer phase or assignment. Logs still name Marta. Use VALLEY_WORK_BEARING from 0 to 3 to fix the camera. Omit VALLEY_WORK_FRAMES for sparse images. VALLEY_WORK_CLOSE=1 keeps close framing with sparse output.
- ARM rows report sample, carry flag, maximum wrist miss, maximum unreachable distance, setup ticks, cumulative graph ticks, cumulative transfer ticks and stopwatch frequency. POSE rows record frame, actor, tool, tool-to-workpiece distance, right grip error, gaze angle in degrees, left and right segment scales and ankle XZ positions once the trestle is set. The saw measure is transverse distance to the blade line. VerifyStrike separately checks the board stays within blade length. Neither a low grip error nor a low ankle displacement establishes convincing motion. Check the actual frames.

The diagnostic player includes logging, mesh baking and captures. Do not compare frame times from these runs. Package import and application size measurements need the same package-free build and cache state as controls.

## Timing controls

Use the Mac and Web Performance profiles in disposable copies with WORKER_PROFILE defined and the timing source copied from Tools. Use the existing profile reporter and Building Rush scene. Compare variants within one package-enabled player in rotating order, with fresh scenes. Replay the woodcutter job and a fixed-step rush and count actual evaluations. Measure one and many simultaneous fitted carriers separately to expose setup and worst-case costs. Switch the same models to ordinary walking for an inactive comparison. Identify these as controlled poses, separate from actual jobs. Omit graph diagnostics and screen capture. Missing allocation counters are unknown. Compare build footprint with a copy omitting the package. Preserve the shipping manifest.
