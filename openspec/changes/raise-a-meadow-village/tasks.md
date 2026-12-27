## Raise a Meadow village

- [x] 1. Start with a failing transition check for a relocated shelter, nonzero seed and two named residents. Prove refusal before unloading and once-only transfer.
- [x] 2. Route work and planner decisions around the chosen gate. Follow timber to a sawmill, a plank back to the hall and a local road. Cover ordinary starts.
- [x] 3. Connect the costed choice, delegation, personal life and return controls. Compare arrival and active crew with an integrated Mac proof and recover mid-build and after delivery.
- [x] 4. Run the [relevant checks](../../../README.md#build-and-check), cumulative coverage and strict OpenSpec validation. Record screenshots, limits and owner questions before acceptance.
- [x] 5. Finish a promised meal with shared fish after founding. Check gate consent, personal portions, duplicate refusal and the remembered favour.

## Evidence · 26 December 2026

- Decisions 01, 11, 12, 17, 18, 19 and 27. The existing worker return path walked east toward (0,1) from a yard near (-35,2). [MeadowEconomyChecks](../../../Tests/MeadowEconomyChecks.cs) follows a new plank back to (-35,3) under manual and delegated planning. [CommunityChecks](../../../Tests/CommunityChecks.cs) covers relocation, stock, actual catches, two workers, supper and recovery. No separate pre-implementation failure log was retained for task 1.
- Passed `dotnet run --project Tests -c Release`, `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py 417e93b` (verified main base), and `openspec validate --all --strict`.
- Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyScenario meadow`, 1280 × 720 and 390 × 844. [Arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Community/Together.jpg), [optional order in portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Community/Portrait.jpg), [building](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Community/HallWork.jpg), [restored workshops](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Community/NewVillage.jpg), [personal supper](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Community/VillageSupper.jpg). The scenario uses the buttons to cancel, reopen and appoint Marta. It resumes the build, reclaims planning and orders the two workshops directly through the simulation. It restores after delivery and checks the ordinary start.
- Physical touch, WebGL and owner acceptance remain open. The next design question is whether sending the letter should fix the site or whether the player should still be able to move until the hall order. The current letter states the commitment. The two loaves and timing of the handover are tuning choices.

- [x] 6. Check search and chart bearings for halls west, east and directly in line with the cabin. Keep the existing reward location.

The review correction shares the chart offset between the reveal and the completed card. The focused Release suite (`--solo-journey`) passed for all three hall bearings, including the case where the search points east and the chart points west.
