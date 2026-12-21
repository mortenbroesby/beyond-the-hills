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
- Unity 6000.3.31f1 `ValleyBuild.Mac` and `-valleyProof` returned `VALLEY PASS` at 390×844 and 844×390. Both logs confirm full reversal, rotating timber, four selection bearings, restore and deliberate paving. Inspected the [phone bend](../../../captures/RoadBendPhone.png), [flat preview](../../../captures/GateRoad.png) and [uphill preview](../../../captures/UphillRoad.png). The two five-step trips read 2.7 and 3.6 seconds respectively at 1×.

## Room outside the hall · 3c.iii

- [ ] 1. Trace crowded pairs in the grown valley and reproduce the cause.
- [ ] 2. Improve spacing at rest and compare work, replay and passing with the baseline.
- [ ] 3. Check both player layouts, Lab and stress valley, record limitations and remaining economic questions.
