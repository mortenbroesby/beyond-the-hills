## ADDED Requirements
### Requirement: Explicit construction responsibility
A fresh game SHALL require a construction choice and permit later reassignment outside Settings.

#### Scenario: New valley
- **WHEN** a player reaches setup on any difficulty
- **THEN** neither choice is selected and starting requires choosing personal construction or appointing a mayor

#### Scenario: Personal orders
- **WHEN** the player chooses to build
- **THEN** nobody is mayor and the village places no new orders until the player appoints one

#### Scenario: Council handoff
- **WHEN** a player appoints a mayor or takes charge in the council
- **THEN** only future orders change responsibility, current work and hero control continue and saving and continuing preserve the choice

#### Scenario: Settings
- **WHEN** Settings opens before or during a game
- **THEN** it contains no automatic building switch
