## ADDED Requirements

### Requirement: Read the phone field and pack
The game SHALL visually group persistent phone navigation, planning and inventory while keeping the existing input paths.

#### Scenario: Check plans
- **WHEN** Runa opens Overview or Ledger on a phone
- **THEN** a painted heading identifies the page and the named choices remain available in their existing positions

#### Scenario: Inspect gear
- **WHEN** Runa opens Pack on a phone
- **THEN** filled, selected and empty positions are visually distinct and item quantities remain readable

#### Scenario: Return to work
- **WHEN** Runa dismisses a panel and selects a resource
- **THEN** the three shortcuts remain grouped opposite the anchored dial with a distinct explicit work action above them

#### Scenario: Check recentering in portrait
- **WHEN** the menu proof frames the actual resident after testing Find Runa off screen
- **THEN** the menu hides Find Runa while she is in view even on a narrow screen
