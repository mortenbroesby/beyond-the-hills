- [x] 1. Capture the unmodified packaged baseline and inspect hot paths.
- [x] 2. Verify rolling terrain against direct sampling and keep rendering unchanged.
- [x] 3. Reuse the validated checkpoint and prove independence, fallback and build rejection.
- [x] 4. Reduce recurring HUD work and verify dynamic labels and controls.
- [x] 5. Compare packaged profiles, check ordinary player and Web, document limits and validate cumulative coverage.

## Results

Use the [profiling workload and commands](../measure-valley-runtime/baseline.md) with Unity 6000.3.31f1. Compare Mac at `1b5e64d` with `e64e948` and a repeat of that same candidate binary. Web ran the same candidate code at `e125d2d` in Chrome 159.0.8154.108. All runs used the same Intel Iris Plus 640 laptop, 1280×720, Meadow seed 7, eight residents, five idle minutes, a minute of travel, 20 crossings, 20 saves and ten restarts. Each began with five sites, reached nine after idle and ten after travel. `python3 Tools/profile-report.py mac.log web.log` accepted all three pairings. Web has no matched pre-change timing in this experiment.

Times in ms, median / p95 / maximum.

| Work | Mac before | Mac first | Mac repeat | Web candidate |
| --- | ---: | ---: | ---: | ---: |
| Mesh update | 59.5 / 133.3 / 153.0 | 16.9 / 65.5 / 135.3 | 9.6 / 44.3 / 132.6 | 7 / 39 / 45 |
| Discovery on crossings | 30.2 / 92.4 / 101.1 | 86.0 / 162.2 / 201.2 | 25.8 / 70.4 / 135.7 | 3 / 34 / 48 |
| Whole crossing | 107.1 / 248.3 / 250.3 | 140.3 / 229.9 / 361.2 | 57.2 / 166.3 / 384.2 | 29 / 91 / 109 |
| All travel frames | 17.2 / 33.4 / 262.6 | 18.3 / 50.4 / 361.2 | 17.5 / 31.7 / 384.2 | 17 / 26 / 179 |
| Save | 54.4 / 80.7 / 119.7 | 105.7 / 203.8 / 220.6 | 31.3 / 50.4 / 75.0 | 29 / 40 / 86 |

A straight crossing now evaluates 5,016 of 43,681 samples. The mesh median fell on both runs. Whole-frame and save timing varied with competing Unity jobs. Two other players ran during the first candidate travel. Another player overlapped part of the repeat. Worst crossing frames were slower in both captures. Do not promise uniform speedups. Next isolate discovery sweeps and woodland work on quiet hardware before changing rendering.

Both Mac runs reduced median managed bytes per HUD frame from 2,300 to 1,412 (39%) and per save control frame from 2,412,832 to 1,730,766 (28%). The frozen control stayed at 368 bytes. Unity's IMGUI string overload prepares padded text on every draw. Reusing GUIContent by position and setting the current text avoids doing that for unchanged labels. The bounded cache holds 32 entries. After ten restarts, Unity allocated bytes changed by +6,400 before, +6,520 first, +6,216 repeat and −1,032 on Web. These are whole-frame and heap observations on development builds.

## Verification

- `ValleyCapacity.Run` exercised fresh and travelled checkpoints across all four maps. The packaged proof checked detached workers, rejection of a foreign build and invalid replacement, fallback to the other slot and same-build recovery.
- `ValleyBuild.Mac` and `-valleyProof` passed at 1280×720 and 390×844. On Meadow, ten moves checked 436,810 vertex positions, colors and both UV pairs against full evaluation. Review also checked row bounds and direction across 289 overlapping shifts. Triangle order, normal recalculation and visibility logic are unchanged.
- Inspected Arrival, MillBearing0–3, portrait Arrival and FieldLoad. Checked day, phase, layout and slot count changes plus harvest and turn controls. Portrait was a Mac window. No physical phone or production deployment test.
- The measurements predate the trading, room, music and hero integrations. Keep those comparisons pinned to the tested revisions.
- Integrated through `dbbe4ca`. At `37b02ab`, repeated the ordinary Mac proofs at both sizes, including lantern, trade, hero, audio and recovery. Both passed. The combined four-map capacity run also passed. Independent review found no blockers. No new Web run after integration.
- `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main` passed.
