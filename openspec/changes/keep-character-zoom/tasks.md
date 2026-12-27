- [x] 1. Update zoom regressions and cover wide steering, travel, Runa and explicit handoff.
- [x] 2. Remove distance-based role changes and correct guidance.
- [x] 3. Verify both Mac player layouts, strict validation, coverage and integration checks.
- [ ] 4. Check pinch and stick transitions on real phone hardware.

## Evidence at b1bf155

- The new walking assertion failed on the original Mac build with “Zoom cancelled walking”. Removing role changes from Magnify fixed the regression.
- Unity 6000.3.31f1 via `Tools/unity-batch.sh`, `ValleyBuild.Mac` and `-valleyProof` passed at [844×390](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalWide.png) and [390×844](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalWidePortrait.png). Both logged “VALLEY wide steering, tap, restore and explicit role switches passed” and “VALLEY PASS”. Verified wide steering, a projected tap, the saved wide view, Village close-up, Runa handoff, harvest, gathering, garden preview and paused fishing at four bearings.
- `openspec validate --all --strict` passed 60 items. `python3 Tools/check-openspec.py origin/main` and `python3 Tools/valleys.py --check` passed. [PR #62](https://github.com/mortenbroesby/beyond-the-hills/pull/62) tracks coverage, simulation and replay.
- The player proof exercises steering and zoom directly. It does not reproduce physical pinch input. On a phone, release both fingers after zooming, then steer with the stick and switch via Village. Browser and hardware acceptance remain open.

After integrating #58 at a0a746e, both Mac orientations passed again, including wide steering, tap, restore and explicit role switches. The linked captures show the integrated slate and amber controls. Strict validation passed 61 items.

## Role handoff
- [x] 5. Exercise the top role button at close, intermediate and wide scales.
- [x] 6. Preserve scale and centre in Village, reframe Runa on return and verify both layouts.

The original Mac player failed the new button check with “Village changed the camera at 0.75”. After the change, Unity 6000.3.31f1 ValleyBuild.Mac and `-valleyScenario dialogs` passed at 390×844 and 1280×720. The test submits the role button at 0.75, 5 and 24, checks the Village centre and both zoom values, tests a small close-up zoom gesture, pans away and checks the return to Runa with headroom. Physical pinch testing is still open.
