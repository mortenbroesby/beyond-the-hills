# building-rules Specification

## Purpose
Keep building plans and completed structures consistent by sharing the rules for yards, room dimensions, floors, access, housing capacity and material costs.

## Requirements

### Requirement: Shared physical building rules
Each existing building SHALL retain its yard, room dimensions, number of floors, housing limit, access and material cost.

#### Scenario: Placement through completion
- **WHEN** a building is previewed, rotated through four bearings and completed
- **THEN** its dimensions and costs match the original and only completed indoor sites can be entered

#### Scenario: Storage and housing
- **WHEN** the settlement queries a home or outdoor storage site
- **THEN** housing capacity and floor addresses remain consistent with the original layout and completion state

#### Scenario: Catalog change detection
- **WHEN** a kind is added or an existing definition changes
- **THEN** a parity test requires explicit coverage of the changed rule

### Requirement: Room around river crossings
Every building yard SHALL leave two whole tiles clear of the deck and both ramps, including corners, throughout construction and removal.

#### Scenario: Crossing first
- **WHEN** a resident plans a stop or hall, or a player or steward turns a building into the protected strip of an ordered or finished bridge
- **THEN** the plan is refused before spending, the player can see the clearance requirement and an otherwise legal yard two full tiles away is allowed

#### Scenario: Building first
- **WHEN** a proposed bridge would crowd a planned, completed or dismantling yard
- **THEN** the order cannot take planks or dispatch labour until the obstruction is gone

#### Scenario: Restoring the bank
- **WHEN** a checkpoint puts a structure inside the protected strip
- **THEN** validation rejects it while the legal boundary supports walking across the bridge

#### Scenario: Engineering works
- **WHEN** a two-by-two machine foundation would enter the margin or a ramp would crowd existing works
- **THEN** either order is refused before spending, including after a checkpoint reload

### Requirement: Read a household at all four village homes

Village homes SHALL show occupancy, shared living and delivered furniture independently of their size and without changing access or capacity.

#### Scenario: Settle the longhouse or loft
- **WHEN** a completed six-bed home gains its first resident, a housemate and a dining set
- **THEN** painted shutters, planting and carved trim follow those states using the existing household palette
- **AND** vacancy removes the household decoration without losing the dining set

#### Scenario: Furniture arrives at home
- **WHEN** the carpenter’s loaded trip ends at a cottage, family cottage, longhouse or loft
- **THEN** a supported table appears clear of the entrances, one local contact sounds and the number of beds stays fixed
- **AND** restoring the delivered order shows the same household and furniture without a second sound or payment

#### Scenario: Evening in River Meadow
- **WHEN** an occupied longhouse reaches cooking time
- **THEN** smoke rises from its ridge hood except in reduced motion
- **AND** vacancies and the unvented loft produce no smoke

#### Scenario: Confirm capacity
- **WHEN** a player finishes a longhouse or loft and two people move in
- **THEN** its completed status reports six beds and its inspector distinguishes occupancy from capacity

#### Scenario: Check the family after delivery
- **WHEN** a planner selects any completed village home
- **THEN** the inspector reports the household and table, with Meals and homes instead of Suspend
- **AND** opening Meals and homes and returning keeps the same home selected without changing its occupants or stock
- **AND** demolition still requires a separate confirmation
