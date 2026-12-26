## ADDED Requirements

### Requirement: Deliberate first actions
The solo interface SHALL let players predict and choose activities without committing by browsing.

#### Scenario: New arrival
- **WHEN** a player starts as Runa and opens Actions
- **THEN** the menu explains the available activities and keeps movement, inventory and settlement unchanged

#### Scenario: Compare a stop and a home
- **WHEN** the player opens the camp options
- **THEN** temporary fire and shelter have distinct explanations with their cost and the player can go back without spending or inviting

#### Scenario: Reach ordinary work
- **WHEN** a player chooses to gather, visit a neighbour or return to camp
- **THEN** the label describes the outcome, existing eligibility checks apply and a blocked action remains recoverable

#### Scenario: Continue after founding
- **WHEN** the player confirms a hall
- **THEN** the existing settlement controls and personal role remain reachable

#### Scenario: Look up a request
- **WHEN** Runa opens the journal from her personal map
- **THEN** a named view distinguishes optional pursuits from world actions, preserves unread letters and lets the player browse without accepting work or moving

#### Scenario: Learn a symbol
- **WHEN** an icon replaces a navigation label on the HUD
- **THEN** it has a stable position, a named action and an immediately recognisable destination with an exit, without requiring hover to learn the outcome

### Requirement: Check for floating UI
The game UI review skill SHALL require a visual anchoring check for every UI change.

#### Scenario: An adjacent control moves
- **WHEN** a HUD change leaves the mobile joystick base stranded above empty space, even if its coordinates are stable
- **THEN** the review flags the floating control and requires a corrected layout before acceptance
