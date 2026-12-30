## ADDED Requirements

### Requirement: A continuous personal interface
The Meadow SHALL preserve personal control and navigation through both founding choices.

#### Scenario: Before founding
- **WHEN** Runa opens her controls
- **THEN** the clock, journal, settings, pack and actions have stable positions and browsing does not spend, found a village or start work

#### Scenario: The cart arrives
- **WHEN** the player delegates planning or plans personally and restores after arrival
- **THEN** Runa remains controlled with the chosen planning policy, same personal anchors and access to village tools

#### Scenario: Village actions
- **WHEN** Runa browses buildings, people or reports and returns to the map
- **THEN** she remains controlled without automatically issuing orders or walking during placement
- **AND** the full Village workspace remains available by explicit choice

### Requirement: One-tap destination switch
A founded Meadow SHALL show the other view as the switch destination.

#### Scenario: Switch and return
- **WHEN** the player taps the village icon on Runa’s idle map and then the portrait on the Village toolbar
- **THEN** each takes one tap, returns to Runa without changing the planner or zoom, and neither starts a world action

#### Scenario: Quiet solo play
- **WHEN** the village has not been founded
- **THEN** no switch appears and founding still requires confirmation

#### Scenario: Locate Runa
- **WHEN** Runa is outside the camera view
- **THEN** Actions offers Find Runa until she is back on-screen

### Requirement: Shared Meadow header
Both founded map views SHALL keep the same clock, map, journal and settings.

#### Scenario: Check mail while planning
- **WHEN** a player switches to Village, opens the journal and closes it
- **THEN** the journal and its unread indicator use the same location and source as in Runa view and the player stays in Village
- **AND** the sky clock still offers pause, speed and daily report and the destination changes under the right edge of navigation

#### Scenario: Read without accepting
- **WHEN** the player reads a letter from Village
- **THEN** the letter is archived across both views without accepting invitations, walking or switching to personal play

### Requirement: Destination tab under navigation
The founded Meadow SHALL put a named destination under the right edge of navigation in both idle views. Narrow navigation SHALL share a panoramic header and wide mouse layouts SHALL group playback with time and center the action tray.

#### Scenario: Switch using pointer or keyboard
- **WHEN** a player taps the destination, swipes horizontally from the tab or presses V on the idle map
- **THEN** the view switches once, frames the destination without changing zoom, and offers the way back
- **AND** a cancelled or vertical swipe, or input on an unrelated control, cannot activate the switch

#### Scenario: Touch and mouse
- **WHEN** playing as Runa before and after founding
- **THEN** the touch stick stays anchored at the lower left and desktop actions remain reachable by mouse without a swipe
- **AND** solo care remains available before founding without a role switch

#### Scenario: Role switch after play review
- **WHEN** the player changes role in a founded Meadow on phone or desktop
- **THEN** the tab stays attached to the same upper right edge and shows Runa or Village with the corresponding portrait or cottage and opposed arrows
- **AND** notices and mail leave the tab usable and the lower tray has no duplicate switch
