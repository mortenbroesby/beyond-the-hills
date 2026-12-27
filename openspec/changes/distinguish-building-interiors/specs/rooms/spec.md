## ADDED Requirements

### Requirement: Playable building scale
Each room SHALL have a walkable floor appropriate to the corresponding building footprint.
#### Scenario: Compare a small hut, cottage and hall
- **WHEN** Runa enters each one
- **THEN** the hut has fewer cells than the cottage, and the hall has greater width and depth with accessible permanent stores
#### Scenario: Walk and furnish
- **WHEN** a player turns the camera and selects the edge of a room or previews a chest
- **THEN** the selected cell matches the rendered grid, invalid cells are rejected, and the doorway stays usable
#### Scenario: Save and restore
- **WHEN** a valid layout is restored in the same build
- **THEN** usable beds, storage contents and access persist and invalid off-floor layouts are rejected

### Requirement: Recognisable interiors
Every finished village building with a room and both visitable landmarks SHALL have purpose-specific fittings and coordinated materials.
#### Scenario: Compare workplaces
- **WHEN** a player visits a bakery, school, smithy or other workshop
- **THEN** the visible tools and surfaces identify its trade independently of the heading without granting inventory or blocking interactions
#### Scenario: Turn inside
- **WHEN** Runa rotates the room
- **THEN** the near walls and attached fittings cut away together, the floor remains framed and the outer void stays black

### Requirement: Permanent work areas
Each indoor workplace SHALL reserve a permanent, recognisable working area on the floor, separate from player furnishings.
#### Scenario: Arrange around equipment
- **WHEN** Runa walks or previews a chest across a fixed workstation
- **THEN** occupied cells are visibly marked during placement, movement routes around them, and overlapping placements and saves are rejected
#### Scenario: Keep useful space
- **WHEN** a new room is furnished
- **THEN** working areas cannot be moved or removed and count toward neither stock nor the player furniture limit, and cottages retain their existing flexible grid
