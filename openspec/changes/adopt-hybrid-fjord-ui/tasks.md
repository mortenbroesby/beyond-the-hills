- [x] 1. Apply shared Hybrid Fjord surfaces to controls, navigation, Settings and dialogs. Check focus, selection and warnings.
- [x] 2. Carry the living clock and portrait into the solo trail and refine Village and personal HUDs. Check pause, day, night and rollover.
- [x] 3. Bring the selected portraits and framed dialogue into real choices. Check the inn, mill and neighbour paths.
- [x] 4. Share Mac player captures, run regression checks and validate scope.
- [x] 5. Review and refine loading, title, settings and recovery in both orientations including version visibility.
- [ ] 6. Review specialised planning, inventories, inspectors, work, atlas and knowledge screens for density and touch.
- [ ] 7. Review interiors, travel, cave, mail and new gameplay surfaces with active owners.
- [ ] 8. Verify WebGL and physical phone readability and obtain owner acceptance before archive.

For 6–8, reuse [grouped interface 7](../adopt-grouped-interface/tasks.md#following-unity-ui-toolkit-batches) for technical checks. Apply the [whole-screen review](../../../.agents/skills/game-ui-review/SKILL.md) with hints off from River Meadow. Record actual desktop, portrait and short landscape inputs, target sizes, clipping, focus and safe areas. Include the anchored joystick at rest, during drag and after release before and after founding. Check rotation, the first press after dismissal and role changes. Block acceptance on floating controls. Separate simulator results from physical phone evidence and retain the owner checkpoint.

## First review · 26 December

[Trail](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/LanternDay.png) · [Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/SkyRuna.png) · [Moon](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/SkyMoon.png) · [Inn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/ReturnToEdda.png) · [Wide story](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Wide.png) · [Edda’s choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Advice.png) · [Settings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/TitleSettings.png)

- Built with Unity 6000.3.31f1 and `-executeMethod ValleyBuild.Mac`. Tested the player with `-valleyProof` and targeted `-valleyScenario` runs for daylight, lantern, lanternday, dialogs, opening, millstory and friends. Reviewed phone-shaped 390×844 and 844×390 captures. Checked role and pause controls, save and recovery, navigation submit, warning and active styles. The inn proof checks the trail’s live dial and both portrait regions.
- Checked the WebGL loading template in Chrome at both sizes using the local project version and simulated progress. The loader, menu and Settings showed v1.0. This does not verify a packaged WebGL build or physical touch and keyboard use.
- Run `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict`, the valley and production generator checks and `python3 -B Tools/test_production.py` for scope and regression coverage.

Next question for [epic #214](https://github.com/mortenbroesby/beyond-the-hills/issues/214) is how much of the world to leave visible when the needs meters, inventory and work actions compete for space. Keep the cycle and time controls available.

## Solo HUD follow-up
- [x] 9. Verify the quiet arrival, optional time, pause, mail, stacked needs and full tool access on the solo journey.
- [x] 10. Review player captures in both orientations and repeat the inn, founding and regression checks.
- [x] 11. Check needs symbols, named details and settlement only through Tools.

[Arrival](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Arrival.png) · [Wide](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/ArrivalWide.png) · [Inn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/TrailInn.png)

Built with `ValleyBuild.Mac`. The original Meadow HUD failed the new folded-tools check. Replayed `-valleyScenario meadow` at 390×844 and 844×390 and `-valleyScenario lantern` after the change. Checked the sky menu, pause and resume, icon access to named values, mail, camp, work and confirmation. Cancelling leaves the log and site intact. The saved trail clock preference is separate from the valley save. The settlement HUD retains its existing time controls. Building-based settlement remains a later design question.
- [x] 12. Verify settings turns, no floating arrows, work and room state, and care while fishing.
- [x] 13. Check the brass cog, focusable Settings action and camera access from the trail and rooms.

[Camera controls in Settings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Camera.png). The old build failed the new floating-arrow and fishing checks. Tested both directions from the Settings cog with the work picker open and closed in the Mac player. The Meadow run opens the same controls and checks the needs action while fishing. The room path checks return from a turn and the unchanged exterior camera. Use `-valleyScenario work-menu`, `meadow`, `dialogs` and the full `-valleyProof` run. Physical phone comfort remains an owner check.

## Settings finish
- [x] 14. Generate reusable plates and switch artwork alongside the satin menu. Apply them to Settings without changing navigation or warnings.
- [x] 15. Inspect the Settings controls, labels, state changes and safe edges in the built player and record limitations.

Generated with `node Tools/satin-menu.cjs --controls`. Unity 6000.3.31f1 ProofMac dialogs passed at 390×844, 844×390 and 1280×720. Inspected title and in-game Settings with the close button in the header, labelled switches aligned with each row, and return actions in the footer. The player check toggled Village hints and verified the switch state both ways. Limited to native player windows. Physical touch and a full WebGL run remain open.

## Settings hierarchy
- [x] 16. Centre the Close icon on its face and give Scenarios a tertiary finish.
- [x] 17. Verify the controls and return path in portrait, short landscape and desktop layouts.
- [x] 18. Show the same phone view with a thin outline for owner comparison only.

Unity 6000.3.31f1 ProofMac passed dialogs at 390×844, 844×390 and 1280×720, including the Scenarios return path. Inspected title and in-game Settings for alignment, clipping and floating controls. Phone-sized scenarios and dock passed, including anchored stick at rest, drag and release. A separate 390×844 player capture with a one-pixel frame and flat buttons passed dialogs. Its temporary styles were removed pending owner selection. Physical touch and WebGL remain untested.

## Approved hybrid
- [x] 19. Generate the selected hybrid controls, separate rotation and distinguish checkpoint priorities.
- [x] 20. Inspect Settings in portrait, landscape and desktop player views and verify navigation.
- [x] 21. Check the smaller uppercase Settings title and visible version.

Regenerated with node Tools/satin-menu.cjs --controls. Unity 6000.3.31f1 ProofMac dialogs passed at 390×844, 844×390 and 1280×720. Inspected both Settings views at each size for the heading, version, gap, action colours and safe edges. Phone-sized scenarios and dock passed. The stick stayed anchored through drag and release before and after founding. No physical touch or WebGL run.

## Quiet in-play outlines
- [x] 22. Generate and scope the faint-edge button face to Settings actions including Scenarios.
- [x] 23. Compare the three priorities and check the whole panel at phone and desktop sizes.

Generated the faint plate with node Tools/satin-menu.cjs --controls. Unity 6000.3.31f1 ProofMac dialogs passed at 390×844, 844×390 and 1280×720. Compared the hybrid phone view and inspected all layouts for readable actions, unchanged footer and switch contrast and safe edges. Phone scenarios and dock passed, with the joystick anchored at rest, drag and release before and after founding. No WebGL or physical touch run.

## Settings spacing
- [x] 24. Share the gap after switches and account for it in the panel height.
- [x] 25. Check laid-out spacing above Scenarios and rotation in portrait, landscape and desktop player views.

Unity 6000.3.31f1 ProofMac dialogs measured zero above Scenarios before the fix at 390×844. Both row checks passed after the change at 390×844, 844×390 and 1280×720. Inspected full Settings layouts and the scenario picker. Phone scenarios and dock passed, with anchored joystick through drag and release before and after founding. No physical touch or WebGL run.

## Shared navigation
- [x] Verify the same three navigation targets before and after founding and in the mine, retaining the personal journal and role switch.

Decision 27. ProofMac meadow-map, role-tab and mine-header passed at 390×844, 844×390 and 1280×720 with simulated insets. The targets match across starts and roles. The meadow portrait journey also reached care through Journal and Overview. The role tab stays below the row after founding. No WebGL or physical phone check.
