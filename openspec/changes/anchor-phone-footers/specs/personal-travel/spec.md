## ADDED Requirements

### Requirement: Bottom edge continuity
On phones the game SHALL paint bottom dock backgrounds to the physical screen edge while keeping interactive controls within the safe area.

#### Scenario: Travelling
- **WHEN** a player steers or releases in portrait or landscape with a bottom inset
- **THEN** the base stays anchored through the inset and only the knob moves

#### Scenario: Changing activity
- **WHEN** switching between field kit, village tools, building, interiors and supported bottom panels
- **THEN** the lower backing meets the glass without moving button targets under system gestures
- **AND** floating dialogs and panels above another row retain their spacing
