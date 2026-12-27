## Why
The cumulative coverage check treats unchanged change metadata moved by OpenSpec as implementation. This blocks archiving accepted work on its own.

## What Changes
Recognize an exact metadata move for the same change into a dated archive. Exercise the checker against real Git diffs. Archive the five accepted extractions from #294–298 and check their purposes and evidence links.

## Impact
Only the coverage check, its tests, CI and OpenSpec records change. Preserve the existing implementation evidence gate and review of semantic scope. No player decisions change.
