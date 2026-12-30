## ADDED Requirements

### Requirement: Continuous walking controls
The hall and windmill SHALL retain the outdoor personal HUD when crossing their thresholds.

#### Scenario: Walking indoors
- **WHEN** a resident walks through a cutaway entrance
- **THEN** the outdoor clock and navigation stay in place and the stick retains its outdoor centre and held gesture
- **AND** the visitor can reach local storage or supplies and leave without a replacement room title screen

#### Scenario: Interaction
- **WHEN** the visitor inspects storage, opens the pack or chooses a furnishing
- **THEN** controls remain reachable and dismissing the interaction restores the walking controls
- **AND** village inspection retains its own planning actions

#### Scenario: Leaving
- **WHEN** the visitor walks outside
- **THEN** zoom and the personal controls continue without an extra confirmation or loading screen

#### Scenario: Approach scenery
- **WHEN** a walking visitor crosses the threshold
- **THEN** the live scenery aligns with the approach without the village inspector's blur or vignette
- **AND** other residents remain in view while the visitor appears only once

#### Scenario: The same field kit
- **WHEN** Runa walks from River Meadow into either modeled building
- **THEN** Pack, Actions, Work and the contextual gathering control retain their outdoor art, positions and controls
- **AND** Outside and the local stock action take the nearby slots, with chest placement under Actions
- **AND** dismissing Actions or Work leaves Runa inside

#### Scenario: Choosing work indoors
- **WHEN** a stationary visitor opens Work and time advances
- **THEN** the chooser stays open until dismissal, movement or selection
- **AND** choosing an outdoor job returns the resident to the valley with that job enabled
