## Compact farmhouse
- [x] 1. Restore independent placement and check all four 3×2 orientations.
- [x] 2. Choose crop, paint, preview, confirm, clear and restore exact plots.
- [x] 3. Verify nearby helpers, one seed and one delivery.
- [x] 4. Review the compact model and replay Village controls and production in both orientations.

## Evidence
The owner superseded the 5×4 trial with this 3×2 barn. Decisions 17, 19, 20 and 27. The two starter plots and one-plank cost remain. Six extra squares are available within six tiles of the door.

- `dotnet run --project Tests -c Release` passed 121 groups. FieldOrderChecks exercises a missing corner, stale confirmation, mixed planting, interruption, a resting harvester, a neighbouring helper and one returned seed. OrientationChecks and SoilChecks cover rotations and growth.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `ValleyBuild.Mac`. Mac player scenarios `workplaces`, `fields`, `farm-staff`, `soil` and `bread-shift` passed at 390×844 and 844×390. The fields replay paints an L, undoes a tap, confirms, recovers and completes eight deliveries.
- [Barn](../../../captures/Farmstead/Farm0.png) · [Painting](../../../captures/Farmstead/FieldPlan.png) · [Orders](../../../captures/Farmstead/FieldOrders.png) · [Harvest](../../../captures/Farmstead/FieldHarvest.png).
- Physical phone gestures, WebGL and owner visual acceptance remain open. No manual deployment.

## Work the land
- [ ] 5. Replace starter plots and fixed masks with designated squares and independent preparation, growth and repeat state.
- [ ] 6. Dispatch two workers by default, support changing staffing and shared jobs, and replay the delegated village economy.
- [ ] 7. Show reach, markers, tilled rows, progressive fences, work tools and field status.
- [ ] 8. Verify large fields, release, interruption and recovery, both player orientations and regression checks.
