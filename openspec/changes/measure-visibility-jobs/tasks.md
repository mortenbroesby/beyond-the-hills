- [x] 1. Capture current-main Mac and Web Building rush, crossings, size and replay.
- [x] 2. Compare visibility layouts, Jobs and Burst with parity checks where supported.
- [x] 3. Report platform limits, ECS options and recommendation for owner review.

Baseline pinned at 8958351b. Mac startup verified Building rush with 32 residents, 30 sites and 12 projects. See [measurements, reproduction steps and decision](results.md). The owner approved keeping the [benchmark tool](../../../Tools/VisibilityTrial/stage.py) and measurements. The simulation and production package manifest remain unchanged.

## Integration check

Reprocessed both saved logs with the documented 30-site fixture and verified all five saved scan runs reported parity. Tested staging against disposable copies of the profile and manifest from 8958351b and 8b5fda79. Each received one probe call and the trial dependency. These checks cover staging and the historical data. Fresh timings on the rebuilt meadow remain unmeasured. See [the engineering plan](../../engineering.md#performance-comparison) for the next comparison.
