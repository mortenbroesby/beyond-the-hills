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

- [x] 5. Rebuild the profiles and physical details against panels A and B.
- [x] 6. Compare front and rotated views at normal and close zoom and rerun stock, delivery, steam and build checks.
- [ ] 7. Review and verify the correction through integration.

### Correction evidence

Compared Rack5 and Loaves3 at identical yaw and zoom with #513. The first pass hid the hatch and repeated moss rows. Shortened the canopy, broke the moss into tufts and moved the chopping block forward to clear the brace. Verified the new profiles in Facade, FrontPlay and VillagePlay (orthographic size 7.5 for normal views), construction and four bearings. The outer roof edge touches the portrait close-up boundary.

After integrating b510d637, ValleyBuild.ProofMac and workshop-fronts passed at 1260×800, 390×844 and 844×390. Rack, steam and bread-shift passed at 1260×800, including a working fire and one remaining loaf on pickup. Release simulation suite, cumulative scope check and strict validation passed. Phone hardware and WebGL remain untested. Owner review remains open.

- [x] 8. Record matched idle and hot dome baselines, isolate the plaster and compare all six views.

Two packaged ProofMac workshop-fronts runs at 1260×800 used matching cameras for hot and idle captures. Only the dome region differed. In both states the close view changed 27,572 pixels, the side 21,985 and normal zoom 1,315. The three-loaf view changed within x400–540 and y347–493. Shared shaders were untouched. No WebGL or hardware phone checks for the new material.

- [x] 9. Compare matched idle and lit views around the chimney, verify its roof clearance, support and flue alignment.

- [x] 10. Model the hollow chamber, bind active batch and heat and check idle, work and collection views and rotations.

## Vault and chimney checks

ProofMac workshop-fronts compares idle, baking and ready states at six matched angles without a neighbouring roof in the way. The diagonal wall shading no longer crosses the brickwork. With the +0.26 translation, maximum shake width and lift put the left edge at x ≥ −0.886 while the shaft at roof height ends at −0.967. The cap and smoke use OvenFlue. Rear and profile captures show the plaster shoulder supporting the brick seat. The profile hides the flame completely. The 390×844 extreme close view crops the left edge of the stack, while the front view frames the whole bakery.

Workshop-fronts passed at desktop, phone portrait and landscape. Rack, steam and bread-shift passed in the packaged Mac player. The morning shift shows a hot recessed batch at 05:50, an empty hearth with two finished loaves at 06:10, then one loaf on the counter and one carried at 06:30. No WebGL or hardware phone test. The chamber and chimney checks preceded integration of the independent skiff change #515.

- [x] 11. Fit a smaller mouth, lining and masonry, inspect paired angles and verify normal baking and pickup.

- [x] 12. Compare a compact hatch-width counter with the original board, preserving three-loaf capacity.

## Fitted counter and oven

Matched the previous vaulted build, fitted arch alone and fitted arch with compact counter. The clear mouth drops from about 0.59 to 0.452 across. The counter lip is 0.955 wide instead of 1.104 and the board stops short of the arch. Three local loaves fit beneath the cloth. The proof fixture clears a boulder beneath its staged worker. The actual village map is unchanged.

ProofMac workshop-fronts at 1260×800, 390×844 and 844×390, rack, steam and bread-shift passed. Compared angled, profile, front and rear shots, including a real bake, two waiting loaves and one collected. Verified the temporary gallery's 57 matched images. No WebGL or hardware phone test.

- [x] 14. Reduce woodcutter frame, wall and roof dimensions while preserving tool and stack positions.
- [x] 15. Compare matched packaged views at desktop and phone dimensions, including rotations, stock and worker pickup. Validate scope.

Unity 6000.3.31f1 ProofMac passed workshop-fronts at 1260×800, 390×844 and 844×390, timber and rack at 1260×800, and rack-transfers at 390×844. Compared Rack5, Rack6, Pair0–3 and FrontPlay with the prior lodge. Checked construction, 18 logs, porter pickup and personal transfers. Mac player windows only. No WebGL or device check.

- [x] 16. Verify tops of the post and stump footings meet their timbers on the final model.

Repeated all six packaged checks on the combined branch with shared footing heights. Reviewed Rack5 and Pair0–3 for contact and RackFull and RackPickup for clearance. All passed.
