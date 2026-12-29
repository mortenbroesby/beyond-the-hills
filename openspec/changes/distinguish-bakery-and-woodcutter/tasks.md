- [x] 1. Model the two workshops and bind visible stock and oven effects.
- [x] 1a. Correct inverted loaf scoring seen on the first shelf capture and check delivery.
- [x] 2. Verify empty and stocked views, the three-loaf shelf, multiple angles and phone scale.
- [x] 3. Run regressions, validation and review.
- [ ] 4. Owner reviews the visuals.

## Verification

- Packaged ProofMac workshop-fronts at 1260×800, 390×844 and 844×390. Compared local counts 0–3 and a rack at 0, 8 and 0, four bearings and construction stages. The paired portrait view crops the outer edges, so inspect the separate close views on phones.
- ProofMac rack, steam and bread-shift passed. BusyOven, FreshLoaves and CarryLoaf show fire, stock and pickup in sequence. Reduced motion and chimney activity passed renderer checks. The two paused oven frames were visually identical, so smoke motion is unconfirmed.
- dotnet run --project Tests -c Release, python3 Tools/check-openspec.py origin/main, openspec validate --all --strict and diff review. No physical phone or WebGL run for this pass.
- Remaining question for the owner is whether the silhouettes and local stock read clearly during normal play.

## Owner revision after #513

- [ ] 5. Rebuild the profiles and physical details against panels A and B.
- [ ] 6. Compare front and rotated views at normal and close zoom and rerun stock, delivery, steam and build checks.
- [ ] 7. Review and verify the correction through integration.
