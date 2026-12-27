## ADDED Requirements

### Requirement: Anchored activity
The game SHALL attach passive work and travel messages to the quick bar.
#### Scenario: Travelling home
- **WHEN** Runa carries fish or grain or walks to a task
- **THEN** the activity shares the toolbar width and background, clears when done and leaves controls accessible

### Requirement: Expedition score
Music SHALL follow the expedition independently of enemy proximity.
#### Scenario: Through the galleries
- **WHEN** a player enters the cave with Music enabled, explores and fights
- **THEN** Frostwatch fades in at entry and stays through safe passages and combat, obeys mute and stops on exit or title

### Requirement: Spear grip
The spear SHALL move with the gripping hand.
#### Scenario: Using the spear
- **WHEN** Runa walks, guards, thrusts and recovers
- **THEN** her wrist stays on the shaft and the attack extends forward without changing weapon scale, mining or combat timing
