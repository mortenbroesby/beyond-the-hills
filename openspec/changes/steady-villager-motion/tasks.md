## Verification and delivery

- [x] 1. Reproduce pacing, passing and selection problems.
- [x] 2. Adjust movement and camera, verify simulation regressions.
- [x] 3. Check both player orientations and record limits.
- [x] 4. Verify braking and turning on reversal.

## Evidence

- Decisions 02, 21, 27 and 28. Waiting at the hall failed the new takeover check before the fix. Road costs used to drop from nine to four ticks and the old pair correction displaced both villagers.
- `dotnet run --project Tests -c Release` passed 52 groups. Grass and paved deliveries each took 45 ticks after the choice. The Hard opening waits for a passing worker to clear the yard and still feeds eight on the first evening on every map.
- The player proof checks takeover from 6×, gradual framing, braking through an opposite input, bounded rotation, all eight headings with and without timber, and stationary frames. Movement smoothing is visual. Orders and work timers still use simulation ticks.
- An extra week-long diagnostic observed workers falling behind the route position near a crowded hall. The route clock can finish work before a walker visually catches up. Keep this open for crowd tuning. No physical device or WebGL verification yet.
- Unity 6000.3.31f1 `ValleyBuild.Mac` and `-valleyProof` returned `VALLEY PASS` at 390×844 and 844×390. Both logs confirm full reversal, rotating timber, four selection bearings, restore and deliberate paving. Inspected the [phone bend](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoadBendPhone.png), [flat preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GateRoad.png) and [uphill preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/UphillRoad.png). The two five-step trips read 2.7 and 3.6 seconds respectively at 1×.

## Room outside the hall · 3c.iii

- [x] 1. Trace crowded pairs in the grown valley and reproduce the cause.
- [x] 2. Improve spacing at rest and compare work, replay and passing with the baseline.
- [x] 3. Check both player layouts, Lab and stress valley, record limitations and remaining economic questions.

The last route step could leave two feet too close. The next tick locked both idle villagers in place. A larger final correction alone left a 0.17-tile gap in one case. Allow only new returns in villages over eight adults to finish settling for up to 12 ticks, searching nearby clear points and moving 0.12 tile per settling step. Existing waiting neighbours stay planted. Applying this to the smaller opening too failed the existing week-long gate jump check, so the founding group keeps its earlier behaviour.

Run `dotnet run --project Tests -c Release -- --hall-spacing`. In the ordinary day 29 opening of Meadow seed 7 over 120 measured ticks, the same .NET probe at 60262a9 and after counted 1580 → 63 awake pair observations under 0.42 tile, 360 → 10 under 0.40 and 1560 → 0 stationary idle pair observations under 0.42. Repeated observations of one pair are counted each tick. Peak idle step was 0.15 tile. One second of replay from a mid-arrival save matched. The full suite, both `--growth` routes, strict OpenSpec and cumulative guard passed. Daily growth reports matched 60262a9 apart from snapshot byte counts. Eight Hard Lab openings matched apart from state hashes, all replayed and five Lab tests passed.

Both Mac views passed growth, crowd and residents. The [day 29 crowd](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallMorning.png) still gathers at the hall. The same [Mac protocol](../grow-square-households/tasks.md#3cii--food-before-an-invitation) measured 653 → 68 close pair observations on both layouts and zero in the stress save. Summed movement changed from 37.8 to 20.5 tiles in the ordinary sample. After other tests finished, ordinary median / p95 / max frame intervals in ms were 16.66 / 17.82 / 34.72 at 390×844 and 33.31 / 33.88 / 39.04 at 1280×720. The earlier concurrent run peaked at 65.79 ms in landscape. No claim about physical phones, unrelated routes or other map sizes. Next evaluate economic benefits and labour costs of milestone studies.

## Match the fitted walk
- [x] 4. Measure the authored stride and match ordinary villager phase to travel, preserving the game clock and Runa.
- [x] 5. Check loaded and free movement, cadence bounds and matched player motion in packaged views.

The fitted boots travel about 0.208 tile backwards from sample 4 to 12 of a 32-frame walk. Advance one cycle per 0.83 tile multiplied by stature. At normal travel the previous time cap let the body move 2.34 tiles per cycle. Keep the existing reduced-motion and hero paths. Fast-forward and sudden corrections can still slide because cadence is capped at three cycles per valley second.

Ran ValleyBuild.ProofMac via Tools/unity-batch.sh. The worker-motion proof samples both ankles on Marta and Erik over 0.176 tile of straight travel at work and stroll speeds, empty-handed and carrying a plank. Worst middle-stance drift measured 0.0051 and 0.0056 tile respectively. This checks the loaded skeleton, not toe contact on turns, slopes or the start and stop blends. The same proof checks pause, zero distance and accelerated cadence.

[Compare the 24 fps plank delivery](../../../captures/VillagerStride/Delivery.gif) in the 640×480 packaged player with VALLEY_WORK_FRAMES=1. These are matched crops of frames 44–71. Both recordings ended at frame 437. The letter card partly covers the upper body. No physical phone or WebGL trial.
