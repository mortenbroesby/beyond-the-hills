- [x] 1. Capture the existing animation cost at two zoom levels and re-entry.
- [x] 2. Optimize resident mesh work without changing visible movement.
- [x] 3. Check matched frames, player scenarios and record timings.

## Verification

Built with ValleyBuild.Mac on Unity 6000.3.31f1. Ran three alternating pairs of `-valleyScenario resident-cost` at 1280×720 on the 32-resident fixture. The baseline uses 13eea3d with the same timing and camera script. Each pass advances 0.05 seconds per frame, warms up five frames and measures 60 per zoom. Times in milliseconds are the median CPU duration of Animate per run.

| Zoom | Before | After |
| --- | --- | --- |
| 12, village | 5.249, 4.527, 4.716 | 5.331, 4.431, 4.529 |
| 2, near the hall | 4.336, 3.568, 4.795 | 0.158, 0.194, 0.180 |

Wide-view results overlap. The first wide pass requested 33 poses per frame. Near the hall just one or two figures need a pose request in the first run. Savings depend on framing. Village.png, Close.png and Return.png were byte-identical across all six passes. Return captures the first frame after a quarter turn and zoom out.

The separate Mac `-valleyScenario crowd` save and recovery check also passed. These timings exclude GPU cost and other frame work. How much does this help frame time in a busy phone browser? WebGL and physical phones remain unmeasured.
