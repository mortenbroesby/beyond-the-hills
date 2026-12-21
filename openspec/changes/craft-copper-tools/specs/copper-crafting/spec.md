## ADDED Requirements
### Requirement: Mine and trade copper
Players SHALL be able to get copper in a dungeon, a quarry or a purchase.
#### Scenario: Finish a swing
- **WHEN** Runa explicitly mines a nearby intact vein with a pickaxe and room
- **THEN** completion puts copper in the pack once and persists depletion across visits
#### Scenario: Cancel or run out of room
- **WHEN** mining is interrupted or storage cannot accept its yield
- **THEN** the deposit remains intact
#### Scenario: Choose peace
- **WHEN** Runa selects copper in the quarry or buys it at the post
- **THEN** the appropriate seam or purse is charged once and copper arrives in the pack or village stores respectively
### Requirement: Crafting book
A single book SHALL present tools, smelting and upgrades with requirements and sourcing help.
#### Scenario: Browse
- **WHEN** the player inspects a missing ingredient or a locked action
- **THEN** the book indicates where to get it or where to craft without spending supplies
#### Scenario: Smelt a batch
- **WHEN** a player confirms a valid batch at the hall
- **THEN** the exact displayed ore and fuel are charged and the ingots are added once
### Requirement: Useful upgrades
The game SHALL let the owner upgrade and share pickaxes.
#### Scenario: Hand off
- **WHEN** a copper pickaxe is exchanged at the hall and its new owner works a quarry
- **THEN** its quality persists and it speeds production, with iron still faster
#### Scenario: Recover
- **WHEN** the game is restored or a copper pickaxe is recycled or reforged
- **THEN** the grade is preserved on restore and its ingot is returned once on recycling or reforging
