## Delivery

- [x] 1. Align the guard, report and documentation on 200,000,000 bytes.
- [x] 2. Rehearse the observed failures, exact limit, one byte over, oversized package and missing assets.
- [x] 3. Check strict validation and cumulative coverage.

Record the automatic main packaging result on the PR when available.

## Evidence

After rebuilding Workbox, python3 Tools/test-web-assets.py passed for both failed measurements, exactly 200 MB, one byte over, missing files and a complete export. python3 Tools/web-inputs.py origin/main reports 200 MB and separately exits on the existing FjordStories prefix warning. The report lists all five numbered previews. The release guard uses Tools/web-assets.py directly. Revisit the measured ceiling during consolidation.
