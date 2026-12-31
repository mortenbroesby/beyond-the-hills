# village-agriculture Specification

## Purpose
Follow a new crop from first planting to village production and keep field work tied to the farmer’s actual route.

## Requirements

### Requirement: Introduce a discovered field crop

Runa SHALL be able to bring Mosgrim’s turnip variety to village farmers in River Meadow.

#### Scenario: Discovery and demonstration
- **WHEN** Runa discovers quartz, buys Mosgrim’s turnip seeds and completes a hand planting of that variety
- **THEN** the planting consumes one mixed seed and keeps its personal head start
- **AND** the receipt explains how to unlock the farm crop and the farm remembers it after founding, role changes and recovery

#### Scenario: No automatic planting
- **WHEN** Runa plants ordinary turnips, only buys the packet, cancels planting or merely walks
- **THEN** no farm unlock or field order is created
- **AND** unavailable orders and checkpoints with an unearned field crop are rejected

#### Scenario: A farm harvest
- **WHEN** the planner paints and confirms turnips after introduction
- **THEN** a farmer tills and sows using one mixed seed, grows the crop for the ordinary field duration and carries it to the gate
- **AND** restoring the trip delivers exactly one serving and one mixed seed without grain
- **AND** the existing field choices and policies remain available on desktop and phone layouts

### Requirement: Reach the field visibly

A harvester leaving a crowded hall SHALL reach the ripe plot visibly before carrying its grain.

#### Scenario: Morning departure through a group

- **WHEN** a resident takes the market morning harvest while neighbours wait outside the hall
- **THEN** the worker reaches the plot on foot and departs with the sheaf without displacing stationary neighbours
- **AND** local spacing leaves the job schedule and deposit unchanged
