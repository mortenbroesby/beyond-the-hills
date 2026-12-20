- [x] 1. Check initiative, stewardship, handoffs, costs, manual override and save behaviour in simulation.
- [x] 2. Open in village view, connect zoom and selection, expose planning and guidance, replace the role fork and dismissal.
- [x] 3. Check both player layouts, optional lessons, construction, manual harvest and same-build recovery. Update the manual and player roadmap.
- [ ] 4. Review the handback and camera feel on a physical phone with the owner.

## Verification

- Unity 6000.3.31f1, `ValleyBuild.Mac`, packaged `-valleyProof` passed at 1280 × 720 and 390 × 844 before the discoveries merge. Includes same-build recovery, foreign build rejection, four harvest bearings, manual planning and autonomous harvest while building.
- `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict` passed after integrating `7513155`.

- Phone layout at 390 × 844. [Village](../../../captures/PhoneVillagePlan.png) · [Resident](../../../captures/PhoneResidentWork.png)
- `dotnet run --project Tests -c Release` passed 43 groups after the discoveries integration. Tested a full day across all four maps and three difficulties, saving after gathering, automatic harvest and construction, deliberate movement and choosing the steward. Separately verified a hand-planted crop stays untouched alongside a guided bed.
- [Setup](../../../captures/ValleySetup.png) · [Construction](../../../captures/VillagePlan.png) · [Gathering seed](../../../captures/ResidentWork.png) · [Settings](../../../captures/Settings.png)
- The current trial gives the active resident one garden routine. Compare Hold and Carry on gardening on a real phone before deciding how much initiative other activities should have.
