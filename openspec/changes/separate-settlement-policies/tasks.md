- [x] 1. Capture deterministic baseline traces, challenge preview purity and add geography and supply cases.
- [x] 2. Extract terrain and shore queries without storing mutable settlement data in the shared object.
- [x] 3. Unify stock, capacity, recovery and timber protection rules.
- [x] 4. Separate the steward's planning calculations from scheduling, validation and execution.
- [x] 5. Enforce an engine-free Unity assembly and verify transient interpolation access.
- [x] 6. Compare traces, run full simulation and packaged proof, document boundaries and validate cumulative coverage.
- [x] 7. Check transient construction outcomes across pause, batching, player orders and restore. Replace construction snapshots in Advance and repeat replay and player checks.

## Verification

- On base `bd1a724`, commit `984eae5` added the replay before changing production code. In that revision and after extraction run `dotnet build Tests -c Release` followed by `dotnet Tests/bin/Release/net8.0/Tests.dll --settlement-trace > trace.jsonl` with SDK 8.0.416. Keep the two outputs outside the tree and compare with `cmp`. All 144 lines (26,070,106 bytes) matched exactly. The trace uses seed 7, four maps, three difficulties and twelve samples each. It includes a paused half step, a pace change, suspension, restore and 641 more seconds. This checks sampled state and decisions, not every possible playthrough.
- `dotnet run --project Tests -c Release` passed, including independent map changes, supplier protection, recovery, capacity, preview purity and construction outcomes. It also passed against a temporary combined tree from `git merge-tree --write-tree b11e3e1 e6a85f0a` with the parallel timber PR #33. Its hauling changes are excluded from this branch and replay.
- Unity 6000.3.31f1 `ValleyBuild.Mac` succeeded. Both editor and packaged Hills.Simulation assemblies reference only netstandard. A temporary UnityEngine.GameObject declaration compiled against the player simulation compiler references failed as expected with CS0246.
- Packaged Mac player at 1280×720 with `-valleyProof` reported `VALLEY PASS`, including foreign-build rejection, same-build restoration and the bridge and hall notices after restore. The combined tree, Web and phones have no packaged verification here.
- Next question for the frame and memory baseline is how much of a busy frame goes to worker assignment compared with rendering and saving. Measure before changing dispatch order.
