## ADDED Requirements

### Requirement: Playable merchant interior
The game SHALL offer a painted encounter to Runa in the mine after discovering a gem.

#### Scenario: Explore
- **WHEN** a player taps painted objects or pans the narrow view
- **THEN** Liv, door, shelves and stove are accessible without a character model or joystick
- **AND** dragging or examining spends nothing

#### Scenario: Discovery and return
- **WHEN** Runa solves a discovered gem's riddle and accepts the gift
- **THEN** she gains three appropriate seeds and her hand plantings of that variety begin one quarter grown
- **AND** each new gem type opens a different riddle even if sold
- **AND** saving and returning preserves claimed gifts and blocks duplicates and invalid discoveries

#### Scenario: Barter
- **WHEN** a player examines or cancels an offer
- **THEN** no gem is spent
- **WHEN** a learned variety is restocked by confirmed exchange
- **THEN** one matching gem buys three seeds without changing discovery history

#### Scenario: Leave
- **WHEN** a visitor leaves
- **THEN** Runa returns to the same expedition with her rewards
- **AND** a standalone preview instead returns to title without transferring anything
