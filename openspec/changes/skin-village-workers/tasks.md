## Verification order

- [x] 1. Compare Marta against current geometry, lighting, hands and pose CPU in a packaged player.
- [x] 2. On success switch all eligible village workers and check visibility, work and recovery.
- [ ] 3. Measure packaged Mac and Web performance and memory and record rollout decision.

## Single resident gate

On 27 December 2026 a temporary population proof rendered Marta twice with the same cloth, camera and lighting. Unity's baked mesh matched the CPU reference within 0.00000025 world units at every vertex across rest, walking, lifting a log and working. Grip differences were zero. Across 300 changing loaded poses, average CPU time submitting a pose in ProofMac fell from 0.589 to 0.0069 ms. This excludes Unity's later rendering and skinning work.

Reviewed all four 384×600 pairs. Transforming normals makes small shading changes near joints. Mean absolute RGB differences over the figure ranged from 1.22 to 1.56 levels out of 255 per channel. No visible displacement or broken lighting. The permanent population proof checks both paths for every eligible name in the cast, including bounds at all four poses.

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

The unfiltered proof rejected a foreign save and recovered the current one. It stopped at frame 44 with “No solid wheel beside river” on both the candidate and an unchanged build from c847aac0. The waterwheel check remains in place. To reach the affected later checks independently, run `-valleyScenario worker-grip` (frames 271–296). The first attempt exposed an old assumption that the timber stayed level. The existing stride tilts it by design. The focused check now verifies both palm positions against the log within 0.0001 units at all eight bearings. Passed at 1280×720 and 640×1136, including clearance beside cottage walls. No change to tool geometry.

- [ ] 4. Remove scratch comparisons and duplicate timing hooks. Recheck the remaining gameplay journeys and profiler records.
