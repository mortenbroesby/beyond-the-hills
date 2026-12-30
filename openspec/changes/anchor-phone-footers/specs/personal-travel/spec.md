## ADDED Requirements

### Requirement: Rounded phone docks
On phones the game SHALL move bottom controls and their existing frames down together with a small visible margin.

#### Scenario: Travelling
- **WHEN** a player steers or releases in portrait or landscape with a bottom inset
- **THEN** the rounded base stays near the bottom and only the knob moves

#### Scenario: Changing activity
- **WHEN** switching between field kit, village tools, building and interiors
- **THEN** controls and hit targets move with the dock without stretching the backing
- **AND** top and side insets remain intact

#### Scenario: Desktop input
- **WHEN** the primary pointer is a mouse even on a touch-capable desktop
- **THEN** the joystick and its steering region are absent and keyboard shortcuts remain available
