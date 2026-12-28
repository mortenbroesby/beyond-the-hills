## First three in delivery order

- [x] 1. Capture replay. Separate input, simulation outcomes, notifications, session timing and presentation. Verify pause, batching, restore and ordinary play.
- [x] 2. Split the packaged proof into named scenarios covering farming, construction, commerce, exploration, recovery and resident controls. Check focused selection and rejection, frame and capture parity and run both layouts.
- [x] 3. Extract clock and worker policies, test them directly and compare full replay, simulation and packaged proofs.

## Follow-up choices

- [ ] 4. Trial an isolated NUnit or Unity Test Framework case alongside the existing runner. Compare reliability, timing and player coverage.
- [ ] 5. Record the owner decision after the [UI Toolkit and screen reviews](../../engineering.md#ui-toolkit). The [Settings pilot](../pilot-toolkit-settings/tasks.md) is complete. Track Input System and localization only under [consolidation 8–9](../consolidate-valley/tasks.md#p2--future-decisions). Retain owner selection before visual changes.
- [ ] 6. Check remaining coverage of [building costs and research](../../../Economy/README.md) before extending validated authoring to items, equipment, professions, trade and difficulty. Check each domain with valid and invalid edits.
- [ ] 7. Decide whether terrain chunks, pooling or mesh changes warrant a trial. Share the [packaged baseline](../../engineering.md#performance-comparison) with [simulation 8](../streamline-village-simulation/tasks.md#future-work-outside-this-implementation). Verify crossings, restarts, retained memory and all four bearings on Mac and Web.
- [ ] 8. Review remaining production, inventory and daily-life dependencies as new features land. Extract only rules that can be tested independently.

## Verification

Run the following from the repository root in a clean base and again on the change. Use distinct output paths and compare with `cmp`.

```sh
dotnet build Tests -c Release
export DOTNET_TieredCompilation=0
dotnet Tests/bin/Release/net8.0/Tests.dll --settlement-trace > "$TRACE"
dotnet Tests/bin/Release/net8.0/Tests.dll
```

- Loop at `b45883b` matched all 144 records from `f5bed86`. Paused advances, the active study when a queued topic starts, supper and bakery notices after restore are covered in [SettlementChecks](../../../Tests/SettlementChecks.cs).
- Before and after splitting the runner at `319845c`, both Mac layouts passed with the same 271 capture names per layout. Compared every numbered case body after normalizing indentation, the hold action and moving the terminal pass check into the runner. All 357 matched. The comparison covers case contents and capture names, not pixel equality.
- Integrated village trades at `c5e1772` and public chests at `38901c8`. Rebuilt a clean trace for each base with its own Tests and Assets/Simulation. After extracting the clock and worker policy at `eb31d9b` and integrating chest rules at `a43d0a6`, each comparison matched its corresponding 144 records byte for byte. All 366 updated case bodies matched the latest base. Direct tests cover invalid time, fractional resume, ordered ties, controlled residents, guests, reserved haulers and staged crews.
- Use the [Mac proof command](../../../README.md#build-and-check) with Unity 6000.3.31f1, separate capture folders, `-screen-fullscreen 0` and `-screen-width` / `-screen-height` at 1280×720 and 390×844. The full journey shares state across chapters. Focused runs start fresh and cannot substitute for that journey.
- Both full Mac layouts passed on the combined code with 280 captures each, including trades and chest recovery. At 1280×720, `-valleyScenario crew`, `studies` and `residents` each exited zero with their own scenario marker. An unknown name exited one. No focused run emitted the full pass marker.
- Staged coverage and validation use `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main`. See the implementation PR for additional Web verification. Next question is whether a small independent test benefits from a framework without adding a slower mandatory path.

## Second pass · decisions 04, 11, 12, 27 and 28

- [x] 9. Record baseline and verify stable HUD bindings, toolbar and inspector behavior.
- [x] 10. Separate command consumption and simulation timing. Verify shortcuts, stale targets and pause.
- [x] 11. Extract and test independent settlement policies. Compare replay bytes.
- [x] 12. Verify Mac and Web controls, measure costs, record limitations and assess Unity candidates.

### Second pass evidence

- The stock identity check first failed on the old HUD. In the packaged `dialogs` scenario a plank change now preserves the Build button, count elements and unchanged stone text. A Toolkit submit cannot pause during presentation or repeat on a second consume. A stale demolition request is discarded and cancelling a valid request preserves selection. The inspector still composes descriptive text. Specialist overlays retain their existing handling.
- The simulation keeps its step order and serialized state. [Direct policy checks](../../../Tests/SettlementPolicyChecks.cs) cover partial stacks, atomic overflow rejection, packed and short meals, research eligibility, builder preference, construction, mill gifts and delivery reservations. Run the Release commands above. Both 144-record comparisons matched byte for byte, first against `022aaa0` and again against `5d52be0` with field orders. Each comparison used that base's own Tests, Assets/Simulation, Maps and Economy. The integrated .NET suite passed.
- Both full Mac layouts passed with matching sets of 300 capture names, including field orders, the new command checks, same-build recovery and foreign-build rejection. Spot-checked the portrait village and field inspector. On the ordinary Web build, run `node Tools/screens-web.cjs` with Chrome and the player at port 8819. Desktop and emulated phone passed. The desktop comparison of B and Build uses the nonempty heading lettering mask because comparing the full translucent crop picked up differences even when both showed the same catalog. Real phone hardware remains untested.

### Mac measurement

Use the [profile procedure](../measure-valley-runtime/baseline.md) with ProfileMac, Unity 6000.3.31f1, 1280×720. Compare `022aaa0` and `6afe292`, before policy extraction and field orders. Both used the default resident, 300 idle seconds, 60 travel seconds, 20 crossings, 20 saves and ten restarts. These runs do not establish costs for the village toolbar, the final integrated build or Web.

| Metric | Before | HUD and commands |
| --- | ---: | ---: |
| Idle median allocated bytes per frame | 988 | 788 |
| Travel median allocated bytes per frame | 988 | 788 |
| HUD-only median bytes per frame, 180 samples | 988 | 788 |
| Idle frame p95 in ms | 33.825 | 38.338 |
| Travel frame p95 in ms | 31.943 | 60.363 |
| Crossing frame p95 in ms | 45.827 | 194.892 |
| Idle simulation p95 in ms | 0.345 | 0.400 |
| Save p95 in ms | 77.812 | 1175.939 |
| Managed bytes after restart 10 minus restart 0 | −8,192 | +28,672 |
| Unity allocated bytes after restart 10 minus restart 0 | +520 | −24 |

Both endpoint snapshots succeeded. Endpoint differences alone cannot establish leak freedom. Concurrent builds and tests put uneven load on this laptop, particularly during travel and saving. The allocation result repeated in the HUD-only window. The timing regression needs a quiet rerun on matched builds before attributing it to a subsystem or claiming a speedup.

### Unity evaluation

1. Keep the existing UI Toolkit module. The retained controls fit the current document. The next small trial should exercise the same pause, cancellation and stale selection cases in Unity Test Framework and compare feedback time and reliability with the packaged scenario. Keep plain .NET for settlement replay.
2. Consider Input System if a recorded mouse or phone gesture fails. Test a drag crossing a button, pinch cancellation, keyboard focus and the first tap after a modal against today's input path. Try Localization on one English and Danish inspector when translations are ready, including long labels at 390 pixels.
3. Recheck crossings and saves under stable load before considering Jobs or Burst. The simulation samples provide little reason to move Town to ECS. Keep the existing route heap and map imports. Revisit Addressables if measured loading or asset residency becomes the constraint. No new dependency was installed or benchmarked here.
