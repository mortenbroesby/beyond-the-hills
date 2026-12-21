## ADDED Requirements

### Requirement: Compact work selection
Runa SHALL have one expandable work control instead of persistent seed and fishing shortcuts.

#### Scenario: Exploring
- **WHEN** Runa is idle in the meadow
- **THEN** a work icon is visible and Find seeds, Seeds and Fish are hidden until opened

#### Scenario: Pick an action
- **WHEN** the player opens the work selector
- **THEN** only Garden, Harvest, Gather and Fish are offered and tapping the icon again dismisses the menu without assigning work

#### Scenario: Return to the world
- **WHEN** the player dismisses the selector, moves, switches roles or picks an action
- **THEN** the selector folds away and contextual actions remain available

#### Scenario: Manual work
- **WHEN** the player wants a single action
- **THEN** Tools still offers wild seed and soil previews, crop selection, harvesting and fishing

#### Scenario: Rotate while walking
- **WHEN** Runa can choose work in portrait or landscape
- **THEN** the two rotation targets sit directly left of the sickle on one row and turn in opposite directions with the selector open or closed
