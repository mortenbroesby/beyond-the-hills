## ADDED Requirements

### Requirement: Optional correspondence
River Meadow SHALL present new letters without requiring an activity or interrupting play.

#### Scenario: Mail waits
- **WHEN** mail arrives in Runa or Village view
- **THEN** the next clear map header presents a sender or batch notice with an open action and Later
- **AND** other panels, clocks, notices and world input remain usable without opening or accepting mail

#### Scenario: Later and recovery
- **WHEN** the player chooses Later and restores the same checkpoint
- **THEN** the book still counts unread letters without reannouncing that batch
- **AND** newly eligible senders and a fresh daily invitation are announced independently

#### Scenario: Read on my terms
- **WHEN** the player opens a batch or the unread list
- **THEN** the list preserves unread state until a particular letter is opened
- **AND** a single new letter can be read directly without movement, a reply or a role change

#### Scenario: Journal trial
- **WHEN** the player visits the journal, unread list, archive or a letter
- **THEN** hybrid controls distinguish mail, activities and navigation and fit portrait, landscape and desktop
- **AND** opened letters remain available through Archive under existing replacement rules

#### Scenario: Resume after browsing
- **WHEN** a player closes a folder or a journal letter using Close journal
- **THEN** the map returns immediately in the same role without accepting anything or marking more letters read

#### Scenario: Role before map
- **WHEN** the River Meadow header is available
- **THEN** the role control is immediately left of Map, which sits immediately left of the journal
- **AND** switching roles keeps the destinations in those same slots

#### Scenario: An illustrated first page
- **WHEN** a player opens the journal with read and unread mail
- **THEN** the Letters page lists each available sender once with portrait and subject, a seal on unread rows, the current date and the true unread count
- **AND** opening an individual letter changes only its read state and keeps the filters and return route available

#### Scenario: Fixed index
- **WHEN** the player chooses a tab or scrolls a full page
- **THEN** the five illustrated tabs and return controls stay reachable, a drag never opens a letter and the selected tab shows current information
- **AND** the lamp retains access to personal activities and viewing fish, stone or market information never commits the player

#### Scenario: Solid bound journal
- **WHEN** the player opens Letters and switches tabs over contrasting scenery at phone and desktop sizes
- **THEN** the title has a quiet midnight ground and the parchment has no internal slice seams
- **AND** the world cannot show through selected or unselected tabs and each stays visually connected to the book
- **AND** the journal is opaque even while opening with motion enabled

#### Scenario: Shorter side tabs
- **WHEN** a player views the journal or selects an activity
- **THEN** each illustrated leaf is shorter with space around it, its backing stays opaque and its full original hit area remains active
