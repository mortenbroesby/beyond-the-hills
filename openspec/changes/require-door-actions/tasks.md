## Door actions and timber
- [x] 1. Check movement, threshold taps and deliberate entry and exit, then change the shared controls.
- [x] 2. Verify empty, single and full rack views and transfers, then clarify timber counts and models.
- [x] 3. Check rendered controls, openings, recovery and replay in the packaged player and simulation.

## Verification · 31 December 2026

Packaged Mac Proof player. Run `chest-scale`, `rack-transfers`, `hall`, `dock` and `runa-pace` with `-valleyScenario` at each size. All passed. Portrait also passed `homes`, `homestead`, `cabin-life` and `hearth`. The last proof-only revision checks identical Enter and Exit rectangles and exercises both rack targets.

| View | Enter | Exit | Anchor |
| --- | --- | --- | --- |
| 390×844 | [Hall lane](../../../captures/DeliberateDoors/Lane.jpg) | [Open hall](../../../captures/DeliberateDoors/Resting.jpg) | First action beside the stick, above Pack |
| 844×390 | [Hall lane](../../../captures/DeliberateDoors/WideLane.jpg) | [Open hall](../../../captures/DeliberateDoors/WideResting.jpg) | Upper left of lower right dock |
| 1280×720 | [Hall lane](../../../captures/DeliberateDoors/DesktopLane.jpg) | [Open hall](../../../captures/DeliberateDoors/DesktopResting.jpg) | Bottom row after Actions |

The phone stick stayed at the lower left through idle, [drag](../../../captures/DeliberateDoors/RoomDrag.jpg) and [release](../../../captures/DeliberateDoors/RoomRelease.jpg) before and after founding. Checked [entry](../../../captures/DeliberateDoors/Entering.jpg), [mill](../../../captures/DeliberateDoors/MillEntry.jpg), room turns, threshold taps, pack return, exit and pace restoration.

The old stock captures caught the roof during entry. After full reveal the default portrait crop also missed the first billet on the left. Fill from the right and frame both racks on inspection. Compared [empty](../../../captures/DeliberateDoors/EmptyRacks.jpg), [one](../../../captures/DeliberateDoors/FirstLog.jpg), [take one from sixteen](../../../captures/DeliberateDoors/HallLogs.jpg) and [return it](../../../captures/DeliberateDoors/StockedHall.jpg) including [landscape](../../../captures/DeliberateDoors/WideStocked.jpg). Done restores walking zoom.

`dotnet run --project Tests -c Release` passed including save recovery and replay. No simulation or save changes. Run `openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` for coverage. Physical phone and WebGL acceptance remain open.
