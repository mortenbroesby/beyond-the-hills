## 1. Storage
- [x] 1.1 Test actual storage actions and exits.
- [x] 1.2 Illustrate chests and make ownership, capacity and direction visible.
- [x] 1.3 Fit hall quantities, reasons and confirmed deposits.
- [x] 1.4 Review packaged controls in three layouts and record strict checks.

## Verification

ValleyBuild.ProofMac passed storage-ui at 390×844, 844×390 and 1280×720. The test stores four fresh grain, takes one back, checks cancelled and completed deposits, keeps the axe and private seeds, and returns to a room. It takes the only free plank while four remain protected. A 24-slot fixture fills the last partial stack with one log before checking that three remain at the hall. Reviewed frames for both directions, equipment, blocked and partial transfers, and confirmation.

Passed kit-ui and portable-home at 390×844, chest-transfer at 1280×720 and dock at 390×844 and 844×390. Reviewed the joystick at rest, dragged and released before and after founding. Its base stayed anchored in the lower left. Storage panels replace the walking HUD.

OpenSpec strict validation and cumulative coverage checked against main. See PR for final integration evidence. Physical touch, WebGL and owner acceptance remain open. No simulation or checkpoint change.
