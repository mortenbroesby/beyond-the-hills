## Adventure

- [x] 1.1 Follow Runa underground, mine and return with the movement controls clear.
- [x] 1.2 Review personal mastery and return from both roles’ tutorial choices.
- [x] 1.3 Inspect preferences, checkpoint state and confirmation consequences without changing save semantics.
- [x] 1.4 Verify packaged journeys and share matched views.
- [x] 1.5 Check the in-world guide and underlying controls in both roles.

## Verification

Decisions 17, 19, 22, 23, 26 and 27. The cave shows the collected gems and current swing. The quarry, mastery and lessons share the ledger binding. Native settings identify the checkpoint. Destructive actions explain their consequences and keep existing command identities. No gameplay or checkpoint schema edits.

ValleyBuild.ProofMac passed adventure-ui, gem-mine, lessons, copper, population, drawers, dialogs and demolition at 390×844, 844×390 and 1280×720 across the pass. Inspected full frames and both phone dock orientations at rest, drag and release. A scripted drag initially carried movement into mining. Advancing it before release fixed the test without changing movement. Rechecked gem-mine, lessons, adventure-ui and demolition at all sizes after refinements. Recovery in portrait and dialogs at all sizes rejected a foreign build and restored a valid save.

Ran openspec validate --all --strict and python3 Tools/check-openspec.py origin/main. The PR links the packaged gallery. Physical touch, WebGL and owner visual acceptance remain open.
