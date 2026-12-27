## 1. Regional offers

- [x] 1.1 Test eligibility, cancellation, shortages, quota and replay.
- [x] 1.2 Implement merchant pickup, trade accounting and validation.
- [x] 1.3 Check Village controls and resident separation on desktop and phone layouts.
- [x] 1.4 Compare Village Lab, simulation and update delivery evidence.
- [x] 1.5 Verified [review and public release](https://github.com/mortenbroesby/beyond-the-hills/pull/174) on v199, fd1ac4d.

## Evidence

- Release simulation passed 96 groups plus the pickup check in RiverCraftChecks. Seed 7 on four Normal maps completed the first plank export on day six after five days of mayor planning. The targeted run also checked both directions, active construction, timber, full storage, cancellation, restore, withdrawal of supplies, day rollover and invalid timer.
- Village Lab compared eight Normal 56-day runs with replay and eight Hard openings to v198. Unordered villages matched except for dawn state hashes after adding the pickup fields. Five Lab tests passed.
- Mac offers and rivercraft passed at 390×844 and 1280×720. The player scenario uses staged study and supplies, calls and cancels, restores en route, waits for suppers, settles and checks that Runa keeps the personal board. [Phone controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RegionalOffers.png) and [desktop countdown](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RegionalPromise.png).
- The merchant is a timed exchange at the hall. No visible caravan or pathfinding. The journey takes 400 ticks or 24 seconds at normal speed. The two-for-one rate, one daily delivery and two-supper threshold await owner tuning. Physical phone untested.
