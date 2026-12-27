## Why

A failed Unity data download on mobile can leave the player looking at a subarray exception with no recovery control.

## What Changes

Keep the existing loading art and version. Offer a fresh launch on failure or stalled progress. Retry a failed load once after returning from the background.

## Impact

Web template, Chrome replay and player guidance only. Preserve same-build saves and existing cross-build rejection.
