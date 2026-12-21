- [x] 1.1 Exercise folded and expanded controls through the native player UI.
- [x] 1.2 Consolidate the shortcuts and preserve contextual actions and repeated work.
- [x] 1.3 Update guidance and verify simulation, both orientations, captures, strict specs and coverage.

## Evidence

- Mac `-valleyScenario work-menu` failed on the old HUD with “Work shortcuts visible while walking”. Passed at 390×844 and 844×390 after the change. Compare [walking](../../../captures/RunaWalkingPhone.png) with [the open selector](../../../captures/RunaWorkPhone.png).
- `dotnet run --project Tests -c Release` passed 79 groups. `openspec validate --all --strict` passed 111 items, and `python3 Tools/check-openspec.py origin/main` passed.
- Check physical phone reach and WebGL separately. Full Mac replay results go in the PR.

## Owner refinement

- [ ] 2.1 Test the icon toggle, four jobs and manual tools through the player UI.
- [ ] 2.2 Replace the selector and update the guidance and reference captures.
- [ ] 2.3 Verify both orientations, simulation, coverage and strict specs.
