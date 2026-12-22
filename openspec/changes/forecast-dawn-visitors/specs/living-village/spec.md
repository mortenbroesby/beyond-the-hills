## ADDED Requirements

### Requirement: Forecast a visitor from food remaining at dawn
The village SHALL distinguish immediate welcome eligibility from the next adult visitor's food check.

#### Scenario: Supper consumes the invitation reserve
- **WHEN** a home has space but today's supper would leave too little for the larger household
- **THEN** the square, hall and Growth indicate the food constraint rather than predicting a guest solely from current stock
- **AND** the player can investigate the food supply without placing an order

#### Scenario: Tonight has already been covered
- **WHEN** the current meal is packed or already served
- **THEN** the forecast does not subtract it again and counts only usable public food for a new visitor

#### Scenario: Someone is waiting
- **WHEN** a visitor is already at the square
- **THEN** their invitation is governed by today's bed and stored food, requires consent and does not depend on a second supper

#### Scenario: Recover the remaining places
- **WHEN** a player acts on the shortage after crossing the river on Stone Crown
- **THEN** compare actual growth and meals on the same checkpoints and document the limiting step and remaining risks
