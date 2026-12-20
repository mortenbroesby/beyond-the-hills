## ADDED Requirements

### Requirement: Choose a distinct landscape
The game SHALL offer three isometric relief previews for three different 690 × 690 starting valleys.
#### Scenario: Compare starts
- **WHEN** a player compares the three choices and opens each
- **THEN** the river course, bridge and high ground match the selected geography
- **AND** the existing settlement and personal roles remain available
#### Scenario: Travel beyond the old bounds
- **WHEN** a resident journeys into a distant region and saves
- **THEN** visible ground, targeting, foliage, discovery and road state continue beyond the old edge
- **AND** same-build restore preserves the journey and rejects malformed and foreign checkpoints

### Requirement: A river is geography
The game SHALL keep channels connected, protect banks and bridge crossings and avoid river-specific economic rewards apart from the separately commissioned shore fishing trade.
#### Scenario: Cross a bend
- **WHEN** a route crosses the water
- **THEN** workers, residents and roads must cross at a real bridge rather than cutting across a diagonal channel
#### Scenario: Live inland
- **WHEN** a player builds inland and gathers seeds
- **THEN** both banks offer the same yield rules and all production and keeper gifts are available inland
- **AND** the steward can still reach bread on every map
