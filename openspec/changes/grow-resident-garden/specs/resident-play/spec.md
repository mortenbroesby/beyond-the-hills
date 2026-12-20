## ADDED Requirements

### Requirement: Repeatable visible planting

The resident map SHALL support a repeatable harvest with guidance and the portrait panel closed.

#### Scenario: Approaching and planting

- **WHEN** a resident previews a square, cancels or steers away before arrival
- **THEN** the square is legible while selected and no success or spend occurs on cancellation
- **WHEN** planting succeeds
- **THEN** a shoot appears, the seed supply decreases by one and the player can preview an available neighbour without spending again

#### Scenario: Inspect and reap

- **WHEN** a selected crop grows
- **THEN** the solid shoots develop into golden ears at maturity, progress is readable and harvest destinations require ripe grain and available capacity
- **WHEN** a player confirms a destination
- **THEN** the resident carries a solid sheaf to the hall or packs the harvest, with feedback matching actual goods and returned seeds

#### Scenario: Visible work

- **WHEN** gathering, planting or reaping succeeds with motion enabled
- **THEN** the resident briefly reaches towards the work without blocking movement or changing the clock
- **WHEN** reduced motion is enabled or the player resumes walking
- **THEN** the flourish yields immediately

#### Scenario: Four views and small screens

- **WHEN** playing with touch or mouse at each bearing
- **THEN** turning preserves the planted beds, the menu leaves the movement and camera controls clear and walking alone never orders work

#### Scenario: Ripening under inspection

- **WHEN** a growing crop remains selected until it ripens
- **THEN** the time remaining, outline and harvest choices update together without another tap

#### Scenario: Giving packed grain from the map

- **WHEN** a resident with freshly packed grain chooses to walk home
- **THEN** arriving at the hall keeps the grain in the pack until the player explicitly gives one
- **WHEN** the handoff succeeds
- **THEN** one grain moves to the hall and one seed returns through the existing transfer rule

#### Scenario: An obstructed bed

- **WHEN** a resident turns the camera while inspecting a crop or previewing a grain plot
- **THEN** the selected square stays in view, the camera preserves its zoom and no work starts
- **WHEN** the player taps the visible ears of ripe grain above its ground diamond
- **THEN** inspection selects the crop without issuing a harvest or a walk

#### Scenario: Reverse view through the hall

- **WHEN** a selected crop would project onto the foreground hall roof
- **THEN** the foreground opens at the bed and its outline indicates growing, ready or invalid state
- **WHEN** the player cancels the selection
- **THEN** the crop opening closes and personal visibility remains unchanged

#### Scenario: Working under branches

- **WHEN** a foreground tree covers the controlled resident or the selected garden square after a turn
- **THEN** its branches open locally around the obscured subject and remain visible elsewhere
- **WHEN** inspection ends
- **THEN** the extra crop opening closes without changing any tree or crop in the simulation
