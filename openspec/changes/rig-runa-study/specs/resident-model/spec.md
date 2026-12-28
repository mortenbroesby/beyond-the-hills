## ADDED Requirements

### Requirement: Revisit Runa's animated study

The character study SHALL preserve the matched front and profile T-pose drawing, facial reference and editable skinned models independently of the player build.

#### Scenario: Inspect the source pose

- **WHEN** an artist opens either study with animations stopped in the bind pose
- **THEN** the hands extend to opposite sides at shoulder height and the reference images remain available alongside the model
- **AND** the embedded color and normal maps need no network access

#### Scenario: Review motion

- **WHEN** the artist plays Idle or Walk on either model
- **THEN** the clip loops back to its starting pose and the feet remain grounded in idle
- **AND** walking alternates supporting legs with opposing arm swings and movement in the braid and mantle

#### Scenario: Compare mesh cost

- **WHEN** the artist inspects the lightweight model
- **THEN** it retains the rig and clips under 12,000 stored vertices without changing the shipped Runa

#### Scenario: Exercise reused motions

- **WHEN** the artist plays Run and Wave on the same skeleton
- **THEN** Run repeats with a quicker cadence than Walk and Wave raises a hand for a greeting
- **AND** the source for all four adapted motions is documented

#### Scenario: Worn travelling clothes

- **WHEN** the artist turns the traveller and switches between the two meshes
- **THEN** the cloth has soft local contact shadows and gently worn edges in the same places
- **AND** the mantle border and skirt embroidery follow the fabric in motion

#### Scenario: Articulated hands

- **WHEN** an artist compares the open greeting with the relaxed stance
- **THEN** each hand has separate finger and thumb controls and the greeting opens the fingers

#### Scenario: Check the clothing silhouette

- **WHEN** the artist turns Runa in the bind pose and samples the stride and greeting on each mesh
- **THEN** the cuffs sit against the sleeves, the mantle follows the shoulders and the raised knee remains covered by the skirt

#### Scenario: Weight and propulsion

- **WHEN** Walk and Run repeat in profile and from the front
- **THEN** Walk transfers weight across planted feet and rolls through toe-off
- **AND** Run leans forward with bent arms, alternating landings and a brief flight between them

#### Scenario: Balanced running arms

- **WHEN** the artist compares each hand in profile over one Run loop
- **THEN** the hands swing in opposition with comparable angular travel and neither wrist snaps

#### Scenario: Shoulder clearance

- **WHEN** either arm swings behind Runa during Walk
- **THEN** the sleeve stays under the embroidered edge of the mantle on both models

#### Scenario: Quiet expression

- **WHEN** the artist views the resting face on either study mesh
- **THEN** Runa has closed lips without exposed teeth and the original smiling portrait remains available as reference
