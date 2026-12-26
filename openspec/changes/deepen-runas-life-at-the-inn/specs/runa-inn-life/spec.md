## ADDED Requirements

### Requirement: The independent inn hosts real neighbours

The Lantern Inn SHALL host residents with their own schedules and remembered encounters without becoming a home or village property.

#### Scenario: An evening with Erik

- **WHEN** Erik is free and chooses a reachable evening visit
- **THEN** Runa can follow the same Erik to the table, talk with him and see him return
- **AND** their next encounter acknowledges the conversation without duplicating Erik at work

#### Scenario: Plans change

- **WHEN** a resident is carrying a delivery or the route to the inn closes
- **THEN** no copy appears at the table and unavailable places are released
- **AND** Edda can still host Runa for a game or tale

#### Scenario: Leave an invitation unanswered

- **WHEN** Runa misses the evening or founds a village beside the inn
- **THEN** Edda keeps her establishment, no invitation is accepted automatically and no residence or storage rights are granted

### Requirement: Runa has distinct needs by difficulty

The player SHALL be able to read energy, hunger and health, understand impending consequences and take recovery actions.

#### Scenario: Easy on an empty stomach

- **WHEN** Runa works hungry and tired on Easy
- **THEN** efficiency may decrease but those needs alone cannot injure her, cause collapse or prevent further travel and work

#### Scenario: Normal in the cold

- **WHEN** Runa repeatedly works without food or rest and remains exposed on Normal
- **THEN** visible warnings precede exhaustion, restricted strenuous work and eventual health loss
- **AND** food, rest, warmth and treatment have distinct visible effects with a reachable recovery path even without coins or a home

### Requirement: Self-care follows control

Runa SHALL look after herself during village management using actual time and available supplies, while preserving the player's authority over consequential decisions.

#### Scenario: Return during supper

- **WHEN** the player hands over a hungry Runa, lets her seek food and resumes control while she eats
- **THEN** Runa remains at her actual position with the same meal in progress or accounted for once
- **AND** the player can see what changed and direct her without an energy reset or a second deduction

#### Scenario: No authorised meal

- **WHEN** no allowed food is reachable during village management
- **THEN** Runa seeks safe rest and reports the shortage without inventing supplies, spending funds, trading, accepting work or advancing a personal story

#### Scenario: Time and recovery

- **WHEN** the player pauses, waits for opening, sleeps or reloads a same-build checkpoint during self-care
- **THEN** only elapsed simulation time affects needs and every portion and completed rest counts once
- **AND** a different build’s checkpoint is rejected

### Requirement: Work, purchases and barter belong to Runa

Runa SHALL keep her own purse before and after founding and choose each paid exchange or barter explicitly.

#### Scenario: A kitchen shift

- **WHEN** Runa accepts a quoted paid job, finishes it and tries to collect twice after a restore
- **THEN** her purse receives the agreed reward once and the village balance is unchanged
- **AND** buying supper spends the displayed personal price for one available meal

#### Scenario: Pay with a catch

- **WHEN** Runa has no coins and accepts an offer to trade one personal fish for supper
- **THEN** the fish changes hands once and one meal is supplied without a coin charge
- **AND** declining or lacking the fish leaves both inventories unchanged

### Requirement: Personal stories may change the world

Runa SHALL be able to discover optional missions, develop distinct friendships and influence a character's own ambitions independently of her family story.

#### Scenario: Return to a lead

- **WHEN** Runa hears a rumour, declines a request and later returns to accept it
- **THEN** the terms are visible before commitment and completing the mission leaves an observable result beyond the inn

#### Scenario: A friend remembers

- **WHEN** Runa spends time with a neighbour, learns their preference and helps resolve a personal dilemma
- **THEN** their later behaviour and a visible change reflect her choice across founding and reload
- **AND** another resident does not inherit that friendship or private knowledge

### Requirement: A fresh start leaves room for a mystery

Runa SHALL decide whether to investigate a small connection to her family’s past and whom to trust with what she learns.

#### Scenario: A life without investigation

- **WHEN** Runa ignores the lead across seasons
- **THEN** camping, making a home, friendships, paid work, inn activities and village founding remain available without penalty

#### Scenario: Pick up the thread

- **WHEN** Runa returns after founding, follows the lead beyond the inn and chooses whether to share a discovery
- **THEN** the next conversation reflects only what she revealed and the choice survives a same-build restore
