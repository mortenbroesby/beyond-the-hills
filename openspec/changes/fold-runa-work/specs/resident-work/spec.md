## ADDED Requirements

### Requirement: Compact work selection
Runa SHALL have one expandable work control instead of persistent seed and fishing shortcuts.

#### Scenario: Exploring
- **WHEN** Runa is idle in the meadow
- **THEN** Choose work is visible and Find seeds, Seeds and Fish are hidden until opened

#### Scenario: Pick an action
- **WHEN** the player opens the work selector
- **THEN** they can preview wild seeds, choose crops, sow, cast once, select repeating work or dismiss without assigning work

#### Scenario: Return to the world
- **WHEN** the player dismisses the selector, moves, switches roles or picks an action
- **THEN** the selector folds away and contextual actions remain available
