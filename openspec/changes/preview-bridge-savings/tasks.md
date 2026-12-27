## 1. Bridge choice

- [x] 1.1 Test no early crossing, no improvement, shorter routes, changed site layout and completed bridge after restore.
- [x] 1.2 Implement forecast and check player placement on desktop and phone layouts.
- [x] 1.3 Record matched delivery evidence, Lab replay, simulation and OpenSpec. Update the roadmap.
- [x] 1.4 Verify review and automatic public release.

## Meadow comparison

Run `dotnet run --project Tests -c Release -- --bridge-walk`. Seed 7, staged built hall, bridge at row −9 and a far bank quarry at (13,8) facing west. Row −12 saved nothing. Row 6 reduced the hall walk from 31.1 to 13.6 simulation seconds, or 37.3 to 16.3 at 1×. The simulation compared serialized state before and after the preview, restored the in-progress bridge and checked the finished route. A separate pair of identical single-worker starts with the shortcut absent or finished delivered 2 versus 6 stones over 72s at 1×. The comparison excludes bridge construction and assumes no competition for storage. It establishes a reason to compare rows. The long-term incentive for the first crossing remains open.

Mac bridgegain passed at 390×844 and 1280×720. [First span](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FirstCrossing.png), [saving](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BridgeSaving.png), no saving, confirmation, restore and completion. The first staged player attempted an Easy save without its fixed crossing. Corrected the fixture to Normal with an existing hall. Stoneplots and orientation also passed both layouts. Physical phone untested.

The full simulation passed 95 groups. Village Lab winter.json extended to all four maps, seeds 7 and 17, Normal mayor 56 days, replayed. Each run and each of the eight Hard opening.json runs matched the previous release's full run records. Five Lab tests passed.

[Review and v197 verification](https://github.com/mortenbroesby/beyond-the-hills/pull/172) checked the public preview and Runa handoff at 22f129d.
