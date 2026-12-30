## Context

Decisions 17, 19, 20 and 27 preserve free planting, painted fields, roads, harvest work and the bread chain. Study 3 is the spatial reference. Paths separate crops by player choice.

## Goals / Non-Goals

Show the granary inside a working garden. No automatic subdivision, fences, raised-bed building, greenhouse, new crops or mayor policy changes.

## Decisions

Use the existing terrain road surface with independent granary coverage on completion. Keep roads, field occupancy and simulation paths authoritative. Use cached curved leaves, grain heads and deterministic clump variation. Show straw only on cut grain ground until sowing. Keep the same seed cost, work, progress, stock and controls.

## Risks / Trade-offs

Check overlap with quarry mask, adjoining farms, ground already planted and rotated entrances. Avoid per-frame geometry work and test harvest interruption. Preserve same-build state only.
