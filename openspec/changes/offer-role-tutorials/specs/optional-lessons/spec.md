## ADDED Requirements

### Requirement: Optional role lessons
The player SHALL choose free play or a role tutorial without losing normal controls.

#### Scenario: Ignore the introduction
- **WHEN** a resident starts with default settings
- **THEN** walking, direct harvesting and fishing are available without completing or declining a prompt

#### Scenario: Manage the village
- **WHEN** the player opts into a village tutorial
- **THEN** the lessons explain village work and reflect the starting camp or hall without ordering construction

#### Scenario: Leave and return
- **WHEN** the player skips pages, dismisses a lesson and restores the same game
- **THEN** the lesson stays dismissed, active work is preserved and tutorials are available again on request

### Requirement: Read the game roadmap
The game SHALL present the repository's player roadmap independently of tutorials.

#### Scenario: Discover the game
- **WHEN** a new player opens Settings on the title screen and chooses About & roadmap
- **THEN** they can browse what they can play now and distinguish it from the vision without entering a valley

#### Scenario: Return with a save
- **WHEN** a player opens the roadmap through Settings and closes it
- **THEN** they return to Settings with the same game and tutorial state

#### Scenario: Start from an inspector
- **WHEN** a player opens a lesson through the day report with a building or resident selected
- **THEN** close the inspector so the lesson appears immediately without interrupting the current job

#### Scenario: Read in depth
- **WHEN** a reader scrolls from the overview into the detailed chapters on a phone or desktop
- **THEN** the text flows past the viewport without page turns, contents links reach specific sections and the reader can return to the overview

#### Scenario: Settings owns the guide
- **WHEN** a player opens the fresh title
- **THEN** Settings follows Play directly without an About & roadmap button, and closing the guide returns to Settings before the title

#### Scenario: Other title actions
- **WHEN** a player has a saved valley or a trial
- **THEN** the second action remains New valley or Regular game respectively and the guide remains available in Settings
