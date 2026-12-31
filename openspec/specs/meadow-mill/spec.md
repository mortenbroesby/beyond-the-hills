# meadow-mill Specification

## Purpose
Let Runa renew a milling agreement, carry grain and flour and resume a paid order without losing stock or claiming a gift twice.

## Requirements

### Requirement: Voluntary recurring mill trips

Runa SHALL be able to keep a route between the hall and Nils active after agreeing to mill grain and claiming his gift, without surrendering ownership of her pack.

#### Scenario: Choose another round
- **WHEN** Runa starts mill rounds
- **THEN** the journal offers the next leg according to public grain, carried goods, the order at the mill and available room
- **AND** timed requests remain reachable and opening a card or walking never moves stock

#### Scenario: Bring flour home
- **WHEN** Runa explicitly exchanges a carried flour for the next grain at the hall
- **THEN** both personal and shared quantities and the village ledger change once in opposite directions
- **AND** the route remains active for another paid batch without repeating the gift

#### Scenario: Interrupted or unavailable
- **WHEN** grain runs out, the pack fills, the player switches roles, leaves the hall or repeats the exchange
- **THEN** a failed exchange transfers neither good, a waiting sack stays available and the ordinary single transfers still work when eligible

#### Scenario: End or resume the route
- **WHEN** Runa stops the rounds on either leg or during grinding
- **THEN** carried supplies, the agreement, a paid batch and shared stock remain intact
- **AND** same-build recovery preserves the choice and current work, and rejects a route before the agreement or gift

#### Scenario: Repeat a tap at the hall
- **WHEN** a single deposit finishes or both sides of the exchange succeed
- **THEN** the same spot does not become a different transfer and the next step reflects arrival at the hall
- **AND** a quick return to the village and back preserves the route and custody

#### Scenario: Time a paid batch on the fourteen-minute day
- **WHEN** Runa brings one grain to Nils for an individual order or a recurring round
- **THEN** the journal offers a 28-second grind at 1× for 160 steps of 175 ms
- **AND** selecting that action and restoring during grinding retains the paid batch for collection without another grain charge
