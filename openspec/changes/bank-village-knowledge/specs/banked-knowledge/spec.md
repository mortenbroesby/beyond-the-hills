## ADDED Requirements
### Requirement: Village knowledge
The village SHALL retain scholar work as fungible points and only spend it on authorised, eligible unlocks.

#### Scenario: Scholar shift
- **WHEN** a resident walks to school, works, pauses and resumes after saving
- **THEN** only attended work earns points and partial work and earlier purchases survive

#### Scenario: Choice
- **WHEN** a player browses a locked building or an improvement
- **THEN** Build or the Book shows the benefit, price, balance and any missing conditions without spending
- **AND** an explicit affordable purchase deducts once and does not place a building

#### Scenario: Local conditions
- **WHEN** the relevant workshop or far bank discovery is missing
- **THEN** the dependent purchase is blocked without charge and the player can see how to proceed

#### Scenario: Delegation
- **WHEN** the mayor directs village growth
- **THEN** the village can earn and spend for practical needs without player input while optional baking, framing and regional choices remain manual

#### Scenario: Three scholars
- **WHEN** up to three villagers reach school
- **THEN** each contributes per tick, a fourth is refused and releasing one retains the other workers and all earnings
- **AND** the school interior shows only scholars who have arrived, with a separate place for each

#### Scenario: Browse illustrated plans
- **WHEN** a player scrolls the shorter Book by wheel, thumb or touch
- **THEN** all studies are reachable with painted icons and the selected plan, points and staff controls stay fixed
- **AND** dragging does not select or buy and direct navigation reveals the requested study

#### Scenario: Unlock in Build
- **WHEN** a player taps an eligible locked building
- **THEN** Build shows its 3D preview, study benefit, price and balance after purchase
- **AND** Back preserves points and position while explicit confirmation spends once and returns to the same list without placement
- **AND** insufficient points or missing workshops lead to the relevant Book entry without spending

#### Scenario: Focus an offscreen study
- **WHEN** keyboard focus reaches a study outside the list viewport
- **THEN** the row scrolls into view while selection and points remain unchanged until submit
