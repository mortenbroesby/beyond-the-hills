- [x] 1. Persist facing and rotate simulation, travel, roads, recovery and save checks.
- [x] 2. Turn models, previews and effects around the yard centre and detail opposite faces.
- [x] 3. Add touch and keyboard controls and independent camera tests.
- [ ] 4. Verify simulation, player views, OpenSpec and record evidence and limits.
- [x] 5. Check reciprocal bridge spacing, previews, cancellation and open boundaries.

## Evidence

- Decisions 11, 12, 17 and 27. Run the Tests project in Release for the four gate directions, road and crew access, salvage, checkpoint round trip, both banks, bridge cancellation and dismantling.
- Built with ValleyBuild.Mac and ran `-valleyScenario orientation` at 390×844 and 1280×720. Both passed. Compare [front](../../../captures/Rotation/Plan0.png), [rear](../../../captures/Rotation/Plan2.png), [cottage](../../../captures/Rotation/RearCottage.png) and [blocked landing](../../../captures/Rotation/BridgeClearance.png). The scenario calls the same turn handler as the button and R. Physical touch and WebGL remain separate acceptance checks.
- The clearance rule changed automatic layouts. A six-seed check found 270 moving ticks and 345 pause ticks on seed 2 in the day-four midday window, with identical replay. Keep the original thresholds. The road proof now targets the relocated gate on both legs.
