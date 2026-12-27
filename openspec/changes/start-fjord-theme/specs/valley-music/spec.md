## ADDED Requirements

### Requirement: A musical welcome
The game SHALL offer the original title theme before Play without overriding mute.
#### Scenario: An opening that permits playback
- **WHEN** an enabled player loads the game with audible autoplay allowed
- **THEN** the theme starts without choosing Play and continues through the title without doubling
#### Scenario: Autoplay denied
- **WHEN** the browser blocks audio
- **THEN** the player can unlock music by interacting with the opening without starting a journey and the game remains usable silently
#### Scenario: Muted return
- **WHEN** a player returns with Music off
- **THEN** the opening respects that choice and the player can enable music again
