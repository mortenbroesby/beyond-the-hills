- [x] 1. Add isolated builds and a seeded workload with scoped timing and memory probes.
- [x] 2. Run both packaged targets. Check phase lengths, saves, crossings and ten restarts.
- [x] 3. Verify analysis including incomplete logs and unavailable counters. Check ordinary builds.
- [x] 4. Document reproduction, measured evidence, caveats and priorities. Validate cumulative coverage.
- [x] 5. Correct material property initialization and verify startup in development and ordinary players.
- [x] 6. Repeat on the integrated gameplay revision with crossing discovery and scoped Mac allocation evidence.
- [x] 7. Isolate HUD input in profile builds after review and retain normal controls in the ordinary build.
- [x] 8. Separate measurement logic, check stripped ordinary assembly and repeat packaged measurements.
- [x] 9. Verify allocation controls with Unity GC frame measurements after the native thread counter returned all zeros.
- [x] 10. Reject browser errors and verify a clean Web profile export.

## Verification

- [Paired measurements, reproduction and ranked work](baseline.md) from both development players at `439b1a2`. Both logged PROFILE done with the required durations, 20 crossings, 20 saves and ten restarts. Two native snapshots succeeded. The clean Web driver exited without console errors.
- `python3 Tools/profile-report.py "$D/mac.log" "$D/web.log"` validated the pair. Local challenges covered 13 invalid log variants including short runs, missing phases, wrong dimensions, snapshot errors and truncated output, plus a valid missing allocation counter. A local page logging an error then claiming completion failed the Web driver as expected.
- Reviewed the optional partial methods, guarded input, allocation controls, browser errors and merged gameplay changes independently. The [ordinary Mac proof](../../../README.md#build-and-check) after the discovery, village and room integrations passed at `9fc07c2` with foreign-build rejection and current-build recovery. Unity's monodis found no profiling methods in Assembly-CSharp. A pre-existing TagManager.asset parser warning appears in Unity build logs. These builds succeeded without project settings edits.
- `node --check Tools/profile-web.cjs`, `python3 Tools/check-openspec.py origin/main`, `openspec validate --all --strict` and `git diff --check origin/main` passed. No phone run, production deployment test or performance threshold. Next investigate repeated terrain and visibility work.
