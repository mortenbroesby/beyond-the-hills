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
- [ ] 2. First visit — title actions, map selection, difficulty, character setup, tutorials and guide. Preserve the fjord, first safe walk and version.
- [ ] 3. Everyday play — village and resident HUD, selection, actions, camera controls, alerts and hints. Keep the world clear and check first harvest with hints off.
- [ ] 4. Building — Build catalog, placement, roads, bridges, site inspectors, crews and production. Keep costs and destructive choices explicit.
- [ ] 5. People and goods — roster, council, daily life, food and stock reports, backpack, chests and indoor furnishings. Verify transfers and capacity.
- [ ] 6. Progression — learning atlas, trade, contracts, expeditions, discoveries, mine, forge and specialty panels. Preserve artwork, return paths and recovery.
- [ ] 7. Remove remaining IMGUI controls. Audit every panel, tooltip, notice and loading state at narrow and wide sizes. Remove superseded drawing paths and compare idle and travel costs before closing.

## Review and verification

The owner preferred painted blue to the plain blue, grey-green and sandstone trials. Both stationary action styles use the original generated atlas. Switches show state through the thumb position and On or Off text. Destructive actions use muted red and still require confirmation. The unchanged five-item toolbar opens Build directly. The second row was rejected and removed from both the preview and player.

- Ran the packaged Mac dialogs scenario at 390 × 844 and 1280 × 720, including the roadmap return, confirmation cancellation and disabled demolition with chest contents. Checked the menu, toolbar, services, workshop and in-game Settings in both orientations. Phone dimensions are simulated.
- Regenerate controls with `uv run Tools/carve-controls.py`. Use the README Mac command with `-valleyScenario dialogs` to capture the adopted controls. The comparison-only drawings and palette overrides are absent from normal builds.
- UI Toolkit currently owns Settings and confirmations. The village bars and inspectors use the new art with their existing IMGUI routing. The remaining work above is a framework migration with no additional navigation changes.

- Ordinary ValleyBuild.Web, served locally on port 8819, passed `node Tools/settings-web.cjs` with Chrome and Playwright Core. Verified five row changes, the roadmap round trip, Back, Close, desktop Escape, release outside, resize and reload. Four preferences persisted. Automatic building reset. Inspected 320 × 640 and 844 × 390. Landscape text is small. This Web input run predates the clock and parallel Runa and forestry integrations. No physical iOS test.
- Packaged Mac views at 390 × 844 and 1280 × 720 show the [village clock](../../../captures/Grouped/Settlement.png), preserved resident portrait, [Settings](../../../captures/Settings.png), [services](../../../captures/Grouped/Commands.png) and [inspector](../../../captures/Grouped/Workshop.png). Keep the clock static and show elapsed time with the existing day bar.

## Completion checks
- [ ] 8. Reuse one document and retained controls, remove legacy drawing and input, preserve scroll and clipping.
- [ ] 9. Verify native control activation, screen transitions and bounded reuse. Run packaged gameplay, Web input, simulation, and cumulative checks. Record gaps separately.
