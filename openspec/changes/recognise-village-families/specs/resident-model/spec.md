## ADDED Requirements

### Requirement: Illustrated cast
The game SHALL provide 32 distinct illustrated resident identities per settlement and illustrate Runa and fixed human encounters separately.

#### Scenario: Recognise a neighbour
- **WHEN** a resident appears as a visitor, in a list, on the map or in conversation
- **THEN** the same portrait follows their identity across assignment, ordering and same-build recovery
- **AND** a full settlement has 32 different portrait crops even with shuffled names

#### Scenario: Recognise a host
- **WHEN** Runa meets an innkeeper, trader, surveyor or miller
- **THEN** the named person has an illustrated identity independent of resident namesakes and the controls retain their anchors

### Requirement: Visible childhood
The game SHALL show housed children without introducing workers or changing growth.

#### Scenario: At home
- **WHEN** a household has a child
- **THEN** the child can be seen playing near the home by day and inside the home at night
- **AND** the figure respects pause and reduced motion and blocks neither the doorway nor the player

#### Scenario: Growing up
- **WHEN** a child is restored, loses housing or reaches working age
- **THEN** their representation follows the current home and disappears without housing or on maturity
- **AND** only the existing simulation can turn them into one working adult with the same identity

#### Scenario: Meet Nils with either timber source
- **WHEN** Runa takes a letter to Nils and repairs his mill using a packed log or a log from the yard
- **THEN** the conversation uses the miller illustration and the repair spends exactly one log on either route
