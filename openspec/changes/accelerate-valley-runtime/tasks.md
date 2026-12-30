- [x] 1. Capture baseline workloads and identify repeated costs.
- [x] 2. Characterize seeded starts and reduce redundant generation work.
- [x] 3. Characterize busy ticks and reduce repeated simulation work.
- [x] 4. Check world refresh costs and verify any retained changes in packaged players.
- [x] 5. Compare replay, timings and allocations, run repository gates and record limitations.

## Measurements on 30 December 2026

Compared with 05b0cf63, Unity 6000.3.31f1, Intel Mac. Numbers below describe local runs. They exclude network download and production load time.

### Generation

In a temporary Release harness compiled with Assets/Simulation, construct a fresh `new ValleyTerrain(ValleyDefinition.For(Valley.Meadow), journey)` for false then true. Use one warmup, eight repetitions, Stopwatch around the constructor, five alternating process pairs. Compare medians of process medians. Journey took 85.658 → 62.894 ms, challenge 54.657 → 49.018 ms. Extra river bounds cost up to 16 managed bytes in these samples. Whole-grid digests matched for elevation, water, distance, upper bank, crossings, symmetry and shore. The committed geography check covers switching between starts.

The main channel and feeder bounding boxes cut river queries from 916,930 to 349,737 per Journey survey. Applying bank and neighbour height limits first skips crag calculations where the result cannot change. A further distance shortcut was dropped after inconsistent timings.

### Simulation

Use .NET SDK 8.0.428, `DOTNET_TieredCompilation=0`, `dotnet build Tests -c Release`, then `dotnet Tests/bin/Release/net8.0/Tests.dll --crowd-profile`. Medians of five alternating pairs, 4,800 ticks per day. All sampled state hashes and outcome counters matched, including 805 fetch ticks in Building Rush. The 36 records from `--settlement-trace` matched byte for byte.

| Day | Total ms | Tick p99 µs | Managed bytes |
| --- | ---: | ---: | ---: |
| Opening | 22.5 → 23.1 | 24.4 → 25.0 | 87,416 → 75,736 |
| Crowded | 105.6 → 105.3 | 79.0 → 79.4 | 390,456 → 37,952 |
| Building Rush | 331.2 → 325.5 | 188.0 → 188.9 | 3,930,184 → 223,512 |

A captured predicate allocated even outside the tavern branch. The warmed conversation and workshop tests went from 4,368 and 2,880 bytes respectively to zero. The remaining timings do not establish faster ticks. An arithmetic shortcut for grid coordinates did not consistently improve berry growth and was dropped.

### Roads

The original mask visited up to 592,900 cells after every map revision. Building Rush has 79 painted cells. In a temporary Release comparison, a warmed full scan took 9–15 ms. A fresh packed scan produced the same mask in 0.26–0.29 ms in four of five warmed runs (one 4.62 ms outlier). Ordinary non-road revisions now skip both scans. BuildRoad publishes a validated replacement array and the renderer retains the last published reference. Future in-place editing would break this assumption. The packaged splines proof checks the full texture against RoadEdges, including bridge access and a branch.

### Rejected animation trial

[Unity's animation guidance](https://docs.unity.com/en-us/engine/6000.0/manual/animation-section/animation-mecanim/mecanim-peformanceand-optimization) prompted a trial with cached local transforms for the 22 non-root joints constant throughout idle and walking, retaining the original run and work paths. Three interleaved ProfileMac pairs yielded median resident times of 5.086, 5.115, 5.129 ms before and 5.121, 5.045, 5.143 ms with the trial. Discarded the cache because those ranges overlap.

### Packaged Mac

Build with ValleyBuild.ProfileMac and run `-decisionProfile -screen-fullscreen 0 -screen-width 1280 -screen-height 720` on Intel Iris Plus Graphics 640. Three pairs (old/new, new/old, old/new), one player at a time. Each recorded 300 frames, 299 passes, two pickups and two claims with 32 residents, 30 sites and 12 projects. Medians of run statistics follow. Setup includes scenario creation and synchronous world refresh.

| Metric | Baseline | Updated |
| --- | ---: | ---: |
| Setup ms | 1,352 | 1,258 |
| Refresh median / p95 ms | 6.114 / 16.110 | 6.151 / 11.281 |
| Other refresh p95 ms | 11.350 | 6.170 |
| Tick batch median / p95 ms | 0.618 / 1.298 | 0.605 / 1.209 |
| Frame median / p95 ms | 34.499 / 57.713 | 34.487 / 55.958 |
| Frames above 33⅓ ms | 247 | 243 |
| Managed bytes per frame median / p95 | 3,288 / 4,344 | 2,520 / 3,576 |

Lighting stamps now share the vertical distance across a row and skip irrelevant colour channels. The same 192×192 field updates at the same cadence. The refresh tail fell in all three pairs. Most frames still miss 30 fps. The frame median is essentially unchanged.

ValleyBuild.ProofMac passed splines, crowd and worker-motion on the road change. The nordic scenario passed before and after the lighting edit. Compared 33 captures at 1280×720. 31 PNGs were identical. The differing pixels in Settings and Lighting were confined to the Controls, Checkpoint and Valley Lighting headings. All scene pixels matched. Independent review found no blocking issue. Isolated the waiting regression to Assign on the mill and bakery so unrelated ticks do not affect it. Reproduced 2,880 bytes on baseline and zero after.

- [x] 6. Compare the live visibility window during camera travel, verify equivalent output and keep only a measured improvement.

### Packaged WebGL

Built ValleyBuild.ProfileWeb from 05b0cf63 and f0fa0dfc. Served each locally on loopback and ran `node Tools/profile-web.cjs --decisions` with Chrome 159.0.8154.113 and playwright-core 1.66.1, in the same three-pair order and viewport as Mac. Each recorded 299 passes, two pickups and two claims. Both development exports were 193 MiB on disk. This measures neither a compressed release nor download latency.

| Metric | Baseline | Updated |
| --- | ---: | ---: |
| Setup ms | 3,758 | 3,666 |
| Refresh median / p95 ms | 5 / 9 | 5 / 8 |
| Tick batch median / p95 ms | 6 / 14 | 6 / 13 |
| Frame median / p95 ms | 34 / 44 | 34 / 45 |
| Frames above 33⅓ ms | 162 | 159 |
| Managed bytes per frame median / p95 | 2,246 / 2,756 | 1,862 / 2,372 |

Web frame p95 varied from 37–52 ms before and 44–46 ms after. Only whole milliseconds were available. Allocations fell consistently. No general Web frame-rate improvement is established. No changes to quality settings, fixed steps, controls, asset delivery or checkpoint format.

- [x] 7. Reduce repeated terrain work during camera travel. Compare live mesh streams, frame times and memory with full generation.

### Camera travel

At 1280×720 on the same Building Rush scenario, a temporary profiling copy used the existing Measure loop with 600 fixed frames at 0.06 seconds each. Move the camera with `world.Focus(-Mathf.PingPong(n*.8f,120),0)` before each AdvanceFrame. Restart between phases. Order was original, candidate, candidate, original. Each phase crosses 20 region boundaries, two round trips. This accelerated route deliberately stresses streaming and is separate from the fixed-camera runs.

The row scan alone reduced ProfileMac median fog work from 2.419 / 2.418 to 1.527 / 1.532 ms. The two candidate crossing medians remained 171.652 / 173.585 ms, against 170.454 / 167.294 ms. The dominant cost was rebuilding the mesh. Reuse samples from the preceding window, including quarter-tile vertices along river banks. Keep recalculating normals and triangle indices for the new boundary. Rebuilding the terrain invalidates both buffers. Retained capacity is bounded by the largest two windows, independent of travel distance.

| ProfileMac median ms per crossing | Original 1 | Candidate 1 | Candidate 2 | Original 2 |
| --- | ---: | ---: | ---: | ---: |
| Terrain streaming | 132.255 | 36.599 | 36.682 | 131.439 |
| Fog | 2.408 | 1.495 | 1.526 | 2.394 |
| Whole crossing frame | 172.960 | 79.235 | 69.157 | 172.081 |
| Whole crossing frame p95 | 206.137 | 132.856 | 114.780 | 205.533 |

The comparison build ran both implementations. Verified all cells and bounds for 27 discovery windows against Known and exact mesh streams against the original generator at eight positions, including diagonals, jumps and returns. Each mesh had 43,681–104,521 vertices. The retained checks use direct Known comparisons with empty, full and patterned bitsets in ValleyTests and forced full refreshes in VerifyTerrainWindow. Only Meadow is currently defined. No Jobs, Burst or Entities dependency was needed.

- [x] 8. Isolate travel allocations and checkpoint staging, run size and recovery checks, and compare before and after costs.

The same temporary route and equivalence checks passed in ProfileWeb. Both implementations were present in the comparison player, so its retained memory cannot identify the cost of a single implementation. After collection the two candidate phases used 76.10 and 76.13 MB of managed memory.

| Chrome ms per crossing | Original 1 | Candidate 1 | Candidate 2 | Original 2 |
| --- | ---: | ---: | ---: | ---: |
| Terrain streaming median | 393 | 27 | 27 | 396 |
| Fog median | 1 | 1 | 1 | 1 |
| Whole crossing median | 457 | 107 | 109 | 468 |
| Whole crossing p95 | 550 | 316 | 318 | 557 |

### Elapsed-time runs

Ran separate unmodified ProfileMac and ProfileWeb exports at 05b0cf63 and e139e8a7. Each ran five minutes idle, one minute of travel, 20 saves and 11 starts including the initial memory sample. Used Tools/profile-report.py with only its historical 38-site checks adjusted locally to 30. Both started with 32 residents, 30 sites and 12 projects and finished travel with 33 sites. Each saw 20 crossings. Wall time determines step counts, so the workloads differ slightly. These single runs include machine load and give weaker evidence than the fixed route.

| ms, original → candidate | Mac | Chrome |
| --- | ---: | ---: |
| Idle frame median | 46.0 → 48.3 | 37 → 37 |
| Crossing median | 173 → 225 | 528 → 227 |
| Crossing p95 | 1,518 → 397 | 878 → 824 |
| Save median | 50 → 104 | 110 → 67 |
| Save p95 | 55 → 212 | 163 → 219 |

Mac managed memory from restart 0 to 10 grew 0.15 MB before and 0.14 MB after. Web grew 0.12 MB before and 0.11 MB after. The camera can still hitch and saves can still block a frame. The old and new ProfileMac captures matched exactly at village and close zoom. One channel differed by one level in one pixel on return. ProofMac passed recovery, river, splines, crowd, worker-motion, nordic and meadow at e139e8a7.

- [x] 9. Align the elapsed-time profile check with the frame fixture and verify it rejects altered input.

Ran `python3 Tools/profile-report.py <mac> <web>` and the same command with `--frames` on both revisions. Both report modes accepted each pair. The elapsed reports matched the temporary 30-site validator byte for byte. Changing the Mac opening site count from 30 to 31 in a copy of each log caused both modes to reject the input.

### Checkpoint staging

On 16f52b21 including ad675652, ran ProfileMac with `-checkpoint cost` before and after the staging change in three alternating pairs after warmup. Each fixture measured 40 switched and 40 repeated writes. The median of repeated allocation medians fell from 2,296,346 to 1,715,590 bytes. Switched fell from 3,634,368 to 2,763,234 bytes. Repeated time medians ranged from 40.4–42.5 ms before and 39.9–43.0 ms after. No consistent speedup. The shared pool can retain scratch space and a first rent can still allocate.

The control and candidate both produced 11 sites and both initially failed the historical nine-site assertion. The packaged trial now compares cold recovery to the same deterministic Developed fixture. Write, latest, backup, stress and cost passed on Mac, including corrupt data, foreign build rejection and 750 sites followed by a fresh small town. The test compares the gzip length with the UTF-8 byte count of the actual smaller JSON. It does not depend on getting a particular array from the pool.

### First overlap allocation

One more full ProfileMac pair based on 16f52b21, before and after the reserve and checkpoint changes. Both had 51,077,120 managed bytes at setup. Reserving the second mesh's vertex lists and lookup table on first overlap reduced the peak travel allocation from 17,595,977 to 8,600,260 bytes. This also reproduces the earlier 17.6 MB peak. Both completed 20 crossings. The travel median was 1,212 bytes in both. The five lists can retain spare capacity after a dense window. Non-overlapping jumps skip the reservation. Save control median allocation fell from 3,653,916 to 2,675,944 bytes. The two changes target different phases, and this single pair cannot establish a frame-rate gain.

### Integrated checks

At 3bba0ef0 including 21ad9536, both ProfileMac and ProfileWeb passed write, latest, backup, stress and cost. On Mac use `-checkpoint <phase>` in order. For Chrome serve ProfileWeb locally on port 8818 and use `node Tools/checkpoint-web.cjs`. Chrome closed between phases. The 750-site checkpoint pairs measured 51,868 bytes on Mac and 51,852 bytes on Web. The Web repeated-save median was 18 ms, with no paired Web control for that metric.

ProofMac passed recovery, river, splines, crowd, worker-motion, nordic and meadow. The elapsed profile and four frame controls passed on both platforms. Each recorded 20 crossings, 20 saves and 32 residents with 33 sites after travel. Mac idle median was 48.3 ms and crossing median / p95 / max were 70 / 133 / 139 ms. Chrome idle median was 38 ms and crossing times were 320 / 634 / 1,301 ms. Other Unity jobs ran on this laptop. Treat these runs as functional checks. The worst Chrome hitch calls for separating terrain upload, woodland and browser scheduling in a subsequent trial on a quiet device.

The 21ad9536 Release comparison matched all 36 trace records, three state digests and day outcomes across five pairs. Building Rush allocation was 3,927,312 → 214,360 bytes, time 320.7 → 320.0 ms. After integrating through 05b6025a, the same comparison at d0cf19b8 again matched every trace and digest. Building Rush allocation was 3,924,592 → 215,032 bytes. Discarded the latter timings because of concurrent builds.

Repeated the seven ProofMac scenarios and all five ProfileMac checkpoint phases at d0cf19b8. All passed. Local gates included the Release suite, locked SimulationProperties run, valleys, production and research generator checks, their Python tests, test_unity_editor.py, test_openspec.py, VillageLab/test_lab.py, the cumulative OpenSpec gate and strict validation. Rebuilt ProfileWeb at 9b0ecf4d after those merges. All five Chrome checkpoint phases passed again. The fixed 300-frame decision run had 299 passes, two pickups and two claims, 34 ms median and 45 ms p95. The subsequent inspector and phone HUD changes in main are outside that Web build. No mobile hardware, network download, release or sustained frame-rate acceptance is implied.

- [x] 10. Let the reporting frame finish before timing browser persistence and rerun cold Chrome launches against the same export.

### Browser persistence timing

Rebuilt ProfileWeb from the tree delivered by PR 526 (7512c987 and squash 3c3640e0 match). The 300-frame decision test completed with 299 passes, two pickups and two claims. During concurrent Unity jobs three of four stock restart trials failed before reading the latest or backup. With the frame yield, ran `node Tools/checkpoint-web.cjs` three times against that exact export served on loopback port 8818. All 15 fresh Chrome launches passed, including recovery and the stress-to-small write.

To reproduce the timing fault, use a temporary Playwright page init script wrapping console.log. Forward the message normally, then hold the browser thread for three seconds immediately after CHECKPOINT PASS write. Run write and latest with the same temporary Chrome profile across launches. The old runner failed latest. The updated runner passed both. The forced delay and IndexedDB tracing are absent from the shipped check. The runner still uses the original two-second grace period after the frame. It makes no promise about a tab closed mid-write.
