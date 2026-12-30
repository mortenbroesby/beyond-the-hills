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
- **WHEN** the player uses a desktop browser even with touch emulation, or uses a mouse as primary input
- **THEN** the joystick and its steering region are absent and keyboard shortcuts remain available

#### Scenario: Joined field kit
- **WHEN** the joystick shares the field kit frame
- **THEN** the lower left border follows the boot base around to the bottom, meeting the straight rail tangentially at rest and during a drag

#### Scenario: Leather boot
- **WHEN** a player uses the touch joystick
- **THEN** a chestnut boot sits on a teal cap with four brass marks and four teal diamonds on the base
- **AND** pulling the cap shows pace without changing the walking or running thresholds
