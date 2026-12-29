- [x] 1. Characterize mixed ownership, ordering, live changes and rejected transfers before refactoring.
- [x] 2. Unify public traversal and slot operations. Resolve chest direction and limits once per action.
- [x] 3. Check simulation, generated properties, allocation behavior and replay against the pinned baseline.

SettlementPolicyChecks passed on 1afafae4 with the new cases before extraction. On that same base, Release --crowd-profile with DOTNET_TieredCompilation=0 matched both 4,800-tick state digests after extraction (8 and 32 residents). A local Release probe on Town.BuildingRush ran four rounds of 10,000 calls each to PublicSlots, Available(Log), SpaceFor(Grain) and HasSpace(Log). GC.GetAllocatedBytesForCurrentThread reported zero bytes during each query loop before and after. The sum per round, counting true as one, was 189420000 in both versions.

The Release simulation replay and 680 generated cases passed on the pinned base (dotnet run --project Tools/SimulationProperties -c Release --no-restore, seed 1739). See the PR checks for the integrated full Release suite. No presentation or save layout changed.
