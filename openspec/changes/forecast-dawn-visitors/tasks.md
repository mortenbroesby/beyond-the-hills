## 1. Forecast arrivals
- [x] 1.1 Characterize the missed dawn and compare ordinary interventions with waiting.
- [x] 1.2 Reuse food accounting in all three views and preserve current guest consent.
- [x] 1.3 Check both player layouts, simulation replay, Lab and UI guidance and update the roadmap.
- [x] 1.4 Verify review, remote main and automatic release.
- [x] 1.5 Verify low and sufficient bakery orders, direct inspection without mutation and the next invitation.

## Stage 3c.vi evidence

Run the Release Tests project with --crown-welcome. On Normal Stone Crown with heating enabled, take the first crossing on day 42 and welcome willing guests whenever eligible. At day 70 both branches had 32 beds and 39 flour. Seed 7 had 29 residents and 12 bread. Seed 17 had 27 residents and 11 bread. Copy each checkpoint and change only the bakery order. Replay the first dawn after the change from a serialized copy.

| Bakery target | Seed 7 | Seed 17 | Missed portions to day 85 |
| --- | --- | --- | --- |
| Auto (20) | Stayed at 29 | Stayed at 27 | 0 |
| 32 | Full on day 73 | Full on day 75 | 0 |

Both raised targets had a visitor on day 71. A target is a stopping rule. It cannot supply missing flour or guarantee delivery. These two examples do not establish an optimum for every village. Keep default orders and invitations unchanged.

Release simulation passed 104 groups. The --space-trial and household checks cover packed meals, mixed food, stored food after service, waiting guests and active oven limits. Village Lab matched all daily records on 4ae2165 for 448 Normal and 40 Hard days. All eight Normal cases replayed and five Lab tests passed.

Packaged Mac gueststores, square, growth and space passed at 390×844 and 1280×720. After independent review, gueststores repeated both layouts via the hall, Meals and homes, Families and Growth. It opened the orders unchanged, raised the target, restored the save and explicitly welcomed the waiting guest. See [square](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DawnGap.png) and [Growth](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RaiseTarget.png). Physical phone and owner assessment remain open.

[Reviewed and merged #200](https://github.com/mortenbroesby/beyond-the-hills/pull/200) as 04baf3d. Automatic v225 verified on both domains. Desktop and phone-sized Chrome showed 22 beds and readiness for a dawn guest after crossing.
