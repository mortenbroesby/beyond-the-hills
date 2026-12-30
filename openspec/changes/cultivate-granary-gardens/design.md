## Context

Decisions 17, 19, 20 and 27 preserve free planting, painted fields, roads, harvest work and the bread chain. Study 3 is the spatial reference. Paths separate crops by player choice.

## Goals / Non-Goals

Show the granary inside a working garden. No automatic subdivision, fences, raised-bed building, greenhouse, new crops or mayor policy changes.

## Decisions

Use the existing terrain road surface with independent granary coverage on completion. Keep roads, field occupancy and simulation paths authoritative. Use cached curved leaves, grain heads and deterministic clump variation. Show straw only on cut grain ground until sowing. Keep the same seed cost, work, progress, stock and controls.

## Risks / Trade-offs

Check overlap with quarry mask, adjoining farms, ground already planted and rotated entrances. Avoid per-frame geometry work and test harvest interruption. Preserve same-build state only.

## Motion and lighting review

The first player pass showed the shared timber finish on standing foliage. Give planted crops soft two-sided light and a shared outdoor material. Drive small bending waves and matching shadow projection from world position and the existing presentation clock, suppressing motion when reduced. Keep worker loads, previews, stubble and buildings on their existing materials. Use one cached mesh per plant type and stage. Check a steady camera in the packaged player across a gust and with reduced motion.
