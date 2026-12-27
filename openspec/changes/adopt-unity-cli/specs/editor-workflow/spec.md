## ADDED Requirements

### Requirement: Target the current worktree with Unity CLI
The live Mac workflow SHALL use the actual worktree and its Library with project-owned Pipeline. It SHALL isolate normal Editor preferences from other worktrees and players.

#### Scenario: Open twice
- **WHEN** a developer launches, closes and relaunches in a worktree
- **THEN** the CLI opens Assets/Valley.unity at that root using the existing Library without staging copies, rewriting the product name or fetching a separate package archive
- **AND** local edits remain available and neither development nor release players enable the runtime command server

#### Scenario: Isolated preferences
- **WHEN** normal Play Mode saves checkpoints, hints or settings
- **THEN** their keys are stable within this worktree and distinct from other worktrees and packaged keys
- **AND** packaged keys and same-build recovery and foreign-build rejection remain unchanged

#### Scenario: Occupied or unavailable Editor
- **WHEN** a worktree is busy, readiness fails or status identifies another project or process
- **THEN** the launcher issues no scene command and leaves other Editors untouched
- **WHEN** opening the scene fails
- **THEN** the launcher reports failure and stops only its own process

#### Scenario: Generated package settings
- **WHEN** Unity writes its local Package Manager UI state
- **THEN** the generated settings file is excluded from Git status while manifest and lock changes stay visible
