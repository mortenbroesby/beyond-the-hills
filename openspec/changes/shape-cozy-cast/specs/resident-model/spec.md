## MODIFIED Requirements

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
- **THEN** her red kerchief, plait, cream knit and separate heeled boots belong to the same moving figure and the other residents have their own distinct silhouettes

#### Scenario: Hand-sized construction tool

- **WHEN** a resident walks with a hammer, works on a site or carries a log
- **THEN** the hammer is shorter than a third of the resident height, has a distinct striking face and stays clear of the ground, without changing tool loans or construction speed

## ADDED Requirements

### Requirement: A family of twelve distinct character models

The player SHALL see a consistent sculpt style with at least four different builds, individual faces and identifying details.

#### Scenario: Compare the cast
- **WHEN** the twelve designs are shown at one camera scale
- **THEN** their shapes and expressions vary independently of clothing colour and no body exceeds 12,000 vertices

#### Scenario: Follow a villager
- **WHEN** an existing resident enters a room or carries a load
- **THEN** the same figure follows the action and Runa keeps her travelling cloak and pack

#### Scenario: Meet the hosts
- **WHEN** the merchant and surveyor appear
- **THEN** they have their own models without adding new workers to the simulation

#### Scenario: Welcome Astrid
- **WHEN** Astrid waits by the square or joins the settlement
- **THEN** her golden hair and rust sweater distinguish her from the cloaked Runa in their portraits and the village
