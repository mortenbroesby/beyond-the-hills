- [x] 1. Persist facing and rotate simulation, travel, roads, recovery and save checks.
- [x] 2. Turn models, previews and effects around the yard centre and detail opposite faces.
- [x] 3. Add touch and keyboard controls and independent camera tests.
- [x] 4. Verify simulation, player views, OpenSpec and record evidence and limits.
- [x] 5. Check reciprocal bridge spacing, previews, cancellation and open boundaries.

## Evidence

- Decisions 11, 12, 17 and 27. Run the Tests project in Release for the four gate directions, road and crew access, salvage, checkpoint round trip, both banks, bridge cancellation and dismantling.
- Built with ValleyBuild.Mac and ran `-valleyScenario orientation` at 390×844 and 1280×720. Both passed. Compare [front](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Rotation/Plan0.png), [rear](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Rotation/Plan2.png), [cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Rotation/RearCottage.png) and [blocked landing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Rotation/BridgeClearance.png). The scenario calls the same turn handler as the button and R. Physical touch and WebGL remain separate acceptance checks.
- The clearance rule changed automatic layouts. A six-seed check found 270 moving ticks and 345 pause ticks on seed 2 in the day-four midday window, with identical replay. Keep the original thresholds. The road proof now targets the relocated gate on both legs.
- On b28bf2c, `dotnet run --project Tests -c Release` passed 67 groups, the full Mac journeys passed at both sizes, and GitHub passed coverage, simulation and replay. Strict validation passed all 83 items. The same simulation and four player checks passed provisionally with the HUD and nearby-entry changes together. Check the combined head again after integration.
