# Measuring a busy valley

Run both development players sequentially on an otherwise quiet Mac with a visible desktop. The profile builds start automatically, bypass normal input and autosaves, and write only the `profile.` checkpoint keys. Avoid clicking in the game or backgrounding Chrome during the run. Keep the two outputs out of the publisher. Neither profile is a release build.

## Findings on 20 December 2026

**Start with terrain crossings.** A typical travel frame took about 17 ms on either platform. The median crossing took 74 ms on Mac and 39 ms on Web. Only 20 frames out of more than 3,000 per player crossed a boundary, so even the overall travel p95 misses the problem.

Paired capture at `439b1a2` on game base `5c411b8`, Unity 6000.3.31f1, macOS 13.7.8, i5-7360U, 8 GB RAM, Iris Plus 640, 1280×720. Chrome 159.0.8154.108 used ANGLE Metal. Both players began with eight residents and five sites, reached nine sites after idle and ten after travel. Mac processed 6,000 then 1,200 fixed steps. Web processed 5,996 then 1,200. The game caps catch-up after slow frames. Neither player ran an input script during the timed phases.

These are development builds on a shared laptop. Other Unity jobs overlapped both idle windows and some Web travel. Treat spikes and differences between platforms cautiously. In the earlier, quieter pair at `adf1118` before the timber and rooms changes, median crossings were 74 ms Mac and 35 ms Web. Web idle p95 was 27 ms in that run. Recheck on quiet hardware before setting budgets. The combined game with discoveries, the new opening and room grid was integrated afterward. It has separate ordinary player verification, no timings in this table.

### Timing in milliseconds

Each cell gives the sample count, then median / p95 / maximum. The Web timer returned whole milliseconds. A zero median means below timer resolution.

| Sample | Mac | Web |
| --- | ---: | ---: |
| Idle frame | 11,101 · 25.402 / 34.253 / 106.442 | 11,038 · 19 / 70 / 328 |
| Idle active tick batch | 5,989 · 0.049 / 0.116 / 3.652 | 5,226 · 0 / 1 / 97 |
| Idle world refresh | 11,101 · 2.831 / 5.555 / 75.01 | 11,038 · 3 / 14 / 244 |
| Travel frame | 3,100 · 16.808 / 31.806 / 83.701 | 3,453 · 17 / 21 / 138 |
| Travel active tick batch | 1,181 · 0.057 / 0.123 / 0.611 | 1,190 · 0 / 1 / 14 |
| Travel world refresh | 3,100 · 2.188 / 3.914 / 76.682 | 3,453 · 2 / 5 / 76 |
| Mesh rebuild | 20 · 41.233 / 46.191 / 46.723 | 20 · 20 / 32 / 46 |
| Crossing discovery | 20 · 18.293 / 26.992 / 30.37 | 20 · 3 / 23 / 28 |
| Crossing frame | 20 · 73.776 / 83.609 / 83.701 | 20 · 39 / 86 / 134 |
| Save | 20 · 35.587 / 51.764 / 72.974 | 20 · 29 / 40 / 70 |

### Allocation and retention

Each cell below gives median / p95 / maximum managed bytes per frame.

| Sample | Mac | Web |
| --- | ---: | ---: |
| Idle | 2,136 / 2,866 / 2,104,018 | 1,576 / 2,056 / 2,099,834 |
| Travel | 2,136 / 2,886 / 593,880 | 1,576 / 2,242 / 592,436 |

On Mac, frozen frames with HUD suppressed allocated 368 bytes throughout. Enabling HUD drawing raised all 180 samples to 2,136 bytes. Advancing without drawing the HUD had a median and p95 of 368 bytes and a maximum of 1,928. The 20 separate save controls on the reset settlement allocated 2,397,464 / 2,397,560 / 2,402,024 bytes. These comparisons locate activity without identifying individual allocating methods.

| After collection | Reference → tenth restart (MiB) | Byte change |
| --- | ---: | ---: |
| Mac managed | 17.855 → 17.867 | +12,288 |
| Mac Unity allocated | 74.346 → 74.352 | +6,136 |
| Mac Unity reserved | 213.320 → 214.320 | +1,048,576 |
| Web managed | 17.465 → 17.484 | +20,480 |
| Web Unity allocated | 24.261 → 24.260 | -520 |
| Web Unity reserved | 32.117 → 32.112 | -4,948 |

The Mac reservation increase occurred on the first restart and stayed flat. No evidence of large accumulating retention in this ten-restart workload. This does not exclude smaller leaks. Both native object snapshots succeeded. Inspect them locally with Unity Memory Profiler if object-level attribution becomes necessary. No object-by-object diff, physical phone, GPU timing or production performance claims.

### Priorities

1. **Terrain crossing stalls** (high benefit, medium complexity, visual risk). [StreamLandscape and Discovery](../../../Assets/World/Landscape.cs) rebuild a 209×209 vertex grid and refresh visibility and woodland. First compare reuse of overlapping height and habitat samples against the same 20 crossings. Verify normals, seams, fog, vegetation and all four camera bearings before adoption. Keep the owner review gate for rendering changes.
2. **Save latency and temporary allocations** (high benefit, medium complexity, recovery risk). Time the writes and repeated reads in [ValleySave](../../../Assets/Play/ValleySave.cs) individually. Trial reusing an already validated read only if alternating-slot fallback, foreign-build rejection and independent live state still pass.
3. **Recurring HUD allocations** (moderate benefit, low complexity, stale text risk). Sample call stacks during [HUD repaint](../../../Assets/Play/Interface.cs) before caching labels. Repeat frozen and active controls and check notices and counts after a change.

Keep simulation scheduling as it is for now. Active tick p95 was below 0.2 ms on Mac and 1 ms on Web. Revisit at a larger population or if repeatable long ticks appear on a quiet machine.

## Reproduce

From the repository root set `U` as in [Build and check](../../../README.md#build-and-check). Install Mac and Web support, Google Chrome, Node 22 and Python 3. Use a fresh directory for logs. Keep raw logs and snapshots local as they can include paths and process memory.

```bash
set -e
D=$(mktemp -d)
echo "$D"
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod ValleyBuild.ProfileMac -logFile "$D/mac-build.log"
Tools/unity-batch.sh "Builds/ProfileMac/Valley.app/Contents/MacOS/Beyond the Hills" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$D/mac.log"
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod ValleyBuild.ProfileWeb -logFile "$D/web-build.log"
npm install --prefix "$D" playwright-core@1.66.1
(
  python3 -m http.server 8800 --bind 127.0.0.1 --directory Builds/ProfileWeb >"$D/http.log" 2>&1 &
  server=$!
  trap 'kill "$server"' EXIT
  sleep 1
  kill -0 "$server"
  NODE_PATH="$D/node_modules" node Tools/profile-web.cjs > "$D/web.log"
)
python3 Tools/profile-report.py "$D/mac.log" "$D/web.log"
```

## Interpretation

- Seed 7, Meadow, Normal, zoom 6. Advance 160 simulation seconds before measuring. After warmup, let the steward work at normal speed for 300 wall seconds with the camera still. Then pan west and back twice over 60 seconds at eight cells per second. The camera moves through fog without discovering extra ground. This measures streaming, not pathfinding.
- Each frame spans two consecutive coroutine resumes, including rendering and pacing. The simulation column times only calls to `Town.Tick` with at least one 50 ms step. Slow frames can batch several steps, with the game's usual 250 ms cap. Refresh includes the landscape rebuild. A crossing frame includes the whole frame in which that rebuild ran. The stream timer covers mesh work up to discovery invalidation. The separate discovery timer covers visibility sweeps, woodland and texture work on those same crossings. Never add nested times or subtract unrelated percentiles.
- The timer uses Unity real time. Samples are buffered and sorted outside the interval. Report the lower median, nearest-rank p95 and maximum. Zero at timer resolution is distinct from an unavailable counter. Unity Profiler's GC Allocated In Frame recorder measures whole-frame allocation, including instrumentation. The four large buffer arrays stay live throughout measurement (about 2.75 MiB). No input polling or normal autosave runs during these windows.
- Measure 20 consecutive explicit saves of the same end state, one per frame. Include alternating-slot validation, serialization, PlayerPrefs.Save and readback. Browser storage may finish asynchronously.
- Recreate the seeded world once for the reference and ten more times through StartValley. Wait 30 frames for destruction and run a managed collection before sampling. The managed heap in use and total Unity allocated and reserved bytes are different, overlapping views. They exclude parts of process and GPU memory. The pre-run sample (-1) predates checkpoint creation and is excluded from deltas. Native Memory Profiler snapshots at 0 and 10 include managed and native objects. Find the paths in the Mac log. Snapshot capture can itself perturb the following samples. A repeat run replaces the two local snapshots.
- After the Mac memory samples, use the same scene for four extra controls. Wait 30 frames before each sample group. Record 180 frozen frames with the HUD hidden, 180 frozen frames with the HUD drawn, 20 save frames without the HUD, and 180 frames advancing the settlement without the HUD. Rendering, atmosphere and Unity overhead still run. Compare whole-frame bytes. Mono returned zero for thread allocation queries even for serialization, so the benchmark uses Unity counters and treats all-zero series as inconclusive.
- The [profile source](../../../Assets/Play/ValleyProfile.cs) implements optional C# partial methods. Clock reads and counter state live there. Ordinary builds omit the calls. The simulation has no dependency on the profiler. The regular world now creates its MaterialPropertyBlock in Init because the development player rejected construction in a field initializer.
