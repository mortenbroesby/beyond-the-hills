## 1. Review and changes
- [x] 1.1 Trace menu, role and panel paths and compare pre-change portrait and landscape captures.
- [x] 1.2 Check appointment and settled first views in packaged proofs.
- [x] 1.3 Carry through service and report art, clarify appointment and fill lone request rows.
## 2. Validation
- [x] 2.1 Review affected surfaces and anchors at three sizes and exercise Back, selection and role changes.
- [x] 2.2 Record coverage, limitations and validation.

## 3. Additional repeated choices
- [x] 3.1 Differentiate the two contacts, cabin decision and Tools, then verify Runa can return without committing.

## 4. Power grid
- [x] 4.1 Replace flat connection symbols with cached portraits, verify rendering and placement routes.

## Interface review evidence

Decisions 27 and 29. I want to recognize what I opened and return without starting work. Used Unity 6000.3.31f1 ValleyBuild.ProofMac with fresh isolated saves, River Meadow and scripted UI submissions. Inspected full screens. Local captures follow Builds/Hour-{width}-{scenario}/{shot}.png.

- Before editing, compared the title, Settings, roadmap, both starts, planner, construction, inspectors, inventory, smith, journal, letters, fishing, inn, arrivals and service screens. Replayed dialogs, drawers, actions, place-square and chest-transfer at 390×844 and 844×390. The landscape SquareCard and VillageChest were clipped on their first frame. Allowing initial UI layout before proof input restored the full controls without altering player geometry.
- 390×844, 844×390 and 1280×720 on d5c4437b plus the service changes. Passed quick-village, place-square, chest-transfer, neighbour-help, drawers, restore-village, mayor and first-gathering. MayorRoof shares the row, MayorFall uses all of it. Requests remains actionable. Restorations returns without spending and appointment still works. The bottom or right service drawer repeats the selected icon above the actions, with Back inside the header.
- With Runa changes at all three sizes, actions/Contacts, cabin-life/Decision, drawers/FoundedActions and goods/Stock passed. People uses letter portraits, Back leaves unread counts intact and Keep tent preserves camp and timber. Both phone sizes passed dock, toolbar, population and power-view. In Solo and Founded Rest, Drag and Release the stick stays lower left with only the thumb moving. FullBar lifts the base above inventory and VillageRole switches to the bottom group.
- Rebased onto 40d6eecc. Fixed a proof variable name clash, rebuilt and passed power-view, utility-yards, power-poles and wind-power at all three sizes. Machines shows a rotor and timber crossarm on the centred panel, Drives retains the workshop, WindPreview retains bottom placement controls. Reopening Connect reuses both textures and preserves grid counts. Reran portrait quick-village, drawers, restore-village, neighbour-help, actions and cabin-life successfully.
- git diff --cached --check, python3 Tools/check-openspec.py origin/main and openspec validate --all --strict passed (255 items).

This is a sampled review. Physical touch, manual mouse and keyboard navigation, web rendering, every specialist report and independent comprehension remain unverified. Next playtest question is whether the boot and accompanying Keep tent label make portability clear.
