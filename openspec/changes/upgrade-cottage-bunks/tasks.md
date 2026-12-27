- [x] 1. Check capacity, occupants, cancellation, restore and recovery.
- [x] 2. Add the cottage order and render bunks in the existing footprint.
- [x] 3. Check the player and document the upgrade.

## Evidence

- `dotnet run --project Tests -c Release` passed 79 groups. Trade checks cover duplicate orders, cancellation, saved delivery, retaining occupants, rejection of excess occupants, salvage and reuse.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, then `-valleyProof <folder> -valleyScenario bunks` at 390×844 and 1280×720. The [order](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BunkOrder.jpg) survived a checkpoint before delivery. The [four residents](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BunkHousehold.jpg) and [two bunks](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BunkInterior.jpg) survived a second restore.
- The crowd scenario also passed at 1280×720 with the carpenter available. Household capacity is independent of the two movable furniture positions. Ordinary and test population limits are unchanged. Physical phone play remains unverified.
