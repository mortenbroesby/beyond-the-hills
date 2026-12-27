## ADDED Requirements

### Requirement: Target the current worktree with Unity CLI
The Mac Editor workflow SHALL launch Unity CLI with an isolated snapshot of the current game files, a distinct preferences namespace and a verified local Pipeline package. It SHALL preserve the source project and player build inputs.

#### Scenario: Open a working copy
- **WHEN** a developer launches from a worktree with local game edits
- **THEN** the CLI opens Assets/Valley.unity in a fresh project containing those edits and reports its path for subsequent commands
- **AND** other Editors, player manifests and save preferences remain untouched

#### Scenario: Reject an unverified dependency
- **WHEN** the Pipeline archive does not match the pinned digest
- **THEN** the launcher stops before starting Unity

#### Scenario: Editor unavailable
- **WHEN** the CLI cannot reach the requested Editor or open the scene
- **THEN** the launcher fails without reporting a usable project or selecting an unrelated instance
