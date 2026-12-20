- [x] 1. Check initiative, stewardship, handoffs, costs, manual override and save behaviour in simulation.
- [x] 2. Open in village view, connect zoom and selection, expose planning and guidance, replace the role fork and dismissal.
- [ ] 3. Check both player layouts, optional lessons, construction, manual harvest and same-build recovery. Update the manual and player roadmap.
- [ ] 4. Review the handback and camera feel on a physical phone with the owner.

## Verification

- `dotnet run --project Tests -c Release` passed 42 groups. Tested a full day across all four maps and three difficulties, saving after gathering, automatic harvest and construction, deliberate movement and choosing the steward. Separately verified a hand-planted crop stays untouched alongside a guided bed.
- [Setup](../../../captures/ValleySetup.png) · [Construction](../../../captures/VillagePlan.png) · [Gathering seed](../../../captures/ResidentWork.png) · [Settings](../../../captures/Settings.png)
- The current trial gives the active resident one garden routine. Compare Hold and Carry on gardening on a real phone before deciding how much initiative other activities should have.
