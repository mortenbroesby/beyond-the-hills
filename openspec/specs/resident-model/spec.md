# resident-model Specification

## Purpose
Make each resident recognizable at work with a consistent model across scales.

## Requirements

### Requirement: Playable three-dimensional Marta

Marta SHALL use one articulated solid model throughout the playable village.

#### Scenario: Direction and zoom

- **WHEN** Marta walks in any of eight directions and the player zooms
- **THEN** the same figure follows the ground heading and retains its scale in world units

#### Scenario: Work and return

- **WHEN** Marta chops a tree and carries the log back to the hall
- **THEN** her arms change from work to a two-handed carry and the solid disappears at handoff

#### Scenario: Motion preference

- **WHEN** reduced motion is enabled
- **THEN** the stride is subdued and repeated chopping movement stops without changing work timing

#### Scenario: Sculpt comparison in play

- **WHEN** the player follows Marta and zooms back to the settlement
- **THEN** her red kerchief, plait, cream smock and separate boots belong to the same moving figure among the fitted villagers

#### Scenario: Hand-sized construction tool

- **WHEN** a resident walks with a hammer, works on a site or carries a log
- **THEN** the hammer is shorter than a third of the resident height, has a distinct striking face and stays clear of the ground, without changing tool loans or construction speed

### Requirement: Individually authored village cast

The game SHALL replace all non-hero resident models with a cast based on twelve visually distinct prototypes and individually fitted additional identities.

#### Scenario: Revisit a resident

- **WHEN** an artist opens the source for any base or related identity
- **THEN** its full front and true side T-pose drawings match in pose, scale and landmarks
- **AND** an editable rigged model and reproducible game import are available

#### Scenario: Recognise the village

- **WHEN** the player sees the full cast including both indoor hosts and later arrivals
- **THEN** the eighteen non-hero entries preserve their individual identity cues across zoom, bearings and work
- **AND** builds, age, face, hair, hats, facial hair, garment outlines and materials distinguish the twelve base silhouettes
- **AND** nobody uses a retired resident model

#### Scenario: Follow someone working

- **WHEN** a resident walks, turns, lifts, carries or works at a site
- **THEN** clothing follows the body, boots meet the ground and the hands support tools and cargo at the correct scale
- **AND** the same figure remains readable at phone and desktop sizes

#### Scenario: Populate a busy map

- **WHEN** more villagers arrive than there are base designs
- **THEN** each keeps their assigned face and variation through selection, work and recovery
- **AND** the game reuses character resources across instances and keeps each mesh within 12,000 vertices

#### Scenario: Inspect a moving crowd

- **WHEN** a reviewer runs the crowd comparison on each build at a fixed screen size
- **THEN** the same village advances for the same number of steps and reports median and 95th percentile frame intervals alongside distance walked
- **AND** the reviewer can compare the same stopped moment at all four bearings without including captures in the timings

#### Scenario: Reuse the approved traveller rig

- **WHEN** an artist opens the new Marta or Erik master
- **THEN** the skeleton retains the approved traveller hierarchy including independent fingers
- **AND** the source locomotion plays at the character’s own proportions with a grounded standing pose and no detached clothing

#### Scenario: Compare standing heights

- **WHEN** a fitted villager stands beside the playable traveller
- **THEN** their height is within the normal individual range around Runa’s measured standing height
- **AND** their tools and loads still meet their hands

#### Scenario: Travel with a pack

- **WHEN** Runa walks, runs or bends in any pack tier
- **THEN** the shaped pack remains attached to her back, with visible closures and clear arm movement
- **AND** the front straps follow the tunic without bowing out into open loops in profile
- **AND** tier changes remain recognisable without changing capacity or controls

#### Scenario: The pack responds to each stride

- **WHEN** Runa walks, accelerates to a run and stops
- **THEN** the pack follows the shoulders with restrained secondary motion, more pronounced when running
- **AND** the lower edge settles at rest without detaching, even after a camera cut or pause

### Requirement: Portraits follow fitted appearances

The gameplay HUD, map and People list SHALL identify a person with a portrait derived from their fitted model and clothing variant.

#### Scenario: An arrival shares a model

- **WHEN** a resident appears as a founder, later arrival or at a slot beyond the current population limit
- **THEN** the same appearance selects the same portrait regardless of slot or list order
- **AND** different clothing variants retain their own colours

#### Scenario: Speak with a host

- **WHEN** a local speaker and resident share a name or model
- **THEN** the HUD identifies the host with a distinct view of their fitted appearance and the resident keeps their own portrait in People

#### Scenario: Update a character

- **WHEN** the population proof renders the roster
- **THEN** the generated sheet covers every fitted appearance, Runa and all five speakers

#### Scenario: Return to the journal after supper

- **WHEN** Runa closes My supper in a founded settlement
- **THEN** the Journal returns on the map and the player can reach the miller’s portrait through the mill story

### Requirement: Illustrated speakers

Conversations, signed letters and story quest portraits SHALL use paintings that match the model’s defining features.

#### Scenario: A neighbour speaks

- **WHEN** a resident speaks at home or at the inn
- **THEN** their design determines the illustrated portrait across roster slots and wool colours
- **AND** their name and the dialogue choices remain available

#### Scenario: Read a story

- **WHEN** a player views a named sender or quest speaker
- **THEN** the painting matches the speaker and the village hall keeps its own seal
- **AND** returning to People shows fitted portraits again

### Requirement: Visible neighbour conversations
The game SHALL show natural idle motion for resting villagers and mutual attention between neighbours sharing a cottage visit or an ordinary square stop without changing their duties or visit length.

#### Scenario: Two residents settle together
- **WHEN** both residents arrive empty handed at the same cottage gate or ordinary square
- **THEN** they face each other and continue to breathe and shift their weight independently without a repeating hand signal

#### Scenario: Interrupted or unavailable exchange
- **WHEN** one leaves, walks or works, a festival dance takes priority, or reduced motion is enabled
- **THEN** the social pose yields to the current action or a quiet stance and no reserved action delays either resident

#### Scenario: Final adjustment at the meeting place
- **WHEN** a pair is together and only tiny standing position adjustments remain
- **THEN** their feet settle as they begin resting without marching in place, and the walk animation resumes on departure

#### Scenario: An unoccupied resident waits alone
- **WHEN** an empty-handed villager rests without a companion
- **THEN** the standing pose continues to move subtly until interrupted and freezes when paused
