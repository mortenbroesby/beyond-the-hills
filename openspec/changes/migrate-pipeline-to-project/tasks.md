## Registry migration

- [x] 1. Confirm baseline and test the fixed package delta, tamper rejection and normal build isolation.
- [x] 2. Land a main-only, manual, non-publishing WebGL verification option.
- [ ] 3. Verify cold Linux WebGL export with seat return and unchanged package inputs.
- [ ] 4. Verify authenticated clean interactive Mac restore with the same pair.
- [ ] 5. Migrate the launcher and tracked packages, remove the temporary probe and update CLI tests and instructions.
- [ ] 6. Verify live Editor controls, packaged players and runtime isolation, then review and verify integration on remote main.

## WebGL verification preparation

The reviewed delta reproduces the [two cold Mac restores](https://github.com/mortenbroesby/beyond-the-hills/issues/301#issuecomment-8115723050). Evaluated the YAML preparation step in a disposable game export, verified both SHA-256 values and rejected a modified lockfile. Both added steps require manual dispatch and an explicit boolean. Ordinary pushes and unselected manual builds retain the original package inputs. The build remains main-only with the existing license and cleanup steps. PR #307 landed at 9c73bdf2. The protected manual candidate run is tracked under task 3.
