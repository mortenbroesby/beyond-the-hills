# Paths beyond the bridge · long-running plan

[Proposal](proposal.md) · [Decisions and quantities](design.md) · [Acceptance scenarios](specs/valley-expeditions/spec.md) · [Roadmap](../../roadmap.md)

At b211cb8 the fields, keeper and personal exploration worked. Biscuits ended the bakery lesson. Integrated the parallel role controls at c826e53 before implementing the first village journey.

## 1. Send one person
- [x] 1.1 Prove a free trip before construction, continued village work, physical discovery, return and depletion.
- [x] 1.2 Cover recall, personal takeover, unavailable workers, shared time and stable identity.

## 2. Give the bakery a destination
- [x] 2.1 Exchange bread for limited sawmill magic and biscuits for ore. Test shortages, interrupted loads, exhausted deposits and actual production.
- [x] 2.2 Verify checkpoint custody in both directions and reject invalid and foreign saves.

## 3. Play the map
- [x] 3.1 From the hall inspect three rumours, pick a hero, compare costs, preview and confirm a trip. Track and recall from the same world.
- [x] 3.2 Check discovery, delivery feedback, pause, rotation and return to resident play. Preserve the keeper and first harvest.

## 4. Prove the two openings
- [x] 4.1 Run the simulation and packaged Mac player in portrait and landscape. Capture scout-first and bakery-first evidence.
- [ ] 4.2 Update the manual and controls, validate OpenSpec, recheck main ancestry and CI. Exercise published touch controls where feasible.
- [ ] 4.3 Owner playtest on phone. Can you tell what you give up by sending the baker away and where to spend the reward? Record balance feedback before archive.

## Evidence and handoff

- `dotnet run --project Tests -c Release` passed. A scout and builder worked concurrently. Tests followed all three stone seams, recalled bread, invalid provisions, takeover on both legs, steward succession at dawn, three enchanted sawmill loads followed by an ordinary one, and two ore at the hall.
- The [simulation](../../../Assets/Simulation/Expeditions.cs) owns the trip. The [chart](../../../Assets/Play/Expeditions.cs) reads its state. Directions stay fixed as the village turns. The traveller remains the same villager across a roster change. Only idle workers can be dispatched. Future work could let players queue a busy specialist after the current load.
- Manual balance review stays open. Look for an incentive to choose the grove over supper, whether the ore trip makes the personal mine redundant, and whether the player recognises the three landmarks at phone scale. Separate hero careers, multiple parties and combat remain outside this trial.
- `Tools/unity-batch.sh` with `ValleyBuild.Mac`, then the packaged game with `-valleyProof` at 390 × 844 and 1280 × 720 passed both openings. [Pick a hero](../../../captures/AdventureMap.png), [watch stone return](../../../captures/SlateRidge.png) and [restore ore in transit](../../../captures/IronTor.png). The player rejected a changed pack and a foreign build, preserved both journey legs, paused through four turns, resumed personal play and checked the keeper and first harvest.
- `openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed. Next check the public build with touch input after publication.
