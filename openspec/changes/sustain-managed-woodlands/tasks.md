- [x] 1. Baseline openings, separate professions, price Forestry, integrate school and lodge planning and prove renewal without player intervention.
- [x] 2. Implement persistent mixed designations, cutting and protection with preview, confirmation, cancellation, clearance and recovery.
- [x] 3. Prove species timing, physical yields, seed custody, labour and solo control. Verify models, stages and stumps.
- [x] 4. Forecast production and demand. Tune mayor reserves, shortage response and expansion against long-run trials.
- [x] 4a. Inspect species palette, pale world previews and dismissal in phone and desktop layouts.
- [x] 5. Add renewable fruit, resin and nuts with real uses and recovery checks.
- [x] 6. Verify complete journeys, dock, touch-sized and desktop views, replay, documentation and integration on main.

## First increment · separate professions

The Village Lab five-day opening scenario compares River Meadow seeds 1–12 in Easy and Normal with the mayor active. At the 1b60d238 baseline, 856 of 856 meals were served, 208 residents were present at the fifth dawn after starting, and none of the 24 villages had a forester. With separate jobs all 24 finished a lodge by the second dawn after starting, served 860 of 860 meals and reached 212 residents combined. This covers the initial two species at the original growth speed. Repeat after changing tree growth. Commands from the repository root follow.

```sh
out=$(mktemp -d)
python3 -B Tools/VillageLab/lab.py run Tools/VillageLab/opening.json -o "$out/opening.json"
dotnet run --project Tests -c Release -- --forest
python3 -B Tools/research.py --check
python3 -B Tools/test_research.py
```

The two-adult inn journey exposed competition for the only available worker. Release the scholar after learning Forestry and give a depleted grove a turn before routine quarry work. Keep enough planks for the lodge while studying. On classic starts, the first bakery stays ahead of the school to preserve the second supper. The Hard fishing test prioritises the second hut. Rack capacity fixtures supply standing trees for real cuts.

Full Release simulation passed with tips on and off, same-build checkpoints and replay. Unity 6000.3.31f1 ProofMac passed grove and rack at 390×844, 844×390 and 1280×720 plus portrait knowledge and dock. The inspector groups the cutter role beside Staff at the bottom, the lodge shows its named worker and the Book shows 30 points. Checked the lower-left joystick at rest, steering and release before and after founding. Native Mac windows only. Physical touch and WebGL remain unverified.

## Woodland painting

Release simulation and focused forest checks passed, including mixed orders, a road added during preview, two cutters observing the same protection on arrival and checkpoint restoration. Unity ProofMac passed grove and rack at 390×844, 844×390 and 1280×720. Inspected both previews, the confirmation controls and portrait dock through steering and release. A compact first planting preserved the existing movement regression check. Physical phones and WebGL remain untested.

## Mixed timber

The Release suite and focused forest checks passed. For each species check the last unripe tick, the mature tick, the in-transit total before any delivery, restoration while hauling, final rack and hall quantities, and exactly one replant. The existing falling trunk leaves a short cosmetic stump. ProofMac grove passed at 390×844, 844×390 and 1280×720. The forester planted oak last, so the proof observes all four ripe at 230 seconds. Inspected brush sizes, labels and mixed trees. Closely planted crowns can hide each other, so include spaced specimens and a stump in the integrated review. No physical touch or web run.

## Forecast and silhouettes

The 24 Village Lab starts served 864 of 864 meals and reached 216 residents combined at the fifth dawn after starting. All completed a lodge by the second dawn. In 12-day Easy and Normal runs (seed 7), planting grew from four to six cells. Each had 18 on the rack before the test withdrew unbooked timber and boards on day nine. Both harvested another 60 logs before the end. Personal edits held through an additional day. Release suite and focused forestry checks passed. Brush times convert simulation ticks to normal player seconds, including the 5/6 clock rate.

ProofMac grove and rack passed at all three window sizes, plus portrait dock. Inspected selected outlines, labels, projected crowns, the comparison stand and temporary stump. Initial shared shading also tinted the hall. A separate tree preview material resolved that in all three views. The proof compares spaced specimens after real planting and explicitly removes one for the stump close-up. Recheck chips after a large time step during final integration. Physical touch and WebGL remain untested.

## Produce and integration

Release and focused forest checks passed. In each of three staffed groves the first basket survived restoration in transit, arrived once and was renewed the following day with no seeds. Protected pine resin shortened an ordered firing and the kiln returned two charcoal. Apples and acorns each contributed one foraged portion. The repeated 24 Village Lab starts served 864 of 864 meals and reached 216 residents combined.

Unity 6000.3.31f1 ProofMac passed grove and rack at 390×844, 844×390 and 1280×720. Inspected both planting selections, the five profiles, forecast, compact mixed canopy and stump without stray chips. The apple control and cancel path left six seeds, zero planned trees and no committed orders. The player then grew all five species and saved. Portrait dock, numbers and recovery passed. Inspected joystick at rest, steering and release, before and after founding. Recovery explicitly rejected a foreign build and restored the current save. Physical touch, WebGL and owner acceptance of final visuals remain open.

For the full-year check, use the same Village Lab opening configuration with seeds [7] and days 56. Both villages reached 32 residents, served 1,315 of 1,315 meals each and ended with 40 planks. From day nine the minimum dawn log count was 14 on Easy and 19 on Normal. The separate day-nine stock withdrawal exercises renewed production under demand.

- [x] 5a. Verify recall during kiln delivery and consume resin only on ignition.

The focused forest run passed after moving resin use to ignition. Recall returns the log and leaves resin available. Reloading after ignition leaves the next delivery for a future batch. Rebuilt with the parallel map update before this simulation-only adjustment and rechecked portrait grove, rack, dock and recovery.
