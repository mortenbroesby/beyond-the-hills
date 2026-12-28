## ADDED Requirements

### Requirement: Reuse the visible Register rows

The Register SHALL preserve row identity on screen and use bounded visual elements.

#### Scenario: Scroll across row boundaries
- **WHEN** a resident enters at either edge of a busy list
- **THEN** portraits, text and row actions match the current roster without rebuilding the visual tree on each boundary

#### Scenario: Change the roster
- **WHEN** the player filters, opens a profile or returns from Free time
- **THEN** only current results are visible and the last person remains selectable with the existing gestures
