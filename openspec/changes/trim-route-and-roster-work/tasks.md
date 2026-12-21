- [x] 1. Capture baseline and challenge uphill travel and named crew slots.
- [x] 2. Reduce route and staffing work without changing deterministic results.
- [x] 3. Compare route, crowd and settlement replays and verify the player.

## Results

Baseline 3c5c3c4 on .NET 8 Release with DOTNET_TieredCompilation=0. Four alternating pairs of `--crowd-profile` gave matching state digests. Median total tick time over one crowded day fell from 185.4 to 158.4 ms, p99 from 169.3 to 99.2 µs and the median slowest tick from 2.53 to 1.04 ms. Opening village totals went from 26.1 to 23.0 ms. Allocation counts were unchanged. These are combined changes, excluding rendering.

Two paired `--routes` runs retained exact fixtures and zero managed bytes per measured query. On the second pair the long Inlet trip fell from 10.50 to 4.33 ms. `--settlement-trace` matched all 144 records byte for byte. `dotnet run --project Tests -c Release` passed 79 groups. Unity 6000.3.31f1 ValleyBuild.Mac and the 1280×720 crowd scenario passed including save recovery. Physical phone performance remains unmeasured.
