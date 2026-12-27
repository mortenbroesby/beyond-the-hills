## 1. Control and work
- [x] 1.1 Cover control rejection, gathering, felling and work choices in simulation.
- [x] 1.2 Enforce hero assignment and replace takeover with inspection.
- [x] 1.3 Update game guidance and player checks for autonomous jobs.
## 2. Verify
- [x] 2.1 Check simulation, strict validation, coverage and Mac player in both orientations.
- [ ] 2.2 Verify touch comfort on a physical phone.
- [x] 2.3 Integrate named fisheries from #83 and verify both hut jobs and Runa’s work menu.

## Evidence

- `dotnet run --project Tests -c Release` passed 58 groups after #83. The initial gathering assertion failed before the change. Covered every map, difficulty and planning combination, blocked takeover, gathering, felling into the pack, harvest, fishing, construction and hero contracts.
- Unity 6000.3.31f1 through `Tools/unity-batch.sh`, `-executeMethod ValleyBuild.Mac`, full `-valleyProof` at 844×390 and 390×844 passed with the gameplay code in 865765d. #85 subsequently changed menu and loading art only. Cases 12–13, 337–339, 457 and 518–526 exercise Runa, invalid role saves, [forager](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/InspectForager.png), [fisherman](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/InspectFisher.png) and [work choices](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWork.png). Mid-cast restore retained the timer, inspection let it advance and one fish arrived.
- `openspec validate --all --strict`, `python3 Tools/check-openspec.py origin/main` and `git diff --check origin/main` passed. Live web and physical phone checks remain open.
