## ADDED Requirements

### Requirement: Learnable world actions
The personal interface SHALL keep selectable targets identifiable and preserve explicit consent.

#### Scenario: Choose between a door and a neighbour
- **WHEN** a resident stands beside a usable building and an available neighbour
- **THEN** the player can recognise and select either destination without cycling through unnamed numbers
- **AND** browsing never enters or greets automatically

#### Scenario: Pick a visible neighbour
- **WHEN** Runa selects a visible adult neighbour on the map in a founded village
- **THEN** a named portrait offers a reversible way to inspect that person without walking, talking or starting an outing
- **AND** cancellation and movement clear the choice while selecting open ground still moves Runa
- **AND** existing doorway and workplace actions remain reachable

#### Scenario: Approach a resource
- **WHEN** the player selects a tree, shore, camp, workshop or clear ground
- **THEN** applicable actions identify the target and distinguish moving, inspecting and committing
- **AND** walking alone cannot cut, spend, clear, fight or accept a mission

#### Scenario: Choose a tree or a bank
- **WHEN** Runa selects a known tree or a fishing bank while free to work
- **THEN** the dock offers walking, cancellation and an explicit cut or nearby fishing order
- **AND** cutting checks that the same tree is still available and fishing describes the existing nearest-bank behaviour
- **AND** leaving the dock does not start a job

#### Scenario: Return to camp
- **WHEN** the player selects the existing camp
- **THEN** the dock offers a walk back or the available camp actions without automatically accepting the invitation

#### Scenario: Read a symbol on a phone
- **WHEN** a navigation icon appears without a persistent text label
- **THEN** it has a programmatic name, feedback and an identifiable reversible destination without hover

#### Scenario: Align the independent journal with the header
- **WHEN** Runa walks alone or after founding on phone or desktop
- **THEN** the book keeps its own button and unread count, aligned just outside Settings or the toolbar with a six-unit gap
- **AND** one press opens the journal without reading a letter or changing the role, time controls or settings
- **AND** the portrait stays beside the clock after founding without overlapping the journal

### Requirement: Compact equipment
The resident HUD SHALL keep tools and supplies accessible without requiring permanent empty slots.

#### Scenario: Carry a single tool
- **WHEN** the pack has one occupied quick slot
- **THEN** the tool and pack remain reachable and unused slots can collapse without renumbering keyboard shortcuts
- **AND** the stick, journal and cancel remain usable, the journal opens care during the no-energy trial and map actions require no energy

#### Scenario: Anchor movement across founding
- **WHEN** Runa rests, steers and releases before or after raising the hall
- **THEN** the base stays at the lower left safe edge or directly above visible slots while only the knob moves
- **AND** nearby choices stay clear of the stick
- **AND** equipment feedback leaves the header and journal readable

### Requirement: Map-visible construction
The build tools SHALL support browsing categories and projects while retaining a view of the site.

#### Scenario: Compare a home and a road
- **WHEN** the player browses construction choices or returns from a prerequisite
- **THEN** Road and the original catalogue remain reachable, costs and placement feedback remain clear and no materials are spent before confirmation

#### Scenario: Browse while keeping a site visible
- **WHEN** a player opens Build with a completed hall
- **THEN** a bottom tray on narrow screens or a right edge tray on wide screens shows illustrated categories and Road without a full-screen dimmer
- **AND** browsing and scrolling never place anything, and returning from research restores the catalogue position

### Requirement: Distinct learning paths
The interface SHALL distinguish resident practice from school discovery.

#### Scenario: Inspect a locked reward
- **WHEN** the player selects an illustrated school discovery
- **THEN** the required path, actual benefit, time and next possible action are visible without assigning staff, changing a queue or adopting a craft

#### Scenario: Compare personal and village learning
- **WHEN** a player checks a resident’s trade practice and the school tree
- **THEN** the resident view identifies personal experience and its benefit while illustrated school nodes show village research and prerequisite paths

### Requirement: Local electrical information
Power planning SHALL reveal connection state without altering simulation rules.

#### Scenario: Preview near separate grids
- **WHEN** a player moves a pole or machine preview between networks
- **THEN** reach, connections and unmet demand reflect the relevant network and leaving planning removes the temporary overlays

#### Scenario: Compare a connected load with an isolated one
- **WHEN** a player moves a machine preview between two independent lines and open ground
- **THEN** the map indicates the lead radius, selected connection and current local supply, demand and unmet demand or an off-grid explanation
- **AND** power values describe live networks only and never attribute another line’s supply to this preview

#### Scenario: Preview a pole without committing a network change
- **WHEN** a player previews a new pole, cancels and leaves the tool
- **THEN** the map distinguishes post and device reach, shows proposed spans and removes all temporary guides on exit
- **AND** stock, generation and active connections stay unchanged until an explicit order

### Requirement: Integrated recovery
The game SHALL retain current-build recovery across interface changes and reject other builds.

#### Scenario: Recover from an interrupted session
- **WHEN** a player restores a valid checkpoint or the newest slot is invalid
- **THEN** the current state or valid backup remains playable and a checkpoint stamped with a different build is rejected

#### Scenario: Separate mail from pursuits
- **WHEN** Runa opens the journal
- **THEN** unread mail and archived mail are grouped separately from activities and the unread count matches the book
- **AND** opening either folder does not mark letters or start activities

#### Scenario: Put opened letters away
- **WHEN** Runa opens a letter and returns
- **THEN** it leaves Unread and can be reopened in Archive without accepting a request
- **AND** empty folders explain their state, ongoing pursuits remain reachable and the next day’s invitation appears as unread
