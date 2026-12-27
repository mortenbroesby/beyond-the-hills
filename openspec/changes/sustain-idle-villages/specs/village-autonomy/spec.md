## ADDED Requirements

### Requirement: Ready village growth
A ready River Meadow village SHALL begin with active planning and build through ordinary labour and supply.

#### Scenario: Watch without input
- **WHEN** the player starts with a village and waits in daylight
- **THEN** real construction starts and completes without player orders
- **AND** choosing to plan personally still stops automatic orders

### Requirement: Idle help
Runa SHALL help a founded village after a short idle delay in both personal and village views.

#### Scenario: Need fish
- **WHEN** Runa is free in daylight and village food needs work
- **THEN** she walks to a known bank, fishes and brings the catch home without changing the view or spending pack goods

#### Scenario: Take over
- **WHEN** a player steers or takes control before a catch
- **THEN** Runa yields immediately without awarding a fish or overwriting explicit work
- **AND** a catch already earned remains subject to ordinary delivery

#### Scenario: Hands off the journey
- **WHEN** Runa is still travelling alone or the player gave her another job
- **THEN** the idle routine leaves that state untouched

#### Scenario: Resume
- **WHEN** restoring an idle or helping Runa
- **THEN** she continues without duplicating work, cargo or rewards
