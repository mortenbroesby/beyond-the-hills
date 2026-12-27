## Why

Room fitting and dismantling duplicate idle worker selection and trip initialization. Construction and dismantling separately decide hammer pickup. Removing and suspending a site duplicate recall logic, making cargo and site indices easy to mishandle.

## What Changes

Share these operations without changing assignment order, job eligibility, costs, delivery timing or recovery. Decisions 11, 12, 13 and 17.

## Capabilities

### New Capabilities
- site-work: deterministic selection, trip setup and release of work for a site.

## Impact

Simulation and focused tests only. Preserve existing job identifiers, serialized fields, specialist dispatch and the order in WorkDispatch.
