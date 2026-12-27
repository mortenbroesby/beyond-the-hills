## Compact farmhouse
- [x] 1. Restore independent placement and check all four 3×2 orientations.
- [x] 2. Choose crop, paint, preview, confirm, clear and restore exact plots.
- [x] 3. Verify nearby helpers, one seed and one delivery.
- [x] 4. Review the compact model and replay Village controls and production in both orientations.

## Evidence
The owner superseded the 5×4 trial with this 3×2 barn. Decisions 17, 19, 20 and 27. The one-plank price remains. Tasks 5–8 supersede the starter plots and six-square expansion trial.

- `dotnet run --project Tests -c Release` passed 121 groups. FieldOrderChecks exercises a missing corner, stale confirmation, mixed planting, interruption, a resting harvester, a neighbouring helper and one returned seed. OrientationChecks and SoilChecks cover rotations and growth.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh` and `ValleyBuild.Mac`. Mac player scenarios `workplaces`, `fields`, `farm-staff`, `soil` and `bread-shift` passed at 390×844 and 844×390. The fields replay paints an L, undoes a tap, confirms, recovers and completes eight deliveries.
- [Barn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/Farm0.png) · [Painting](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldPlan.png) · [Orders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldOrders.png) · [Harvest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldHarvest.png).
- Physical phone gestures, WebGL and owner visual acceptance remain open. No manual deployment.

## Work the land
- [x] 5. Replace starter plots and fixed masks with designated squares and independent preparation, growth and repeat state.
- [x] 6. Dispatch two workers by default, support changing staffing and shared jobs, and replay the delegated village economy.
- [x] 7. Show reach, markers, tilled rows, progressive fences, work tools and field status.
- [x] 8. Verify large fields, release, interruption and recovery, both player orientations and regression checks.

- Release simulation passed 121 groups including 46 designated squares, four tillers across restore, interrupted work, repeat planting and the 12/13 boundary. The social replay now uses seed 7 for two visits during the day-four window after the labour change. SimulationProperties passed 680 cases at seed 1739.
- Replayed the five Mac scenarios above after merging #247. [Paint](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldPlan.png), [mark](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldOrders.png), [till](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/Tilling.png) and [staff](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FarmStaff.png). The fields scenario restores partial preparation and grain in transit, then checks eight deliveries and eight returned seeds. Soil now checks actual painted squares. Crew control changes two workers to three. Physical phone and WebGL visual acceptance remain open.

- [x] 9. Use circular distance for designation, restoration and shared work. Verify the ring and cell boundaries in both orientations.

FieldOrderChecks verified the straight boundary, inside and outside diagonals, invalid saved corners and neighbour reach. The Unity Mac fields replay delivered eight harvests in [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldPlan.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldPlanWide.png). The ring follows the ground plane. Physical phone and WebGL checks remain open.
