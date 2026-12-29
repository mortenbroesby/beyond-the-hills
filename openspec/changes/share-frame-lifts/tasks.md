- [x] 1. Check existing crew lanes and reproduce the lone lift on a staffed warehouse.
- [x] 2. Share a board with separate grips and clear the third work position.
- [x] 3. Verify crew changes, quiet motion, recovery, solo work and completion in the player.

## Verification

The previous StageBoards stopped after assigning one builder, irrespective of warehouse staffing. Decisions 11, 12 and 22 keep labour, stock and controls intact. ValleyBuild.ProofMac crew with VALLEY_WORK_FRAMES=1 captured the three-person warehouse. Reviewed the lift, tilt and return to work. A pair handles the board and the third worker stays clear. The movement is brisk with a full crew.

After integrating 93085c25 the 1280 × 720 crew journey passed pause, reduced motion, helper release, solo grips, restore, shared contact, spacing and warehouse completion. Saw-feed and worker-motion also passed. Checked with python3 Tools/check-openspec.py origin/main and openspec validate --all --strict. No exhaustive visual pass over every building, terrain or tool combination.

## Independent work supersedes the paired lift

- [ ] 4. Remove paired grips and position each active builder by the oriented footprint.
- [ ] 5. Verify two and three builders, reduced motion, release to solo, restore and completion.
- [ ] 6. Review packaged crew motion and recheck solo construction.
