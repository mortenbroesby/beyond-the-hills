## Builder’s book · decisions 27 and 29

- [ ] 4. Exercise category switching, expansion, scroll, placement, research and grid management in the player proofs.
- [ ] 5. Implement the illustrated binding, common project list, expandable plans and footer across categories.
- [ ] 6. Check actual player captures and input at phone and desktop sizes and update the guide.

## Earlier card layout

- [x] 1. Check card geometry, first and last choices, drag cancellation and reopening in the player proof.
- [x] 2. Replace the mixed-size controls with a scrollable set of uniform cards and preserve placement behaviour.
- [x] 3. Check both player sizes and refresh the menu captures and guidance.

## Verification

The packaged player checks equal card dimensions and scroll bounds, drag release without selection, wheel access to Warehouse, opening at the top again, and choosing Bridge without spending a plank. The pre-hall prompt and existing placement actions are unchanged.

- [Wide opening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Build.png) and [last row](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BuildEnd.png)
- [Portrait opening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuild.png) and [last row](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuildEnd.png)

Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 1280 × 720 and 390 × 844. Inspected the first and last rows in both layouts. The gestures use synthetic pointer events. Physical touch feel remains unverified.
