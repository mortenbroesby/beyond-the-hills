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

## Opening matrix

- Village Lab `opening.json` and `busy.json` covered 48 five-day Easy and Normal runs (seeds 1–12), serving 1,721 of 1,721 meals. The opening records matched the pre-change baseline.
- Sent 40-day village cases to the same Release VillageLab.dll on stdin for seeds 1, 3 and 9, Easy and Normal, watch and busy. All 12 reached 32 residents by the end of day 36 and served 803/803 portions each through day 40 with one bakery. Seed 3 had 10 beds after day five while 1 and 9 had 14. These runs overlap the opening matrix and should be counted separately.
- The second oven addresses the older Easy expansion route with individual invitations. Both older controls now run without flags in CI alongside the occupied Runa replay. The seeded matrix remains a separate experiment.
