## ADDED Requirements

### Requirement: Operated village forge

The village SHALL depict a working blacksmith with an assigned operator and a mechanically connected hammer.

#### Scenario: An operator takes a batch

- **WHEN** a resident arrives at a completed smithy with the charge
- **THEN** the resident wears an apron and grips the tongs at the anvil
- **AND** the raised hammer drops onto the billet and rebounds with a brief spark at contact

#### Scenario: The operator leaves or reduces motion

- **WHEN** the worker stops firing
- **THEN** the forge stops striking and the worker leaves without the apron or tongs
- **WHEN** reduced motion is enabled during work
- **THEN** the station shows a steady working pose without sparks

#### Scenario: Select a drive

- **WHEN** the wheel side borders water or a fitted motor receives grid power
- **THEN** the appropriate powered drive runs during staffed work with electric priority
- **AND** an inland forge without supplied power uses the treadle
- **AND** each batch still consumes two ore and one charcoal for one iron

#### Scenario: An open timber frame

- **WHEN** the smithy frame goes up
- **THEN** four round log columns carry the roof and the open front leaves the striking area visible

#### Scenario: An open quench bucket

- **WHEN** the finished forge is viewed from the village
- **THEN** the quench bucket has a visible opening, a handle and a waterline below the wooden rim
