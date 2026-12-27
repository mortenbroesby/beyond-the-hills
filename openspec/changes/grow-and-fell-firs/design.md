## Context

The [simulation](../../../Assets/Simulation/Meadow.cs) already matures a tree after 45 seconds. Both cutter paths remove it through FellFir. [Current grove](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirWork.png).

## Goals / Non-Goals

Give each growth phase a readable silhouette and keep mature woodland variants. No new harvesting mechanics or scene-wide rendering changes.

## Decisions

Split the growing time into thirds. The existing ripe flag alone selects the adult crown. Use fewer branch tiers and brighter tips on young trees. Pivot the removed tree near the ground, accelerate into the fall and scatter short-lived chips. Keep the effect separate from the carried log. No falling on loading a save, on interrupted work or under reduced motion.

## Risks / Trade-offs

A falling crown can hide a worker. Prefer clear space away from nearby people, trees and buildings. A short animation cannot reserve land. Remove it on replanting and keep it out of picking and saves.
