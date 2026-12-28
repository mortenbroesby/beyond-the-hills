## Approach

Use an isolated checkout of 23df03cc. Build unmodified players before installing Editor tools. Compare portrait and landscape with real panel bounds, picking, clipping and safe insets. Keep synthetic input distinct from physical results. Use the same camera and cadence for motion samples. Pair 1280×720 Building rush profiles with #428 and the older runtime baseline. Isolate intrusive captures from frame timing. Verify tool staging, remove temporary sources and report unsupported cases.

## Risks

Device emulation cannot establish phone browser behavior. Owner will test a LAN build. Editor samples include Editor overhead. Raw memory snapshots may contain private data and stay local. Coordinate quiet time with world refresh.
