## The miller’s return

- [x] 1. Start with a failing story check. Establish both destinations and protect paths and ordinary starts.
- [x] 2. Carry the favour through recovery and founding. Test consent, timber, a single gift, grinding, full pack and hall transfer.
- [x] 3. Connect the journey and village controls and render both states with existing models.
- [x] 4. Exercise a Mac player journey, review captures and record remaining limits. Run simulation, terrain and scoped OpenSpec checks before integration.

- [x] 5. Exercise the village route with a stocked timber yard and no mature fir available. Take a single log at the gate and use it to repair the wheel.

## Evidence · 26 December 2026

Decisions 08, 11, 16, 18 and 27. The first story check could not compile against the previous Town. The original ground allowed walking through (5,−8). [MillGroundChecks](../../../Tests/MillGroundChecks.cs) now covers access, placement, bridges, invalid saves and ordinary starts. [MillStoryChecks](../../../Tests/MillStoryChecks.cs) starts the story before founding, resumes it with the same people and transfers two sacks to shared stock. A full pack leaves the order at the mill.

Passed `dotnet run --project Tests -c Release`, `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py 0f3bdd4` against the verified main base and `openspec validate --all --strict`. Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyScenario millstory`, 1280 × 720 and 390 × 844. [Desktop captures](../../../README.md#the-millers-return) and [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/Portrait.jpg).

The first player run found no ripe fir. The revised proof follows the previous village proof through the first plank, leaves the letter unanswered, returns to take it and uses a stocked woodcutter. It verifies one log spent, a visible wheel, a cleared upstream hub, recovery mid-order, news for Signe and two sacks in the hall after reload. The inherited proof places the two workshops through simulation calls. The new actions use player controls. Physical touch, WebGL and owner acceptance remain open. Next question for the owner is whether a nearby hall should earn regular deliveries or whether the walk is part of the appeal.
