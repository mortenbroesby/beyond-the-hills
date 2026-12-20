- [x] 1. Measure real and stress pairs and reproduce damaged marker recovery in isolation.
- [x] 2. Harden storage and validation, compare capacity alternatives and test failed writes.
- [x] 3. Verify both checkpoints across packaged Mac and Web restarts, including fallback and build isolation.
- [x] 4. Run checks and record limits, instructions and follow-up evidence.
- [x] 5. Confirm the current opening and validate 20 ordinary save timings on Mac and Web.

## Recovery decision

Keep [Unity PlayerPrefs](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/playerprefs) with two bounded GZip strings. Its Web allowance is 1 MB shared with settings. GZip covers repeated site records and the large map arrays without temporarily rewriting a live Town. A separate file store would need its own browser synchronization, publication and recovery logic. The measured pairs fit the existing backend with substantial headroom. We did not benchmark a file backend.

Each slot allows 450 KiB of Base64 text and at most 8 MiB of expanded UTF-8 data. Validate the candidate before writing, check the exact stored string and publish the head last. A valid marker takes precedence over a staged higher sequence. For a missing or invalid marker use the highest readable same-build sequence. Repair a damaged marker before reusing a broken slot. Sequence is local to these two slots. There is no reader for previous builds.

## Capacity

Measured both strings in bytes. Use Meadow seed 7 Easy, walk to (−116, 83), pave one edge, advance 300 simulation seconds and add grain to a pack. The stress case reveals all terrain and places legal unfinished cottage orders until the total reaches 750 sites. It exercises serialization and validation only. The scenario is repetitive and cannot predict every player's compression ratio or establish playable settlement scale.

| Pair | Nine sites | 750 sites |
| --- | ---: | ---: |
| Editor original JSON at `0b8e305` | 371,862 | 1,028,162 |
| Editor packed at `83487e1` | 9,816 | 21,168 |
| Packaged Mac | 9,920 | 21,272 |
| Chrome 159.0.8154.108 | 9,872 | 21,240 |

The Editor raw stress estimate doubles the serialized candidate before writing. Its original run reproduced the marker failure with head 17. The new Editor proof passed on all four maps. Player figures include the subsequent practical studies merge at `defa7b1`. Player saves differ by a second and one grain to distinguish latest from backup.

## Reproduction

Use Unity 6000.3.31f1 from the repository root with U set to the Editor executable. Use the existing [profile build instructions](../measure-valley-runtime/baseline.md) for ProfileMac and ProfileWeb. Use playwright-core 1.66.1 resolvable by Node, Chrome and an unused loopback port 8818. Stop the local test server after the check.

```sh
Tools/unity-batch.sh "$U" -batchmode -nographics -quit -projectPath "$PWD" -executeMethod ValleyCapacity.Run -logFile /tmp/valley-capacity.log
for phase in write latest backup stress; do
  Tools/unity-batch.sh "Builds/ProfileMac/Valley.app/Contents/MacOS/Beyond the Hills" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -checkpoint "$phase" -logFile "/tmp/checkpoint-$phase.log"
done
python3 -m http.server 8818 --bind 127.0.0.1 --directory Builds/ProfileWeb
# In another terminal
node Tools/checkpoint-web.cjs
```

Require CAPACITY PASS and CHECKPOINT PASS for all four phases on both platforms. The browser runner uses a fresh temporary profile, fully closes Chrome after each phase and reopens the same origin. Both platforms checked latest and backup age, inventory, road, exploration and site count, then reopened the stress save and rejected foreign builds. The trial challenges a truncated stream, missing and out-of-range markers, a staged but unpublished slot, invalid map, an oversized candidate and failure with a single good backup. Tests run under separate keys.

The interruption is simulated between payload and marker. Chrome gets two seconds to settle before shutdown. Local readback does not guarantee durable writes after immediate power loss, browser eviction, permission changes or simultaneous writers. No private browsing, physical phone or Safari test.

## Timing and verification

Follow the [profile workflow](../measure-valley-runtime/baseline.md) with the current report script. Both development players at `defa7b1` opened with eight residents and four sites and finished with nine sites. The historical five-site guard rejected this opening. Changing a copy of the Mac log back to five sites now fails with "unexpected settlement". Each run passed five minutes idle, one minute travel with 20 crossings, 20 timed saves and ten restarts.

| Save duration in ms | Median | p95 | Maximum |
| --- | ---: | ---: | ---: |
| Mac during Web build | 124.256 | 183.032 | 535.153 |
| Mac repeat after build | 57.670 | 108.587 | 172.814 |
| Web, whole milliseconds | 26 | 62 | 101 |

These figures measure ordinary saves, not the 750-site stress case. Mac allocated a median 2,345,540 bytes per save control frame in both runs. Web lacks that counter. Background load varied on this shared laptop and the opening has changed since the original baseline. The runs establish no controlled speedup. Next measure the cost of reading the active slot, encoding and validating the replacement, and flushing preferences separately. Keep the restart and damage trials as acceptance checks before reducing the work.

After merging metalworking at `13b4914`, reran ValleyCapacity.Run and the ordinary ValleyBuild.Mac player with `-valleyProof` at 1280×720 and 390×844. Both passed mid-smelt recovery, different-build rejection and current-build restore. The cold Web and timed runs above predate that merge.

Passed `dotnet build Tests -c Release`, `DOTNET_TieredCompilation=0 dotnet Tests/bin/Release/net8.0/Tests.dll`, `python3 Tools/valleys.py --check`, `python3 Tools/production.py --check`, `python3 -B Tools/test_production.py`, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`.
