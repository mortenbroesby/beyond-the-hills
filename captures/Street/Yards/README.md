# At the edge of the village

This page records the earlier comparison. See [the selected ground and yards](../../MeadowPlaces/Selected/README.md) for the combined player.

These views record the first trial at `727cf318`. For the revised trial see [Washing between showers](../../Yards/Washing/README.md).

The little woodpile sits below the side window facing the hall. On the second street look for a short fence and pale laundry between the lit windows. Open an image to inspect the full frame. Compare the [close views](../../Yards/README.md) and [original street rotation](../README.md).

| Current | Trial |
|---|---|
| ![Current autumn lane](CurrentAutumn0-1280.jpg) | ![Trial autumn lane](TrialAutumn0-1280.jpg) |
| ![Current electric village](CurrentLit45-1280.jpg) | ![Trial electric village](TrialLit45-1280.jpg) |

The logs are visible at 0°. Turn to [270°](TrialDusk270-1280.jpg) and the wall hides them. The steps stay clear in both views. The laundry is easiest to spot at 45°. It repeats on neighbouring family houses and stays out after dark. The trial uses occupancy and the resident palette, with no laundry schedule. In the blackout the cloth is hard to distinguish from the wall. The lantern pools disappear while the hall stays lit.

| Same pose | Current | Trial |
|---|---|---|
| Sunrise | [Current](CurrentDawn0-1280.jpg) | [Trial](TrialDawn0-1280.jpg) |
| Rain | [Current](CurrentRain0-1280.jpg) | [Trial](TrialRain0-1280.jpg) |
| Summer | [Current](CurrentSummer0-1280.jpg) | [Trial](TrialSummer0-1280.jpg) |
| Evening | [Current](CurrentDusk270-1280.jpg) | [Trial](TrialDusk270-1280.jpg) |
| Snow | [Current](CurrentSnow0-1280.jpg) | [Trial](TrialSnow0-1280.jpg) |
| Power cut | [Current](CurrentBlackout45-1280.jpg) | [Trial](TrialBlackout45-1280.jpg) |

## Sunrise and reduced motion

![Dawn over the river and edge of discovered ground](TrialWideDawn0-1280.jpg)

[0°](TrialWideDawn0-1280.jpg) · [45°](TrialWideDawn45-1280.jpg) · [90°](TrialWideDawn90-1280.jpg) · [135°](TrialWideDawn135-1280.jpg) · [180°](TrialWideDawn180-1280.jpg) · [225°](TrialWideDawn225-1280.jpg) · [270°](TrialWideDawn270-1280.jpg) · [315°](TrialWideDawn315-1280.jpg)

In [reduced motion](TrialStillWideDawn0-1280.jpg) the cloud drift stops. The boundary stays put. The player checks the red channel of the discovery texture at every cell, the sunrise light and the mist clock. At each bearing the wider frame contains explored ground, the cloud bank and the black outer edge. Both runs check the same River Meadow sunrise. Compare [rain](TrialRain45-1280.jpg) and [snow](TrialSnow45-1280.jpg) with [still rain](TrialStillRain45-1280.jpg) and [still snow](TrialStillSnow45-1280.jpg).

## Phone layouts on Mac

| Window | Autumn | Night | Power cut | Sunrise |
|---|---|---|---|---|
| 390×844 | [Current](CurrentAutumn0-390.jpg) · [Trial](TrialAutumn0-390.jpg) | [Current](CurrentLit45-390.jpg) · [Trial](TrialLit45-390.jpg) | [Trial](TrialBlackout45-390.jpg) | [Trial](TrialWideDawn0-390.jpg) |
| 844×390 | [Current](CurrentAutumn0-844.jpg) · [Trial](TrialAutumn0-844.jpg) | [Current](CurrentLit45-844.jpg) · [Trial](TrialLit45-844.jpg) | [Trial](TrialBlackout45-844.jpg) | [Trial](TrialWideDawn0-844.jpg) |

## Frame intervals in rain

Each entry gives median / p90 in milliseconds and the count above 33.3 ms. Each setting has 64 samples.

| Window | Run | Normal | Above | Reduced | Above |
|---|---|---|---|---|---|
| 1280×720 | Current | 134.16 / 135.09 | 64/64 | 133.93 / 134.51 | 64/64 |
| 1280×720 | Trial | 134.21 / 134.85 | 64/64 | 134.10 / 134.89 | 64/64 |
| 390×844 | Current | 132.58 / 133.06 | 62/64 | 132.65 / 132.99 | 64/64 |
| 390×844 | Trial | 132.74 / 133.44 | 64/64 | 132.61 / 133.26 | 64/64 |
| 844×390 | Current | 133.18 / 133.56 | 64/64 | 133.12 / 133.60 | 64/64 |
| 844×390 | Trial | 133.11 / 133.79 | 64/64 | 133.07 / 133.81 | 64/64 |

At `727cf318`, run `street` and `yard-street` separately with the [Mac proof command](../../../README.md#build-and-check) and distinct output directories. Both use the same Unity 6000.3.31f1 ProofMac build with the original ground. The trial ran first on desktop and landscape, second in portrait. The same eight blocks per run alternate settings in pairs, with four warm-up frames and 16 recorded intervals per block. Timing covers consecutive player updates including presentation, after fitting the cottages and before reading images back. It excludes the first build of the meshes. It measures the rainy cottage street only.

On this Intel Iris Plus Graphics 640 Mac the two runs were similarly slow. The small differences between separate launches cannot establish the cost of the new geometry. Timing does not predict physical phone or Web performance. Ordinary play used the unfitted street at the time of this comparison.
