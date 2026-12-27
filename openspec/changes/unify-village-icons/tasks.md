## 1. Painted navigation
- [x] 1.1 Share Toolbar crops across the village bar, trail commands and headings, including late texture changes.
- [x] 1.2 Extend the toolbar proof and record a reusable art consistency check.
## 2. Verify
- [x] 2.1 Check packaged navigation and anchors in portrait, short landscape and desktop, including personal movement.
- [x] 2.2 Validate OpenSpec and record evidence and limitations.

## Evidence

- Decisions 27 and 29. Built ValleyBuild.ProofMac with Unity 6000.3.31f1. Fresh River Meadow, quick-village at 390×844, then toolbar and place-hall at 390×844, 844×390 and 1280×720. Scripted submits in the packaged Mac player. All passed.
- Local captures under Builds/Hour-{width}-{scenario}. In toolbar/Village the four labels stay inside the bottom bar under distinct silhouettes, also checked in grayscale at 390. One press opens the matching Build, People, Overview or Services heading. Back returns to the map. Normal founding keeps the power restriction. Scroll and mill rely on labels to distinguish summary and services. The same three commands sit inside the bottom or right panel in place-hall/Actions.
- Both phone layouts passed dock. Solo and Founded Rest, Drag and Release show a steady lower-left base with moving thumb. FullBar lifts the stick above inventory. VillageRole replaces personal controls with the bottom bar.
- The initial exact pixel comparison failed on the visible hammer. The proof checks the Toolbar texture and expected crop centre and size within 0.1 pixel after UV conversion. All four passed. No change to navigation or simulation.
- git diff --cached --check, python3 Tools/check-openspec.py origin/main and openspec validate --all --strict passed (252 items).
- Physical touch, manual pointer testing, delayed browser downloads and independent player recognition remain unverified. Next owner check is whether the scroll and mill read clearly at play size.
