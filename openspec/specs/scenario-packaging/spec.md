# scenario-packaging Specification

## Purpose
Keep development and stress scenarios available to verification tools while preserving the normal opening for players.

## Requirements

### Requirement: Ordinary opening
Normal Mac and Web players SHALL omit temporary village starts and test settlement constructors.

#### Scenario: Settings on the title
- **WHEN** a player opens Settings with or without a checkpoint
- **THEN** audio and controls remain grouped, the guide and Back remain reachable and there is no scenario action or empty row

#### Scenario: A real valley
- **WHEN** a player starts or continues a valley
- **THEN** the ordinary landscapes, solo and village choices and checkpoint rules remain available without a trial route

### Requirement: Isolated developer fixtures
Headless, proof and performance tests SHALL keep their existing deterministic workloads outside regular play.

#### Scenario: Stress and restore
- **WHEN** a developer runs Building rush or exercises a temporary village in proof
- **THEN** the workload can still run and leaving the trial preserves the ordinary checkpoint
