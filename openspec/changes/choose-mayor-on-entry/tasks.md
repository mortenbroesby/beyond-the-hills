- [x] 1. Test and separate founding and scenario preparation from appointment.
- [x] 2. Move the choice into play and preserve pending and completed decisions on restore.
- [x] 3. Exercise both answers, role continuity, Back and the public entry routes in the packaged player.
- [x] 4. Inspect phone and desktop layouts and update the manual and decision record.

## Verification · 27 December 2026

“I want to see my village before I decide who orders buildings.” The two buttons sit beneath their consequences on one card. The sky clock shows Paused. Both answers take one press. Open Mayor later to appoint or take charge.

- `dotnet run --project Tests -c Release -- --scenarios` initially failed because Established village already had a mayor. It passed after separating planning from preparation. The full `dotnet run --project Tests -c Release` also passed on the open-field economy, including invitation recovery and later delegation.
- Run the [Mac proof player](../../../README.md#build-and-check) with `-valleyScenario quick-village` and `scenarios` at 390×844, 844×390 and 1440×900. Inspect VillageChoice and EstablishedChoice. The bottom card leaves the world and top-left clock visible. Back leaves both choices open. Restore an unanswered checkpoint, appoint Marta in the quick start and keep control in Established village. Continue and Retry retain answered choices. Exiting a temporary scenario preserves the ordinary save.
- At 390×844, `place-hall` covers reconsidering the site, calling the cart, resuming unloading and choosing personal orders. In `dock`, Together shows the prompt after the settlers join. Appointing keeps Runa under control. SoloRest, SoloDrag, SoloRelease and the corresponding Founded frames show the joystick anchored at the lower-left safe edge with only the thumb moving.
- The `lantern` route at 390×844 founds through Marta’s letter, resumes Runa from village help and returns to the inn. The `meadow` route at 844×390 confirms the appointment after the cart unloads.
- `mayor` and `village-choices` at 390×844 and `pacing` at 844×390 cover the other setup, later delegation, dismissal, pause and season lengths. The player guide, in-game guide and [decision 19](../../../game-design.md#decision-19) describe the new timing.

The player proofs submit controls in Mac windows. Physical touch and Web were not tested. No deployment. The remaining playtest question is whether first-time players find Mayor again when they want to switch.
