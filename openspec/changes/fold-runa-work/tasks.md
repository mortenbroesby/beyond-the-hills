- [x] 1.1 Exercise folded and expanded controls through the native player UI.
- [x] 1.2 Consolidate the shortcuts and preserve contextual actions and repeated work.
- [x] 1.3 Update guidance and verify simulation, both orientations, captures, strict specs and coverage.

## Evidence

- Mac `-valleyScenario work-menu` failed on the old HUD with “Work shortcuts visible while walking”. Passed at 390×844 and 844×390 after the change. Compare [walking](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWalkingPhone.png) with [the open selector](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWorkPhone.png).
- `dotnet run --project Tests -c Release` passed 79 groups. `openspec validate --all --strict` passed 111 items, and `python3 Tools/check-openspec.py origin/main` passed.
- Check physical phone reach and WebGL separately. Full Mac replay results go in the PR.

## Owner refinement

- [x] 2.1 Test the icon toggle, four jobs and manual tools through the player UI.
- [x] 2.2 Replace the selector and update the guidance and reference captures.
- [x] 2.3 Verify both orientations, simulation, coverage and strict specs.

The revised Mac `work-menu` proof failed on the old two-section menu and passed at 390×844 and 844×390 after the change. It toggles the sickle, picks each job, stops each with Hold, switches roles and tests manual Gather, Sow, Crops, Harvest and Fish. Compare the updated [walking view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWalkingPhone.png) and [four jobs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWorkPhone.png). Release simulation passed 79 groups. Strict validation passed 113 items and cumulative coverage passed. Physical phone and browser checks remain open.

## Camera placement

- [x] 3.1 Check alignment and both turns in the player with the selector open and closed.
- [x] 3.2 Group the controls above the quick slots and keep contextual actions clear.
- [x] 3.3 Verify both orientations, update evidence and validate coverage.

The Mac `work-menu` proof rejected the previous placement. At 390×844 and 844×390 the new layout passed alignment, separation from stick and quick slots, left and right turns and preserving the open or closed menu. See [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWalkingPhone.png) and [landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWork.png). Release simulation passed 79 groups, strict OpenSpec passed 113 items and cumulative coverage passed. Physical phone testing remains open.
