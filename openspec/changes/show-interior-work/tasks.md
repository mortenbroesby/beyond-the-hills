- [x] 1.1 Resolve workers from live jobs and cover transitions in simulation tests.
- [x] 1.2 Show named activity, rigs, equipment movement and active hearths on existing stations.
- [x] 1.3 Check idle and active player views, pause and reduced motion in both orientations, record evidence and validate OpenSpec.

## Verification

- Release simulation via `dotnet run --project Tests -c Release` passed 70 groups including baker handoff and recovery, joinery, two guests, school and furnace arrival.
- Unity Mac `-valleyScenario interior-work` passed at 390×844 and 844×390. Compare the [cold oven](../../../captures/Interiors/IdleBakery.png), [baker](../../../captures/Interiors/BakerAtWork.png) and [kiln](../../../captures/Interiors/KilnAtWork.png). Four bakery angles, reduced motion, pause, batch completion, suspension and active sawmill re-entry passed.
- Strict OpenSpec validation and cumulative coverage passed. Physical phone acceptance remains open. Check whether names and gestures are legible at arm’s length.
