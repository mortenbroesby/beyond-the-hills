## ADDED Requirements

### Requirement: In-person workplace transfers
Runa SHALL be able to approach the visible supply station and explicitly give one supported input or take one free output using her pack and the workplace’s real stock.

#### Scenario: Approach an indoor rack without spending
- **WHEN** Runa selects the rack or its phone shortcut from across the room
- **THEN** she walks beside it without moving any goods and may cancel or exit

#### Scenario: Transfer and recovery
- **WHEN** an available transfer is confirmed at the station
- **THEN** a single unit changes hands, the visible count updates and save recovery preserves stock and any seed exactly once

#### Scenario: Conflicts and shortages
- **WHEN** a load is reserved, a recipe or stock changes, the site is suspended, the pack lacks room or no path is open
- **THEN** the unavailable action explains the obstacle and cannot change stock or disrupt workers
