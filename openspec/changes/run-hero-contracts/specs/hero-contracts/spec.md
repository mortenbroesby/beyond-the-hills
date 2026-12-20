## ADDED Requirements

### Requirement: Daily notice
The trading post SHALL offer a daily sealed delivery with a visible deadline, destination, payment and reputation.

#### Scenario: Decide at the post
- **WHEN** a player reads a notice
- **THEN** show the merchant, parcel, completed hall destination, time to dawn, two village coins and one reputation and allow declining without charge

#### Scenario: Sign for the parcel
- **WHEN** a directly controlled Runa accepts at the post with a hall ready
- **THEN** only one parcel becomes active without consuming coins, village stock or pack capacity

### Requirement: Only Runa can earn the payment
The game SHALL require explicit hand-in, persist the result and rotate the board at dawn.

#### Scenario: Change roles and reload
- **WHEN** the player switches away, restores a checkpoint or arrives at the hall
- **THEN** retain the current parcel until dawn without automatically paying or letting another character deliver

#### Scenario: Complete the route
- **WHEN** Runa explicitly hands the parcel in at the hall before dawn
- **THEN** pay two coins and one reputation exactly once, show her updated standing and retain completion across reloads

#### Scenario: Expire and rotate
- **WHEN** dawn arrives before hand-in
- **THEN** clear the parcel without payment or penalty and offer a different notice with the existing reputation intact
