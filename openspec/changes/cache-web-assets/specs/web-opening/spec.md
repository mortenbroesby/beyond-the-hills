## ADDED Requirements
### Requirement: Reusable web downloads
The player SHALL reuse locally available unchanged game assets and fetch changed ones without requiring storage.

#### Scenario: Another release
- **WHEN** a player returns and an illustration changes
- **THEN** the browser requests the new illustration and reuses cached unchanged files while checking the current page normally

#### Scenario: Cache unavailable
- **WHEN** caching fails or the browser evicts files
- **THEN** the player can still download and run the game

### Requirement: Web size controls
The build SHALL discover preview-enabled art and guard the initial transfer.

#### Scenario: Reviewing new art
- **WHEN** a pull request adds a large resource
- **THEN** the review reports source size changes and identifies candidates for deferred delivery

#### Scenario: Packaging a release
- **WHEN** an export exceeds the startup budget or lacks referenced artwork
- **THEN** packaging fails before publication
