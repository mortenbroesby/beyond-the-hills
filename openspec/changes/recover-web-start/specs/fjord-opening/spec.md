## ADDED Requirements

### Requirement: Recover an interrupted web launch
The web loader SHALL retain the version and offer recovery without exposing raw exceptions or clearing the saved game.

#### Scenario: Background interruption
- **WHEN** startup fails after the page is hidden
- **THEN** retry once when visible and online and offer a manual retry if it fails again

#### Scenario: Failed or stalled launch
- **WHEN** the loader script or runtime fails or loading stops progressing
- **THEN** show a touch-sized retry control in portrait and landscape and keep healthy transfers alive

#### Scenario: Return after successful startup
- **WHEN** the runtime is ready and the player switches apps
- **THEN** loading recovery never reloads the running game
