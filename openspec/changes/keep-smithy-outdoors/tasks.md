## Outdoor forge

- [x] 1.1 Assert outdoor access and remove the blacksmith room and its duplicated visuals.
- [x] 1.2 Verify the playable inspector, worker, reduced motion, order and motor controls.
- [x] 1.3 Run coverage, strict validation and simulation checks, record evidence.
- [x] 1.4 Test and implement chest reservations, staff, suspension, recovery, inventory and handoff.
- [x] 1.5 Model both chests and verify personal controls, costs, capacity and ordinary orders in the player.
- [x] 1.6 Verify shared orders, queued ore trips, single pickup and automatic return without Runa.
- [x] 1.7 Check the open bin, hinged lid and handoff rules including shared storage and demolition.

## Verification

- Decisions 19, 20 and 27. Ran `dotnet run --project Tests -c Release -- --wind` with a stocked queue round trip, interrupted smelting handoff, demolition salvage, a full pack, rejected public storage and one hall credit. Ran strict OpenSpec validation and the coverage checker.
- Unity ProofMac, `-valleyScenario forge` passed 27 steps at 1260×800, 390×844 and 844×390. Reviewed ForgeInput, ForgeStocked, ForgeBoth, ForgeQueue and ForgeOutput. The open bin stays opaque beside Runa. The lid reveals a single bar. Inspector actions stay grouped. The worker returns two remaining bars.
- Mac window sizes simulate phone layouts. Physical touch and owner visual acceptance remain open. Web replay covers a pinned export.
