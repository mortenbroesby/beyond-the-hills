## Delivery
- [x] 1. Test protected spending, visitors, eligibility, explicit acceptance and recovery.
- [x] 2. Integrate the square, both modes, portrait, ninth diner and guide. Check the visible result.
- [x] 3. Run simulation, strict validation, coverage and packaged checks. Document remaining acceptance.

## Evidence
The simulation builds five cottages, checks protected timber, turns down a gathering with only three hands, waits for enough food and rechecks the bed and food before consent. Both planner and resident welcomes keep Runa last. A second invitation is rejected after restore and the following dawn.

A five-cottage rehearsal initially left the square empty while an earlier house visit was in progress. The square now gets the first leisure slot. The packaged square scenario checks two neighbours at the square, the waiting visitor, Runa's welcome, same-build recovery and a ninth diner. The planner path also runs in simulation.

## Player acceptance
Select a finished hall, build the square and leave one more bed and supper portion than the current population needs. Inspect the hall after dawn. Try the welcome in Village or walk to the hall as Runa. Check the household and next supper under Meals and homes. Judge the frequency of gatherings in a busy production village. The visitor waits at the square without a journey from the valley edge. Further immigration and independent square placement remain open.

## Verification
- `dotnet run --project Tests -c Release` passed 77 groups. The generated checks passed 680 cases at seed 1739.
- `openspec validate --all --strict` passed 95 items. `python3 Tools/check-openspec.py origin/main`, generated catalog checks and four production tests passed.
- Unity 6000.3.31f1 Mac build with the integrated Marta model passed `-valleyScenario square` at 390×844 and 844×390. Reviewed the square, Welcome Astrid and nine-diner captures. No hosted or physical phone acceptance.

## Village economy roadmap · 3a

- [x] 3a.1 Share supper and reserve calculations with a read-only guest projection. Check bunk cancellation and delivery, building completion, food rounding, packed supper, role, restore and actual acceptance.
- [x] 3a.2 Open the forecast in Village and in person. Check cancellation, a blocked invitation and explicit acceptance at phone and desktop sizes.
- [x] 3a.3 Check the simulation, Village Lab and replay, strict scope, guide and roadmap evidence. Keep growth pacing for the owner.

- Release simulation passed. The ninth diner required five loaves or four plus one fish. Packed food covered tonight without changing the square's stored food requirement. Planned cottage beds, cancelled bunks and delivered bunks stayed separate from current beds. The post-welcome household matched its projection after restore.
- Mac scenarios `square` and `population` passed at 390×844 and 1280×720. [Ten beds planned](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PreparingSquare.png) granted no early places. [Four loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortWelcome.png) blocked confirmation. Back retained Astrid, [five loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/GuestPreview.png) allowed Runa to accept at the door, and the saved valley fed nine. Planner confirmations grew to 16.
- Eight five-day Hard Village Lab comparisons against 2b.ii matched on all daily outcomes except state digests. Replay verified all eight and five lab tests passed on the final simulation. A preliminary replay correctly rejected an edit made during its run.
- Verify public navigation after publication. Physical touch and owner feedback remain open. Next review the household growth trial before making arrivals standard.

## Village economy roadmap · 3b

- [x] 3b.1 Test matched household trials and implement automatic arrivals, visitor reservation, food, bed, growth, role, validation, save and replay.
- [x] 3b.2 Show households, the growth rule and eligibility in the player, keep children outside jobs and exercise both layouts and roles.
- [x] 3b.3 Run comparisons, update evidence and roadmap, validate OpenSpec and verify publication.
- [ ] 3b.4 Review pacing with the owner before adopting standard timing.

- The 21 December owner choice was automatic arrivals with secure food and beds. A village-level trial controls these provisional values. An adult waiting at the square keeps their invitation. The game has no child rig. Children are at home in the cottage and Meals and homes until adulthood.
- Release simulation including `--families` exercised visitor priority with one bed remaining, insufficient stored meals, missed supper, demolition and rehousing, duplicate identity rejection, stopping, save and replay. Matched real-day copies with ten loaves and a waiting guest fed eight for four loaves (off) or nine for five (on), both with eight adults. The enabled pair replayed identically.
- Eight five-day Hard Village Lab defaults compared against 3a matched all daily fields except state digests. Replay verified all eight cases. Five lab tests passed. These opening runs have no eligible household. The matched simulation and player scenario exercise the enabled trial.
- Packaged Mac `families`, `square` and `population` passed at 390×844 and 1280×720. [First secure dawn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SecureDawn.png), [home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FamilyCottage.png), [third fed night](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/GrowingUp.png), [fourth dawn as a worker](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/NewAdult.png). This fixture grants bunks and replenishes bread to isolate timing. It retains Runa and Astrid’s pending invitation on restore. Real bunk orders have separate coverage in 3a.
- Verify public release and owner timing. The cap remains 16. Test larger settlements with equivalent openings in 3c.

[Automatic release v182 and baseline](https://github.com/mortenbroesby/beyond-the-hills/pull/157) verified the trial controls in public desktop and simulated phone Chrome. Owner pacing and hardware touch remain open.
