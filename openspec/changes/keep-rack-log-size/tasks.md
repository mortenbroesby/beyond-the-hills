- [x] 1. Demonstrate the length mismatch in packaged rack checks.
- [x] 2. Share a detailed cut length and refit the supported rows.
- [x] 3. Guide the piece through the opening at its own height.
- [x] 4. Review normal and reduced motion, restoration, stock counts, frame continuity and both Mac layouts.
- [x] 5. Confirm the seated position and orientation at both transfers. Remove the unsupported turn.

## Verification

- Before the change the packaged rack check measured a 1.44-unit stored length against 0.66 in hand. The first size fix still failed the release check because the stored piece moved after the worker stepped away.
- Built with ValleyBuild.ProofMac via Tools/unity-batch.sh. Ran rack, trade-shift and rack-transfers at 1280×720 and 390×844, plus saw-feed, haul-staff, worker-motion, recovery and studies at 1280×720. The rack journey fills from real cuts, checks the empty, one and two log states, restores 18 pieces and follows the hauler picking up the eighteenth. CheckLift verifies the row, orientation, both palms and pause. CheckRelease verifies handoff against the stationary first piece.
- Reviewed 24 Hz Mac player frames at working and village zoom. The cut end settles before the worker turns away. The high pickup reaches above the shoulders and withdraws lengthwise. Individual grips are hard to see from village distance, particularly at night. Temporary local recording and interruption probes were removed before the final build. Suspension before the last stroke left the tree intact. After cutting, restoring and toggling reduced motion retained a single load. Deposits passed at 1×, 3× and 6×.
- Ran python3 Tools/check-openspec.py origin/main and openspec validate --all --strict. No Web or physical phone run. The separate cart bundle and mill feed keep their prior dimensions. Next question is how to carry a single piece onto the mill bed.
