## ADDED Requirements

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
