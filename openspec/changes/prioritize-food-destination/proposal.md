## Why

Food carriers can search several routes before testing the explicit delivery preference. A source without a carrier can also compute a best route when only a yes or no answer affects its status.

## What Changes

Reuse delivery priority order and reject claimed receivers before pathfinding. Stop once a reachable preferred destination is found, or once the waiting source knows that a delivery is possible.

## Impact

Decisions 17 and 19. Preserve real loads, workforce appointments, nearest-time fallback, ties, statuses and checkpoints. No scheduler, UI or route algorithm edits.
