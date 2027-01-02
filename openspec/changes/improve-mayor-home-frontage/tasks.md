## 1. Housing

- [x] 1.1 Reproduce an undeserved street preference and check usable frontage.
- [x] 1.2 Score the chosen residential entrance and preserve legal alternatives.
- [x] 1.3 Exercise current delegated growth and checkpoint recovery.
- [x] 1.4 Verify simulation, stress and OpenSpec checks and record limits.
- [x] 1.5 Restore delegated growth and verify both routes plus hall spacing.

## Verification

Run from the repository root with .NET 8 Release. Baseline 0a3f5d5a failed the new blocked-door assertion and stalled at 30/32 in the Easy delegated replay. Once that recovered, the manual control stalled at 31 with two ovens until the player prioritized bread at 24.

- `dotnet run --project Tests -c Release -- --mayor-housing` passed. Normal River Meadow seed 9 used the current 5×6 hall, square, two occupied homes and one frame. It reached 32 residents in 32 beds by day 40, with all suppers served, no help from Runa and matching state after replaying day 12. Simulation days use the game clock independently of display speed.
- `--growth` passed. Easy Meadow seed 7 with player invitations filled 32 beds on days 29 (mayor) and 27 (manual). Shutting both bakeries reduced meals to 6 and 22 respectively. Both recovered to 32/32 after restart. Each route checked saves at 12, 16, 24 and 32.
- `--hall-spacing` passed with zero stationary close pairs and matching mid-arrival recovery. `--village-replay` produced 20 headless records covering 8 and 32 residents.
- The 40-day result covers one inhabited seed. It does not establish all-seed survival or Mac and Web player acceptance. The PR checks cover the full default simulation, generated properties and packaging replay.
