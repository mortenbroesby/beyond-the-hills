## ADDED Requirements
### Requirement: Addressable resident detail
The Web player SHALL load full resident colour and relief together on demand through Unity Addressables.

#### Scenario: Opening and entering a valley
- **WHEN** a player opens the menu and then starts a valley
- **THEN** the resident group stays out of menu downloads and loads at world entry, with both textures applied together

#### Scenario: Unavailable or cached detail
- **WHEN** the group cannot be retrieved or the player returns to the same build
- **THEN** the preview remains usable on failure and cached content can be reused on return

#### Scenario: Packaging
- **WHEN** web delivery is assembled
- **THEN** required catalog and bundle files are verified and shipped alongside the hashed player files, while native builds retain local originals
