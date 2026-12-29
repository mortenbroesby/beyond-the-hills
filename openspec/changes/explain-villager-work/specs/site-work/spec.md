## ADDED Requirements

### Requirement: Explain a selected neighbour
The map inspector SHALL show a villager's current task and relevant purpose or waiting condition without changing simulation orders.

#### Scenario: An automatic helper
- **WHEN** a free automatic hauler takes a workshop batch for a shortage
- **THEN** the selected villager explains the temporary job while it is active, including after same-build restore
- **AND** completed work leaves no stale explanation on the next task

#### Scenario: An appointment waits
- **WHEN** an idle named worker has a known workplace delay
- **THEN** the inspector identifies the delay and a relevant next step
- **AND** unknown causes use factual activity or availability instead

#### Scenario: Read more and return
- **WHEN** a player opens villager details or selects the next resident
- **THEN** equipment and training remain accessible, the new selection opens on its current work and no role is taken over
