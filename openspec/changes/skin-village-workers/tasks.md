## Verification order

- [x] 1. Compare Marta against current geometry, lighting, hands and pose CPU in a packaged player.
- [x] 2. On success switch all eligible village workers and check visibility, work and recovery.
- [x] 3. Measure packaged Mac and Web performance and memory and record rollout decision.
- [x] 4. Remove scratch comparisons and duplicate timing hooks. Recheck the remaining gameplay journeys and profiler records.

## Single resident gate

On 27 December 2026 a temporary population proof rendered Marta twice with the same cloth, camera and lighting. Unity's baked mesh matched the CPU reference within 0.00000025 world units at every vertex across rest, walking, lifting a log and working. Grip differences were zero. Across 300 changing loaded poses, average CPU time submitting a pose in ProofMac fell from 0.589 to 0.0069 ms. This excludes Unity's later rendering and skinning work.

Reviewed all four 384×600 pairs. Transforming normals makes small shading changes near joints. Mean absolute RGB differences over the figure ranged from 1.22 to 1.56 levels out of 255 per channel. No visible displacement or broken lighting. Before retirement the comparison ran for every eligible name in the cast, including bounds at all four poses and the tilted timber grip.

## Populated comparison

Unity 6000.3.31f1, 1280×720 on Intel Iris Plus Graphics 640. Used the [existing fixed sample](../trim-village-refresh/tasks.md) with the previous ProfileMac binary and the new build in alternating order. Each run advanced 299 steps across 300 measured frames. The first pair was isolated. Another session began a local editor probe near the end of the second pair.

| Mac timing in ms (median unless marked) | Pair 1 before → after | Pair 2 before → after |
| --- | ---: | ---: |
| Residents | 24.74 → 4.78 | 28.73 → 5.15 |
| Refresh | 25.43 → 5.47 | 29.61 → 5.92 |
| Whole frame | 50.14 → 33.75 | 51.18 → 33.84 |
| Frame p95 | 59.75 → 50.17 | 68.15 → 55.34 |

Reviewed the village, close view and turned return. In pair 1 respectively 0, 5 and 4 pixels out of 921,600 changed by more than 20 levels averaged across RGB. These checks cover selected poses and camera transitions only.

## Regression checks

Run ValleyBuild.ProofMac via Tools/unity-batch.sh and use the [packaged proof instructions](../../../README.md#build-and-check) with each named `-valleyScenario`. Passed population, resident-cost, residents, worker-motion, meadow, scenarios and crowd at 1280×720. This includes log and hammer work, Marta and Erik arriving by cart, camera return, load and checkpoint recovery. Reviewed the arrival, construction, return and carrying views.

The unfiltered proof rejected a foreign save and recovered the current one. It stopped at frame 44 with “No solid wheel beside river” on both the candidate and an unchanged build from c847aac0. The waterwheel check remains in place. A temporary `worker-grip` entry ran frames 271–296 independently. The first attempt exposed an old assumption that the timber stayed level. The existing stride tilts it by design. The existing carrying check now verifies both palm positions against the log within 0.0001 units at all eight bearings. Passed at 1280×720 and 640×1136, including clearance beside cottage walls. No change to tool geometry.

## Rollout decision

Keep Unity skinning for outdoor village workers and the arriving pair. The pose solver still sets hands, loads and direction. Runa's separate clothing rig, portraits and indoor meshes keep their existing paths. No change to controls, timing or the simulation.

The longer development runs used the player code from b847d3fd (before the independent research changes from #306), Unity 6000.3.31f1 and Chrome 159.0.8154.108. Compare with [the previous profile](../trim-village-refresh/tasks.md) on the same laptop. Results are medians in milliseconds unless marked. Timers inside Refresh exclude later Unity rendering. Whole frames include scheduling and presentation.

| Building rush | Mac previous → repeat | Web previous → current |
| --- | ---: | ---: |
| Residents | 22.45 → 0.76 | 19 → 1 |
| Village refresh | 22.98 → 1.41 | 22 → 3 |
| Village frame | 49.83 → 33.64 | 38 → 37 |
| Village frame p95 | 52.26 → 59.88 | 50 → 47 |
| Travel frame | 16.91 → 16.95 | 17 → 17 |
| Crossing frame p95 | 67.42 → 83.60 | 153 → 158 |
| Save | 63.27 → 50.25 | 46 → 42 |
| Managed MiB after restart 10 | 36.10 → 26.76 | 35.45 → 26.02 |
| Unity used MiB after restart 10 | 194.28 → 208.79 | 145.07 → 165.98 |

The first Mac session overlapped other work. It measured 49.60 ms median village frames, 0.95 ms residents, 83.43 ms saves and 5,836 simulation steps. The repeat still had stalls up to 1.06 seconds and advanced 5,879 steps. Web advanced 5,999. Slow frames cap simulation time. Both platforms finished with 32 residents and 39 sites, 20 saves and 11 restarts. Long runs differ in simulation progress. The fixed Mac pairs provide better evidence of a typical frame improvement. Web frame gains were small. The managed and Unity counters measure different things and should not be added. No claim of lower total memory or better tail latency. Release players, Safari and phones remain unmeasured.

Reproduce the table inputs from [Mac repeat](mac.txt) and [Web](web.txt) with

```sh
p=openspec/changes/skin-village-workers
python3 Tools/profile-report.py "$p/mac.txt" "$p/web.txt"
```

**Next** use the Unity Profiler to separate rendering, synchronization and memory pressure on the slowest frames before changing more animation code.

## Scratch test cleanup

Removed the temporary comparison and grip entry and the earlier 132-frame resident-cost benchmark. The existing crowd journey now checks culling. Use the packaged profiler for timings. After integrating research and food changes through aa9dc637, rebuilt ProofMac and passed population, residents, worker-motion, meadow, scenarios and crowd at 1280×720. Replayed both profile records against the original report. Performance figures above predate those independent gameplay changes.
