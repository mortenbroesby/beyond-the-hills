# A walk through River Meadow

The owner selected [ground B](../README.md) and [the weather-responsive yards](../../Yards/Washing/README.md). These pictures use the ordinary renderer in the packaged Mac proof player at `b21144ac`. The camera, weather samples and prepared residents are scripted. The checks inspect the buildings after the game draws them.

## Along the bank

| Moss between the birches | Gravel beside the crossing |
| --- | --- |
| ![Mixed woodland](WoodlandVillage0.jpg) | ![Clear deck and both ramps](CrossingClose0.jpg) |
| [Open meadow](MeadowVillage0.jpg) | [The worn lane to the cottage](StreetClose315.jpg) |

The moss breaks up the grey slope and the open meadow keeps its clearing. Stronger white streaks follow the shallow gravel. The existing tree distribution, current direction and walking surface are unchanged. The planner [refuses the close site](TooClose.jpg), [accepts two clear tiles](ClearPlan.jpg) and leaves [a way across](Walk.jpg).

## Around the house

| Vacant | Two residents |
| --- | --- |
| ![Empty cottage](FamilyVacant45.jpg) | ![Firewood, fence and washing](FamilyAfter45.jpg) |

The [turf cottage](TurfAfter0.jpg) has split logs under the window. At the [banked gable](HillFamily0.jpg), rising ground leaves room for the line only. At the sawmill compare [blade contact](Cut270.jpg) with [the idle rollers](Rest270.jpg). The tray catches chips during a staffed cut. It adds no stock.

On the same lane, follow [dry weather](Dry45.jpg), [the shower](Rain45.jpg) and [the return of daylight after snow and night](Return45.jpg). The restored views match the first clear day byte for byte in all 24 pairs across the three window sizes.

## One turn around the lane

| Bearing | View | What to look for |
| --- | --- | --- |
| 0° | [Sunrise](WideDawn0.jpg) and [reduced motion](StillWideDawn0.jpg) | The same discovery boundary surrounds the lit roofs. |
| 45° | [Dusk in landscape](StillDusk45.jpg) | The hall partly hides the smaller home. |
| 90° | [Spring rain](Rain90.jpg) | Birch leaves cover part of the shutters. |
| 135° | [Summer](Summer135.jpg) | The lane stops at the cottage. |
| 180° | [Autumn](Autumn180.jpg) | Birch leaves turn gold beside the green fir. |
| 225° | [Dusk](Dusk225.jpg) | Warm windows pick out the entrance. |
| 270° | [Winter](Snow270.jpg) | Snow covers the verge and the birch stands bare. |
| 315° | [Power on](Lit315.jpg) and [blackout](Blackout315.jpg) | The street lanterns go out at the same hour. |

## Frame intervals in rain

Milliseconds between player updates on Intel Iris Plus Graphics 640. Each cell gives the median and 90th percentile. The [earlier street](../../Street/Yards/README.md) used the original ground and unfitted homes for the baseline below.

| Mac window | Earlier normal | Selected normal | Earlier reduced | Selected reduced |
| --- | ---: | ---: | ---: | ---: |
| 1280×720 | 134.16 / 135.09 | 134.10 / 134.97 | 133.93 / 134.51 | 134.23 / 135.29 |
| 390×844 | 132.58 / 133.06 | 131.98 / 133.01 | 132.65 / 132.99 | 132.35 / 133.03 |
| 844×390 | 133.18 / 133.56 | 132.96 / 133.42 | 133.12 / 133.60 | 133.03 / 133.35 |

All 384 intervals exceeded 33.3 ms. Both sets of runs were slow on this Mac. Separate launches cannot isolate the cost of the new meshes. These measurements include presentation, exclude initial mesh creation and screenshot encoding, and do not measure a hardware phone.

Use Unity 6000.3.31f1 ProofMac with the [player commands](../../../README.md#build-and-check). Run `places` at 1280×720 for 64 views at two scales and eight bearings. Run `street`, `yards`, `wash-day` and `bridge-margin` at all three sizes. The street checks eight bearings with both motion settings, saves 88 pictures per layout and records 64 intervals per mode after warm-up. The yard checks use prepared occupancy, terrain and sawmill states. The weather changes use fixed days without advancing work.
