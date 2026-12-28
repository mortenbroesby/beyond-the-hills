## 1. Web export

- [x] 1.1 Align the package guard, PR report and delivery documentation.
- [x] 1.2 Verify the failed estimate, inclusive boundary and oversized case. Rehearse packaging and missing assets.
- [ ] 1.3 Confirm the new main export uses the higher limit and record its measured size in the PR.

Local evidence from python3 Tools/test-web-assets.py and python3 Tools/web-inputs.py origin/main. The 56,043,962-byte estimate and exactly 80 MB passed. One extra byte failed. The complete fixture and missing-file checks passed. The trusted Unity export runs after merge.
