## Context

The solo move fallback runs before several inspection paths. A radius around a door misses high roofs, rotated houses and the ends of large buildings. The silent flour mill shares an exposed saw bench.

## Goals / Non-Goals

Make every known structure recognisable and selectable without changing ownership. No new villager, automatic quest, walking on selection, village storage before founding or changes to building costs.

## Decisions

Test actual rendered geometry on inspection taps. Keep workers, placement, resource and ground controls usable. Route to existing site, camp, visit, merchant or discovery details where supported. Give independent places a safe description when actions require another role. Use the existing small turf home design with a mill detail and the original wheel mechanism. Move the door farther along the straight west bank, keeping the lost part separate and both visible on arrival.

## Risks / Trade-offs

Check rotation, competing targets, placement and empty ground. Keep expensive geometry checks behind a bounds test on taps. Verify discovery, bridge clearance, ordinary starts, save recovery and the milling journey.
