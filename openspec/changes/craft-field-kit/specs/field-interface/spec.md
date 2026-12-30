## ADDED Requirements

### Requirement: Field kit
The personal HUD SHALL anchor the touch stick and group painted commands around a distinct primary action.

#### Scenario: Approaching a door
- **WHEN** Runa walks to a hall with neighbours
- **THEN** the stick base stays fixed while Enter, Meet and Work remain distinct from Pack, Actions and the contextual choice

### Requirement: Pack browsing
The pack SHALL show its actual slots, selection and a visible draggable scrollbar without scrolling away the item actions.

#### Scenario: Browse inventory
- **WHEN** the player drags or wheels to the last row
- **THEN** the final slot is reachable, scrolling alone changes no item and a tap still selects or moves a stack

### Requirement: Workshop and post
The interface SHALL represent the real sawmill and incoming invitation with illustrated panels.

#### Scenario: Inspect a mill
- **WHEN** a completed sawmill is inspected
- **THEN** the player can see input, output and production state and retain the existing management or outdoor actions

#### Scenario: A letter arrives
- **WHEN** an invitation announces itself
- **THEN** the sender and subject are visible and the player can open the journal or defer without accepting the invitation

### Requirement: Continuous phone trim
The phone HUD SHALL present aligned brass edges around the clock, role switch and Field kit.

#### Scenario: Exploring in portrait
- **WHEN** Runa walks in a founded village
- **THEN** the clock and navigation share an uninterrupted rim and the approximately five percent smaller Village and Runa faces align at the right without reducing either touch target
- **AND** the stationary boot surround flows smoothly onto the kit rail during rest, drag and release

### Requirement: Focus follows the face
Focus SHALL visibly identify the active control without drawing an unrelated perimeter or moving its contents.

#### Scenario: Focus changes
- **WHEN** focus moves between the role switch and another command
- **THEN** only the focused command has the cue and no rounded rectangle cuts across the curved tab
- **AND** focusing a painted button preserves its silhouette, dimensions and command

### Requirement: Illustrated first decisions
The journey SHALL carry one illustrated style through the transition from travelling alone to planning a village.

#### Scenario: Travelling before founding
- **WHEN** Runa walks alone on a portrait phone
- **THEN** the fixed boot, Pack, Actions and Gather or its contextual replacement share one continuous Field kit, without the village Work command

#### Scenario: Making a commitment
- **WHEN** the player considers a camp, sleep or calling the cart
- **THEN** the illustrated prompt retains the consequence, cancellation and explicit commit, including unavailable actions

#### Scenario: Choosing a planner
- **WHEN** starting in a village or meeting settlers after founding
- **THEN** two illustrated paths show who plans and how to switch later, without changing role, unpausing or appointing anyone until the player chooses

### Requirement: Correspondence and conversation
Personal prompts SHALL show the sender, speaker or action inside their own control area and preserve explicit responses.

#### Scenario: An invitation arrives
- **WHEN** Runa sees Signe’s first invitation and later reads her letter
- **THEN** the painted sender accompanies the notice and letter and reading alone neither promises supper nor starts travel

#### Scenario: Visiting the inn
- **WHEN** Edda speaks in short landscape
- **THEN** her portrait and message fit inside the dialogue above the controls

#### Scenario: Approaching a campfire
- **WHEN** Cook is available in the Field kit
- **THEN** a cooking symbol accompanies the verb and cooking still requires a deliberate action

#### Scenario: Receiving the sealed letter
- **WHEN** the river opening finishes
- **THEN** the panel shows Signe, her wax seal and distinct Break the seal and Later actions, without accepting her request

### Requirement: Personal supplies and exchange
Inventory, crafting and trading SHALL identify the relevant stock, item or price before a player acts.

#### Scenario: Inspect a pack
- **WHEN** a player scrolls to the last slot
- **THEN** the illustrated heading still shows actual occupancy and the scroll alone neither selects nor moves an item

#### Scenario: Compare a recipe
- **WHEN** a player opens Craft from a resident’s pack and chooses a tool
- **THEN** the tool art, purpose and pack, hall and missing costs appear without spending supplies, and Back returns to the list on narrow layouts or the pack on wide layouts

#### Scenario: Browse stock
- **WHEN** a player views Stores and Ores at the trading post
- **THEN** each row pairs the named stock and available count with its buy and sell prices, browsing leaves balances unchanged, and the receipt or issue remains visible after a trade attempt

#### Scenario: Recognise carried supplies
- **WHEN** a player compares a tool or mineral across the pack, a recipe or a market row
- **THEN** the same painted object represents it at each size, without covering counts, upgrade marks or the selection outline

#### Scenario: Inspect undiscovered gems
- **WHEN** the gem journal or post shows a level that Runa has not collected
- **THEN** the painted gem stays subdued and the name remains hidden

#### Scenario: An unavailable item action
- **WHEN** an item cannot be split or a recipe cannot be made
- **THEN** the inactive action stays visibly subdued, keeps the same silhouette as the active buttons and accepts no press

#### Scenario: Loading tools on the Web
- **WHEN** the player first sees a tool or ore
- **THEN** the local preview is available while detail is requested and the cell remains the same after the download

### Requirement: Recognisable work and supplies
The interface SHALL show the same painted subject for a given work command or stock item wherever it is offered.

#### Scenario: Choosing stone work
- **WHEN** a resident opens Gather, inspects a boulder or studies stonecutting
- **THEN** the picture identifies stone work and leaves the sleeping troll for the game badge

#### Scenario: Moving between screens
- **WHEN** the player compares camp choices, land tools and the pack with village supplies
- **THEN** fire, shelter, sleep and storage have distinct illustrations and the same land tools, planks and stones retain their identities across menus

#### Scenario: Learning an activity
- **WHEN** a player opens Tutorials, resumes the fishing step or reads a village construction lesson
- **THEN** the illustration shows the corresponding equipment, catch, supply or destination and leaving the lesson preserves the current task

#### Scenario: Village lesson under the header
- **WHEN** a player opens the village lesson on a narrow screen
- **THEN** the card follows the visible header or care notice without a reserved empty row or obscuring the role switch

### Requirement: Aligned Cook and touch pack
The field kit SHALL keep input and feedback aligned and show keyboard slot hints only with desktop controls.

#### Scenario: Cooking at a temporary stop
- **WHEN** Runa presses Cook
- **THEN** the pressed face covers the same visible area as the resting control and release opens recipes without spending or activating neighbouring actions

#### Scenario: Inspecting a pack
- **WHEN** viewing slots on a phone in portrait or landscape
- **THEN** shortcut numerals are hidden while stack counts remain readable
- **AND** desktop slots retain their keyboard shortcuts
