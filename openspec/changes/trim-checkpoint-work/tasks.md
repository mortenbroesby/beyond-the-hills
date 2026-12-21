- [x] 1. Characterize repeated and switched writes and challenge a replaced head before changing storage.
- [x] 2. Reuse only the last exact publication and verify independent snapshots and recovery.
- [x] 3. Compare packaged Mac and Chrome, rerun restart and ordinary player checks, and record limits.

## Save trial

At `57415f5` on `00495c5`, run the [previous recovery workflow](../protect-valley-checkpoints/tasks.md#reproduction) with Unity 6000.3.31f1. Include `cost` after `stress` in the Mac phase loop. The Chrome script now includes it automatically. Require five CHECKPOINT PASS lines per platform. PROFILE metric rows give count, lower median, nearest-rank p95 and maximum in microseconds or bytes for .gc.

The new phase calls the same ValleySave.Write as the game on the nine-site fixture. It changes elapsed time every save and uses two isolated prefixes. Each pair switches prefix for a full previous-slot check, then repeats the prefix. Discard four warmup pairs and record 40 pairs. The fixed order can introduce bias. A Mac control before changing storage had nearly identical medians for the two positions. The pre-change trial used the recovery prefix for its untimed damage check. The final trial isolates that check under cost-a.

| Player and path | Median ms | p95 ms | Max ms | Median frame allocation in bytes |
| --- | ---: | ---: | ---: | ---: |
| Mac before, switched | 36.071 | 38.579 | 40.225 | 2,395,558 |
| Mac before, repeated | 36.150 | 37.793 | 41.369 | 2,395,559 |
| Mac switched | 35.182 | 37.235 | 37.454 | 2,395,635 |
| Mac repeated | 32.919 | 34.437 | 34.631 | 1,502,009 |
| Chrome switched | 15 | 17 | 19 | unavailable |
| Chrome repeated | 12 | 13 | 14 | unavailable |

Mac repeated writes allocated 37% less per frame and took 6% less median time than switched writes. Chrome measured 20% less median time at whole-millisecond resolution. This isolates save work in development players. It does not measure a complete gameplay frame, first-save gains or durability after power loss. The cost is one retained encoded string, about 5,000 characters here and bounded to 460,800 characters by the slot limit. No Town is retained by the store.

A separate Mac run sampled the cost process using `sample PID 12 2` during a Web build. The two largest preference write paths had 364 samples in SetInt and 361 in SetString, almost all sending Core Foundation preference messages. These are stack counts under load, not stage durations. Mac still risks visible stalls. Next compare a single atomic file replacement on Mac against these two writes while testing interrupted publication. Keep browser recovery and immediate pause saves intact.

## Verification

Mac and Chrome passed write, latest, backup, stress and cost. The stress pairs occupied 21,104 and 21,072 bytes respectively. Both players checked damaged data immediately after publication, switching the marker to the backup and mutating a returned snapshot without changing the live or stored Town. The earlier recovery suite also checks missing markers, oversized writes and foreign builds. No mobile device or Safari run.

After merging the road changes from `44fabf7`, ValleyCapacity.Run passed all four maps and the nine-site and 750-site trials. ValleyBuild.Mac with `-valleyProof` at 1280×720 and 390×844 passed same-build restore, foreign rejection and mid-smelt recovery. The timing and Chrome captures above predate the road merge. Also passed `dotnet build Tests -c Release`, `DOTNET_TieredCompilation=0 dotnet Tests/bin/Release/net8.0/Tests.dll`, `node --check Tools/checkpoint-web.cjs`, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`.
