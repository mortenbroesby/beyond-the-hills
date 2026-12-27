## Deliver demolition
- [x] 1. Test and implement staffed removal, interrupted work, clearance, appointments and steward cooldown.
- [x] 2. Test and implement private blockers, public salvage, furniture reuse, capacity and manual pickup.
- [x] 3. Add consequences, controls, staged rendering, salvage visuals and same-build recovery.
- [x] 4. Check simulation and packaged layouts, update the player guide and record evidence.

## Evidence

Decisions 12, 16–20, 24 and 27. Run `dotnet run --project Tests -c Release` for the [clearance](../../../Tests/DismantleChecks.cs) and [custody](../../../Tests/SalvageChecks.cs) checks. All 61 groups passed, including interrupted work, public gear in transit, a full hall, carpenter reuse, pickup distance and repeat pickup rejection.

Built with Unity 6000.3.31f1 and `ValleyBuild.Mac`. The full `-valleyProof` run passed in 1280×720 and 390×844, including foreign-build rejection. After copy and proof refinements, reran `-valleyProof <folder> -valleyScenario demolition` at both sizes. The focused run covers the [private veto](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PrivateDemolition.png), [preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Demolition.png), [solid frame](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Dismantle.png), [gate pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Salvage.png), two mid-process checkpoints and separate manual and automatic recovery from the gate.

Checked `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict`, `python3 Tools/production.py --check`, `python3 -B Tools/test_production.py` and whitespace. No previous-build readers.

Open for player acceptance. Is the window to claim an item before the haulers leave long enough on a real phone? Desktop portrait covers layout only. WebGL and physical touch remain untested. Moving a house intact is outside this change.

- [x] 5. Verify the build, demolition, recovery and rebuild cycle with no new supply.

The December 27 [round trip](../../../Tests/SalvageChecks.cs) passed with only workshop reserves plus two planks and one stone. Building exhausted spendable materials. Confirmation released none immediately. After restore and delivery the exact surplus paid for a second completed family cottage on the cleared site. No economy change was necessary.

The packaged demolition check still expected three starting planks. It now records the opening balance and verifies the charge and return. The Mac player recorded 5 → 4 → 5 planks and three returned public logs across 360×640, 390×844, 844×390 and 1440×900. The [gate pile](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Hints/Salvage.png) also supports Runa picking up a load separately from automatic collection.
