- [x] 1. Verify connected movement, dodge, counter, defeat, restore and rewards in simulation.
- [x] 2. Integrate shared steering, room collision, cave follow, landmarks and warnings.
- [x] 3. Exercise player controls and encounters in landscape and portrait, update the guide and record limits.
- [x] 4. Check intermediate walk frames, turns and stop behaviour.

## Evidence

- Decisions 04, 08 and 27. The old cave and cottage routed movement through a tap-only branch. Cave presentation sampled integer ticks directly. In rooms, a zero-time frame snapped to the next cell and the stride switched to idle at each cell boundary.
- `dotnet run --project Tests -c Release` passed 79 checks including direct and spring routes, steering takeover and release, blocked destinations, dodge, counter, retreat, full pack, save and recovery, and single-payment treasure.
- Unity 6000.3.31f1 Mac player with `-valleyScenario interiors` and `-valleyScenario troll-cave` passed at 1280×720 and 390×844. The room proof projects the same stick input through four bearings, walks from the cottage door, stops and taps back. The cave proof checks movement halfway between ticks, both fights, the spring, paused restore and the chest. A portrait projection at the edge of the chest initially failed. Taps on that footprint now approach the near side.
- [Branch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveFork.png), [spring](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveSpring.png), [warning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrollGuard.png), [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrollGuardPortrait.png) and [treasure](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveChest.png). See [player guide](../../../README.md#the-troll-cave).
- The Mac proof drives the steering method. A physical phone still needs a two-thumb playtest and owner feedback on combat timing and animation. The new cave is one authored map with two encounters. No random floors or additional weapons.
- The full 1280×720 Mac player proof passed. Cumulative OpenSpec coverage and all 108 strict validations passed.
