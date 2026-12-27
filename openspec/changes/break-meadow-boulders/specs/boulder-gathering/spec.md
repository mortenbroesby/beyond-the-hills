## ADDED Requirements

### Requirement: Personal surface pick
Runa SHALL start with a primitive flint pick for surface boulders in solo and established starts.

#### Scenario: Recover without stone
- **WHEN** Runa with no stone inspects a known boulder
- **THEN** she sees the tool, yield and explicit break action without committing to work
- **AND** walking or cancelling spends nothing

#### Scenario: Earn stone
- **WHEN** she confirms, reaches the boulder and completes three strikes
- **THEN** two stone enter her pack and the boulder disappears
- **AND** she can give the stone to the hall through ordinary transfers

#### Scenario: Interrupt or lack room
- **WHEN** work stops early or two stone cannot fit
- **THEN** the rock stays intact and pays nothing

### Requirement: Sparse finite deposits
The world SHALL distribute three candidate rocks per 20 by 20 area on eligible known ground and persist depletion.

#### Scenario: Resume
- **WHEN** restoring a same-build save during or after work
- **THEN** partial progress resumes and exhausted rocks cannot pay twice

#### Scenario: Explore
- **WHEN** Runa discovers further clear land
- **THEN** additional deposits can appear outside the starting area without moving existing rocks

### Requirement: Flint pick in motion
Runa SHALL visibly wield a primitive surface pick distinct from the forged quarry tool.

#### Scenario: Swing against granite
- **WHEN** Runa works a boulder with normal motion
- **THEN** a chipped head bound to a wooden grip rises, drives down onto the stone and rebounds with each strike
- **AND** reduced motion keeps a steady working pose with the same yield and timing

### Requirement: Believable equipment scale
Handheld tools and weapons SHALL use realistic proportions relative to their wielder in the world.

#### Scenario: Compare work and combat
- **WHEN** viewing Runa, workers and cave opponents in action
- **THEN** handles fit hands, heads are in proportion to shafts and a primitive hand pick is smaller than the quarry pick
- **AND** work duration, combat reach and damage remain unchanged
