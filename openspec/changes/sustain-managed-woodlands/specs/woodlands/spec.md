## ADDED Requirements

### Requirement: Independent forestry
A cutter SHALL only harvest mature trees. A staffed lodge SHALL plant using available seeds after Forestry is bought for 30 Knowledge Points.

#### Scenario: Renew a clearing
- **WHEN** an assigned planting cell becomes empty
- **THEN** a forester spends a seed at planting and renews the cell while a cutter alone cannot plant

### Requirement: Sustainable planning
The mayor SHALL provide for renewal early and respond to local timber demand while respecting player control.

#### Scenario: Hands off
- **WHEN** a founded village with delegated learning and available land develops from ordinary resources
- **THEN** the mayor funds the school and lodge, obtains Forestry, staffs and renews groves and expands planting as demand grows

#### Scenario: Growing demand under delegation
- **WHEN** a growing village needs more logs and has a staffed mayor-planned lodge with available land
- **THEN** it expands planting, keeps a quick renewal option in shortage, and leaves manually edited plans untouched

### Requirement: Persistent woodland orders
Players SHALL be able to mark mixed planting, cutting and protected land separately.

#### Scenario: Paint and protect
- **WHEN** the player previews a region and cancels or confirms
- **THEN** only confirmed eligible cells change, protection prevents felling, and orders persist across harvest and same-build recovery

#### Scenario: Release a mixed planting
- **WHEN** a player removes a planting designation
- **THEN** the tree stays, the cell becomes available to another lodge and the original forester cannot reseed it

#### Scenario: Restrict the cutters
- **WHEN** two sheds share a cutting plan and a marked tree is protected mid-trip
- **THEN** neither shed nor idle Runa can harvest that tree, even after cutting elsewhere is reopened

### Requirement: Distinct timber
Species SHALL affect appearance, growth, labour and physical returns.

#### Scenario: Fell mature timber
- **WHEN** birch, fir, pine and oak mature and are felled
- **THEN** the player can distinguish stages and stumps and account for 1, 2, 4 and 8 logs respectively through real loads with longer work for larger trees

### Requirement: Woodland outlook
The village SHALL distinguish stored timber, consumption and expected production.

#### Scenario: Wait for a harvest
- **WHEN** the player checks a growing grove
- **THEN** projected yield and timing are visible without counting future timber as stock

#### Scenario: Protected timber
- **WHEN** a healthy tree falls outside the cutting plan or becomes protected
- **THEN** its yield is absent from both ripe and growing timber totals and stored logs are unchanged

### Requirement: Standing produce
Standing woodland SHALL support fruit, nuts and resin.

#### Scenario: Gather without felling
- **WHEN** a mature producer is harvested
- **THEN** its renewable product reaches a usable food, trade or crafting route and cannot be harvested again immediately after reload

### Requirement: Finite starter supply
Starting valleys SHALL allow an initial timber chain and a separate use of logs before the first managed harvest.

#### Scenario: Smelt before planting
- **WHEN** a player opens the classic settlement, builds a cutter, sawmill and quarry and orders copper parts
- **THEN** a finite stand of reachable wild firs provides the opportunity to fuel the bench while the shed remains unable to plant

### Requirement: Species preview
The planting palette SHALL show the shape of the mature tree and describe growth and yield without hover.

#### Scenario: Preview a stand
- **WHEN** a player selects a species and paints empty cells
- **THEN** temporary tree silhouettes identify the intended planting before confirmation and disappear on cancellation, without consuming seeds or changing the grove

### Requirement: Useful standing crops
A staffed lodge SHALL collect renewable harvests from an apple tree and from protected mature pine and oak on its own land, without a new planting fee.

#### Scenario: Supper from a standing tree
- **WHEN** a forester returns with apples or acorns outside winter
- **THEN** the hall gains a foraged food portion for supper and the tree remains available for another day

#### Scenario: Resin for charcoal
- **WHEN** the forester brings pine resin home and an ordered kiln batch starts with resin available
- **THEN** one resin shortens the batch while the log cost and charcoal output stay unchanged

#### Scenario: Restore a gathering trip
- **WHEN** a checkpoint resumes while a forester carries a woodland product
- **THEN** the load arrives once and the same tree cannot be picked again that day

#### Scenario: Recall before ignition
- **WHEN** a kiln worker turns back before reaching the kiln
- **THEN** the log returns and resin stays in stock until the first burning tick of a subsequent batch
