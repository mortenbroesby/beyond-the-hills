## Registry migration

- [x] 1. Confirm baseline and test the fixed package delta, tamper rejection and normal build isolation.
- [x] 2. Land a main-only, manual, non-publishing WebGL verification option.
- [x] 3. Verify cold Linux WebGL export with seat return and unchanged package inputs.
- [x] 4. Verify authenticated clean interactive Mac restore with the same pair.
- [x] 5. Migrate the launcher and tracked packages, remove the temporary probe and update CLI tests and instructions.
- [x] 6. Verify live Editor controls, packaged players and runtime isolation.
- [ ] 7. Review and verify integration on remote main.

## WebGL verification preparation

The reviewed delta reproduces the [two cold Mac restores](https://github.com/mortenbroesby/beyond-the-hills/issues/301#issuecomment-8115723050). Evaluated the YAML preparation step in a disposable game export, verified both SHA-256 values and rejected a modified lockfile. Both added steps require manual dispatch and an explicit boolean. Ordinary pushes and unselected manual builds retain the original package inputs. The build remains main-only with the existing license and cleanup steps. PR #307 landed at 9c73bdf2. The protected manual candidate run is tracked under task 3.

## Cutover evidence

- [Protected Linux run 52081962863](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/52081962863) on 9c73bdf2 passed candidate preparation, WebGL export, Pipeline registration, unchanged SHA-256 checks, seat return and packaging. Cache restore, cache save and release handoff were skipped.
- On 1475b14e with the same package pair, Unity 6000.3.31f1 registered Pipeline 1.2.0 in a windowed project with no Library and an empty UPM_CACHE_ROOT after Hub authentication. No package authentication errors. Lockfile unchanged. The existing TagManager parse issue was present at startup. CLI settings.runtime_pipeline get reported both development and release disabled. Inspected 1280×720 title, setup and Runa captures. Frames 26 → 27 and 263 → 266 advanced. No errors after cursor 2 and graceful close succeeded. This test used direct Editor startup and CLI control because CLI open stalled before launching.
- Final launcher on aa9dc637 with the migration applied. `python3 Tools/unity_editor.py` opened Valley in the isolated copy. Manifest and lock matched byte for byte. CLI submitted Play and Start as Runa. Frames advanced 26 → 32 and 313 → 316. Reviewed three distinct captures. No new errors after cursor 2. CLI closed gracefully with no unsaved changes and the launcher exited 0.
- `ValleyBuild.ProofMac` resolved Pipeline 1.2.0. No Unity.Pipeline.dll in the player. The recovery scenario passed at 390×844 and 844×390 including foreign build rejection and current save restoration. Inspected Title and HeroOpening captures in each. No physical device or WebGL gameplay test.
- Six launcher tests include unchanged package files, target selection, disabled player symbols and failure cleanup. Ran the production, research and OpenSpec tool tests, generator checks, strict validation and coverage. The Web workflow matches the version before #307.
