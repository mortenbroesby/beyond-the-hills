- [x] 1. Check real visits, blocked and busy residents, return, identity and repeat conversation.
- [x] 2. Check both solo difficulty choices, effort, shelter, food, recovery, pending actions and autonomous care.
- [x] 3. Check shift, purchase, barter, deferred errand, reward and both friendship outcomes.
- [x] 4. Integrate controls and save validation. Prove a return visit, recovery, ownership and consequences in the player.
- [x] 5. Verify simulation, ordinary starts, maps, OpenSpec and evidence. Record gaps.
- [x] 6. Check optional surplus fish at the hall, protected portions, revocation and resuming personal control.

## Evidence · 26 December 2026

Decisions 08, 16, 18, 19, 27, 28 and 30. OpenSpec first in 141c604 and the optional sharing rule in 0387579. Initial checks failed against missing visit, care and shift behaviour.

- Passed the full Release simulation suite with `dotnet run --project Tests -c Release`. [Guests](../../../Tests/InnGuestChecks.cs) cover occupied workers, two evenings, absence, blocked paths, a replacement worker and recovery. [Needs](../../../Tests/RunaCareChecks.cs) cover Easy and Normal, warnings, free recovery, mid-stride handoff, reserved fish and revocation. [Inn work](../../../Tests/LanternDayChecks.cs) covers payment, interruption, barter, depleted stock, both outcomes and one reward.
- Passed `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py 71b0d25` against the verified main base, and `openspec validate --all --strict`.
- Unity 6000.3.31f1 Mac build, `ValleyBuild.Mac`, scenario `lanternday`, 1280 × 720 and 390 × 844. Followed Normal from the first morning through the hall. The scenario reclaims planning, walks to the inn and sleeps via simulation calls. It uses player controls to earn three coins, buy stew, invite Erik twice, light the trading post lamp, collect five coins, befriend Edda and choose cheaper stew. The first run exposed a retained guest selection on the second night. Fixed the picker and replayed both sizes. Saved mid-shift and during autonomous eating, resumed with the correct purse and snacks, and rejected a foreign build.
- [Portrait and controls](../../../README.md#runas-day) · [Wide view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternDay/Needs.jpg) · [Edda’s reply](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternDay/Friend.jpg). Health 22 on day four in the scripted journey reflects deliberately missed meals. Review how much warning to give before sleep and waiting. Normal protects a route to recovery and stops at one health.
- Easy, gift, barter, spare fish consumption and higher pay are simulation checks. Physical touch, WebGL, balance and owner acceptance remain open. No pre-hall workforce, family mystery or Hard tuning. The merchant is a visiting character at the table, with one authored errand. This trial uses Edda’s own kitchen for the friendship decision.
