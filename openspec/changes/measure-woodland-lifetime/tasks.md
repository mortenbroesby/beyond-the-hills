- [x] 1. Capture packaged removal and return work with a repeatable camera route.
- [x] 2. Check behavior and trial bounded reuse if supported by measurements.
- [x] 3. Compare timings and memory, verify ordinary players, document limitations and validate scope.

## Paired woodland trial

Decisions 09, 11 and 27 keep the same map, interaction and visibility. Build with the [Mac profile instructions](../measure-valley-runtime/baseline.md) and add `-woodlandProfile` to the 1280×720 player command. This separate mode logs microseconds and bytes. Use the same Unity 6000.3.31f1 Mac and seed 7. After 160 steps, freeze simulation and alternate camera x from −96 to −120 and back at z zero. Discard two warmups. Each of 40 measured pairs removed 161 active-list roots and restored 161. The test stresses repeated returns rather than first exploration.

Compare `7d957ab` and `b962e69` on game base `0e03b74`. Rows are in run order. Times in ms are median / p95. Leave and return measure synchronous woodland work including scans. Frame includes the rest of refresh, visibility activation, deferred engine work and scheduling through the next frame.

| Run | Leave | Return | Leave frame | Return frame |
| --- | ---: | ---: | ---: | ---: |
| Original, initial busy run | 0.29 / 4.83 | 72.71 / 162.54 | 49.20 / 181.92 | 135.09 / 233.78 |
| Reuse | 0.51 / 1.43 | 3.68 / 11.31 | 34.17 / 74.93 | 42.34 / 86.56 |
| Original | 0.35 / 0.79 | 18.69 / 41.50 | 35.33 / 57.20 | 56.15 / 90.36 |
| Original | 0.33 / 0.99 | 18.07 / 47.95 | 33.92 / 51.28 | 60.24 / 116.75 |
| Reuse | 0.52 / 1.26 | 3.64 / 5.42 | 33.41 / 67.93 | 34.66 / 66.98 |

Keep the bounded reuse. Return work fell by about 80% in the alternating runs. Hiding roots adds about 0.2 ms on departure and departure frame p95 rose. Other sessions used Unity on this machine. The first run shows how sensitive absolute times are to load. Recheck on quiet hardware and Web before claiming broader frame gains.

## Retention and correctness

At `0746258` with the ruins integrated, 180 dry-land decorations stayed within two shifts (48 cells) of the window, including those already outside at −96. The 192 cap accommodates this opening with modest headroom. Overflow is destroyed. Bridge-sensitive reeds always regenerate. The same 180 were parked after each of ten restarts and every previous world was destroyed. From restart 0 to 10 the managed reading rose 64 KiB and total Unity allocated memory rose 322 KiB, mostly on the first restart. A jump to −240 left zero parked and reduced Unity allocated memory from 77,741,730 to 77,044,785 bytes. These point samples include other engine work and cannot establish long-term leak freedom.

The new ordinary Mac proof first failed at `7fa020d` with “No evicted tree reused”. With reuse it confirmed 79 returning trees at 1280×720 and 390×844, current activation, hidden root ownership, full fog agreement, seeded positions and checkpoint handling. Inspected the portrait arrival and distant ridge captures. Portrait is a desktop viewport. No candidate Web or physical phone benchmark in this trial. Local logs are in `Builds/GroveEvidence-0746258`.

## Integration

After the gentler opening landed, repeated the profile and both ordinary proofs at `887e869` on `1c9239c`. With the thinner forest, 120 decorations crossed the window, median woodland return was 3.56 ms and all eleven retention samples showed 135 parked roots. The far jump left zero. Both ordinary proofs reused 33 trees. These counts reflect the different opening. Keep this run separate from the paired comparison.

Scope checks used `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`.
