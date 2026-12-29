## ADDED Requirements

### Requirement: Shared satin play controls
The game SHALL use menu artwork on shared in-game controls without changing actions or placement.

#### Scenario: Playing in either role
- **WHEN** a player uses the Village toolbar or Runa dock
- **THEN** the controls show the menu finish and remain attached to their edges in portrait, landscape and desktop layouts

#### Scenario: Opening a panel
- **WHEN** a player opens shared play panels and chooses actions
- **THEN** frame and button art distinguish primary and secondary actions while preserving disabled, warning, focus and press feedback and journal illustrations

### Requirement: Village action strip
The village SHALL show raised painted icons over blue satin keys inside one fine brass perimeter.

#### Scenario: Choosing a village command
- **WHEN** a player views the village on a flat map or hillside
- **THEN** Build, People, Overview and More retain their order with Land before More only on hillsides, with labels and icons inside the reserved strip
- **WHEN** a player presses a key
- **THEN** its face turns honey with dark lettering, the full target retains its command and release restores the idle face with distinct keyboard focus

#### Scenario: Adapting to the available width
- **WHEN** the safe viewport changes or Land appears or disappears
- **THEN** the visible actions automatically share the row equally without stretching their painted icons or leaving a blank slot
