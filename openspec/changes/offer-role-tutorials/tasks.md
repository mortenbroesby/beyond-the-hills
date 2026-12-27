- [x] 1. Default to free play and remove lesson restrictions on world actions.
- [x] 2. Add opt-in role lessons, dismissal, saved state and re-entry.
- [x] 3. Check simulation, emulated touch and mouse play, restore and role-specific captures.
- [ ] 4. Owner playtest of pacing and readability.

## Verification

- Game code at `8c4078c` includes the backpack and quick slots from #17 and building crews from #18. Decisions 01, 04, 08, 27 and 30.
- `dotnet run --project Tests -c Release` passed 34 groups. Across all three difficulties on all three maps, day-one fishing survived starting and dismissing a lesson and restoring the save. Residents then walked without first gathering seeds.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, then `-valleyProof` at 1280 × 720 and 390 × 844, both logged `VALLEY PASS 23.9`. Cases 377–383 cover free play, casting, starting a lesson, page recovery, dismissal, exploration and both role choices. Skipping the full village guide left camp unbuilt and all three planks in stock. The suite also checked foreign-build rejection, direct harvest at four bearings the six quick slots and crew assignment. Portrait used a Mac window.
- Chrome WebGL on the pre-crew build with the same tutorial code as the captures below (`162553f`). At 390 × 844 with touch emulation, skipped walking, chose Fish, exited on the way to the bank, saw the fishing timer continue and reopened Life as a resident via Tools → Tutorials. At 1280 × 720 with the mouse, left Free play selected, gathered, planted, harvested and returned grain to the hall without a lesson. Physical phone and Safari remain untested.
- Rebuilt WebGL at `8c4078c`. With a mouse in Chrome, selected Tutorial and Village on Normal, skipped four pages and clicked Finish. The camp still offered Build, with all three planks and both stones intact. All 26 changes passed strict OpenSpec validation.
- [Role choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChooseRole.png) · [Free play](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreeResident.png) · [Walking lesson](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentWalk.png) · [Resident fishing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitResidentLesson.png) · [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitVillageLesson.png) · [Tutorial menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitTutorials.png)

## Player roadmap

- [x] 5. Replace the instructions with one player roadmap linked from the manual and rendered in the game.
- [x] 6. Check page navigation and return to title and Settings in portrait and landscape.

- [x] 7. Check that opening a lesson clears the inspector while fishing continues.

## Long-form revision

- [x] 8. Expand the shared source from overview to detailed chapters on current play, development and vision.
- [x] 9. Verify continuous scrolling, jumps, wrapping and return navigation at both sizes.

- [Player roadmap](../../../Assets/Resources/Roadmap.txt) · [Landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Roadmap.png) · [Portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitRoadmap.png) · [Contents](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitRoadmapContents.png) · [Today](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitToday.png) · [Planned work](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitIdeas.png) · [Vision](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitVision.png)
- Replaced four summary pages with 11 continuous chapters. Includes personal storage and crafting from #21. Trade and renewable mining are planned. Harbours and the winter journey remain possibilities.
- On the #20 and #21 integration, `dotnet run --project Tests -c Release` passed 36 simulation groups. In case 410 the merged chest test still set the retired Guidance field. Changed it to `SetLesson(Lesson.Off)` so the Mac player compiles.
- Unity 6000.3.31f1 `ValleyBuild.Mac` followed by `-valleyProof` at 1280 × 720 and 390 × 844 logged `VALLEY PASS 23.9` twice on the final reader. Frames 2–11 check the chapter jumps, final heading alignment and return paths. Case 379 checks the inspector while fishing. Checked paragraph wrapping and contents in both layouts. The first portrait pass showed the penultimate status above the last chapter, now corrected. See the PR for browser input evidence. Physical phones and owner readability review remain open.

## Settings owns the guide
- [x] 7. Remove the duplicate and close the gap on the fresh menu. Preserve saved and trial actions.
- [x] 8. Exercise the Settings route, Back and layouts at three sizes. Update player guidance and the current Web settings check.

Unity 6000.3.31f1 ProofMac dialogs at 390×844, 844×390 and 1280×720 passed the Settings → About & roadmap → Back → Settings → Back → title route. The phone-sized satin-menu scenario covered Regular game, New valley confirmation and Continue. The browser scripts for the current release pass node --check. Their full WebGL runs and a physical phone remain unverified.
