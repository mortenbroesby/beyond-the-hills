## ADDED Requirements

### Requirement: Personal slots and quick access
Each resident SHALL own 24 stackable slots including six quick slots.

#### Scenario: Organise and use
- **WHEN** a resident gains goods from the hall, harvest or mine
- **THEN** compatible stacks fill before empty slots and overflow cannot erase or duplicate goods
- **WHEN** a player moves, combines, swaps or splits stacks by touch or mouse
- **THEN** counts and tool upgrades follow the item and both views reflect the same slots
- **WHEN** a player chooses a quick slot by touch, click or keys 1 through 6
- **THEN** selection is clear and a selected tool equips when safe without triggering work or spending resources

#### Scenario: Multiple tools
- **WHEN** the resident crafts another tool, changes active tools, upgrades, recycles or exchanges one
- **THEN** the other tools survive independently and only the active tool affects work
- **WHEN** the worker is busy or underground
- **THEN** switching cannot change the cost or outcome of ongoing work

### Requirement: Custody and recovery
Personal storage SHALL remain separate from village stock and job cargo.

#### Scenario: At the hall
- **WHEN** the resident takes or gives one item or a stack or deposits materials
- **THEN** only available, unreserved quantities move, tools stay personal and fresh seeds return once
- **WHEN** away from the hall or lacking room
- **THEN** disallowed transfers leave inventory and stock unchanged

#### Scenario: Handoff and restore
- **WHEN** switching roles or people and restoring a valid checkpoint from this build
- **THEN** each person retains their ordered slots, selected quick slot and equipped tool
- **WHEN** invalid slots, illegal quantities, impossible tool state or a foreign build are loaded
- **THEN** reject the checkpoint
- **WHEN** a villager departs
- **THEN** recover all their supplies and tool materials once
