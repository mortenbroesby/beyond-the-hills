## ADDED Requirements
### Requirement: Physical public inventory
Each public chest SHALL own 24 stack slots accessible at that building.
#### Scenario: Exchange and spend
- **WHEN** a resident puts a stack in a blue chest
- **THEN** that chest shows the stack, another chest does not, and villagers can spend those goods once
#### Scenario: Abundant shared space
- **WHEN** the hall opens
- **THEN** its six public chests provide 144 slots and a new public chest adds 24
#### Scenario: Safe custody
- **WHEN** a player retrieves items or edits furniture
- **THEN** protected planks remain reserved, fresh goods yield seed only once, private goods stay isolated and occupied chests cannot be lost
#### Scenario: Restore
- **WHEN** the same build restores a village
- **THEN** chest locations and contents persist and invalid inventories are rejected
### Requirement: Restocking and spare space
Automatic work SHALL leave space for residents and trade.
#### Scenario: Surplus
- **WHEN** a workshop has two stacks of its output in stock and no outstanding delivery
- **THEN** it waits for demand, residents may still deposit and trade, and spare villagers may visit neighbours
