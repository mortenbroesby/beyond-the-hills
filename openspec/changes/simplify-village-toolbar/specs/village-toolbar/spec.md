## ADDED Requirements

### Requirement: Village actions
Village navigation SHALL show four labelled Hybrid Fjord actions and keep road planning accessible in Build.

#### Scenario: Open a destination
- **WHEN** a player uses the Village toolbar in either phone orientation
- **THEN** Build, People, Overview and More have distinct icons and working targets in that order, with no Road target or resource strip

#### Scenario: Plan a road
- **WHEN** the player opens Build before or after hall completion
- **THEN** Road is visible without scrolling and enters the existing road tool without placing anything, while the R shortcut, Power grid availability, project scrolling and close control retain their behaviour

#### Scenario: Inspect the main Village toolbar
- **WHEN** the Village toolbar is visible
- **THEN** the four actions share one brass-framed surface without individual outlines, with a visible response to hover, focus and press
