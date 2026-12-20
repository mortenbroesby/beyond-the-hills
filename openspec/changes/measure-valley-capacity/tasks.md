## First baseline

- [x] 1.1 Link the phased engineering roadmap to the existing roadmap.
- [x] 1.2 Measure two fresh and two travelled slots per map with isolated Editor preferences and real recovery checks.
- [x] 1.3 Record warmed route costs, time and allocation counter availability for short and distant trips.
- [x] 1.4 Run the batch proof, review results and check cumulative coverage and strict validation.

## Follow-up evidence

- [ ] 1.5 Capture managed bytes per route with the Unity Profiler on a supported target. The Editor counter failed calibration.

- [x] 2.1 Verify two developed checkpoints in Web after a browser restart and test failed writes in isolation. See [packaged restart evidence](../protect-valley-checkpoints/tasks.md).
- [x] 2.2 Profile native and Web tick time, camera movement, save pauses and repeated restarts before selecting changes. See [paired baseline](../measure-valley-runtime/baseline.md).

## Reproduce from the repository root

Use a separate checkout with Unity 6000.3.31f1. Set UNITY to the Editor executable.

```sh
mkdir -p Logs
Tools/unity-batch.sh "$UNITY" -batchmode -nographics -quit -projectPath "$PWD" \
  -executeMethod ValleyCapacity.Run -logFile "$PWD/Logs/capacity.log"
grep '^CAPACITY' Logs/capacity.log
```

Require exit zero and `CAPACITY PASS`. Times and managed bytes are totals across the reported repetitions. The timer excludes warmup, walking and storage. The two saves at each stage differ by one second of synthetic checkpoint age to identify the fallback.

## 20 December 2026 · Unity 6000.3.31f1, Intel Mac Editor

Both batch runs exited zero with CAPACITY PASS. Same-build latest and backup reads, foreign-build rejection and recovery after corruption passed on all maps. Pair sizes matched across runs. Easy, seed 0, eight residents. Paved one edge after walking from the starting area to (-116,83).

| Valley | Fresh pair bytes | Travelled pair bytes | Short cost / 100 queries ms | Distant cost / 5 queries ms |
| --- | ---: | ---: | ---: | ---: |
| Meadow | 334650 | 337850 | 1.35 / 1.964 | 75.1 / 1855.216 |
| Pine | 334652 | 337970 | 1.35 / 1.793 | 80.5 / 1916.195 |
| Crown | 334650 | 338064 | 1.35 / 1.970 | 76.1 / 1498.858 |

The table uses the second run. From (0,1), short trips end at (3,1) and distant trips at (-116,83). Cost is simulated seconds. The first run took 3081–3222 ms per distant batch under concurrent Editor load. Recheck distant queries in players before comparing queues. The initial counter returned zero throughout. The second run detected that it missed a known 4096-byte array and reported unavailable. Allocation evidence remains open.

At the time of this baseline these were two JSON strings in Editor preferences. Actual browser capacity, heavily built settlements and player frame times were unverified. See follow-up evidence above.

Checks against origin/main (1b265cb) include `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`.
