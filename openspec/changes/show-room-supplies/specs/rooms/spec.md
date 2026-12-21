## ADDED Requirements

### Requirement: Visible goods inside workplaces
The room SHALL show one model per stored input and per finished unit awaiting pickup for the timber and bread chains, within the reserved station footprint. The view SHALL leave stocks, movement and production untouched.

#### Scenario: Log custody
- **WHEN** a log arrives at a shed or sawmill or leaves it
- **THEN** the stack grows or shrinks by one and an empty rack has no logs

#### Scenario: Food and lumber batches
- **WHEN** a batch completes and a carrier takes any output
- **THEN** consumed inputs disappear and only the remaining ready goods are shown, including mixed recipe ingredients and upgraded yields

#### Scenario: Pause and re-entry
- **WHEN** work stops, the room turns or Runa enters another building
- **THEN** the view reflects only the current site's actual goods without changing quantities
