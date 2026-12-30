## ADDED Requirements
### Requirement: Follow a workplace into its shift
The Village inspector SHALL identify each completed reporting workplace with its painted stage and link to that exact site's current report.
#### Scenario: Another bakery
- **WHEN** the player opens Bread chain from the second bakery and browses another stage
- **THEN** the report starts on the second bakery and closing the report returns to the original selection without changing orders
#### Scenario: Material supply
- **WHEN** the player opens Supply routes from a timber, stone or furnace workplace
- **THEN** the matching illustrated stage and site are selected and View site can focus a browsed workplace
### Requirement: Distinguish activity from history
The report SHALL identify the selected stage, recorded activity and comparison period without presenting a past delay as a live instruction.
#### Scenario: Compare shifts
- **WHEN** the player compares two shifts
- **THEN** both periods remain labelled and historical observations cannot issue a production change
