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
