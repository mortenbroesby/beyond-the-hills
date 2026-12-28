## ADDED Requirements

### Requirement: Compare scrolling in the illustrated Village Register

A People evaluation SHALL compare both implementations using the same settlement and navigation outcomes.

#### Scenario: Follow the last resident

- **WHEN** a player scrolls, opens Free time, returns, visits the final profile, goes back and chooses Find from that profile
- **THEN** the list preserves the filter and scroll position on return and follows the chosen worker
- **AND** keyboard focus returns to a usable visible target without moving the world

#### Scenario: Recycle a pressed row

- **WHEN** a drag, cancellation or roster update changes the row beneath a pointer
- **THEN** release cannot open another worker or activate the map
- **AND** each recycled row shows one current resident's portrait, name and status

#### Scenario: Compare packaged players

- **WHEN** both lists run on matched Mac and Web players
- **THEN** evidence distinguishes real dispatched input from direct calls and records the observed row count, timing, allocations or unavailable counters and full screen checks across sizes
