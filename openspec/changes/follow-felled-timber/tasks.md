- [x] 1. Characterise the current cut and deposit in the Mac player.
- [x] 2. Connect the axe stroke, fall, low pickup and departure to the real cutter.
- [x] 3. Guide the carried log into stock and preserve the next pickup.
- [x] 4. Check interruption, pause, recovery and reduced motion.
- [x] 5. Review close and village views, both layouts, simulation and packaged regressions. Record limits.
- [x] 6. Check a short return at normal, triple and sixfold speed.
- [x] 7. Check the worked spruce, the origin of the log, its grip and cancellation across camera angles.

## Mac motion review, 29 December 2026

- Before the change the trade-shift cutter already held the log 0.63 units above the feet on the first frame of the fall. The old rack arc started at a fixed gate offset. A second trial exposed a disconnected cut length and a 0.38-tile step after collection.
- The player now checks both palms on the haft, the edge at the trunk, the lower end of the actual carried mesh at the cut, pause stability, both palms around the low log and the deposit within 0.035 units of last support. The same journey continues through the hauler, mill and quarry.
- Sampled the return at 24 frames per second. The first step after pickup fell to 0.13 tiles. The rear roof can hide the bay and the crown can hide a raised axe. Checked four bearings plus intermediate views, including a 1.75 close camera and 7.5 village camera. The two-angle close clip switches during travel. At village scale the fall and carry are visible. Check fingers up close. The cut length and the deeper stacked asset still differ in size.
- In separate packaged runs, suspending the lodge before the final stroke left the tree intact with an empty rack. Suspending immediately after returned the log with the cutter. Restoring that same-build checkpoint, toggling reduced motion and continuing deposited one log. At 3× and 6× the first trial missed the rack. After using elapsed simulation time the feet reached (-7.32, 4.73) at release at all three speeds. Recording, suspension and speed probes stayed out of the shipped code.
- Both dotnet run --project Tests -c Release -- --forest and the corresponding --timber run passed, including grove renewal, recovery, delivery and reservations. Simulation rules, saved state and tool dimensions are unchanged.
- ValleyBuild.ProofMac with no recording hooks passed trade-shift, timber and grove at 1280×720 and 390×844, plus saw-feed, recovery, greetings, worker-motion, crew and studies at 1280×720. The recovery replay rejected a foreign save and restored its own. No Web or physical device run.
