## ADDED Requirements

### Requirement: Weigh a new crossing
The bridge planner SHALL show the benefit of a valid crossing without changing the map or spending stock.

#### Scenario: Open a bank
- **WHEN** the player previews the first legal crossing
- **THEN** they can see what becomes reachable after completion while the river remains closed and all planks remain available

#### Scenario: Remove a detour
- **WHEN** another legal span shortens a far bank site round trip
- **THEN** the preview names the best affected site type and compares walks before and after, matching the finished route on the same terrain

#### Scenario: Move the plan
- **WHEN** the row, town or site layout changes
- **THEN** the next preview reflects current conditions, distinguishes no savings from a blocked span and leaves confirmation to the player
