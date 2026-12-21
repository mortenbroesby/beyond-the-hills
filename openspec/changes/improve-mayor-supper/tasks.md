## 1. Measure and implement
- [x] 1.1 Trace the baseline and compare priorities and review timing.
- [x] 1.2 Implement the smallest successful change with deterministic opening and interruption checks.
- [x] 1.3 Compare held-out seeds, housing and winter survival, run regression checks and record limitations.

See [paired measurements and remaining cases](design.md#results-against-b251ac6). Passed Release runs of Tests and Tools/SimulationProperties (locked restore), python3 -B Tools/VillageLab/test_lab.py, and exact replays of 8 × 5 and 4 × 56 days. The day-four social replay uses seed 3 because seed 2 no longer has visitors during that window. Packaged Mac and Web were not run.
