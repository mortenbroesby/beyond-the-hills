- [x] 1. Reproduce opening delays and check longer runs across all difficulties.
- [x] 2. Make delegated expansion reliable and preserve the manual handoff and save behaviour.
- [x] 3. Check simulation, combined player proof and council timing. Update player guidance.

## Evidence

- At `9e54608`, an unattended Normal or Hard resident waited 35 seconds for a hall order and 70 seconds for the next order. The village did eventually grow. Taking over temporarily reset the countdown. The new handoff regression failed on the original code.
- A delegated camp now orders its hall on the first daytime tick. The Relaxed workshop clock runs during construction. Resuming the same steward preserves elapsed time. Manual starts, the first supper rules and existing targets for housing and workshops are unchanged.
- `dotnet run --project Tests -c Release` passed 37 groups. The permanent checks cover nine map and difficulty pairs, manual control, switching back after restore, appointment and council resume.
- Separate simulation sweep with no input, 22 seeds per map and difficulty (0–19, 1939273318 and 2147483647). All 198 had two completed buildings by 60 seconds. At 960 seconds all had 11 complete buildings, eight beds, eight people and eight served at the last supper. Hard starts without provisions and all 66 unattended Hard villages missed the first supper.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, then `-valleyProof` at 1280 × 720 and 390 × 844. Both logged `VALLEY PASS 23.9`. Cases 373–379 verify manual camp, delegated construction during fishing and workshop expansion. Case 410 uses the current lesson API after the chest and tutorial merges. See the PR for browser evidence. Physical phones remain untested.
