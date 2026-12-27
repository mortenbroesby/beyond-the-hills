## ADDED Requirements

### Requirement: Coordinated opening controls
The game SHALL use a compact speaker on the title and matching Web loader with a Satin loading panel.
#### Scenario: Music access
- **WHEN** the player needs to enable, unlock or mute the music
- **THEN** the upper-right speaker shows the state and changes it without starting a game
#### Scenario: Loading
- **WHEN** the Web download is pending
- **THEN** the Satin panel keeps the title, progress, version and retry readable and clear of the speaker

### Requirement: Illustrated journey selection
The game SHALL distinguish difficulty selection from the two starts after Play.
#### Scenario: Choosing a start
- **WHEN** the player chooses Easy or Normal
- **THEN** selection and winter crop rate update without starting the game
- **AND** the illustrated Satin actions describe a staffed village and a solo start before entering the chosen path
#### Scenario: Back
- **WHEN** the player backs out of setup
- **THEN** the title returns without replacing a save
