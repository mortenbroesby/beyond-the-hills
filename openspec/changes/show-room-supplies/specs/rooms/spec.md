## ADDED Requirements

### Requirement: Visible goods inside workplaces
An indoor workplace SHALL show one model per stored input and per finished unit awaiting pickup for the bread chain, within the reserved station footprint. The view SHALL leave stocks, movement and production untouched.

#### Scenario: Food batches
- **WHEN** a batch completes and a carrier takes any output
- **THEN** consumed inputs disappear and only the remaining ready goods are shown, including mixed recipe ingredients and upgraded yields

#### Scenario: Pause and re-entry
- **WHEN** work stops, the room turns or Runa enters another building
- **THEN** the view reflects only the current site's actual goods without changing quantities
