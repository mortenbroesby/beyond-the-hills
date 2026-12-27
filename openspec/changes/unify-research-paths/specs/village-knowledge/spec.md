## ADDED Requirements

### Requirement: Compiled research definitions
The game SHALL share validated study definitions between the simulation and the interface.
#### Scenario: Invalid catalog
- **WHEN** a study is missing, cyclic, unreachable, has no benefit or refers to an unknown unlock
- **THEN** generation fails and no player definitions are replaced
#### Scenario: Existing balance
- **WHEN** the current definitions are compiled
- **THEN** costs, prerequisites, progress, building access and queued study decisions match the original ten studies

### Requirement: Goal evaluation
The simulation SHALL report remaining work and the next step for any study goal.
#### Scenario: Interrupted work
- **WHEN** a player returns to a partially studied branch
- **THEN** completed ticks are deducted from the goal and the earliest missing study is identified
#### Scenario: Discovery
- **WHEN** the scholar has learned Handcarts but the far bank discovery is missing
- **THEN** River crafts identifies discovery as the blocker and cannot start or queue

### Requirement: Research impact report
The author SHALL be able to compare an edited catalog with a baseline without running the game.
#### Scenario: Slower Joinery
- **WHEN** the cost of Joinery increases
- **THEN** the report shows the change in normal staffed time for Joinery and Hospitality and identifies the carpenter and tavern

### Requirement: Player-directed paths
The player SHALL be able to compare disciplines and follow the route to a selected goal without committing a worker until explicitly requested.
#### Scenario: Plan a tavern
- **WHEN** the player inspects a locked tavern from a fresh research state
- **THEN** the route identifies Workshop practice first and shows 168 seconds of staffed research
#### Scenario: Change direction
- **WHEN** the player checks another discipline and returns without assigning a scholar
- **THEN** the existing work and queue remain intact and the player can still inspect the intended benefit

### Requirement: Isolated new study trials
The developer SHALL be able to compare food and construction studies before owner adoption.
#### Scenario: Try both rewards
- **WHEN** an experimental scholar completes the prerequisites and new work
- **THEN** a bread batch gains one loaf and a builder needs fewer labour ticks with unchanged materials
- **AND** unlearned studies confer no reward and the shipped player still has ten studies
