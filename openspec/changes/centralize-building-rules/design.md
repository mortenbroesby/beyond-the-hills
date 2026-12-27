## Context

Site exposes room information and Town exposes rotated yards. Placement, logistics, art, household rules and loading rely on the same answers.

## Goals / Non-Goals

Provide one immutable layout per kind and keep the existing production catalog as the price source. No new fields in saved state, data format, or UI.

## Decisions

Retain Site and Town queries as the gameplay API. Keep geometry operations, entry eligibility for unfinished sites and dynamic occupancy separate from static definitions. Preserve fallback behavior for invalid enum values until validation rejects them.

## Risks / Trade-offs

Compact farms have a special anchor. Even plots rotate asymmetrically. Several outdoor sites still need floor dimensions for storage. Pin every existing kind before extraction, including prices, entry and room dimensions, and exercise orientation and budget checks.
