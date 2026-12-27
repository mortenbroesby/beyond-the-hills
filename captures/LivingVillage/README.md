# The Living Village

[Watch one hour in 52 seconds](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LivingVillage/Hour.mp4) · [Benchmark dashboard](Report.md) · [Raw observations](Baseline.csv)

This baseline uses game simulation revision `880931a`. Later changes should rerun the same measurements. No orders, resource grants, speed changes or fixture villages were used in the six starts.

## What needs attention

1. **Food when Runa is busy.** In a separate Normal seed 9 journey Runa lit a fire, caught and ate a fish, cut timber, shared a story at the Lantern, built a shelter at (−5, 0), invited settlers and delegated to Marta. From the same state at the inn, 30 simulation minutes of occupied personal play served **4 of 16** portions and left two residents with six sites. Switching to Village and leaving Runa free served **26 of 26** and reached six residents with ten sites. Demand differs because the populations diverged. Runa could still return to the hall, release control, start helping and take over again. The test checks that agency. The food gap remains open until the occupied branch reliably feeds itself.
2. **Work after growth.** All six unattended villages served every meal. Each added only two or three completed buildings in hour two. Farm stock or target limits accounted for all 3,600 second-hour farm samples in every run. Grain and bread output flattened while Runa continued bringing in fish. Recheck demand and the idle overlap after independent food is addressed. Do not assign pointless work to lower the idle number.
3. **Visible life.** On the Mac player the hall gains a timber district, then a field and homes. The field changes visibly as spring turns to summer. People gather near the hall, but at this scale individual deliveries and conversations are hard to follow. Twelve-second sampling skips short trips. A closer, continuous observation is needed to judge whether a player can follow one log or remember a neighbour.

## Repeat the checks

From the repository root with .NET 8 and Python 3, build first to keep build messages out of the CSV.

```sh
dotnet build Tests -c Release
dotnet run --no-build --project Tests -c Release -- --living-village > /tmp/meadow.csv
python3 Tools/living-village.py /tmp/meadow.csv > /tmp/meadow.md
dotnet run --no-build --project Tests -c Release -- --village-help
```

The matrix starts directly in River Meadow Village mode. Every run lasts 30 game days, beginning at 09:00. Times measure simulation seconds. At ordinary 1× speed, 60 simulation minutes take 72 uninterrupted real minutes. A seed varies planning on the same geography. Neither Hard nor other maps belong to this opening.

- Residents exclude Runa. Finished buildings include the hall. Projects done count observed construction orders that completed. The longest project includes time waiting for resources. A pending order alone does not establish a deadlock.
- Meal coverage sums portions served and diners at each supper. Suppers in reserve use the current population. Production counts use the daily ledger. Runa's fish and log counts follow loaded-to-empty transitions every tick with no player interruptions.
- Work samples are once per simulation second. Idle share uses non-adventurer adults before supper, excluding sleep, rest, visits, square time and strolling home. Social seconds count Visit and Square. Labour overlap uses only samples with at least one tracked workplace requesting labour. Appointments, access and skills can make an idle person ineligible.
- A motion alert tracks unchanged active task, position and timer. It cannot catch every path loop. Gate reachability is checked from the hall at milestones. Route seconds count reported workplace route waits. A usable farm has at least six reserved cells and one tilled cell. Field validity is checked separately.
- The [dashboard](Report.md) lists operational targets. The 12-person threshold and 60-second alert are initial review thresholds. No automatic metric certifies that a town is enjoyable.

## Repeat the capture

Use the [Mac proof build](../../README.md#build-and-check) and an empty output directory. With FFmpeg on PATH, the following produces the same sequence without the elapsed-time caption.

```sh
frames=$(mktemp -d)
bash Tools/unity-batch.sh "Builds/Mac/Beyond the Hills.app/Contents/MacOS/Beyond the Hills" \
  -screen-fullscreen 0 -screen-width 1152 -screen-height 648 \
  -valleyProof "$frames" -valleyScenario living-village -logFile "$frames/player.log"
grep 'VALLEY milestone\|VALLEY SCENARIO PASS' "$frames/player.log"
ffmpeg -framerate 6 -i "$frames/Growth%03d.png" -vf tpad=stop_mode=clone:stop_duration=2 \
  -c:v libx264 -crf 24 -pix_fmt yuv420p -movflags +faststart -an "$frames/Hour.mp4"
```

The 301 frames use Normal seed 9 from second zero through 3,600. Milestone counts matched the simulation. Notifications use real time and can linger across accelerated days.

## Player review still open

Let an unfamiliar player explore for 30 minutes without coaching. Ask what changed, who they remember, what surprised them, what they want to do next and whether they want to continue. Record their words separately from benchmark results.
