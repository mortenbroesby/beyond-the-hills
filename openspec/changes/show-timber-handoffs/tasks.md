## Physical timber chain

- [x] 1. Check the original cut and staging behaviour in the existing player journeys.
- [x] 2. Show the advancing cut, output and delivery without changing inventory.
- [x] 3. Use the staged boards as builders raise the frame.
- [x] 4. Check the packaged sequence, interruption, reduced motion, rotation and recovery. Record limits.
- [ ] 5. Owner visual acceptance.

## Evidence

- Original paths inspected in the saw-feed and cottages journeys on 306e9ab1. Only the powered feeder moved wood. Staging ended at stage 2.
- `dotnet run --project Tests -c Release -- --timber` passed. Dry and river work still took 80 and 60 ticks. No simulation edits.
- Packaged ProofMac on 0da2e73b with #463 passed saw-feed at 1280×720 and 390×844, plus cottages, utility-yards and greetings at 1280×720. Trade-shift, crew and recovery passed on the first Mac iteration, including foreign-build rejection. The first handoff check ran during hammer pickup. The revised check waits for the loaded carrier on approach.
- Reviewed Feed08 through Feed64 across four bearings and the 35-degree turn into outfeed and delivery. A short arc connects the last carried board to the foundation stack. The ground stack shrinks during framing and the last board meets the working trestle. The close portrait view crops part of the house. Inventory is pooled at the hall. There is no per-board tracking, finger simulation or extra haul job.
- Web goes to the combined Living Valley run. Owner question at ordinary play zoom is whether the drop and lift feel natural.
