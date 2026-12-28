## 1. Village pages
- [x] 1.1 Cover the Ledger and roster journey with player proofs.
- [x] 1.2 Implement illustrated pages, linked details, scroll and return navigation.
- [x] 1.3 Verify phone orientations, desktop and existing shortcuts and document results.

## Verification

- Ran `openspec validate --all --strict` and `python3 -B Tools/check-openspec.py origin/main`. The new toolbar check first failed on the old roster.
- Built `ValleyBuild.ProofMac` with Unity 6000.3.31f1. Ran `-valleyScenario ledger` at 390×844, 844×390 and 1280×720. Inspected Ledger, Register, Last, Construction and Delivery captures. Adjusted the row height after finding a partial last name. Six rows fit in portrait and five on the short layouts. Marta's delivery links to her profile and View site selects the cottage.
- At 390×844 the toolbar proof reaches the last person by dragging the right rail, returns to that position and follows them. Goods remains accessible from Food. The dock proof shows the joystick beside the bottom bar at rest, drag and release both before and after founding. The book hides world controls.
- Still needs owner visual acceptance. Mac window sizes do not verify physical phone input or WebGL.
