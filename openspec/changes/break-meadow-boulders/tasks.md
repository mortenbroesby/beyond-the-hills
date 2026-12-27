## 1. Surface work

- [x] 1.1 Cover starting tools, finite distribution, interruption, room and hall transfer.
- [x] 1.2 Implement personal strikes, completion and same-build persistence.

## 2. World and interaction

- [x] 2.1 Show boulders, explicit consent, pack consequences and pick swings.
- [x] 2.2 Verify desktop and phone layouts, recovery and regression checks.
- [x] 2.3 Inspect the distinctive flint model, wind-up, contact and recovery poses.
- [x] 2.4 Audit all held tools and weapons, check relative mesh bounds and document the proportion rule.

## Verification · 27 December 2026

- `dotnet run --project Tests -c Release -- --boulders` and the full Release run passed. Covered solo, new village and ordinary starts, interruption, one free space, distant discovery, finite payout, founding, invalid duplicate claims and giving the stack at the hall.
- Unity 6000.3.31f1 `ValleyBuild.Mac`, then `-valleyScenario boulders` at 390×844, 844×390 and 1440×900. Inspected full frames from arrival through choice, strike, payout and village interaction. Restored a partial job and a depleted rock. Rejected a foreign checkpoint. The [clip](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Flint/Swing.mp4) repeats one 36-frame stroke three times at 60 fps.
- `dock` passed in both phone layouts with the base anchored through rest, drag and release before and after founding. `runa-stride` passed at 844×390. `troll-cave` and `warden-pass` passed at 1280×800. Checked clubs in context and retained their existing scale. The lantern is stock and architecture with no handheld model.
- [Equipment profiles](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Flint/Equipment.png) compare the largest vertical or longitudinal mesh span with standing Runa. Read across each row. Flint pick 31%, quarry pick 42%, axe 43%, hammer 24%, hand hoe 55%, sickle 26%, rod with line 120%, ash spear 156%. These are silhouette checks, not physical measurements. Kept the hammer as built.
- `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and diff checks passed. Touch controls were simulated in the Mac player. Physical phones and WebGL remain untested. Owner review remains open on pick feel and the density of eligible rocks around distant sites.
- Integration check added for occupied ground and view boundaries. A forced berry patch originally left a visible rock. The focused run now passes with the patch taking precedence and both edges of each 39-cell view matching the simulation.
