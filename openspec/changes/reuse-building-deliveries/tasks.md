- [x] 1. Reproduce replacement on delivery and count replacements and grove scans.
- [x] 2. Update material views locally while retaining structural and site invalidation.
- [x] 3. Check stock and stage transitions, compare matched packaged runs and verify Release and OpenSpec.

## Reproduction and limits

[Validated scope](https://github.com/mortenbroesby/beyond-the-hills/commit/5b58962a) preceded the implementation. Use the existing [performance player procedure](../streamline-village-simulation/pickups.md#reproduce) with `-deliveryProfile` on Mac and `node Tools/profile-web.cjs --deliveries` on Chrome. Use a single 1280 × 720 player at a time. The opt-in profile forces the old rebuild and scan triggers in the first window only. Both windows use the new stock renderer. This isolates invalidation, with a possible first-window warmup bias. Counts cover root replacements and grove scans called at the end of Buildings, excluding other road and crossing work.

Each fresh Building Rush window advances 300 frames at 0.06 seconds, 32 residents, 30 sites and 12 projects. Check 299 steps and passes, two pickups and two claims, `PROFILE stock reproduced`, `PROFILE stock checks passed` and `PROFILE done`. The control reproduces a root replacement and grove scan on one board. The candidate checks the same root and scan count through adding boards, adding stones and removing stock, then checks assembly, board consumption and completion. No simulation or UI changes.

Two preliminary Mac runs with other builds or tests active had building p95 of 54.09 → 0.35 and 36.19 → 0.60 ms. Overall frame p95 varied in opposite directions, 201.89 → 240.62 and 132.44 → 83.73 ms. Keep these shared-host results separate.

## Results

The [Mac](mac.txt) and [Chrome WebGL](web.txt) players each reproduced the original behaviour and passed the stock checks. Mac was built against 5c7b2e3b and Web against d00ff2f1 with the same presentation changes. These measurements preceded #500. Both used Unity 6000.3.31f1 on Intel Iris Plus Graphics 640. Other Unity jobs cleared before these player runs. The Mac repeat also waited for the other session's tests and captures to finish.

| 300 frames per window | Mac control → incremental | Web control → incremental |
|---|---:|---:|
| Building replacements | 21 → 11 | 21 → 11 |
| Building-triggered grove scans | 21 → 2 | 21 → 2 |
| Building p95 ms | 26.167 → 0.333 | 137 → 1 |
| Worst building ms | 91.397 → 27.696 | 253 → 119 |
| Frame median ms | 40.650 → 35.214 | 57 → 56 |
| Frame p95 ms | 105.806 → 77.161 | 184 → 145 |
| Frames over 1/30 second | 239 → 236 | 272 → 262 |
| GC median bytes | 2,954 → 2,954 | 2,066 → 2,066 |
| GC p95 bytes | 3,778 → 3,706 | 2,642 → 2,564 |

A separate headless trace of stage, planks, stones and brush count after every advance found ten loads and eleven stage changes including two completions. A load now changes only stack pieces. A stage rebuild keeps woodland when the same unfinished site retains position, appearance and yard. Completion, site replacement, clearance, road changes and other structural invalidation retain their existing checks. No change to simulation steps, crew, hammering or the material positions.

The counts show less work, and the 95th percentile moves below the remaining infrequent scans. The worst Web building frame still cost 119 ms. Investigate completion-time grove queries next. The majority of frames still exceed the budget. No physical phone test or assertion of a general frame-rate gain.
