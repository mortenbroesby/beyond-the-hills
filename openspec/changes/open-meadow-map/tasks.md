## 1. Wayfinding
- [x] 1.1 Test inn ground and map access before and after founding.
- [x] 1.2 Move the inn and add shared map controls.
- [x] 1.3 Check rendered views, routes, saves and strict specs.

## Verification · 27 December 2026

Decisions 3, 4 and 27. InnGroundChecks and the full Release suite passed. Unity 6000.3.31f1 ValleyBuild.ProofMac on base 730095f5, fresh Play → Runa → Map, then Village and founded Runa. The meadow-map journey checks Back without travel, explicit walking, viewing, existing adventure access, same-build recovery and foreign-build rejection.

Inspect local Builds/Hour-{390,844,1280}-meadow-map/{RunaHeader,SoloMap,VillageHeader,VillageMap}.png for 390×844, 844×390 and 1280×720. The label sits beside the portrait, separated from the clock. Phone joystick stays at the lower-left edge through dock rest, drag and release. Dialogs cover movement. Mouse-size and simulated touch layouts passed. No hardware phone or web release test. Follow-up playtest concerns how far the inn feels on foot.

## Header artwork

- [x] 2.1 Give Map a painted icon and matching frame in the existing slot.
- [x] 2.2 Verify the header and map journey in both phone orientations and on desktop.

Unity 6000.3.31f1 ValleyBuild.ProofMac with -valleyScenario meadow-map passed at 390×844, 844×390 and 1280×720. Inspected RunaHeader and VillageHeader in each layout. The painted folds and muted river distinguish Map from Journal. Fine trail details recede on small screens. No physical phone or Web test. Owner feedback on legibility remains welcome.
