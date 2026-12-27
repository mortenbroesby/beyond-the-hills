## 1. Trial
- [x] 1.1 Characterise selection and cancellation in the player and expose the first harvest without the portrait menu.
- [x] 1.2 Verify the packaged player and existing simulation checks.
- [x] 1.3 Play with hints off in phone portrait and with a mouse. Record evidence, interruptions and remaining problems.
- [ ] 1.4 Review the controls with the owner before adoption.

## Evidence

On the committed 3D base `895159a`, [Pick](../../../Assets/Play/ValleyGame.cs) routed every personal Walk tap to movement. With guidance off the [player check](../../../Assets/Play/Proof/PlayerProof.cs) failed on seed selection before the change. The trial keeps the existing [arrival and stock checks](../../../Assets/Simulation/Meadow.cs). It changes no prices or rewards.

- `dotnet run --project Tests -c Release` passed on .NET 8.0.428.
- Unity 6000.3.31f1 on Intel Mac, [Mac build and packaged proof](../../../README.md#build-and-check) via `Tools/unity-batch.sh`, 1280 × 720. Recorded `VALLEY direct selection, interruption and harvest passed` and `VALLEY PASS`. Includes the original guided route, same-build recovery and foreign-build rejection.
- Rebased onto the other session's 3D checkpoint `8415a3f`. Merged main through `4fa1f39`. The updated Mac player proof passed the entire selection, interruption and delivery sequence at bearings 0, 1, 2 and 3. Turn buttons keep their own row. The cumulative simulation diff against main is empty.

## Playtest

Chrome, software WebGL, fresh game, dismiss Liv’s lesson. No opening the portrait menu. Screens are from the rotating 3D build before the subsequent standalone Home Screen CSS change. The Chrome audio renderer reported a device error. This checks interactions, not performance or sound on a physical phone.

- **390 × 844 touch emulation.** Find seeds → Gather changed the supply from four to [six](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentSeed.png). Selected distant soil and cancelled the approach with the stick. Six remained. Turned the camera, planted, then selected an adjacent square. [Two crops](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentPair.png) left four seeds. [Harvest opened a choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentChoice.png). To hall followed Marta back and [reported a returned seed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentHall.png). The supply reached five.
- **Mouse.** At 1000 × 660, dismissed the lesson, gathered two seeds, interrupted with D, then planted [two neighbouring squares](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentMouse.png). Clicking a growing crop kept [both destinations disabled](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentGrowing.png). At 720 × 405 its controls enabled on ripening. To hall [returned one seed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentDelivery.png), leaving five. No performance inference from software rendering.
- **Reading the scene.** The soil preview was faint in grass. In the rotated delivery capture, the hall cutaway makes Marta appear to stand on a roof. Inspect this with the scene owner. Keep the explicit order step. Test a clearer outline before adding more tools.
- **Next question for players.** After one crop, can they find and plant a second square without help? Compare the current return to walking with a deliberate “Plant another” choice. Do not silently repeat an order or turn a walking tap into a planting order.

Both Unity Web builds completed. The incremental export after the Home Screen template update displayed [the new controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentShortcuts.png) but logged repeated Unity class ID 115 errors during startup. Check a fresh export before release. The other 3D session owns integration. This trial does not authorise a public release.

## Combined release check

A fresh Unity 6000.3.31f1 Web export of the combined assets at `d91520f` cleared the class ID 115 errors. Chrome loaded v1.0, turned in portrait, selected a patch, cancelled with four seeds intact, turned back with Q and selected a patch with the mouse. Settings matched the loader. The headless audio device error remained. The owner requested integration into main with the trial still available for review.
