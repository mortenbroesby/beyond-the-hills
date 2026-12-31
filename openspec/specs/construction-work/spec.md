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

### Requirement: Learn from a working builder

A village builder SHALL learn one extra capped point from a skilled villager processing the same completed site and retain the first teacher's identity.

#### Scenario: A shared roof

- **WHEN** a novice finishes with two skilled builders
- **THEN** Build reads 2/3 and the lowest skilled face is remembered regardless of crew order

#### Scenario: No lesson by association

- **WHEN** a skilled worker is travelling, on another site or only reaches skill on this completion
- **THEN** that worker teaches nobody and ordinary practice and cargo rules still apply

#### Scenario: Remember the lesson

- **WHEN** a learner returns after same-build recovery and a third conversation
- **THEN** they name their original teacher and prefer that teacher among equally familiar and equally housed free walking companions without gaining a meeting

#### Scenario: Reject invented teachers

- **WHEN** a checkpoint claims a self, non-resident slot or a lesson below two practice
- **THEN** the settlement fails validation

#### Scenario: Compare assignments in the packaged player

- **WHEN** a player uses Builders to assign a novice alone and then in a fresh matched village with an experienced teacher on the same cottage plan
- **THEN** Details shows Build 1/3 and 2/3 respectively, and after clearing the appointments and restoring the taught village the third greeting names the teacher and Suggest a walk starts a joint visit

### Requirement: Hear construction where it happens

A nearby player with Nature sounds enabled SHALL hear the tool working wood at the crew's actual position without changing the construction clock.

#### Scenario: Shape and fasten wood
- **WHEN** a builder strikes a peg, cuts with the frame saw or pushes the plane without a hammer
- **THEN** a wooden blow, rasp or scrape accompanies the working stroke
- **AND** a continuous hold, return stroke or rest produces no second sound

#### Scenario: Leave and return
- **WHEN** materials are missing, a builder carries or fits timber, the site is suspended or the crew is released
- **THEN** no new tool contact plays
- **AND** pause, restore, mute, reduced motion and time jumps cannot queue missed contacts

#### Scenario: Clear a building
- **WHEN** a worker dismantles a shell with a hammer
- **THEN** the hammer is heard near the shell during work and falls silent when the yard is clear

### Requirement: Read a stalled building site

An unfinished village building SHALL distinguish suspension and a missing next supply from ordinary work without opening its panel.

#### Scenario: Supplies and carriers
- **WHEN** the next required plank or stone is unavailable or protected and no delivery is approaching
- **THEN** a single timber rail stands beside the entrance
- **AND** clearing, a carrier already on the way, available supplies and a fully staged project show no shortage rail

#### Scenario: Suspend and resume
- **WHEN** a player suspends a yard, including during clearing or construction
- **THEN** crossed rails take precedence even with time paused and after a same-build restore
- **AND** resuming recomputes the current state and completion or removal leaves no stale rail

#### Scenario: Fit the yard
- **WHEN** the building faces any of the four directions
- **THEN** the feet stay within the yard beside the gate without changing the route, stock, bridge clearance or footprint

### Requirement: Read outstanding project deliveries

The map SHALL distinguish materials on site, materials on the way and outstanding need.

#### Scenario: Inspect a partly supplied project
- **WHEN** a worker takes a construction load from village supply
- **THEN** inspecting the load identifies the project and quantity and the project shows the remaining needs after assigned deliveries
- **AND** cancellation, suspension, clearing, construction and completion cannot leave a misleading request

### Requirement: Pass on green shingling

A Meadow SHALL preserve the origin of a travelling carpenter's technique from joint building work through a later bakery.

#### Scenario: An apprentice finishes a second job

- **WHEN** a welcomed carpenter is the selected teacher and finishes a job with a less experienced resident
- **THEN** the resident learns green shingling alongside the usual hammer lesson
- **AND** when the learner later finishes a bakery its green shingles and inspection record identify the tradition and both people through same-build restore

#### Scenario: A lesson cannot change its own roof

- **WHEN** an untrained crew finishes a bakery with a carpenter for the first time, or a previous learner only carries supplies
- **THEN** the bakehouse retains the ordinary roof unless another previously taught resident is working on it at completion
- **AND** the lowest eligible face decides shared credit independently of crew order, without changing ordinary training, output or costs

### Requirement: Follow a local builder across generations

The village SHALL retain household history as children enter construction and permit a deliberate handover to a proven local builder.

#### Scenario: Growing into the trade

- **WHEN** a child misses supper, then grows up after four fed nights with a bed
- **THEN** birth and entry to adult work remain distinct across restore with the same face, home and meal history
- **AND** only processing a completed site records the first building day, once, regardless of appointments, deliveries or later work

#### Scenario: Hand over a building post

- **WHEN** the planner confirms retirement after fourteen adult dawns with a housed, available and experienced local successor
- **THEN** the named slot passes once, the elder leaves the labour pool and both retain their own homes, meals, belongings and memories through restore
- **AND** an early, busy, understaffed or otherwise ineligible handover changes nothing

#### Scenario: Inspect two generations

- **WHEN** the player follows a child into work and later confirms a handover
- **THEN** the village shows age, trade experience and who succeeded whom, including after reload
- **AND** cancelling leaves the post and household intact
