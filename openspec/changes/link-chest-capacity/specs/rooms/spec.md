## ADDED Requirements
### Requirement: Physical village capacity
The settlement SHALL derive its storage from public furniture.
#### Scenario: Build and share
- **WHEN** a resident builds a chest with a spare plank
- **THEN** it starts public and adds two places per good for work and trade
#### Scenario: Limits
- **WHEN** a resident lacks spare timber or edits either permanent hall chest
- **THEN** the action fails without spending or changing capacity
#### Scenario: Shrinkage
- **WHEN** a movable public chest is removed or marked private
- **THEN** capacity falls and any excess stays available outside
### Requirement: Local private storage
The game SHALL keep private goods at their chosen chest.
#### Scenario: Ownership
- **WHEN** a player deposits something privately and reloads the same build
- **THEN** only that chest contains it and villagers cannot spend it
#### Scenario: Safety
- **WHEN** a private chest contains goods
- **THEN** the player must empty it before publishing, removing or demolishing it
