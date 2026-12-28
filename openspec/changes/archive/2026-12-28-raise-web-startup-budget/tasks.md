## 1. Web export

- [x] 1.1 Align the package guard, PR report and delivery documentation.
- [x] 1.2 Verify the failed estimate, inclusive boundary and oversized case. Rehearse packaging and missing assets.
- [x] 1.3 Confirm the new main export uses the higher limit and record its measured size in the PR.

Local evidence from python3 Tools/test-web-assets.py and python3 Tools/web-inputs.py origin/main. The 56,043,962-byte estimate and exactly 80 MB passed. One extra byte failed. The complete fixture and missing-file checks passed. [Main run 52197885733](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/52197885733) packaged 56,043,962 of 80,000,000 bytes with 14 images deferred. The automated release verified valley-424-793fb955 on both domains. Recorded on [PR 403](https://github.com/mortenbroesby/beyond-the-hills/pull/403).
