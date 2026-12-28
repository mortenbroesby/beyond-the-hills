## Why

[Issue #301](https://github.com/mortenbroesby/beyond-the-hills/issues/301) asks whether Unity tools help us find missed taps, review motion and explain busy village stalls before adopting dependencies.

## What Changes

Test the tools on the four lighting groups in #443. Keep Editor packages, temporary probes and private captures outside shipped builds. Preserve controls, visuals and simulation under decisions 08, 23, 26 and 27.

## Capabilities

### New Capabilities

- `editor-trials` records comparison and acceptance boundaries.

## Impact

Evidence only. No deployment, runtime dependency or release change.
