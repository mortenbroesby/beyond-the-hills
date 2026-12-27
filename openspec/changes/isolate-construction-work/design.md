## Context

An arriving carrier can finish staging or leave. If building starts, remaining ticks depend on previous progress while the full duration determines each contribution.

## Goals / Non-Goals

Make local transitions testable without running an entire settlement. Preserve work and production order. Do not introduce a new job model or change timers.

## Decisions

ConstructionWork handles material arrival, the base duration, start with the adjusted duration and release of a completed crew. Keep the existing town-wide benefit calculation in Town. On completion, consume materials, fill housing, shelve goods and signal hall completion before releasing workers.

## Risks / Trade-offs

Retain the order of integer rounding, the single-tick minimum, credit only workers already building and send travelling crew home with their cargo. Verify full state replay as well as direct transitions.
