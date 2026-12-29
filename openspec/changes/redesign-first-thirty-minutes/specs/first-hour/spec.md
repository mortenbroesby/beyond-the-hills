## ADDED Requirements

### Requirement: Understandable starts and return
Both normal starts SHALL explain the first meaningful choice and show a useful way forward with hints off, without requiring the player to read mail or complete a lesson.

#### Scenario: First arrival
- **WHEN** a new player selects Play, River Meadow and a start at default difficulty
- **THEN** Runa reaches the world in at most three activations and Village in at most four including planner choice
- **AND** each start states who acts and what can be done first, and preserves Back before committing

#### Scenario: First save and return
- **WHEN** the player reloads immediately after a confirmed start or after completing their first task
- **THEN** a verified same-build checkpoint restores the role, planner decision or pending choice and committed results through Continue without duplication
- **AND** a failed write is reported honestly, incompatible checkpoints are rejected and replacing a valid save requires explicit consent

### Requirement: Predictable movement and action
The outdoor personal interface SHALL keep steering and committing separate, keep the joystick anchored and provide a world route to routine actions on phone and desktop.

#### Scenario: Crossing a busy clearing
- **WHEN** the player steers past a tree, neighbour and crop, rotates or pinches the view, releases a drag or taps empty ground
- **THEN** no work, transfer, takeover, spending, combat or conversation is started by those gestures
- **AND** the stick base remains fixed at the lower-left safe edge while steering is valid and its knob returns to centre on release

#### Scenario: One reachable subject
- **WHEN** Runa is free and a single known, reachable, eligible fir, bank or ripe crop is in context
- **THEN** the player can see the exact subject, verb and outcome before starting work without opening a menu or equipping a tool manually
- **AND** one explicit activation starts work on that exact subject without a separate selection step
- **AND** manual fishing, reeling, long casting, harvesting and automatic work keep their existing separate eligibility and destination rules

#### Scenario: Crowded clearing
- **WHEN** two eligible firs are in context and the player has selected neither
- **THEN** the control offers Choose even if one is closer
- **AND** tapping a distinct trunk or picking a highlighted subject from Choose previews it without starting work
- **AND** one subsequent Cut fir press acts only on that tree

#### Scenario: Focus changes during a press
- **WHEN** a single suggestion becomes ambiguous or Choose resolves to one candidate between press and release
- **THEN** release starts no work and the updated control requires a fresh press

#### Scenario: Choose another object
- **WHEN** several valid targets compete, or the player taps or clicks a specific known object
- **THEN** an unambiguous selection and named commit address only that subject, with cancel and a reversible way to choose another
- **AND** tapping a bank uses that valid bank and tapping water can preview a reachable dry bank without committing

#### Scenario: Changed or unavailable target
- **WHEN** a second touch, movement, mode change or lost eligibility invalidates a press, or a duplicate release arrives
- **THEN** no substitute target or second order is committed and a blocked action cannot fall through to the world
- **AND** when useful the player sees a reason and one recovery action without a forced menu

#### Scenario: Automated help
- **WHEN** a suggestion appears while Runa is free or assisting villagers
- **THEN** it neither resets autonomous help nor interrupts ongoing work
- **AND** watching, explicitly taking over and stopping are distinguishable

### Requirement: Meaningful consequences
The interface SHALL connect work to a visible result and a voluntary next choice without adding a persistent task overlay.

#### Scenario: A log or catch arrives
- **WHEN** the game confirms the actual transfer
- **THEN** feedback names the item, amount and real destination once and gives way to a valid local action
- **AND** walking, working, cancellation, failure, a missed bite and success are distinguishable without opening the journal

#### Scenario: First village project
- **WHEN** a player with planning authority chooses a suggested project
- **THEN** they can reach an uncommitted movable preview in one activation, choose ground and explicitly confirm in at most three total activations on suitable land
- **AND** the preview shows the cost, projected balance, entrance, clearance and blockers before confirmation
- **AND** after confirmation both ordinary and clearing sites show the next real worker, material or obstruction with a way back to the site

#### Scenario: Voluntary priorities
- **WHEN** the player ignores a suggestion, appoints a mayor, finishes a project, stays solo, founds a village or passes a request deadline
- **THEN** the world stays playable, any offered goal remains valid for current authority and state, and optional mail and outstanding requests remain discoverable
- **AND** merely inspecting a goal never authorizes travel, delivery, appointment, clearing, spending or founding

### Requirement: Whole-screen continuity
Touch and desktop layouts SHALL keep frequent interactions attached to safe edges, visible groups or their subjects and preserve reachable recovery across input methods.

#### Scenario: Rotate, switch and resume
- **WHEN** the player changes orientation, switches between Village and Runa, opens a modal, backgrounds the app or returns from placement
- **THEN** each action remains identifiable without hover or colour alone, pending gestures clear, no input leaks through and no detached control or empty reserved strip remains
- **AND** the steering control returns in its usual place when personal movement resumes

### Requirement: A village of your own
The occupied start SHALL open without pending mail and SHALL let the player choose either role without another menu.

#### Scenario: Lead construction
- **WHEN** a player starts with a village and chooses to build
- **THEN** village controls and the real project are available with no mayor appointed, no unread badge and no inherited letters

#### Scenario: Set out from home
- **WHEN** the player chooses to explore with Marta planning
- **THEN** Runa is immediately controllable and Continue restores that role and planner without generating mail
- **AND** switching views alone never changes authority

#### Scenario: Later correspondence
- **WHEN** the village day advances
- **THEN** the inn and neighbours can still invite the player and no obsolete founding offer arrives
- **AND** starting alone and founding by cart preserve their original mail
