## ADDED Requirements
### Requirement: Village Ledger
The village overview SHALL show illustrated live summaries for housing, meals, workers, construction and power with access to existing reports.
#### Scenario: Inspect a delivery
- **WHEN** a player opens construction while a worker brings materials
- **THEN** the page shows actual progress, links to the worker and offers a map action for the site
### Requirement: Village Register
People SHALL show portraits, activities and a draggable scrollbar whenever rows overflow.
#### Scenario: Reach a villager
- **WHEN** a player drags the thumb to the bottom
- **THEN** the last matching villager is reachable without opening a profile during the drag
#### Scenario: Return from details
- **WHEN** a player returns from a profile or Free time
- **THEN** the register retains the filter and scroll position within current bounds
#### Scenario: Follow
- **WHEN** the player chooses Find in a profile
- **THEN** the map follows the chosen worker
