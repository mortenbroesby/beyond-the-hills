## First three in delivery order

- [x] 1. Capture replay. Separate input, simulation outcomes, notifications, session timing and presentation. Verify pause, batching, restore and ordinary play.
- [x] 2. Split the packaged proof into named scenarios covering farming, construction, commerce, exploration, recovery and resident controls. Check focused selection and rejection, frame and capture parity and run both layouts.
- [x] 3. Extract clock and worker policies, test them directly and compare full replay, simulation and packaged proofs.

## Follow-up choices

- [ ] 4. Trial an isolated NUnit or Unity Test Framework case alongside the existing runner. Compare reliability, timing and player coverage.
- [ ] 5. [Title Settings pilot and evidence](../pilot-toolkit-settings/tasks.md) complete. Follow the [UI Toolkit rollout](../adopt-grouped-interface/tasks.md). Independently compare Input System on touch and mouse and Localization on Danish and English. Record the owner decision before changing visuals.
- [ ] 6. Extend validated authoring to building costs and research, then items, equipment, professions, trade and difficulty. Check each domain with valid and invalid edits.
- [ ] 7. Profile crossings and restarts before comparing chunks, pooling, mesh changes or Jobs and Burst. Verify four bearings, Mac, Web and retained memory.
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

- [ ] 9. Record baseline and verify stable HUD bindings, toolbar and inspector behavior.
- [ ] 10. Separate command consumption and simulation timing. Verify shortcuts, stale targets and pause.
- [ ] 11. Extract and test independent settlement policies. Compare replay bytes.
- [ ] 12. Verify Mac and Web controls, measure costs, record limitations and assess Unity candidates.
