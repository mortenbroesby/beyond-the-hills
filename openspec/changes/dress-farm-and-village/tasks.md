## 1. Decorate
- [x] 1.1 Exercise placement, protection, save and clearing.
- [x] 1.2 Implement six optional models, joining borders and grouped choices.
- [x] 1.3 Inspect packaged desktop, portrait, landscape and rotated views. Validate checks.
- [ ] 1.4 Owner visual acceptance.

## Player review · 30 December 2026

Goal — choose a border, preview the corner, then extend it without reopening the menu. Village → More → Decorate → Borders → Stone wall → tap → Place. Clear targets only decorations. Done returns to the map.

- ValleyBuild.ProofMac with -valleyScenario ornaments originally rejected the first new piece. The revised player passed across [desktop](../../../captures/Decorations/Pieces.jpg) 1280×800 with eight bearings and a cleared corner, [portrait](../../../captures/Decorations/Wall.jpg) 390×844 and [landscape](../../../captures/Decorations/Tub.jpg) 844×390. Choices, placement and Done share the bottom card. The village has no joystick. Adjusted the visible tub hoops and included both halves of a join in the preview.
- [Field arrangement](../../../captures/Decorations/Farm.jpg) uses the working-plots fixture with staged growth. The proof uses the village selection and confirmation handlers, rejects crop and road overlap and removes the decorations. Tests/Program.cs exercises three groups on the same clear land, including stock and serialization checks.
- Physical phone input, live WebGL rendering, joystick transitions, full menu navigation and assistive input were not exercised in this proof. No personal control changes.
