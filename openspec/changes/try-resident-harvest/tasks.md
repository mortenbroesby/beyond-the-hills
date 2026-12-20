## 1. Trial
- [x] 1.1 Characterise selection and cancellation in the player and expose the first harvest without the portrait menu.
- [x] 1.2 Verify the packaged player and existing simulation checks.
- [ ] 1.3 Play with hints off in phone portrait and with a mouse. Record evidence, interruptions and remaining problems.
- [ ] 1.4 Review with the owner and repeat with integrated quarter turns before adopting controls.

## Evidence

On the committed 3D base `895159a`, [Pick](../../../Assets/Play/ValleyGame.cs) routed every personal Walk tap to movement. With guidance off the [player check](../../../Assets/Play/PlayerProof.cs) failed on seed selection before the change. The trial keeps the existing [arrival and stock checks](../../../Assets/Simulation/Meadow.cs). It changes no prices or rewards.

- `dotnet run --project Tests -c Release` passed on .NET 8.0.428.
- Unity 6000.3.31f1 on Intel Mac, [Mac build and packaged proof](../../../README.md#build-and-check) via `Tools/unity-batch.sh`, 1280 × 720. Recorded `VALLEY direct selection, interruption and harvest passed` and `VALLEY PASS`. Includes the original guided route, same-build recovery and foreign-build rejection.
- The other session is working on camera turns. Leave the lower right badge row available for those controls. Repeat the harvest at every bearing after integration. The playtest is separate from main and from the 3D owner's visual acceptance.
