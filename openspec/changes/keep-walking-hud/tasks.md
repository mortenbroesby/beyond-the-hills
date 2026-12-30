## 1. Continuous controls
- [x] 1.1 Share header, dock and steering across the threshold.
- [x] 1.2 Preserve storage, pack, placement and return actions.
- [x] 1.3 Check hall and mill in the packaged player and review full-screen captures.
- [x] 1.4 Match approach scenery and verify the current River Meadow HUD on both sides.
- [x] 1.5 Verify live surroundings during personal visits and restoration on exit.
- [x] 1.6 Inspect foreground neighbours and floor clearance in matched player views.
- [x] 1.7 Compare the actual field kit on both sides and exercise its controls indoors.
- [x] 1.8 Exercise Work across simulation frames and select an outdoor job.

## Verification

Built with `ValleyBuild.ProofMac`. Ran `chest-scale` and `rack-transfers` at 390×844, 844×390 and 1280×720. The [player views](../../../art-direction.md#building-interiors) cover the lower-left thumb base during entry and release, the nearby controls, local stock, the desktop dock and the windmill. The checks exercise a held gesture, camera scale, rotation, pack, map, journal archive dismissal, Work dismissal and Garden selection across separate simulation frames, gathering menu, people, free time, chest preview and village view. Phone layouts use simulated touch. Physical phone, WebGL and frame timing remain unverified.

Ran `python3 Tools/check-openspec.py origin/main` and `openspec validate --all --strict`. Review the threshold feel on a phone before expanding to another room.
