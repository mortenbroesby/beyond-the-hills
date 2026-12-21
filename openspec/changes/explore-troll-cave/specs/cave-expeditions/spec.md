## ADDED Requirements

### Requirement: Optional adventure
The game SHALL make the troll cave available independently of peaceful play and the existing ruins choice.

#### Scenario: Approach the arch
- **WHEN** Runa follows the ancient ruins rumour on any starting difficulty
- **THEN** she can see the risk and explicitly enter with her own wooden spear without buying equipment or claiming the existing reward.

#### Scenario: Keep walking
- **WHEN** a player moves near the entrance or walks inside
- **THEN** movement alone never orders a spear attack or spends goods.

### Requirement: Readable encounters
The game SHALL offer connected 3D rooms with mobile and mouse controls for movement, spear attacks, defence and escape.

#### Scenario: Meet a troll
- **WHEN** Runa reaches a guarded chamber
- **THEN** the troll signals a blow before damage, Runa can guard or move clear, and a deliberate thrust in reach costs stamina and reduces enemy health.

#### Scenario: Take a break
- **WHEN** the player pauses, resumes or retreats
- **THEN** pause freezes combat and village time, live play advances both, and retreat restores outside controls.

#### Scenario: Lose a fight
- **WHEN** health reaches zero
- **THEN** the encounter ends safely with belongings intact and a route to try again.

### Requirement: Persistent rewards
The game SHALL track each troll and the treasure independently and preserve progress across same-build recovery.

#### Scenario: Collect materials
- **WHEN** a troll falls
- **THEN** Runa can recover its ore exactly once and retry if her pack is full.

#### Scenario: Open the chest
- **WHEN** both trolls are defeated and Runa reaches and opens the chest
- **THEN** she gains spendable coins once, and neither re-entry nor checkpoint recovery can repeat the reward.

#### Scenario: Preserve the valley
- **WHEN** an expedition is interrupted by a reload
- **THEN** a same-build checkpoint preserves progress and belongings and a foreign build is rejected.

### Requirement: A choice of routes
The cave SHALL include five rooms with a healing detour, space to evade enemies and an optional pickup at each fight.

#### Scenario: Find the spring
- **WHEN** Runa reaches the fork after the first troll
- **THEN** she can choose the treasure route directly or follow a second marked exit to restore health and stamina at the spring and return to the fork.

#### Scenario: Skip the ore
- **WHEN** Runa leaves either drop behind and defeats both trolls
- **THEN** she can open the chest even with a full pack and recover the ore later without duplicating coins or materials.
