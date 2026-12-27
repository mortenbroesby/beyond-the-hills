- [x] 1.1 Test and implement adjacent pack transfers with reservation, recipe, capacity, seed and recovery safeguards.
- [x] 1.2 Add rack picking, walking, explicit phone controls, feedback and cancellation.
- [x] 1.3 Run simulation, both player layouts, OpenSpec and coverage. Record usage and evidence.

## Verification

- Release simulation via `dotnet run --project Tests -c Release` passed 72 groups. Rack checks include a blocked approach, remote attempts, claimed loads, ingredient limits, seed recovery and a full pack.
- Unity Mac `-valleyScenario rack-transfers` passed at 390×844 and 844×390. Used the [woodcutter actions](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/RackChoices.png), restored a saved log, tapped it from four bearings and collected it. Staged food fixtures exercised the actual farm pickup, [grain delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/RackGrain.png), flour pickup and [bakery handoff](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/RackBake.png) controls.
- Both orientations passed `room-supplies` and `interiors`. Strict OpenSpec validation and cumulative coverage passed. Human phone acceptance remains open, especially tapping a single item versus using Supplies.
