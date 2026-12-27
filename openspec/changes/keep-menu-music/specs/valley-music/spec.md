## ADDED Requirements

### Requirement: Ready menu music
The Web title SHALL let players start or mute music after loading without entering Settings or starting the game.
#### Scenario: Gesture required
- **WHEN** autoplay is blocked and the loading screen has gone
- **THEN** Enable music starts the theme on the ready menu and the same control can mute it
#### Scenario: Returning muted
- **WHEN** a player returns with music off
- **THEN** the menu stays quiet until explicitly enabled

### Requirement: Varied village opening
Gameplay SHALL shuffle the six village pieces independently of the title theme.
#### Scenario: Return to play
- **WHEN** a new session starts village playback with a known previous opener
- **THEN** a different piece opens and all six pieces remain available once per round
