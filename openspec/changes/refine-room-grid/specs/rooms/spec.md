## ADDED Requirements
### Requirement: Fine indoor placement
All five interiors SHALL use 81 floor cells and allow up to nine pieces, including multiple chests.
#### Scenario: Arrange
- **WHEN** a resident previews a furnishing and rotates the room
- **THEN** the footprint remains aligned and only explicit confirmation places it
#### Scenario: Valid routes
- **WHEN** furniture overlaps another piece, feet, the door or blocks a walking route or item
- **THEN** the game refuses placement and preserves the layout
#### Scenario: Use and recover
- **WHEN** the visitor selects any occupied cell of a chest or bed
- **THEN** the correct piece can be used or removed, all chests share private contents, and layouts survive same-build restore
#### Scenario: Adjacent chests
- **WHEN** a resident taps a visible lid above another occupied floor square
- **THEN** the nearest visible piece is selected and removing it leaves the other chest intact
