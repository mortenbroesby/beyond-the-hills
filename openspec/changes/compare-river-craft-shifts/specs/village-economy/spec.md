## ADDED Requirements

### Requirement: Compare work before committing a craft
Village SHALL show the recorded work affected by each craft alongside actual output and time spent elsewhere.

#### Scenario: An idle sawmill and a busy quarry
- **WHEN** a player opens the comparison in Trades
- **THEN** show both industries, their measured cutting shares and their largest other activity, without treating lacking logs as time that a craft saves

#### Scenario: Different histories
- **WHEN** reviewing today so far or yesterday after recovery
- **THEN** weight by recorded site time across remaining workshops, distinguish missing data from zero production and exclude demolished sites

#### Scenario: Review an alternative
- **WHEN** the player inspects either craft from the comparison
- **THEN** return to its existing prerequisites, cost and explicit action without committing, switching or spending anything
