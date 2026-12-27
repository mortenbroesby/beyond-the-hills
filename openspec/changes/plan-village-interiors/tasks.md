## Village interiors

- [x] 1. Test dispatch, cost, recovery, cancellation, invalid placement, multiple floors and beds.
- [x] 2. Implement villager jobs, checkpoint validation and interruption handling.
- [x] 3. Add Village inspection, exit, floor controls, placement preview and progress with no personal avatar.
- [x] 4. Verify actual player routes, personal visits, phone orientations and desktop, document evidence and run strict validation and coverage.

## Verification · 27 December 2026

- `dotnet run --project Tests -c Release -- --room-orders` and the full Release suite passed. Checked upstairs replacement, zero spare planks, blocked door, no worker, interrupted deliveries, malformed location, save recovery, suspension and demolition.
- `dotnet run --project Tools/SimulationProperties -c Release --no-restore` passed 680 cases. `python3 -B Tools/VillageLab/test_lab.py` passed five checks.
- Mac player scenarios `village-rooms` and `rack-transfers` passed at 390×844, 844×390, 360×640 and 1440×900. Reviewed [Inside on the inspector](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/RoomOrders/Inspect.png), [floor preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/RoomOrders/Preview.png), [work after restoring the delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/RoomOrders/Build.png) and [finished chest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/RoomOrders/Built.png). Verified stairs, rotation, bed replacement, exit with unchanged zoom and no Inside button on the six outdoor sites.
- Automated Mac player controls and projected floor taps. Physical touch and browser acceptance remain untested. One pending order per building.
