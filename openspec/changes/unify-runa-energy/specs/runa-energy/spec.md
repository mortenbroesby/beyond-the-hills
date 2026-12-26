## ADDED Requirements

### Requirement: Personal energy
Runa SHALL have one energy reserve, independent health and no personal hunger state.

#### Scenario: Recover after work
- **WHEN** Runa eats a snack or a meal
- **THEN** the food is consumed once and energy rises immediately up to full, with a larger boost from a meal and continued recovery through rest and sleep

#### Scenario: Hand off control
- **WHEN** Runa is low on energy while the player manages the village
- **THEN** she uses personal food or rests, uses only explicitly allowed surplus fish, and resuming a saved meal does not consume another serving

#### Scenario: Read the personal HUD
- **WHEN** the player guides Runa on the trail or after founding on a phone or large screen
- **THEN** the vertical energy meter fills from the bottom, adds health during danger and opens care, where Low, Medium or High energy is readable without relying on colour, with no hunger warning or meter

#### Scenario: Keep villagers fed
- **WHEN** the village serves supper
- **THEN** household meals and their existing consequences are unchanged
