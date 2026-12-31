## Why

[Smarter villages · #550](https://github.com/mortenbroesby/beyond-the-hills/issues/550) asks how a village can plan ahead without losing track of what a resident just did. A fast oven cannot help a household if flour arrives after supper. The same question applies to timber, crews and fuel. Give the simulation one reliable way to answer what is available, who has claimed it and when a chain can deliver.

## What Changes

Deliver the [milestones](tasks.md) in order. Separate observation, estimation and commitment inside the existing fixed-step simulation. Build the first two consumers around food delivery and timber supply. Use the same evidence for short actions, medium-term deadlines and longer-term mayor reviews. Compare alternatives in replay before enabling any new policy.

This proposal is planning only. Each implementation must first specify its slice, decision rights, acceptance fixtures and rollback in OpenSpec. Existing player rules stay in force. [River Meadow](../2026-12-31-grow-river-meadow-life/tasks.md) owns the visible workplace and winter stories.

## Capabilities

### New Capabilities

- `village-simulation` — live decision facts, bounded chain forecasts and deterministic comparison of proposed actions.

## Impact

Future work touches Assets/Simulation, Tests and Tools/VillageLab. The Unity player consumes the same outcomes. No new package, save schema, tuning change, mandatory event bus or player interface is part of this proposal.
