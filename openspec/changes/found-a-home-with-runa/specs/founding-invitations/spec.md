## ADDED Requirements

### Requirement: The player invites the first settlers

The first settlers SHALL come by cart only once a founding structure stands and the player explicitly sends for them. The invitation SHALL remain optional without a deadline.

#### Scenario: A home without a village

- **WHEN** Runa has only a fire or has packed up her shelter
- **THEN** sending is unavailable and the reason is visible
- **WHEN** she builds a shelter but leaves the letter unanswered for days
- **THEN** she can return to the letter and no settlers have arrived

#### Scenario: One party on the road

- **WHEN** the player sends for settlers, repeats the input and reloads during travel
- **THEN** one party arrives visibly by cart and unloads once without ordering the hall

#### Scenario: Commit the destination

- **WHEN** the player reads the invitation without sending it
- **THEN** Runa can still pack her shelter and relocate without summoning help
- **WHEN** the player confirms the invitation after seeing that it commits the site
- **THEN** the destination stays fixed for the party, and Runa remains free to travel and return
