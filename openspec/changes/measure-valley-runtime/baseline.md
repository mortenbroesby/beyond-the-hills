# Measuring a busy valley

Run both development players sequentially on an otherwise quiet Mac with a visible desktop. The profile builds start automatically, bypass normal input and autosaves, and write only the `profile.` checkpoint keys. Avoid clicking in the game or backgrounding Chrome during the run. Keep the two outputs out of the publisher. Neither profile is a release build.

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
