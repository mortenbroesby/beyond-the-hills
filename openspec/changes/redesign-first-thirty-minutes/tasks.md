## 0. Evidence and selection

- [x] 0.1 Audit both public Normal starts with hints off, a desktop world action and the existing short landscape layout. Record [what was observed](study.md) separately from source findings.
- [x] 0.2 Trace hidden alternate routes, interruption hazards and first-day timing. Compare four mobile games and both platforms' guidance.
- [x] 0.3 Test the labelled phone comparison for A and B including a blocked action and village placement. Record preview scope and review evidence.
- [x] 0.4 Record the [owner’s targeting choice](design.md#selected-interaction). A leads when clear and B resolves ambiguity.
- [x] 0.5 Owner approved the comparison layout for the first playable chopping and fishing pass. Keep the joystick left and named action right with Pack and Actions beside it.

## 1. Baseline and input safety

- [ ] 1.1 Record identical seed, device, build, input, start, hints, speed, task, screenshot, observed presses, time, error, recovery and destination. Use the script below before and after each slice. Keep counterexamples.
- [ ] 1.2 Add failing simulation tests for preview purity, subject identity, exact bank, stale resource, inaccessible shore, blocked path, full pack, tool restrictions, two firs at different distances, overlapping targets, a second target arriving during a press, Choose becoming clear before release, wrong owner, requests and duplicate release. Preserve current save rejection and recovery.
- [ ] 1.3 Add the read-only resolver and commit validation. Compare general travel against exact target commands. Prove 160 ticks of passive focus leave autonomous work unchanged. Check roster reorder, two fingers, pinch, drag, focus loss and press during arrival before exposing buttons.

## 2. First playable slice · the personal map

- [ ] 2.1 Replace competing idle prompts with one anchored thumb area. Keep movement visible and test idle, drag and release through camera turns, rotation and a role switch. Preserve Pack, explicit target override and navigation Back.
- [ ] 2.2 Deliver Cut fir and Fish end to end under the selected policy. Include the real journey, cancellation, progress, failure, delivery, next action, Reel and Long cast. Capture the first log, first miss and first catch. Test against the current tree and shore proofs.
- [ ] 2.3 Add ripe crops, berries, talk, enter and cook through the same contract. Keep different ownership and eligibility rules. Remove duplicate harvest verbs, auto-harvest interruptions and obsolete menu paths only after parity is verified.
- [ ] 2.4 Test with hints off and mouse as well as touch. A named action must match its actual target every time. Stop here for live review if the core loop misses its safety or speed budget.

## 3. Start, purpose and continuity

- [ ] 3.1 Refresh role and planner copy, preserve Play and Continue budgets, explain the first decision and protect replacement saves. Reproduce immediate solo reload before deciding the smallest checkpoint fix.
- [ ] 3.2 Implement one optional invitation, Today, direct mail and map focus. Keep free exploration viable. Test a new player who ignores every prompt and one who reads each letter.
- [ ] 3.3 Connect first log → fire preview → cook → eat and first fish → pack or hall. Never require either order. Verify discovery, blocked stock, dismissal and completion after sleep, role change and reload.
- [ ] 3.4 Test invitation and arrival without requiring settlement. Verify the solo-to-founded dock, two-person arrival, planner state, independent play, automatic work, take over and return.

## 4. Village decision loop

- [ ] 4.1 Show one real project or supper need. Follow the occupied start's existing frame, worker and planned beds. Observe as a non-planner without giving away authority.
- [ ] 4.2 Shorten a relevant woodcutter plan to preview → ground → explicit confirmation. Keep category browsing, requirements, exact cost, projected balance, rotate, blocked sites and cancellation. Handle clearing, resource loss and map changes.
- [ ] 4.3 Follow a worker and material to a site. Report what is missing and where to recover. Verify real supper results, an available roof request, a declined request and expiry. Make sure a busy day cannot erase the only path to a decision.

## 5. Acceptance and delivery

- [ ] 5.1 Run the public launch and 30-minute playtest matrix, including same-build Continue and incompatible-build rejection. Compare with baseline, inspect all affected screens using game-ui-review and record limitations.
- [ ] 5.2 Run Release simulation tests, strict OpenSpec and coverage checks, and relevant packaged Mac and Web checks. Extend opening, meadow, targets, actions, dock, quick-village, place-hall, hints and recovery checks. Verify exact scenario names in PlayerProof.cs. Include normal and reduced motion and a dense-village frame profile. Resolve regressions before merging each scoped PR.
- [ ] 5.3 Record participant outcomes, owner device acceptance, merged heads and remote main verification. Archive after delivery and acceptance. No manual deployment.

## Repeatable playtest

Recruit at least five unfamiliar players per role for a formative test. Give each a fresh save and no instructions about controls. Counterbalance variants on separate matched tasks. Record first attempts separately from repeats. Do not treat this sample as statistical proof. No accounts or analytics are needed.

1. Ask “What would you like to try?” Observe the first 60 seconds silently. Note which verb they predict and what they ignore.
2. With Runa ask “Get a log from this fir” and “Try to catch a fish”. With Village ask “Find what is being built” and “Plan a woodcutter without paying yet”. Ask where the item will go or what it will cost before the commit. Include a mistaken selection and a safe cancellation.
3. At minutes 5, 10, 20 and 30 record a voluntary goal, completed action, current blocker and how they found their way back. Follow a meal or delivery, change roles where available, inspect a named need and resume from a checkpoint. Do not force founding. Add separate runs for early founding and remaining solo.
4. Run both landscapes, both difficulties, manual and appointed planner, hints off then on. Cover small portrait 360×640, 390×844, short landscape 844×390 and 1280×800 desktop. Check physical iPhone Safari and installed mode, Android Chrome and mouse/keyboard. Inspect notches, home indicator, browser bars, interruption and low-frame-rate input. Sample the full matrix with automated tests and label which combinations humans actually played.

## Provisional release gates

- Zero unintended commitments, changed targets, duplicate costs, blocked-control leaks or lost saved results. No detached controls or overlapping touch zones. One failure stops rollout of that interaction.
- One press for a clear eligible subject. Two for direct selection and commit. At most three via Choose → subject → commit. No tool menu. Suggested project ≤3 and general Build → category → project → ground → confirm ≤5, excluding optional rotation. Setup ≤3 for Runa, ≤4 for Village on Normal, Continue and role switch one each where available.
- Aim for at least 4 of 5 newcomers per role to make a meaningful voluntary choice within 60 seconds of control, find the specified task unaided within 30 seconds of being asked, predict the consequence and name a next goal at minute 30. Report each measure separately. If a target is missed, review the first false expectation and repeat that case before extending the redesign.

## Playable pass · personal dock, Today and village projects

- [x] Record approval before implementation in aa9ae4a4. Keep both normal starts and preserve the alternate general fishing route.
- [x] Verify simulation target identity and interruption with `dotnet build Tests -c Release --artifacts-path /tmp/phone-target-tests`, followed by the Release runner with `--banks` and with no arguments. The first failing check preceded the resolver. Coverage includes same-cell replacement, a second tree appearing, cancellation, pack capacity, the exact shore, an unreachable route and 160 passive ticks.
- [x] Check the first 390×844 Mac player pass with `phone`, `today` and `builder-book`. The phone proof starts via the menu before a fixed seed 9 scene for competing trees and a clear shore. Today verifies first entry without a manual save, planner recovery, optional mail and an expiring request. These are scripted journeys.
- [x] Recheck the integrated game across views. The initial dock and mail checks opened the journal before testing its first invitation. The targets replay expected a distant shortcut after packing up camp. Keep a fresh invitation path and exercise deliberate Gather travel separately.

### Second pass

All six 390×844 scenarios passed on 93bdf724 including `targets`, `mail`, `dock`, `actions`, `today` and `phone`. Also passed `phone`, `today` and `dock` at 844×390, `phone`, `today` and `targets` at 1280×800 and `quick-village`, `place-hall`, `hints`, `opening`, `meadow`, `reeling`, `long-cast` and `work-menu` at 360×640. The carry-fish check failed on a global fish total. Track the carrier through delivery and compare the stock change on arrival.

The next targeted Release run passed `--banks` for two crops sharing a tile, stock custody, wild seeds and target replacement. Preserve villager berry work. Runa cannot take a villager's WildBerries assignment under the current DailyLife rules. Existing Talk, Enter and Cook interactions stay explicit. Playtest grouping and verify any replacements before closing 2.3.

### Player review

The updated `phone` check verifies one press for a single fir, shore or turnip. It submits a cut across an ambiguous transition and checks no work started. At 390×844, `phone`, `targets` and `carry-fish` passed including the stock increase on Runa's arrival. The village work button was isolated above the right edge when no neighbour was present. Attach its labelled tab to the dock and rerun after integrating the timber changes from #491.

### Integrated pass · PR #490

- [x] Recheck after #491. The Mac player from f82b05eb passed `phone` at 390×844, 844×390 and 1280×800. At 390×844 it also passed `dock`, `today`, `targets`, `mail`, `builder-book`, `carry-fish`, `reeling`, `long-cast` and `work-menu`. The Work tab is attached. The desktop action shows F. The shore proof checks the selected tile and the first cast.
- [x] Check numbered Web export valley-49001-f82b05eb. With Chrome touch emulation at 390×844, Normal River Meadow, Play → River Meadow → Start as Runa took three taps. Tapping the distant trunk and pressing Cut fir took two. The tree became a sapling, the pack showed two logs including the starting log and the surrounding grove offered Choose. Two joystick drags brought Runa to the bank. Fish started a perch cast with one tap. These were ordinary controls on a fresh random map. No timed newcomer result is inferred.
- [x] Replay `Tools/opening-web.cjs` with the map choice before difficulty and after save replacement. Back from map selection previously picked Highlands in the test. Verified loading in both orientations, cancelling replacement, one-tap Continue into Village and confirmed replacement with Runa. `Tools/settings-web.cjs` passed on phone and desktop.
- [ ] Keep the wider matrix open for physical devices, the full 30-minute newcomer sessions, dense village frame profiling, simultaneous gesture edge cases and the remaining work in 2.3. No manual deployment.
- [x] Run `Tools/screens-web.cjs` at 1280×720 with a mouse and 390×844 with touch. Compare the Actions lettering with the arrival frame so Cancel work cannot be mistaken for completed construction. Both passed through shelter, founding, planner choice, Pack, role switch, day report, Build, preview cancellation and Knowledge.
- [x] Inspect the 390×844 browser arrival, shelter and village frames and Mac dock rest, drag and release. The joystick stays at the lower left and Cook sits over the right dock. The planner replaces both regions. The village toolbar sits at the bottom. On the Mac landscape phone the action group stays at the lower right. At desktop size the right group remains with no touch stick.
- [x] Both `recovery` and `satin-menu` passed at 390×844. The former forced a replacement dialog on a title with no saved game. The latter now checks Confirm and cancel with a real save. Recovery still checks Quit.
- [x] Replay the complete opening check over the temporary HTTPS tunnel including both starts, save recovery and replacement. The numbered Web build has the same gameplay as this review update, which changes only checks and documentation.

### Village arrival

- [x] Verify quiet starts on both landscapes and difficulties, restored mail, later availability and solo parity.
- [x] Offer direct building and exploration choices, retain planner authority on role switch and check Today with no mail.
- [x] Check packaged village, solo, cart and recovery paths and inspect both layouts on phone and desktop.

The Release `--solo-journey` run first failed at “A village has no inherited mail”. After separating the village start, the mail and restoration checks passed for River Meadow and Grassy Highlands on Normal and Easy. The first 390×844 Mac pass passed `quick-village` but the new Today test expected Close journal on a page with Back. The next `today` and `quick-village` passed including the explicit switch in the empty journal, restored planner, visible project and no incoming note. Review found a house described as a portrait and a zero-stone requirement. Check the revised labels across sizes.
The revised Release run passed including an early inn visit, reading in person without committing, and restoring that letter. Both revised Mac paths passed at 390×844. The project omits unused materials. The journal names the house in personal view and the portrait in village view.

Packaged Mac at 27f64b87 passed `quick-village` and `today` at 390×844, 844×390 and 1280×800. At 390×844 `mail` and `place-hall` passed. Desktop also passed `restore-village` and `travelling-family`. Reviewed VillageChoice and VillageStart at the lower edge, VillageExplorer with the joystick anchored at bottom left and action dock on the right, and both Today pages with their footer attached. These are scripted player checks. No new Web build or physical device test in this pass.

After integrating #492, `--autonomy`, `quick-village` and `today` passed. Review found River lamp could offer Signe’s request before delivery. The revised 390×844 `today` verifies that the early page offers Browse fish, opens the fish log and returns to Today. The Release `--solo-journey` run passed, including a direct agreement with Signe on day one and recovery without new mail.
