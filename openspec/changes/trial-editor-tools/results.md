# Choosing Unity tools for the valley

[Issue #301](https://github.com/mortenbroesby/beyond-the-hills/issues/301) · 28 December 2026 · Unity 6000.3.31f1 · [#443](https://github.com/mortenbroesby/beyond-the-hills/pull/443) at 23df03cc, merged as cd5d5d54.

**Investigate terrain streaming first.** On the packaged Web player a typical travel frame took 17 ms. At a terrain boundary the median frame took 618 ms. The stream sample took 519 ms and fog took 1 ms. Repeat on the same map with instrumentation inside the stream sample to separate generation, mesh submission and upload. Compare identical routes before changing any rendering or simulation code.

## Controls and safe areas

Use the built-in [UI Toolkit Debugger](https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-ui-debugger.html) for panel picking. Use [Device Simulator](https://docs.unity3d.com/6000.3/Documentation/Manual/device-simulator-introduction.html) for the device geometry. Confirm the combination in a packaged browser. Selecting the simulator alongside Game View changed Device.Screen.safeArea while the runtime panel retained desktop dimensions. The game reads browser insets through [ValleyInset](../../../Assets/Plugins/WebGL/ValleyInsets.jslib).

1. Launch the isolated Editor via Tools/unity_editor.py and verify its path with Unity CLI. With Device Simulator Devices 1.0.1, select iPhone 13 Pro. Portrait gave a 1170×2532 screen with 141 top and 102 bottom pixels outside the safe area. Landscape left gave 2532×1170 with 141 on each side and 63 below.
2. Open Settings → Lighting in a valley. Match Game View to 390×844 then 844×390. Select the Valley interface runtime panel in the Debugger. Inspect each button's world bounds, ancestor clip and center pick. In both shapes all eight centers hit the intended button or its child. All bounds fit. Portrait rows measured 45–46 panel units. Landscape scales the 560-unit layout down to 390 pixels.
3. In Chrome 159 touch emulation with the ordinary Web build, apply the simulator insets divided by three using Emulation.setSafeAreaInsetsOverride. Start Electric city via Settings → Scenarios. Verify all four lighting rows start on, select Original, rotate, tap near the right edge of Ambient shadows, select All effects, resume, reopen Settings and rotate back. The canvas received the expected inset fractions. The screens remained readable and unclipped, and the taps worked without browser errors.
4. **Physical acceptance remains open.** Landscape leaves 369 usable CSS pixels vertically. A 46-unit row then occupies about 30 CSS pixels. Check thumb comfort, adjacent toggles, browser bars and rotation on real phones. The owner will test separately.

## Motion review

Use Recorder 5.1.8 on demand for repeatable motion review. In a disposable Editor replay, follow [CheckWorkerMotion](../../../Assets/Play/Proof/OpeningAndRecoveryProof.cs) with village seed 9, normal difficulty, mayor appointed and a woodcutter at (−5, 0). Drive one advance of 1/24 second per frame and suppress ordinary input. Keep the camera at (−3.85, 0.55), size 2.65. Hide the HUD for the second take. Record Game View to silent H.264 at 960×540 and 24 fps.

The 472-frame take shows Marta walking with a plank, working at the site and finishing the structure. Review cuts at 3.42 and 8.92 seconds share one continuous take. The fixed camera makes the transfer and the building stages easy to compare. Hand contact merits a closer view before changing animation. Recording includes Editor and encoder overhead. Keep recordings out of performance comparisons and release assets.

## Matched performance

Used [the packaged procedure](../measure-valley-runtime/baseline.md#reproduce) sequentially after coordinating a quiet window with world refresh. Same Mac, Intel Iris Plus Graphics 640, Chrome 159 with ANGLE Metal, 1280×720. The [Mac](mac.txt) and [Web](web.txt) captures started with 32 residents, 30 sites and 12 projects. Both finished idle and travel at 33 sites. Idle ran five minutes, travel one minute with 20 crossings. Mac processed 4,999 and 1,001 steps, Web 4,988 and 894. Equal elapsed windows covered different simulation trajectories.

Milliseconds, median / p95. The [earlier paired study](../measure-visibility-jobs/results.md) used 8958351b with the same initial counts. It reported concurrent work. The map, lighting and simulation subsequently changed. The differences cannot be attributed to lighting alone. Scopes overlap and percentiles cannot be added.

| Sample | Earlier Mac | Mac | Earlier Web | Web |
|---|---:|---:|---:|---:|
| Village frame | 35.6 / 85.3 | 33.36 / 50.07 | 44 / 136 | 40 / 67 |
| Active tick batch | 1.12 / 4.01 | 0.82 / 1.48 | 9 / 51 | 6 / 16 |
| Travel frame | 17.7 / 50.7 | 16.71 / 33.36 | 18 / 98 | 17 / 37 |
| Crossing frame | 76.7 / 218.7 | 149.96 / 217.53 | 227 / 418 | 618 / 871 |
| Stream mesh | 12.7 / 36.1 | 118.23 / 180.73 | 6 / 28 | 519 / 753 |
| Fog | 8.04 / 47 | 2.35 / 3.45 | 2 / 5 | 1 / 2 |

The older 38-site [runtime baseline](../measure-valley-runtime/baseline.md) reported median crossings of 73.8 ms on Mac and 39 ms on Web. Use the 30-site fixture adjustment from the paired study to verify today's logs. This keeps the repository validator unchanged. Removing local snapshot paths reproduced the same report.

```sh
d=openspec/changes/trial-editor-tools
sed -e 's/"32", "38", "12"/"32", "30", "12"/' -e 's/sites >= 38/sites >= 30/' Tools/profile-report.py > /tmp/valley301-report.py
python3 /tmp/valley301-report.py "$d/mac.txt" "$d/web.txt"
```

### Diagnostic tools

- **Use Profile Analyzer 1.5.0 with focused markers.** A separate development Mac capture used the same start, 96 advances of 0.05 seconds and two camera jumps at indices 52 and 72. Wrap AdvanceFrame and the existing tick and refresh sample boundaries with ProfilerMarker. Enable binary logging only around this loop. In the Editor, load the raw profile and pull the full range into Profile Analyzer. Its 97 frames included 96 advance samples. Median / maximum in ms were 3.48 / 166.78 for advance, 0.89 / 4.25 for tick and 2.25 / 166.77 for refresh. The worst refresh warrants a deeper trace. Keep the current lightweight counters for matched players. Web only has those counters in this test.
- **Use Memory Profiler 1.2.1 for targeted restart diagnostics.** Its snapshot reader opened both Mac files at restarts 0 and 10. Native objects stayed at 9,894 and GC handles at 10,253. Managed heap sections changed from 5,071 to 5,172. The capture flags omit native allocation stacks. Unity used memory after collection moved from 223.70 to 223.71 MiB on Mac and 184.27 to 184.28 MiB on Web. Web has counters only. Stable endpoints cannot rule out a leak. Keep raw snapshots private.

## Cost and removal

All trials used the installed Unity toolchain and existing access. No purchase or additional seat was needed. Versions above came from that Editor's bundled packages. Check their licenses before redistribution. The disposable manifest added four direct packages and eleven new lock entries including Timeline, OpenImageIO, Burst and Collections. The Editor took about two minutes from launch through CLI verification with a warm project Library. Cold import and incremental release size were not isolated.

Before instrumentation and optional packages, regular files in the Web export totaled 149,247,995 bytes. Performance exports totaled 183,010,404 Web and 585,748,203 Mac. These are disk sizes. Keep the packages optional. Close the Editor and remove the temporary harness, profile markers, package changes and generated project data after review. No runtime source, packages or generated assets accompany this report.
