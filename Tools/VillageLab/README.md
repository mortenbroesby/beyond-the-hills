# Village Lab

Run real villages without Unity. Use Python 3.9+ and the .NET 8 SDK. Commands below run from the repository root. Start with a five-day opening before spending time on a full year.

## Can Runa leave the village?

Run [opening.json](opening.json) and [busy.json](busy.json) with the commands below, omitting the bread override. They compare the same 24 River Meadow villages with Runa released and continuously occupied. [runa.json](runa.json) exercises personal movement before founding. A day without diners never establishes meal coverage. Compare reports only within the same opening.

## Does four starting bread prevent missed meals?

```sh
lab=Tools/VillageLab/lab.py
out=$(mktemp -d)
python3 -B "$lab" run Tools/VillageLab/fixture.json -o "$out/base.json"
python3 -B "$lab" run Tools/VillageLab/fixture.json --bread 4 -o "$out/bread.json"
python3 -B "$lab" compare "$out/base.json" "$out/bread.json"
python3 -B "$lab" replay "$out/base.json"
```

Each run prints a JSON summary and writes the scenario and daily records to a new file. Use `summary FILE` to read the summary again. Compare returns the second result minus the first, paired by map, difficulty and seed. Both reports must cover identical cases and days. Check the two scenarios and source fingerprints before attributing a difference to one change.

## Would a faster bakery help?

Use [winter.json](winter.json) unchanged for the baseline. Copy it and add `"recipes": {"Bread": {"ticks": 40}}` as a top-level field for the variant. Run and compare both as above. The existing [catalog generator](../production.py) validates recipe overrides and compiles the variant in temporary storage. The game files stay untouched.

## Scenario fields

| Field | Meaning |
| --- | --- |
| `opening` | `village` starts with six neighbours, two occupied cottages, a hall, a square and a kitchen garden at 09:00. `runa` starts alone at 09:00 with mayor off and no stock overrides or orders. Both use Meadow Easy or Normal. Historical eight-resident experiments use `fixtureVillage` (09:00) or `fixtureRuna` (03:00). |
| `activity` | Public starts only. `watch` releases Runa (village default), `idle` keeps control (solo default), `busy` holds the occupied flag, `walk` alternates horizontal steering every ten seconds. These are controlled inputs. Movement can be blocked. `helpSamples` counts ten-second observations of assistance. |
| `maps` | List drawn from Meadow, Pine, Crown and Inlet. |
| `difficulties` | List drawn from Easy, Normal and Hard. |
| `seeds` | Unique integers from 0 to 2147483646. The layout seed influences mayor decisions. Maps retain their authored geography. |
| `days` | 1–280 days, including the opening day. Up to 10,000 village days across the Cartesian product. Winter is days 43–56 of each 56-day year. |
| `mayor` | Boolean initial planning choice. Without a mayor, the runner does no manual building. |
| `orders` | Optional ordered list such as `[{"day": 3, "mayor": false}, {"day": 5, "mayor": true}]`. Applied before advancing the named day. One order per day. |
| `bread` | Optional absolute starting stock within storage capacity. The CLI flag overrides this field. Packed supper and other supplies are unchanged. |
| `recipes` | Optional per-product overrides of `ticks` or `yield` within the [production catalog](../../Economy/production.json) ranges. Use one change at a time. |

## Read the evidence

- `runs[].days[]` holds each completed day. The game records diners, servings and loaves baked. Missed meals count individual diners, while short days count suppers with anyone left out. A village can lose people until only two remain. Check departures and meal coverage separately.
- `beforeSupper` observes public bread and flour, carried bread, packed supper, completed bakeries and loaves baked one tick before serving. `shortDaysWithLateBread` counts days with a short supper and subsequent baking. It cannot prove the late bread would have reached the hall in time.
- `ovenTicks` counts one state per completed bakery per tick (20 ticks per simulation second). `Full` means no room for output. `Target` and `Stocked` distinguish a player target from the automatic limit. `Route` means a blocked gate, `Pickup` means goods waiting for a carrier and `Collection` includes walking to a job. Compare `Flour`, `Labour`, `Delivery`, `Baking` and `Paused` separately. The shared activity list also has field and mill keys that are zero for bakeries. Site time can overlap across workplaces. A zero total gives no evidence about the limiting step. Check when the first bakery opened.
- `jobSamples` counts villagers by task every ten simulation seconds, including night and excluding Runa. These samples can miss short jobs. Divide idle samples by worker samples to compare runs of different sizes.
- `dawn` observes the next day after its first simulation step. It includes public stock, full suppers available under the game's forecast, beds, departures, completed and pending buildings. A departure here follows the previous supper. The winter subtotal includes only the simulated winter days.
- Replay rebuilds the same scenario and compares every recorded day, including a SHA-256 digest of serialized Town fields. It requires the same C# simulation and runner sources. Use the same .NET environment. It covers the scenario’s mayor orders. It does not record interactive player input or test saves.

Run `python3 -B Tools/VillageLab/test_lab.py` for the short integration checks. Larger batches run sequentially. Store output outside the project. See the [experiment record](../../openspec/changes/streamline-village-simulation/tasks.md#headless-balancing-results) for measured examples and limitations.
