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

### Requirement: Prototype C mine

The mine SHALL retain prototype C’s original shapes, siding, cart, timber supports and lighting, without monsters.

#### Scenario: Compare the selected mine

- **WHEN** Runa enters and visits a gemstone seam
- **THEN** the same ten stone profiles and curved track frame the floor, with detailed weathering following the surfaces
- **AND** only the visible cart blocks its position while the former upward ladder position is clear

#### Scenario: Open a covered passage

- **WHEN** Runa breaks a loose rock
- **THEN** the rock fully clears to reveal a usable descent without a combat encounter

#### Scenario: Assess a new model

- **WHEN** a contributor adds a model
- **THEN** the review compares detail with the playable cast and relevant concept art at normal and close views and requests human review if uncertain

### Requirement: Direct return and descent

Runa SHALL have a direct return home at every depth without upward ladders.

#### Scenario: Leave at any time

- **WHEN** Runa selects Return home while exploring, paused or mining
- **THEN** she immediately appears at the village hall gate, her camp approach or her starting position if she has neither
- **AND** an unfinished stroke grants nothing and saved inventory, progress and completed discoveries persist

#### Scenario: Inspect entrance and descent

- **WHEN** Runa approaches the mine and explores inside
- **THEN** the surface entrance remains marked and no upward ladder stands at arrival and a descending ladder is recessed in a framed hole
- **AND** no ladder or action leads to a previous level

#### Scenario: Check ladder construction and return

- **WHEN** Runa finds the open shaft
- **THEN** the timber ladder has distinct shaped rails, joined rungs and fastenings descending into shadow
- **AND** choosing Return home shows Runa at home on the first outdoor frame

#### Scenario: Walk over an extracted deposit

- **WHEN** Runa mines a gem or metal deposit and walks through its former position
- **THEN** the empty tile permits movement, including after saving and restoring on it
- **AND** other unmined deposits still block movement

#### Scenario: Inspect the overhead set and descent

- **WHEN** Runa stands under a timber set or beside the shaft
- **THEN** shaped lamp glass, cap, guards and hanger read separately from the supported beam, bracing and bolted ironwork
- **AND** the narrower ladder sits inside the original opening with its rungs still joined to both rails and the same descent action

#### Scenario: View the turnout

- **WHEN** Runa approaches the curved siding
- **THEN** the cart and buffer remain visible without a lever or handle beside the track

### Requirement: Living mine

The mine SHALL have peaceful environmental motion and an original underground score.

#### Scenario: Cross the dry approach

- **WHEN** Runa arrives on any level
- **THEN** the rails run over dry ground with no river or riverbank, while mineral pockets retain their local colour
- **AND** small spiders retreat into the rocks without combat or damage
- **AND** reduced motion suppresses decorative movement

#### Scenario: Hear the mine

- **WHEN** Runa enters with Music enabled
- **THEN** a quiet instrumental loop replaces surface music and fades out on return
- **AND** Music mutes it independently of Nature

#### Scenario: Compare the kit

- **WHEN** the player examines the mine beside Runa
- **THEN** comparable details are visible across the hand-modelled rocks, crystal bases, cart, rail fittings, supports and new objects at normal and close views

#### Scenario: Follow the water
- **WHEN** Runa approaches the pool down a side passage with Nature enabled
- **THEN** the trickle grows louder before arrival and drops send rings across reflected mineral light
- **AND** muting Nature silences the water independently of music

#### Scenario: Rest by the deep pool
- **WHEN** Runa stops at the fifth level pool
- **THEN** glowworms gradually light up overhead and tally marks remain beside the spent seam
- **AND** reduced motion gives a steady view without animated rings or new prompts

#### Scenario: Watch the stone opposite the cart
- **WHEN** Runa waits near the crossing
- **THEN** several very small near-black spiders climb the stone faces independently
- **AND** nearby spiders retreat when approached, without combat, prompts or movement blocking

### Requirement: Familiar navigation underground

The mine SHALL retain Runa’s regular top bar with expedition-specific destinations.

#### Scenario: Check the expedition
- **WHEN** Runa opens the map, journal, journal’s pack or settings underground and backs out
- **THEN** she sees the current gallery, the gemstone record, her status or settings respectively and returns to the same expedition without moving or extracting

#### Scenario: Control time and leave
- **WHEN** the player uses the clock or adjacent mine controls
- **THEN** the time display, pause and resume remain operable and only explicit departure ends the expedition
- **AND** the top bar stays clear of the stick, extraction and merchant actions

### Requirement: Familiar controls under the hill

The mine SHALL use the surface Field kit with expedition-specific actions.

#### Scenario: Check supplies and directions
- **WHEN** Runa opens Pack or Actions while underground
- **THEN** she can check supplies or consult guidance, the map and gemstones without starting work
- **AND** Back retraces the opened pages to the same position

#### Scenario: Work from the dock
- **WHEN** Runa approaches a seam, loose rock, ladder or Mosgrim’s threshold
- **THEN** the primary slot offers the nearby interaction alongside Pack and Actions without overlapping the joystick
- **AND** pausing prevents work, extraction shows progress and movement still cancels it
