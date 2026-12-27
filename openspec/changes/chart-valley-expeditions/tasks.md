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
- [x] 4.2 Update the manual and controls, validate OpenSpec, recheck main ancestry and CI. Exercise published touch controls where feasible.
- [ ] 4.3 Owner playtest on phone. Can you tell what you give up by sending the baker away and where to spend the reward? Record balance feedback before archive.

## Evidence and handoff

- `dotnet run --project Tests -c Release` passed. A scout and builder worked concurrently. Tests followed all three stone seams, recalled bread, invalid provisions, takeover on both legs, steward succession at dawn, three enchanted sawmill loads followed by an ordinary one, and two ore at the hall.
- The [simulation](../../../Assets/Simulation/Expeditions.cs) owns the trip. The [chart](../../../Assets/Play/Expeditions.cs) reads its state. Directions stay fixed as the village turns. The traveller remains the same villager across a roster change. Only idle workers can be dispatched. Future work could let players queue a busy specialist after the current load.
- Manual balance review stays open. Look for an incentive to choose the grove over supper, whether the ore trip makes the personal mine redundant, and whether the player recognises the three landmarks at phone scale. Separate hero careers, multiple parties and combat remain outside this trial.
- `Tools/unity-batch.sh` with `ValleyBuild.Mac`, then the packaged game with `-valleyProof` at 390 × 844 and 1280 × 720 passed both openings. [Pick a hero](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/AdventureMap.png), [watch stone return](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SlateRidge.png) and [restore ore in transit](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/IronTor.png). The player rejected a changed pack and a foreign build, preserved both journey legs, paused through four turns, resumed personal play and checked the keeper and first harvest.
- `openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` passed.
- [Main CI](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50626881207) and [publication](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50627674876) passed at `b458bfc`. On v1.0.32, Chrome at 390 × 844 with emulated touch reached Village → More → Adventure map. [Missing bread](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GroveCost.png) disabled dispatch. Switched from Marta to Erik, recalled him with three seams intact, then dispatched again. [Followed Erik home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ScoutReturn.png) and checked hall stone rose from two to three. A fir partly covered him near the ridge. Confirm the sightline and touch targets on a physical phone before acceptance.
