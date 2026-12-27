## First playable cave
- [x] 1. Verify the voluntary entrance, persistent encounter, guarded strikes, retreat, defeat and one-time rewards with simulation checks.
- [x] 2. Add original rooms, trolls, spear, chest, movement and combat tells in the established 3D style.
- [x] 3. Connect the rumour, controls, live village time, pause, recovery and player guide.
- [x] 4. Check portrait and landscape, review captures and record evidence and remaining acceptance.
- [x] 5. Exercise the five-room route with and without the spring, verify optional drops with a full pack and inspect spacing at the chest and in combat.

## Later milestones for separate proposals
- [ ] Compare forging and buying a sword, visible armour, skill practice, healing and a boss.
- [ ] Test varied dungeons, deeper risks, recoverable bags, enchanted loot and new workshop unlocks.

## Evidence and acceptance

Decisions 04, 05, 10, 16, 24 and 27. The 21 December follow-up expanded the cave from three rooms to five. Fighting floors now span 7.5 units per axis instead of 6. The treasure can be claimed with a full pack.

- `dotnet run --project Tests -c Release` passed 69 check groups. [Cave checks](../../../Tests/TrollCaveChecks.cs) cover the route to the ruins on every map and difficulty, remote refusal, live village time, attack timing, guard, defeat, retreat, both paths, drinking, a full pack, both drops after a return, chest payment and restored state.
- Unity 6000.3.31f1, `ValleyBuild.Mac`, `-valleyProof <folder> -valleyScenario troll-cave` passed in 1280×720 and 390×844. [Player scenario](../../../Assets/Play/Proof/TrollCaveProof.cs) includes paused combat recovery, deliberate actions, the unspent arch choice and return to a cleared cave. Reviewed [arch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveArch.png), [entry](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveEntrance.png), [warning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrollGuard.png), [ore](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrollOre.png), [two paths](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveFork.png), [spring](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveSpring.png), [chest clearance](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveChest.png) and [reward](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CaveReward.png).
- Portrait scenarios `nearby` and `dialogs` passed, including foreign-build rejection and current-build restore.
- Checked `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict`, valley and production catalogues, production tests and whitespace.

Open for player review. Can a first-time phone player spot the two routes and guard in time? Desktop captures exercise the portrait layout. Physical touch and live WebGL acceptance remain open. The spear is personal to Runa and appears in her pack header and in her hands in the cave. It occupies no work slot. No sword crafting, XP or procedural rooms in this slice.
