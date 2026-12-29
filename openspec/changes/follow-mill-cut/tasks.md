- [x] 1. Demonstrate the length mismatch in the existing saw journey.
- [x] 2. Carry one length through the bed, blade, powered grip and output.
- [x] 3. Verify stock, quiet motion, recovery and both Mac layouts. Review frames and record limitations.
- [x] 4. Review side transfers with level support and clear guards.
- [x] 5. Verify the operator takes one board from the bed before walking away.

## Evidence

- Before the fix, saw-feed measured 1.636111 units of raw log plus 0.2638892 sawn. The same check now requires 0.66 in total, tests the blade plane during cutting and parks the log with reduced motion.
- Reviewed a continuous 253-frame ProofMac take at 24 Hz, the four Feed bearings and the 35-degree turn into Outfeed. A first pass showed the log jumping up. Level decks removed the rise. The next showed the porter in the platform. Moving the first delivery to the near edge cleared the boots. The last take shows the operator taking one board in both hands and the other board continuing to the deck. Recording hooks were removed before the final build.
- Ran dotnet run --project Tests -c Release with --timber and --feeder separately. Both passed, including dry and water work at 80 and 60 ticks, automatic supply, recovery and accounting.
- Ran ValleyBuild.ProofMac with Tools/unity-batch.sh. The clean player passed saw-feed and trade-shift at 1280×720 and 390×844 plus utility-yards, rack, worker-motion, recovery and cottages at 1280×720. The utility checkpoint checks the gripper against the log before and after reload. The staffed check covers both palms and the stock left on the deck. OpenSpec coverage and strict validation passed.
- The split section represents the cut until the simulation resolves yield. There is no per-board identity after pooling. The deck transfer is an animation, with no simulation of roller forces. A nearby roof can hide the operator's legs from the side. Web, hardware phones and individual bonus batches were not visually tested. A useful next review would follow the porter at a busy mill where passing workers can overlap.
