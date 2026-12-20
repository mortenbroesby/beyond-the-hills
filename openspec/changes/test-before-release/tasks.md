## Work

- [x] 1. Run three parallel PR checks and verify real results.
- [x] 2. Require those checks before merge and verify the ruleset.
- [ ] 3. Remove tests from release and verify automatic delivery on main.
- [ ] 4. Wait for the Pages upload to appear before deployment and verify on main.
- [x] 5. Isolate upload names across attempts and check the deployment action inputs.

## Evidence

[Coverage and simulation](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50653314083) took 16s and 25s. [Browser replay](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50653314161) passed in 30s. Main ruleset 30056506 required all three GitHub Actions checks. PR 26 changed from blocked while pending to clean after completion. See [PR 26](https://github.com/mortenbroesby/beyond-the-hills/pull/26) for post-merge evidence.
