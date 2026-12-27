## 1. Web repeat visits
- [x] 1.1 Test eligibility, packaging limits and repeat visits.
- [x] 1.2 Discover preview-enabled art and report PR resource changes.
- [x] 1.3 Package immutable files, enforce startup size and reuse cached downloads.
- [x] 1.4 Verify fallback, release changes and the integrated pipeline.

## Verification

- With the previous fixed count, the one-sheet export failed before the budget test. `python3 Tools/test-web-assets.py --browser` now passes with a synthetic engine, a new key, missing and stale files, an oversized data file and a local Chrome server disabling HTTP caching. Verified same-origin repeat use, changed art and version metadata, a release query change, eviction and a blocked service worker.
- Compiled ValleyBuild.cs against Unity 6000.3.31f1 managed references. `python3 Tools/web-inputs.py e1c41b0c` found 4,337 additional source bytes through c94b6988 including the new nested chart shader. PR input bytes do not predict IL2CPP or texture compression. The main export checks the actual gzip budget.
- Run the rehearsal on every PR using the existing replay job. Native imports and checkpoint storage are unchanged. Physical Safari retention, low-storage behavior and real host encoding remain field checks.
