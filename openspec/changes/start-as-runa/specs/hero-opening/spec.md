## ADDED Requirements

### Requirement: Start with one playable hero
Every new valley SHALL assign and directly follow Runa from the start without requiring travel or recruitment.

#### Scenario: New map
- **WHEN** a player starts any map and difficulty with either planning setting
- **THEN** one Runa is playable near camp with eight separate villagers, unchanged village supplies and the chosen planning setting

#### Scenario: Hand off control
- **WHEN** the player opens Village and guides another available villager
- **THEN** Runa waits outside normal labour and the player can guide her again with her own pack

#### Scenario: Restore and visit
- **WHEN** a player restores a checkpoint or visits the trading post
- **THEN** the selected role is preserved without a duplicate hero or recruitment prompt and in-person trade remains available
