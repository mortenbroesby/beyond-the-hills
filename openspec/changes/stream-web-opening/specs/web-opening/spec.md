## ADDED Requirements
### Requirement: Interactive opening
The web game SHALL accept reversible input during download and respect existing checkpoints.

#### Scenario: Before the engine is ready
- **WHEN** game data is delayed
- **THEN** the visitor can read the guide and choose an entry with visible version and real progress

#### Scenario: A checkpoint already exists
- **WHEN** a visitor requests a new start before save validity is known
- **THEN** Unity protects the existing checkpoint and requires its normal replacement confirmation

#### Scenario: Confirming a queued start
- **WHEN** a player confirms replacement
- **THEN** the selected role and difficulty apply once and cancelling instead discards both

#### Scenario: Interrupted loading
- **WHEN** the download stalls or fails
- **THEN** the player can retry without losing a checkpoint or entering an automatic reload loop

### Requirement: Independent artwork
The web build SHALL deliver large textures separately with stable URLs for identical content.

#### Scenario: Opening a new release
- **WHEN** a release reuses an illustration
- **THEN** the illustration has the same content address and the initial data file omits its full-size copy

#### Scenario: Optional art is delayed
- **WHEN** a portrait or study illustration has not arrived
- **THEN** the interface remains usable and displays a local preview
