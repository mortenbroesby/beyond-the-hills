## Builder’s book · decisions 27 and 29

- [x] 4. Exercise category switching, expansion, scroll, placement, research and grid management in the player proofs.
- [x] 5. Implement the illustrated binding, common project list, expandable plans and footer across categories.
- [x] 6. Check actual player captures and input at phone and desktop sizes and update the guide.
- [x] 7. Removed the gold dots beside all seven tabs. ProofMac 844 passed builder-book in the three phone and desktop layouts above excluding 540×600, plus dock in portrait. Inspected Homes, Power and Materials with the cream selection intact.

### Player checks

The old toolbar failed the new Power tab check. The new `ValleyBuild.ProofMac` player (Unity 6000.3.31f1, release 843) passed `-valleyScenario builder-book` at 390×844, 540×600, 844×390 and 1280×720. Start with a new River Meadow village. Open Build and compare Build, Cottage, Power, Battery and Engineering captures. The first two sizes anchor to the lower edge and the last two to the right. All seven tabs stay in the binding and the expanded action fits above the footer. The Power tab replaces the former Connect route. The model previews remain selectable on return from Manage grid.

The `toolbar`, `planning`, `knowledge`, `place-square`, `power-poles`, `wind-power`, `utility-yards`, `district` and `recovery` scenarios passed, including scroll without selection, an explicit purchase, restoring a save and rejecting a different build. The 390×844 `dock` captures show the joystick anchored at the lower left during rest, drag and release both solo and after founding. These are scripted Mac windows. Physical touch feel, WebGL rendering and the owner’s visual assessment remain open.

Run `openspec validate --all --strict` and `python3 Tools/check-openspec.py origin/main` for the cumulative change.

## Earlier card layout

- [x] 1. Check card geometry, first and last choices, drag cancellation and reopening in the player proof.
- [x] 2. Replace the mixed-size controls with a scrollable set of uniform cards and preserve placement behaviour.
- [x] 3. Check both player sizes and refresh the menu captures and guidance.

## Verification

The packaged player checks equal card dimensions and scroll bounds, drag release without selection, wheel access to Warehouse, opening at the top again, and choosing Bridge without spending a plank. The pre-hall prompt and existing placement actions are unchanged.

- [Wide opening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Build.png) and [last row](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BuildEnd.png)
- [Portrait opening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuild.png) and [last row](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuildEnd.png)

Unity 6000.3.31f1 `ValleyBuild.Mac` and packaged `-valleyProof` passed at 1280 × 720 and 390 × 844. Inspected the first and last rows in both layouts. The gestures use synthetic pointer events. Physical touch feel remains unverified.
