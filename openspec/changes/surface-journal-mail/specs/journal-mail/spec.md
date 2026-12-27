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
