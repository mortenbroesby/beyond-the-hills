# valley-checkpoints Specification

## Purpose
Use the same settlement checks in the player and headless tests so an invalid checkpoint cannot displace a recoverable save from the same build.

## Requirements

### Requirement: Independent settlement acceptance
The player SHALL use the same engine-independent settlement checks that headless tests can invoke.

#### Scenario: Preserve legitimate work
- **WHEN** a valid settlement with an active furniture delivery is validated and restored
- **THEN** the order and its carried material survive and the worker finishes once without an extra charge

#### Scenario: Reject malformed state
- **WHEN** settlement data contains invalid control, terrain, sites, workers or dependent jobs
- **THEN** validation fails without publishing the candidate or accepting a partially repaired settlement

#### Scenario: Preserve the checkpoint boundary
- **WHEN** an otherwise valid checkpoint has a foreign build, invalid sequence or mismatched stress slot
- **THEN** the player rejects that checkpoint and keeps recovery from the other valid same-build slot available

#### Scenario: Exercise recovery with a legal construction sequence
- **WHEN** the packaged recovery scenario builds its six workplaces on seed zero Meadow
- **THEN** each plot uses ordinary placement and confirmation with legal footprints before checking carried planks, foreign-build rejection and fallback
