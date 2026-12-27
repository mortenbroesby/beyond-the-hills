## Why

Every new worker job or building rule currently extends the Unity save parser. Simulation tests can exercise individual checks but cannot run the same combined acceptance decision. Decisions 11, 12, 13, 17 and 27 depend on restoring the same village and control state.

## What Changes

Move settlement validation to the engine-independent simulation. Retain the Unity build, sequence, stress slot, serialization and recovery boundary. Preserve the format and the outcome for existing same-build state.

## Capabilities

### Modified Capabilities
- valley-checkpoints: make settlement eligibility independently testable while preserving safe checkpoint rotation.

## Impact

ValleySave, simulation and regression tests. No storage, gameplay, presentation or deployment changes. Coordinate with consolidate-valley on player measurement.

Update the packaged recovery fixture where necessary to reach the original checkpoint assertions with current building geometry.
