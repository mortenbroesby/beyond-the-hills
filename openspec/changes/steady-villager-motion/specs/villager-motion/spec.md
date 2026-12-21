## ADDED Requirements

### Requirement: Steady movement
The game SHALL use the same pace on grass and roads and protect stationary villagers from passing traffic.

#### Scenario: Walking on a road
- **WHEN** a resident or hauler walks straight on a level road
- **THEN** a tile takes nine simulation ticks at full pace on either surface and paving leaves climb costs unchanged

#### Scenario: Passing a bystander
- **WHEN** a walker passes a stationary neighbour on open ground
- **THEN** the walker steers around the neighbour and the neighbour stays put

### Requirement: Continuous takeover
The game SHALL preserve visible position during resident selection.

#### Scenario: Take over at the hall
- **WHEN** the player takes control of a waiting resident
- **THEN** the resident remains in place and the camera follows visible feet without snapping to the gate at normal motion settings

### Requirement: Momentum
Walkers SHALL visibly accelerate, brake and turn through a reversal while preserving immediate input and deterministic work timing.

#### Scenario: Reverse the stick
- **WHEN** a resident walking at speed receives the opposite direction
- **THEN** their visible stride slows before travelling back and their body turns over multiple frames

### Requirement: Room to stop outside the hall
Returning villagers SHALL settle into available space without displacing neighbours who are already standing.

#### Scenario: An ordinary valley grows to 32
- **WHEN** returning workers collect near the hall after the last welcome in Meadow seed 7
- **THEN** persistent overlaps below 0.42 tile diminish against 60262a9 while residents still complete scheduled work and deliveries

#### Scenario: Keep a place
- **WHEN** a resident takes control or another worker passes a stationary neighbour
- **THEN** standing feet stay in place, moving residents retain their pace and decorative paving changes no route costs
