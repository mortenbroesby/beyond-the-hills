## Walk to the dungeon

- [ ] 4. Check travel, blocked remote entry, busy states, restore and retreat.
- [ ] 5. Replace the shortcut with a marker on both maps and ordinary travel to the arch.
- [ ] 6. Exercise player routes and update the guide and decision record.

## Superseded direct-entry trial

- [x] 1. Check direct entry across starts, persistent progress, guarded walking entry and active scout custody.
- [x] 2. Add the chart action, availability feedback and return flow.
- [x] 3. Check portrait and landscape, restoration and existing encounters. Update player guidance.

## Verification

Decisions 04 and 27. Direct entry failed with the original arch-only check. The new action uses available Runa without changing outdoor coordinates, discovering the ruins, spending provisions or dispatching the selected scout.

- `dotnet run --project Tests -c Release` passed 79 checks including direct entry on all twelve map and difficulty combinations, returning from scouting, defeat, restore and shared progress.
- Unity 6000.3.31f1 Mac player `-valleyScenario map-dungeon` passed at 390×844 and 1280×720. The proof opens More, submits the [Adventure map](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/AdventureMap.png) and Enter dungeon controls, reloads the visit paused, retreats to Village and checks unavailability during scouting.
- Existing `troll-cave` landscape and `vault` portrait scenarios passed for the ruins entrance, rewards and warden. Live WebGL and physical phone input remain untested.
