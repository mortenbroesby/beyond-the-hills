- [x] 1. Characterize individual movements and crowded and opening days before the refactor.
- [x] 2. Split movement and spacing responsibilities and verify refreshed clearance after a same-count edit.
- [x] 3. Compare exact feet, state, costs, settlement replay, simulation properties and Mac player.

## Results against f30bbf88

Decisions 08 and 27. StepWorkers records logical travel. Standing places, pair steering, crowd correction and final arrivals remain ordered. Each pass reads the current gate once and materializes each wall's centre and clearance once. The existing non-serialized array is reused. The new moved-wall test relocates one cottage without changing site count and checks the same worker's feet on each pass.

With .NET SDK 8.0.428, compare both versions using a temporary binary writer. For each of NewValley(32, Easy mode), CrowdedValley and InhabitedVillage(9, Easy, false), set DayTick to 1200 and release control if Villagers equals eight. Advance 4,800 calls of Tick(.05f). After every step write each worker's Face and Task as integers, then FootX and FootZ as single precision, in roster order. All 235,200 records matched byte for byte.

Release --crowd-profile, DOTNET_TieredCompilation=0, four pairs alternating order. Median of the per-run results follows. Every digest matched.

| Residents | Total tick time ms | Tick p99 µs | Median allocated bytes |
|---|---:|---:|---:|
| 8 | 25.65 → 24.75 | 25.30 → 24.35 | 152,664 → 152,664 |
| 32 | 129.70 → 117.35 | 87.30 → 79.90 | 399,704 → 407,472 |

The crowded baseline ranged from 129.2 to 133.3 ms and the revised runs from 116.7 to 132.5 ms. Median slowest tick remained over 5 ms without the separate placement improvement. Crowded allocation totals varied in both binaries. A second instrumented comparison with per-tick logging showed overlapping ranges and identical low totals of 396,584 bytes. Treat these results as directional simulation CPU evidence only. No allocation or rendered frame improvement claimed.

## Verification

Release Tests including --building-rules and --earth, 680 Tools/SimulationProperties cases and the full simulation passed. The --settlement-trace output matched all 144 baseline records byte for byte. Unity 6000.3.31f1 ProofMac crowd passed at 1280×720. No Web or physical phone timing.

In a separate disposable copy of f30bbf88, applied the source and test diffs of #435, #436 and #437 plus these changes. The moved-wall check sits outside the lines changed by #435. The combined Release simulation and settlement trace passed. The UI was tested separately in #437. No combined player build or merge.
