- [x] 1. Observe the missing lift and release in the existing player journeys.
- [x] 2. Connect rack pickup to two-hand carry and lower timber before release.
- [x] 3. Check pauses, cancellation, reduced motion and same-build recovery.
- [x] 4. Review packaged motion at two scales and both layouts and record limits.
- [x] 5. Verify cart eligibility at a nearly full mill.
- [ ] 6. Owner timing review.

## Mac review, 29 December 2026

- Before the change, the new trade-shift pickup check failed at carry height (0.66). The packaged player now checks both palm offsets, stillness on pause and the last supported position against the first resting position within 0.035 world units at both deliveries.
- In a separate ProofMac run, save at pickup, suspend the mill and observe the hauler return with the log (Back, Log). Restore that checkpoint, toggle reduced motion on and off and verify the same worker carries the log through to delivery. Capture and interruption hooks were local only.
- Sampled trade-shift and saw-feed at 24 frames per simulated second, camera sizes 1.75 and 7.5. The builder initially snapped from the pile to work. The revised sequence shows a step after release. At village scale read the bend and the empty-handed departure. Use close frames to judge grip. The rack log turns and scales to the carry mesh, and the mill rail briefly obscures the hands. Handcarts retain their separate motion.
- Simulation check with dotnet run --project Tests -c Release -- --timber passed. No change to simulation rules or checkpoint format.
- Final ValleyBuild.ProofMac passed trade-shift and saw-feed at 1280×720 and 390×844. Reviewed the portrait contact frames. Worker-motion, crew, recovery, studies and greetings passed at 1280×720. Recovery rejected a foreign build and restored a current save. Web and device play remain untested here.
- Review follow-up with dotnet run --project Tests -c Release -- --feeder passed. The same query used by the pose and pickup allows a second log with spare capacity and disallows it for the last booked slot despite multiple logs in stock.
