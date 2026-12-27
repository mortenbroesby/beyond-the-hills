## ADDED Requirements

### Requirement: Illustrated daily decisions
The game SHALL expose activity, authority, leisure and meal effects without changing simulation.

#### Scenario: Find a villager
- **WHEN** a player scrolls People
- **THEN** illustrated activity rows replace pages and only an intentional tap selects a resident

#### Scenario: Manage leadership
- **WHEN** viewing a mayor
- **THEN** show the portrait, current priority, a planning toggle and a separate dismissal action

#### Scenario: Read the village schedule
- **WHEN** either role opens free time with an appointed mayor including during a planning pause
- **THEN** show the day and both durations without editable sliders
- **WHEN** nobody is appointed
- **THEN** illustrated half-hour controls update the timeline

#### Scenario: Cook at camp
- **WHEN** choosing a recipe
- **THEN** show ingredient cost and stock, servings and meal effect with explicit cooking and eating controls
