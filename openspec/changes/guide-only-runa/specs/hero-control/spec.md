## ADDED Requirements

### Requirement: Only Runa is directly playable
New and restored adventures SHALL allow direct control of Runa only.

#### Scenario: Inspect a villager
- **WHEN** a player selects a worker from the map or roster
- **THEN** the worker keeps their job, inspection shows their status and skills without a takeover or ownership action, and village management remains available

#### Scenario: Switch and restore
- **WHEN** the player returns to Village and continues from a checkpoint
- **THEN** the village stays autonomous and the personal shortcut returns to Runa

### Requirement: Everyday work for the hero
Runa SHALL keep her manual actions and gain access to the existing repeating work choices.

#### Scenario: Work in person
- **WHEN** Runa gathers seed, chops a tree or chooses a fishing routine
- **THEN** the existing work and inventory rules apply and the player can stop repeating work without taking over a villager

#### Scenario: An appointed fisherman or forager
- **WHEN** the player inspects either named hut worker during a trip or cast and restores the valley
- **THEN** the worker keeps their appointment and delivers the catch or basket without requiring a player handoff
