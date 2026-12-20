## Connections

Record reciprocal cardinal edge bits per cell independently of traffic. Two roads may meet or cross at a node. Sharing a segment in either direction, including a partial retrace, invalidates the entire proposal. No zero-length road. Preserve current occupancy checks along both legs including bridge, apron and discovery. Keep free movement off road. Routed hauls and strolls use the current faster cost only on built edges. Stick movement remains continuous on the road surface.

## Feedback

Compute fastest walk time between the chosen endpoints through the real pathfinder, first on the current network and then with a temporary overlay. Never mutate the town during preview. Cache the estimate by a player's choice instead of running searches every frame. Express the result as travel time, never a promise of production. Show length, a clear disabled reason and both possible bends where applicable. Keep the start for corrections. Recheck at commitment. Draw over the actual terrain from the active camera. Reuse the meadow rendering and let only paved edges receive stone. Show checks on phone and desktop and measure delivery of the same plank.

## Tradeoff

Unpaved carries stay legal under decision 02. An empty road can still be a poor investment of space. No new economic constraint or dependency on road access is introduced.

## Real journeys

Workers approach a worksite at (X, Z + 1). Let the player start from the hall gate directly, or select a building footprint as an endpoint to use its gate. Only the endpoint snaps. Intermediate buildings still block the line. Leave side access strips selectable. Compare each endpoint trip before confirmation. Use an outline for every cell on the terrain and a broken outline on an invalid proposal.

Cache map, discovery and forestry revisions with each preview. Use a separate forestry counter so cutting a fir does not force workers to recalculate walking routes.

## One route per pair (20 December 2026)

Maintain a forest of paved connections. Check the entire proposed network for cycles during preview, confirmation and checkpoint validation, including a route that touches the same tree twice midway. This also protects gates built later. Joining separate networks and extending a branch remain legal. This supersedes unrestricted crossings. Use the same road bits for meadow and chart. Remove the obsolete walking trail mask and saved wear data. Preserve movement, discovery, delivery timing, gate selection, forestry invalidation and road occupancy. No road removal tool in this change.
