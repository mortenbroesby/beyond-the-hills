## ADDED Requirements

### Requirement: Batch baking
A bakery SHALL earn an additional loaf every second completed batch after the player learns Batch baking for 800 ticks after Milling.
#### Scenario: Learn and deliver
- **WHEN** a bakery finishes four batches after learning
- **THEN** it yields normal, extra, normal and extra output using the same inputs and the hall receives each loaf once
#### Scenario: Resume production
- **WHEN** the player reloads before a bonus batch or during hauling
- **THEN** the bakery retains its cadence, a legitimate full rack is accepted and excess stock is rejected

### Requirement: Timber framing
A scholar SHALL be able to learn Timber framing for 400 ticks after Joinery.
#### Scenario: Shorter labour
- **WHEN** a builder starts work after learning
- **THEN** adjusted work duration is reduced by 20 percent rounded up, with deliveries and materials unchanged

### Requirement: Optional research choices
The game SHALL expose both studies on the tree and comparison screen without changing automation.
#### Scenario: Browse
- **WHEN** a player compares the new goals from scratch
- **THEN** Batch baking shows 120 seconds and Timber framing shows 144 seconds at normal speed and neither study starts automatically
#### Scenario: Winter
- **WHEN** matched villages run through winter
- **THEN** the comparison reports growth and food outcomes with and without the new studies
