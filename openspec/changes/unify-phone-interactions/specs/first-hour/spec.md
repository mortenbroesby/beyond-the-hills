## ADDED Requirements
### Requirement: Predictable field and inventory choices
The game SHALL keep Pack in a stable slot and describe the nearby action and navigation destinations independently.

#### Scenario: Compare inventory options
- **WHEN** the owner compares the current inventory with two trial densities
- **THEN** the study shows the same items and allows selection, move, split, cancellation and reset without accessing saves

#### Scenario: Consult mine help
- **WHEN** Runa opens Guide from the middle mine shortcut
- **THEN** mining instructions, gallery map and gemstones are available and Back returns to the same position
- **AND** the shortcut bounds match the outdoor row

#### Scenario: Select a stack
- **WHEN** a player selects a stack, single item or empty slot
- **THEN** the selected item and equipped tool remain distinguishable, only valid operations can run and cancelling preserves the contents

#### Scenario: Confirm an action
- **WHEN** a player presses, releases or cancels an action
- **THEN** feedback preserves the target and adjacent layout and reduced motion retains the result without travel

#### Scenario: Look through all 24 positions
- **WHEN** Runa opens Pack at 390 × 844 with phone safe insets
- **THEN** all 24 slots appear in five columns without a scrollbar and slot 24 is selectable
- **AND** at 320 × 568 or short landscape she can scroll four columns to reach the last slot without selecting while dragging

#### Scenario: Finish arranging the solo touch pack
- **WHEN** Runa starts moving or splitting an item
- **THEN** Cancel preserves the stack, Smith and Done are inactive during destination choice and Done returns to the world after cancellation

#### Scenario: Choose a visit
- **WHEN** a resident inspects the quiet mill before supper or can greet a neighbour and propose a walk
- **THEN** only the story lead or greeting has primary emphasis and the other choices remain operable without automatic travel or conversation

#### Scenario: Check a full Pack after founding
- **WHEN** the player fills the final space in hall stores and returns to the Pack grid on a phone
- **THEN** the full contents remain accessible and Done is the single on-screen exit to walking

#### Scenario: Compare reduced field feedback
- **WHEN** a reviewer presses the illustrated collection trial repeatedly with motion off
- **THEN** the count updates once per valid action up to capacity without an animated item or a moving hit area

#### Scenario: Know which inventory is open
- **WHEN** a player views a full stack on the phone Pack page next to My chest and Hall stores
- **THEN** the current page is marked independently from the gold transfer action
- **AND** choosing another page leaves the selected stack and village stock unchanged

#### Scenario: Cancel demolition in the building inspector
- **WHEN** a player opens removal for a furnished home and goes back
- **THEN** the same home remains in the village and its orders are still accessible
