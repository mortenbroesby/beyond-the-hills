# Finding a home with Runa · story order

Checked boxes record delivered or verified work. P0 is the alpha release boundary. Each story builds on the previous playable result. Record the tested revision, commands, captures and limitations against each story before ticking it.

## P0.1 · Arrive on my own

- [ ] Record the decision 01 trial amendment, agree on the entry and review the proposed visual changes with the owner. Capture the ordinary opening for comparison.
- [x] Start with a failing headless test for an unclaimed valley. Enter in daylight as Runa alone with a log and axe. Walk with hints off. Advance the clock and prove no hidden crew, household demand, mayor, hall delivery or construction appears.

## P0.2 · Look for home

- [x] Cross River Meadow on foot. Approach a bank and turn back. Keep the horse and cart with the invited party.
- [ ] Compare the old meadow with a broad uninterrupted field on the same scale. Demonstrate three different accessible sites in one continuous clearing, with room for a future hall and adjacent workshops at each. Use the river, tree line and open centre as examples, never designated slots. Record footprints and a wide capture.
- [ ] Compare local observations at two sites. Accept a poor but legal position, reject water and blocked access with reasons, and cancel without changing the world. Check the simulation and preview agree after camera rotation.

## P0.3 · Spend a night on the road

- [ ] Light a temporary fire, rest through dawn and pack. Repeat at a second spot. Compare the inventory before and after each stop. Verify waiting several days never forces settlement. Check that the direct route skips this story entirely.

## P0.4 · Make this place home

- [ ] Confirm a chosen site, unpack once even on a double tap and pitch a shelter. Return after walking out of sight. Check the camp remains useful without a hall, invitation or crew.
- [ ] Try a blocked departure, then pack successfully and move to a new home. Verify one load, one camp, unchanged landmarks and no route back to a phantom gate.
- [x] Recover each stage in the same build. Check a foreign build is rejected without disturbing the current journey.

**First playable checkpoint.** Put both routes in front of the owner now. Record whether the meadow feels spacious and stopping feels different from choosing home. Do not wait for quests or settlers.

## P0.5 · Enjoy the journey

- [x] Catch a fish or gather food with personal controls, cook a simple supper at the fire and check exactly one portion changes hands. Try again without ingredients. Confirm no village store or worker is needed.
- [ ] Visit one named neighbour at an independent property, decline a favour, return to accept it and finish it before founding. Reload and verify the visible result persists. Test the property boundary and free access when camped nearby.

## P0.6 · Accept the solo alpha

- [ ] Run `dotnet run --project Tests -c Release`, `python3 Tools/valleys.py --check`, `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Compare ordinary starts across difficulties and builder choices on River Meadow, including mayor orders and restored deliveries.
- [ ] Follow [Build and check](../../../README.md#build-and-check) for Mac and Web. Replay both [journeys](design.md#evaluation-and-rollback) with mouse and phone portrait, hints off. Capture arrival, site comparison, fire, unpacking and the restored home. Verify the same version during portrait and landscape loading, in the menu and in Settings.
- [ ] Owner playtest. Can the player tell when they are only resting, choose freely and return to the same home? Resolve findings before acceptance. Keep the [later stories](proposal.md#after-the-alpha) separate.

## P1.1 · Invite the first party after settling

- [x] Use the hand-built shelter. Build it and leave the letter unanswered across several days and a reload. Pack it up and verify no invitation can be sent from a vacant site.
- [x] Send once, repeat the input, reject packing after committing the site and restore mid-route. Observe one arrival by cart at the current shelter, one unloading and useful work without an automatic hall order. Repeat the simulation, recovery and mouse and phone checks above before acceptance.

## First slice evidence · subset of P0.1, P0.2 and P0.4

- [x] Enlarge River Meadow and prove its additional land and open clearing while retaining the other presets' limits.
- [x] Verify on-foot solo entry, no preassigned camp, explicit placement and same-build recovery. Compare village starts.
- [x] Exercise the playable controls and record tested platforms and remaining gaps before owner review.

**26 December · first slice.** [Arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Founding/MeadowArrival.jpg) · [Site preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Founding/MeadowPreview.jpg) · [Restored camp](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Founding/MeadowHome.jpg). River Meadow now spans 770 × 770. The other three remain 690 × 690. A headless walk reached three sites with neighbouring space and recovered at the western limit. The trial uses existing supply crates, without a tent or cart.

Passed `dotnet run --project Tests -c Release`, locked SimulationProperties and Village Lab checks, generated map and production checks, cumulative OpenSpec coverage and strict validation. Unity 6000.3.31f1 Mac build passed the scripted `meadow` scenario at 1280 × 720 and 390 × 844 including cancel, pitch, same-build recovery, wrong-build rejection and packing up. The `mayor` scenario passed at 1280 × 720. The first portrait run showed the site off centre. Choosing a site now centres the preview. Mac support only on this machine. WebGL, physical touch, owner acceptance and the wider P0 stories remain open. Next question for the owner is whether the clearing offers enough distinct places to stay.

## The road and the hearth · integrated solo journey

- [x] Arrive alone. Verify deliberate chopping, timed hand construction, cancellation, scarce timber and recovery, then invite help only after settling.
- [x] Verify a shore catch, leaving and returning, two recipes, eating, waking, repacking, supply conservation and restore.
- [x] Show local site advice and prove the optional favour at the independent post changes it once.
- [x] Record one integrated player journey and remaining owner or platform checks.

**26 December · integrated trial.** [Journey and captures](../../../README.md#find-a-home-in-river-meadow). The owner clarified that Runa arrives alone. The cart arrives with the invited party. A one-log trial lets Runa settle immediately or use a temporary fire first. Cutting a mature fir replaces the log and leaves a sapling. The first party brings two grain. Chores are ambient, without a hall or autonomous worker assignments.

Passed `dotnet run --project Tests -c Release` including [supper](../../../Tests/JourneyChecks.cs), [manual work](../../../Tests/FoundingWorkChecks.cs) and [invitation](../../../Tests/InvitationChecks.cs). `ValleyBuild.Mac` and the scripted `-valleyScenario meadow` at 1280 × 720 and 390 × 844 followed one journey from arrival through a fire, catch, cooking, morning, hand building, helping Signe and inviting Marta and Erik. Save checks covered foreign-build rejection, waking, a shared supper, partial shelter, the approaching cart and one delivery. The earlier order of favour and shelter is optional. Mac viewport checks do not prove physical touch or WebGL. Owner review, soil and stone guidance, detailed comparison of possible sites and full village work remain open. Next decision is whether the invitation should commit the current site even before the permanent hall.

## P1.2–3 · From shelter to village

[Raise a Meadow village](../raise-a-meadow-village/tasks.md) follows the invitation trial. The order to raise a hall is optional. Marta and Erik become working residents at the chosen site, and Runa can keep playing in person while Marta plans. See [the controls and captures](../../../README.md#find-a-home-in-river-meadow). Wider household and neighbour stories remain open.

## P2.1–2.2 · Neighbours and a lasting story

[The miller’s return](../restore-the-meadow-mill/tasks.md) adds an independent property, a personal story, an agreement and grain milling. See [the controls](../../../README.md#the-millers-return). The miller remains independent. Community membership and distance-based trade are still open.

## P3 · Social evenings

[Gather at the Lantern Inn](../gather-at-the-lantern-inn/tasks.md) covers the inbox, Edda’s independent property, a repeatable pastime, stories and lodging. [Player controls](../../../README.md#an-evening-at-the-lantern-inn). Household participation, a festival calendar and the wider relationship system remain open.

## P3 · Life between jobs

[Grow Meadow friendships](../grow-meadow-friendships/tasks.md) adds individual routines, shared visits, remembered friendships and Runa’s conversations after the hall opens. See [the neighbour book](../../../README.md#meet-your-neighbours). Children, romance and new needs remain outside this trial.

## Direct founding · supersedes the earlier shelter and invitation gates
- [x] 9. Verify both starts, placement, rotation, optional camp, arrival, custody, role and restore.
- [x] 10. Present the two starts and direct founding in the player with progress and anchored controls. Replay the opening and update the guide.

Release simulation (dotnet run --project Tests -c Release) covers both difficulties, all four hall facings, invalid sites, one grant, shelter and fire custody and both roles. Mac player scenarios quick-village, place-hall, meadow, lantern and dock passed at 390×844, 844×390 and 1280×720. [Player captures](../../../README.md#find-a-home-in-river-meadow) show the start, completed hall, placement and planning choice. Verified prebuilt storage and restore, cancellation, recovery during arrival, completed hall rotation and role switching. The stick stays bottom left and Actions bottom right before founding. The personal tools stay clear of the stick after founding. No physical phone or WebGL acceptance claimed.

Review follow-up for task 9. Hall access and footprint checks both exclude the stop being packed. InvitationChecks covers all four facings over both a fire and a shelter with Runa clear of the walls. Replayed all five scenarios plus friends at all three sizes after integrating #261.
