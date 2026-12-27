## Neighbours in River Meadow

- [x] 1. Start with failing checks. Match idle pairs with a place, route and reason. Protect work, supper and ordinary starts.
- [x] 2. Remember shared breaks, personal conversations and friendships by resident identity. Cover interruption, departure, repeat visits, saves and invalid data.
- [x] 3. Connect the village letter, profiles, inspection, follow, walk and conversation controls. Verify in the Mac player.
- [x] 4. Review the diff, run simulation, terrain and scoped OpenSpec checks and record captures and limitations.

- [x] 5. Check the revised follow view on desktop and in portrait. Identify both participants and their shared destination.

## Evidence · 26 December 2026

Decisions 08, 11, 18, 19 and 27. The first checks failed to compile against missing friendship and meeting APIs. [Friendship checks](../../../Tests/FriendshipChecks.cs) cover real time together, interruption, both directions, repeated days, greetings, roster shifts and departures. [Walk checks](../../../Tests/NeighbourWalkChecks.cs) exercise a larger test roster, interests, companion preference, the two-person reserve, appointments, inaccessible gates, route changes, demolition, supper and ordinary starts.

- Passed `dotnet run --project Tests -c Release`, `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py 730c91c` against the verified main base and `openspec validate --all --strict`.
- Native Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyScenario friends` at 1280 × 720 and 390 × 844. The proof follows the Meadow journey through a plank delivery, pauses the two workshops, releases automatic hauling and commissions a cottage via simulation calls. The player opens the letter, speaks to Marta, suggests a walk, follows Erik, restores at the door, returns the next day and opens a profile from the inspector. [Profiles and follow view](../../../README.md#meet-your-neighbours) · [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Friends/Portrait.jpg).
- The first capture hid the pair behind the inspector. The revised view places the panel to the side or frames their feet above it. Both actors turn towards each other without moving their logical positions.
- Adult villagers use four interest profiles. Two shared days count as friends and four as close friends. Physical touch, WebGL and owner acceptance remain open. Next design question is whether friendships should affect anything beyond visiting preferences and dialogue.
