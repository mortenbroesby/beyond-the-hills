# construction-work Specification

## Purpose
Keep construction independent of workshop production so deliveries, building time, builder training and crew release follow the same rules across building sites.

## Requirements

### Requirement: Preserve construction transitions
Local building work SHALL preserve the existing timing, material and training rules independently of workshop production.

#### Scenario: Delivery before the last material
- **WHEN** a carrier arrives with a load and a material is still missing
- **THEN** the site keeps that load and the carrier returns without starting work

#### Scenario: Resume with a tool
- **WHEN** a builder reaches a staged site with partial progress
- **THEN** full duration reflects cost, hammer, training and settlement benefits and remaining time is rounded with a minimum of one tick

#### Scenario: Complete with a crew
- **WHEN** a worker finishes the site
- **THEN** only processing builders on that site gain practice, travelling crew return with their cargo and unrelated assignments stay intact
