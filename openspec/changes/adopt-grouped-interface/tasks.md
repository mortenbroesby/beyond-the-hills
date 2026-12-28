## Batch 1 · Settings and confirmations
- [x] 1.1 Share the retained shell, styles and actions and remove the experiment from normal development.
- [x] 1.2 Apply title and in-valley Settings, preserve save, pause, feedback and roadmap behavior.
- [x] 1.3 Apply New valley, Quit and removal confirmations. Verify cancellation and protected contents.
- [x] 1.4 Verify layout, mouse and touch, packaged proofs, version and build checks. Record captures and limitations.
- [x] 1.5 Verify matching flat primary and secondary controls, stable labels and release outside.
- [x] 1.6 Compare muted alternatives and both Settings surrounds on the same screens.
- [x] 1.7 Obtain owner palette selection before adoption.
- [x] 1.8 Compare painted controls against the flat baseline at both sizes.
- [x] 1.9 Inspect the village HUD, services and sawmill alongside in-play Settings.
- [x] 1.10 Remove the rejected second row and verify the original five actions and direct Build entry.
- [x] 1.11 Check the village clock and unchanged resident portrait at both widths.
## Following Unity UI Toolkit batches
- [x] 2. First visit — title actions, map selection, difficulty, character setup, tutorials and guide. Preserve the fjord, first safe walk and version.
- [x] 3. Everyday play — village and resident HUD, selection, actions, camera controls, alerts and hints. Keep the world clear and check first harvest with hints off.
- [x] 4. Building — Build catalog, placement, roads, bridges, site inspectors, crews and production. Keep costs and destructive choices explicit.
- [x] 5. People and goods — roster, council, daily life, food and stock reports, backpack, chests and indoor furnishings. Verify transfers and capacity.
- [x] 6. Progression — learning atlas, trade, contracts, expeditions, discoveries, mine, forge and specialty panels. Preserve artwork, return paths and recovery.
- [ ] 7.1 Compare the current [People roster](../../engineering.md#ui-toolkit) with a UI Toolkit [ListView](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/UIElements.ListView.html). Keep the same actions, art and labels. Compare bind and unbind work, allocations, input latency and the effort to maintain both paths. Retain one path after review.
- [ ] 7.2 Test a short roster and a full roster. Scroll to the last resident, drag across a row without selecting, open Free time and return, then follow the intended person. Check changed status, cargo and portraits during row reuse. If a person leaves between press and release, never follow their replacement. Check cancellation, Back, keyboard focus, pointer release and no world action beneath the list.
- [ ] 7.3 Audit remaining IMGUI controls and superseded drawing paths. Remove any confirmed leftovers. Compare idle and travel costs. Share narrow and wide evidence for every panel, tooltip, notice and loading state with [Hybrid Fjord 6–8](../adopt-hybrid-fjord-ui/tasks.md). Completion of the roster trial alone cannot close this review.

## First batch review and verification

The owner preferred painted blue to the plain blue, grey-green and sandstone trials. That trial used the original generated atlas. Switches show state through the thumb position and On or Off text. Destructive actions use muted red and still require confirmation. The unchanged five-item toolbar opens Build directly. The second row was rejected and removed from both the preview and player.

- Ran the packaged Mac dialogs scenario at 390 × 844 and 1280 × 720, including the roadmap return, confirmation cancellation and disabled demolition with chest contents. Checked the menu, toolbar, services, workshop and in-game Settings in both orientations. Phone dimensions are simulated.
- The painted atlas and its generator have been retired. Use the README Mac command with `-valleyScenario dialogs` to capture the adopted controls. The comparison-only drawings and palette overrides are absent from normal builds.
- Batch 1 moved Settings and confirmations to UI Toolkit. Village bars and inspectors received their new artwork before the remaining screens moved.

- Ordinary ValleyBuild.Web, served locally on port 8819, passed `node Tools/settings-web.cjs` with Chrome and Playwright Core. Verified five row changes, the roadmap round trip, Back, Close, desktop Escape, release outside, resize and reload. Four preferences persisted. Automatic building reset. Inspected 320 × 640 and 844 × 390. Landscape text is small. This Web input run predates the clock and parallel Runa and forestry integrations. No physical iOS test.
- Packaged Mac views at 390 × 844 and 1280 × 720 show the [village clock](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Grouped/Settlement.png), preserved resident portrait, [Settings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Settings.png), [services](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Grouped/Commands.png) and [inspector](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Grouped/Workshop.png). These captures predate the owner’s request to remove the clock and reclaim its space.

## Completion checks
- [x] 8. Reuse one document and retained controls, remove legacy drawing and input, preserve scroll and clipping.
- [x] 9. Verify native control activation, screen transitions and bounded reuse. Run packaged gameplay, Web input, simulation, and cumulative checks. Record gaps separately.


## Retained screen tests before restyling · 21 December 2026

Decisions 11, 12 and 27 keep the same construction, work and personal actions. The original toolbar opens Build directly. The title, gameplay and specialist screens share a UIDocument with Settings and confirmations. Screen layout still runs each frame. Stable elements are reused and Toolkit owns activation, focus and pointer capture. The Web loading page remains HTML until Unity starts.

- Ran the full Mac player proof from README at 390 × 844 and 1280 × 720, with 288 captures per size after the dismantling integration. Checked native title reuse, submit and teardown, harvest at all four bearings, transfer limits, roles, construction, return paths, recovery and foreign-build rejection. Compared the Village button edge on Settlement and AdventureMap at both widths after explicitly repainting changed atlas regions.
- Ran the Release simulation suite with tiering disabled, including openings with tips on and off. Ran the ordinary Web build with Chrome and Playwright Core on port 8819. Both input scripts passed on desktop and emulated touch. The screen journey uses visible regions to check guide scrolling, pack return, Village, catalog drag versus selection, placement and Knowledge. It does not automate every individual command. Harvest uses the packaged replay, without a separate human mouse or phone playtest.
- Ran ValleyBuild.ProfileMac at 1280 × 720 on Intel Iris Plus 640 during Web compilation, before the atlas repaint correction and the later main integrations. Median allocations were 1,140 bytes/frame for 300 seconds idle and 60 seconds travel (20 crossings). Median/p95 frame times were 25.36/49.33 ms idle and 19.82/41.02 ms travel. The earlier defa7b1 checkpoint run measured 1,588 and 1,584 bytes/frame and 24.99/50.62 and 23.15/58.02 ms respectively. These different builds and workloads cannot isolate a speedup. The frozen control returned no usable allocation measurement. Mono used memory rose 44 KiB from restart zero to ten. Both snapshots succeeded.
- Audit with `rg 'OnGUI|IMGUIContainer|GUIStyle|GUIContent|Event.current|\bGUI\.' Assets -g '*.cs'`. No matches. Run `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Keep the exhaustive visual audit open for brief notices, tooltips and physical device acceptance.

## Owner amendment · simple line-based controls
- [x] 10. Remove the Village icon and reclaim its width. Preserve resident mode and verify the full daily report hit target.
- [x] 11. Replace painted controls, carved frames and recessed wells across all Toolkit flows. Retain scene and content art.
- [x] 12. Inspect portrait and wide captures, verify activation and state distinctions, and rerun player and browser checks.

- [x] 13. Compare fonts on paired player views. Verify the slightly softened perimeter, readable headings and unchanged actions.

### Type and surface review

- Compare the [first flat pass](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/FirstPass.png) with the same [Village on a phone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/Settlement.png) and [wide display](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/Wide.png). The former icon area is part of the full text and day bar. The five actions and building previews retain their places.
- [Settings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/TitleSettings.png), [Build](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/Build.png), [pack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/Pack.png), [inspector](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/Workshop.png), [knowledge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/VillageKnowledge.png) and [confirmation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Toolkit/Demolition.png) show the shared line weights, selected and disabled choices, project art and separate destructive state.
- The second pass uses Lato Medium for text, Bree Serif for larger headings and a 1.5-unit warm perimeter with 7-unit corners. Interior controls use 1-unit lines and 5-unit corners. Removed the three decorative atlases. Regenerate the independent study backdrop with `uv run Tools/study-hills.py`.
- Rebuilt with `ValleyBuild.Mac`. Both 390 × 844 and 1280 × 720 full replays passed with 290 captures each, through the builder integration. Compared 16 screens at each size against the earlier plain sans serif. Simulated phone dimensions. The subsequent mill and bakery staffing integration passed the Release simulation suite. Prior profile numbers do not measure this later art or typography.
- Final Lato Web player at the builder integration passed `node Tools/screens-web.cjs` and `node Tools/settings-web.cjs` on Chrome with a mouse at 1280 × 720 and emulated touch at 390 × 844. Verified a click at logical (31, 35) in the former icon column opens the populated day report and Close returns to Village. Checked settings resize, version, restore, release outside, list scrolling and project selection. The header in resident mode still shows the portrait. The HTML loader did not change.
- Complete IMGUI removal and idle/travel comparison are recorded above. Task 7 stays open for the exhaustive visual review of short-lived states. No physical iOS run or deployment.
