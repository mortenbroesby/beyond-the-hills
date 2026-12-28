## REMOVED Requirements

### Requirement: Wolf spider silhouette

**Reason**: The owner has retired underground enemies and hazards.
**Migration**: Replace encounter checks with the safe exploration scenarios. No cross-build save migration.

## ADDED Requirements

### Requirement: Safe working mine

The mine SHALL offer direct exploration without combat, hazards or defeat.

#### Scenario: Visit and return

- **WHEN** Runa enters from the arch, explores the galleries and returns
- **THEN** she encounters worked rock, timber supports and visible seams without enemies, combat controls, fighting music, damage or forced retreat
- **AND** she can always leave with her pack and collection intact

#### Scenario: Steering and mining

- **WHEN** Runa approaches a seam, equips a pickaxe and explicitly mines
- **THEN** completion grants ore or a gemstone and marks the seam worked
- **AND** tapping empty floor, cancelling or leaving does not grant items

### Requirement: Lasting gemstone journal

Runa SHALL be able to discover a complete set, sell any owned stone and retain the discovery.

#### Scenario: Sell the last stone

- **WHEN** Runa sells her only specimen of a variety at the trading post
- **THEN** her holding drops to zero, coins increase once, the journal retains the discovery and another sale is unavailable

#### Scenario: Complete and recover

- **WHEN** Runa finds the final variety and restores a same-build checkpoint
- **THEN** the illustrated journal still shows the completed set, accurate holdings and worked seams
- **AND** invalid inventories and foreign checkpoints are rejected

### Requirement: Descending galleries

The player SHALL find the way deeper through varied persistent floors.

#### Scenario: Hidden descent

- **WHEN** Runa finds a covered ladder hole and breaks the covering rock with her pickaxe
- **THEN** a visible ladder leads down to a different reachable gallery with rarer finds
- **AND** climbing back up reveals the same cleared opening

#### Scenario: Reachability

- **WHEN** a new valley generates its mine
- **THEN** every level has a reachable entrance, deposits and a way down except at the bottom, and returning home is always safe

#### Scenario: Solo visit before founding

- **WHEN** Runa enters with only her starter axe
- **THEN** a mine-only borrowed pick allows collecting gems and uncovering ladders without adding a tool to her pack or unlocking metal extraction

### Requirement: Peaceful equipment

The smith and forge SHALL only advertise available benefits and sources.

#### Scenario: Visit the smith after the cave retires

- **WHEN** Runa reviews equipment and ore sources
- **THEN** she cannot spend materials on a combat spear and sees no promise of cave defence or troll drops
- **AND** she can still order clothing, fishing rods, packs and axes

### Requirement: Legible mine workings

The mine SHALL show varied rock formations and a connected cart route.

#### Scenario: Inspect the entrance

- **WHEN** Runa enters a gallery
- **THEN** irregular stone surrounds a continuous pair of rails with sleepers and a curved cart siding ending at a stop
- **AND** the route remains walkable and the ladder and nearby seams remain visible

### Requirement: Original stone and rail kit

The visual trial SHALL use original reusable mine geometry throughout.

#### Scenario: Compare galleries

- **WHEN** Runa follows the track past the loading bay and finds a covered descent
- **THEN** tilted layers, chips and interlocking boulders drawn from ten original shapes line the route
- **AND** mine fittings share weathered wood and iron details and the loose stone is recognisable by its fracture
- **AND** no third-party rock geometry or textures ship in the trial

#### Scenario: Assess a new model

- **WHEN** a contributor adds a model
- **THEN** the review compares detail with the playable cast and relevant concept art at normal and close views and requests human review if uncertain

#### Scenario: Inspect a rock beside Runa

- **WHEN** a wall or cover is seen close to Runa
- **THEN** broken bevels, smaller planes and fine grain remain visible along the stone profile
- **AND** moving closer changes neither its placement nor its interaction range

#### Scenario: Compare the three studies

- **WHEN** the fin, loose block and layered shelf are viewed from front and right
- **THEN** each has a different profile in both directions and the loose block has a visible Y fracture
- **AND** mapped colour and surface relief remain attached to the rock as the camera turns

### Requirement: Direct return and descent

Runa SHALL have a direct return home at every depth without upward ladders.

#### Scenario: Leave at any time

- **WHEN** Runa selects Return home while exploring, paused or mining
- **THEN** she immediately appears at the village hall gate, her camp approach or her starting position if she has neither
- **AND** an unfinished stroke grants nothing and saved inventory, progress and completed discoveries persist

#### Scenario: Inspect entrance and descent

- **WHEN** Runa approaches the mine and explores inside
- **THEN** the surface arch and arrival have visible timber portals and a descending ladder is recessed in a framed hole
- **AND** no ladder or action leads to a previous level

#### Scenario: Check ladder construction and return

- **WHEN** Runa finds the open shaft
- **THEN** the timber ladder has distinct shaped rails, joined rungs and fastenings descending into shadow
- **AND** choosing Return home shows Runa at home on the first outdoor frame

#### Scenario: Judge one cover before choosing a material

- **WHEN** the owner compares both covers at the same shaft
- **THEN** Runa, framing and lighting provide a consistent scale reference
- **AND** the scan is excluded from the shipped player pending approval

#### Scenario: Fit the selected scanned cover

- **WHEN** a shaft is covered
- **THEN** a cool-toned scanned boulder and rubble fully conceal the opening from all bearings
- **AND** clearing the rock removes both pieces and reveals the usable timber ladder
