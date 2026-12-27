## Context

Dismantling uses the gate as a target. A room order uses the building centre to identify the site and walks to its gate. Neither uses a live site index. Regular deliveries do.

## Goals / Non-Goals

Keep those identities intact. Make the common rules easy to test without replacing the scheduler or introducing a job queue.

## Decisions

Choose the first idle worker without a hut, otherwise the first eligible idle worker, retaining the existing adventurer restriction for room fitting. Initialize coordinate jobs in one place. Share hammer loan and pickup for construction and demolition. Share recall for indexed work, furniture sets and incoming food pickups. Keep site-specific order cancellation, salvage, production, priority updates and worker return inventory in their existing owners.

## Risks / Trade-offs

The order of mutations is observable. Preserve dismantling priority, goods in transit, the difference between suspending and removing a site, and indices of unrelated destinations. Compare pre-change examples and post-change settlement traces. No new gameplay or data schema.
