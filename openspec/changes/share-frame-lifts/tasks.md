- [x] 1. Check existing crew lanes and reproduce the lone lift on a staffed warehouse.
- [x] 2. Share a board with separate grips and clear the third work position.
- [x] 3. Verify crew changes, quiet motion, recovery, solo work and completion in the player.

## Verification

The previous StageBoards stopped after assigning one builder, irrespective of warehouse staffing. Decisions 11, 12 and 22 keep labour, stock and controls intact. ValleyBuild.ProofMac crew with VALLEY_WORK_FRAMES=1 captured the three-person warehouse. Reviewed the lift, tilt and return to work. A pair handles the board and the third worker stays clear. The movement is brisk with a full crew.

After integrating 93085c25 the 1280 × 720 crew journey passed pause, reduced motion, helper release, solo grips, restore, shared contact, spacing and warehouse completion. Saw-feed and worker-motion also passed. Checked with python3 Tools/check-openspec.py origin/main and openspec validate --all --strict. No exhaustive visual pass over every building, terrain or tool combination.

## Independent work supersedes the paired lift

- [x] 4. Remove paired grips and position each active builder by the oriented footprint.
- [x] 5. Verify two and three builders, reduced motion, release to solo, restore and completion.
- [x] 6. Review packaged crew motion and recheck solo construction.

The revised crew proof failed on #501 because the workers lifted staged timber. The first independent run exposed a missing trestle on the first frame after restore. A worker restored at a crew station now starts in the working pose.

ValleyBuild.ProofMac with #503 passed crew at 1100 × 680 and 390 × 844. Reviewed CrewRestored and 50 VALLEY_WORK_FRAMES=1 samples at 20 Hz. Builders saw separately and work by hand, with the far worker partly obscured by the corner post at this bearing. Checked two and three stations, tool state, stock, reduced motion, reducing to one, restoring and completion. Worker-motion, recovery, forge and saw-feed passed at 1280 × 720. No exhaustive survey of every layout or bearing.

## Hand fitting after #504

- [x] 7. Replace empty-handed construction swings with supported joint work.
- [x] 8. Check both palms, quiet motion, tools and release, and compare the packaged crew footage.

Compared 50 frames at 20 Hz from the same camera in #504 and after integrating #505. The right worker previously dipped with neither a tool nor a workpiece. With both warehouse benches forward of the posts the worker braces the board and slides the other palm toward the peg. ValleyBuild.ProofMac passed crew at 1100 × 680 and 390 × 844 with contact, tool, release and reduced-motion checks. Worker-motion, saw-feed, recovery and forge passed at 1280 × 720. No Web or physical phone check.

## Planing after #506

- [x] 9. Replace the unexplained arm sweep with a two-handed plane stroke.
- [x] 10. Verify the grips and sole, scale, return, reduced motion and crew release in the player.

Reviewed matched 50-frame warehouse samples against #506. The plane is about one fifth of standing height, with a 0.023-wide rear grip in the palm and 0.128 between hands in local bench units. Both grips follow the stock along the near edge of the board. The sole rests at 0.42 through the cut and clears it by up to 0.019 while returning. The peg remains behind its path. No zoom scaling.

ValleyBuild.ProofMac passed crew at 1100 × 680 and 390 × 844 with grip, sole, tool, release and quiet pose checks. Worker-motion, saw-feed, recovery, carry-fish and runa-stride passed at 1280 × 720. The footage shows the regular village builder. No dedicated shot of Runa using the plane, Web test or physical phone check.

Review found the hammer swing still rotated the fitted right wrist around a stationary grip. Aligned the rear handle vertically and locked the wrist pitch. The proof now checks the fitted wrist axis through the stroke in addition to the two target positions. Repeated all seven player runs successfully.

## Forward stroke after #507

- [x] 11. Align the bench, grips and weight transfer with the builder's forward direction.
- [x] 12. Check outward contact, lighter return and grip alignment in the player and compare the footage.

Compared #507 with 50 packaged samples at 20 Hz and checked the side view. The first side capture exposed an open forward hand. The revised fitted fingers wrap around the front knob, with the thumb visible above it. The same plane travels from 0.245 to 0.475 forward in worker-height units. The player check measures the stroke relative to the body, verifies both wrist axes and requires contact going forward and clearance coming back.

ValleyBuild.ProofMac passed crew at 1100 × 680 and 390 × 844 with VALLEY_WORK_FRAMES=1. Forge, worker-motion, saw-feed, recovery, carry-fish and runa-stride passed at 1280 × 720. Reviewed the warehouse worker, without a separate traveller planing shot, Web or hardware phone test.
