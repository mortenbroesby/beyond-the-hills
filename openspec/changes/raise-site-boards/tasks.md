- [x] 1. Reproduce the unsupported board and inspect existing tool contact.
- [x] 2. Connect one builder and the actual staged timber to frame progress.
- [x] 3. Vary hammer motion and verify the working end and grip.
- [x] 4. Review the packaged sequence, interrupted work, recovery and both layouts.
- [x] 5. Check the upright against the open bay and interrupt an active lift.

## Verification

The original packaged saw-feed run showed a board at 78% size. The first lift also exposed the right arm following a tool arc. Both palms now follow the delivered board. The first woodcutter recording showed a stud in the entrance. The revised pass puts it against the front corner.

ValleyBuild.ProofMac with main through #489 passed cottages, crew, recovery, trade-shift, rack, worker-motion and saw-feed at 1280 × 720, plus worker-motion, saw-feed and cottages at 390 × 844. Saw-feed checks the grip, pause, reduced motion, suspension and same-build recovery during a cottage lift. Reviewed the 640 × 420 VALLEY_WORK_FRAMES=1 recording and sampled the rotating journeys. The roof can obscure hands from behind. No Web, hardware phone or exhaustive per-building visual pass. Timing with multiple builders remains a question for visual review.

Checked with python3 Tools/check-openspec.py origin/main and openspec validate --all --strict.

- [x] 6. Recheck the solo lift after separating multi-builder work.

After removing the paired lift, ValleyBuild.ProofMac saw-feed at 1280 × 720 retained the solo grip and frame checks. The crew journey also returned to the solo action when the last helper was released. See [independent crew checks](../share-frame-lifts/tasks.md).
