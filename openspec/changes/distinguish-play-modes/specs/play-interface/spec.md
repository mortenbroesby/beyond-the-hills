## ADDED Requirements

### Requirement: Resident work

The personal map SHALL identify the controlled worker and expose everyday actions directly.

#### Scenario: Working with tips closed

- **WHEN** a resident walks freely with tips off
- **THEN** the player sees their identity, pack and work choices, can inspect or preview without spending, and can cancel without starting work

#### Scenario: Guided start

- **WHEN** a lesson is visible
- **THEN** its next step and dismissal remain reachable without covering movement or the role change

### Requirement: Village decisions

The village map SHALL keep planning details in the council and inspections, leaving the space above the toolbar available for play.

#### Scenario: Watch or plan

- **WHEN** a player opens the village with automatic building on or off
- **THEN** the map shows no project row, a tap above the middle of the toolbar reaches the world and More opens services including Village council.

#### Scenario: Visiting a work site

- **WHEN** a job is paused or under construction
- **THEN** the map remains free of the planning row and the player can inspect the site without resuming work.

#### Scenario: Found the hall

- **WHEN** a player starts at camp without a hall
- **THEN** Build offers the hall order and the camp can be inspected without an extra permanent row.

### Requirement: Deliberate handoff

The game SHALL make changes of control explicit on touch and desktop.

#### Scenario: Switching roles

- **WHEN** a resident asks to open the village and cancels
- **THEN** the resident remains controlled with the current tool and selection
- **WHEN** they confirm and later choose personal play
- **THEN** the village shows management controls, then the resident view returns with the correct portrait and no stale village targets

#### Scenario: Small display

- **WHEN** using a phone, rotating the map, opening shortcuts or viewing a notice
- **THEN** controls remain reachable and pressing one never also issues a map order

### Requirement: Choose how to begin

A fresh valley SHALL offer Resident and Village before play starts. Continue SHALL restore the saved role.

#### Scenario: Resident start

- **WHEN** choosing Resident
- **THEN** Marta is controlled, Liv plans, one main action is prominent and the tool drawer offers alternatives

#### Scenario: Building first

- **WHEN** choosing Village or confirming the normal management switch with an appointed steward
- **THEN** the player decides construction with Build and Road directly available and no automatic new orders
- **WHEN** returning to Marta
- **THEN** Liv resumes if still appointed and permanent leadership choices are respected

#### Scenario: Changing one's mind

- **WHEN** backing out of the role choice for a new valley
- **THEN** any existing checkpoint remains intact

### Requirement: Understand work before committing

The game SHALL explain the cost on the placement screen and distinguish tools by image and label.

#### Scenario: Direct preview

- **WHEN** choosing a building through Build
- **THEN** the preview names the building, required materials and available counts before commitment, including stone for a windmill or bakery
- **WHEN** a material is short
- **THEN** flag the shortage without preventing a legal staging order

#### Scenario: Finding the right tool

- **WHEN** opening resident tools
- **THEN** pack and buildings use distinct illustrations and sowing, planting trees, harvesting, felling, stone and clearing have distinct labelled choices
