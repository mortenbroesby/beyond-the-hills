## ADDED Requirements

### Requirement: Balance the four edges of phone actions
The game SHALL account for the painted button shadow when placing compact touch actions and their contents.

#### Scenario: Hold Cook
- **WHEN** a player presses the camp action in portrait or landscape
- **THEN** the painted face has equal space on all four sides within rounding tolerance and the press rim is evenly inset without moving the label

#### Scenario: Nearby work and notifications
- **WHEN** a player sees work, a neighbouring resident or Signe's letter
- **THEN** the end buttons line up with the vertical margins and the command targets remain separate

#### Scenario: Pack actions
- **WHEN** Runa selects a stack, tool or empty slot
- **THEN** available and disabled controls align in two evenly spaced rows and Cancel stays accessible
