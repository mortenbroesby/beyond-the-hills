## ADDED Requirements

### Requirement: Package from tracked settings
The player builder SHALL consume the tracked project settings and preserve the original project version after a release build.

#### Scenario: Numbered export
- **WHEN** a release number is provided
- **THEN** the exported player reports that version and subsequent builds inherit the original project version

#### Scenario: Incorrect scene
- **WHEN** the Valley scene is missing or is not the first enabled scene
- **THEN** packaging fails without creating a scene or replacing the scene list

#### Scenario: Existing delivery commands
- **WHEN** the Mac proof and Web release commands build the game
- **THEN** the Mac player supports recovery and the Web package includes the versioned loader, artwork and game files
