## ADDED Requirements
### Requirement: Shared labour
The village SHALL allow one to three builders per unfinished hall or building with automatic staffing, visible tool use and one material bill.
#### Scenario: Workers join
- **WHEN** three idle workers without gear build together
- **THEN** two take hammers and one contributes more slowly by hand, finishing sooner than a pair
#### Scenario: A worker owns a hammer
- **WHEN** an equipped worker joins
- **THEN** personal gear keeps its speed advantage without using a loan
#### Scenario: Work is interrupted
- **WHEN** staffing shrinks, the project stops or a builder is recalled
- **THEN** released workers stop contributing and bring borrowed tools back
#### Scenario: Save during work
- **WHEN** a paused crew resumes in the same build
- **THEN** progress, crew limits and loans survive and another build rejects the checkpoint
### Requirement: Expandable storage
The game SHALL display camp crates and allow additional warehouse capacity for shared trade goods.
#### Scenario: A bin fills
- **WHEN** stock reaches its production limit
- **THEN** new production waits until spending or a completed warehouse creates room
#### Scenario: Capacity falls
- **WHEN** a warehouse is removed with surplus remaining
- **THEN** visible outdoor overflow remains spendable
