## ADDED Requirements

### Requirement: Deliver to reachable stores
Supply SHALL favour reachable demand, honour storage filters and reserves, and conserve every load across interruptions.

#### Scenario: Closed destination
- **WHEN** a bakery fills or its bridge closes while flour is travelling
- **THEN** the porter releases the obsolete claim and redirects or safely deposits the same load without duplicating inventory.

### Requirement: Make transport investment visible
Haulers SHALL select feasible hand, cart or wagon trips and report delivered quantities and travel time.

#### Scenario: Impassable cart route
- **WHEN** a footpath remains open where wheels cannot pass
- **THEN** a pedestrian can still deliver and the route preview explains the cart restriction.

### Requirement: Keep basic production viable
Advanced recipes SHALL expose competing uses and respect protected necessities.

#### Scenario: Last logs
- **WHEN** charcoal and furniture compete with protected fuel and construction inputs
- **THEN** the protected amount stays available, the blocked recipe names the shortage and ordinary recipes remain selectable.

### Requirement: Kiln and blacksmith
Metalworking SHALL unlock the pair together after Workshop practice. Building and operation SHALL use real sites, inputs and workers. A player SHALL retain the basic hall forge.

#### Scenario: Make iron with half the timber
- **WHEN** a player orders one kiln batch with one hall log and then two smith batches with four deposited ore
- **THEN** two charcoal reach the hall before use, two iron arrive after smithing, and the same two iron would cost two logs at the hall.

#### Scenario: No automatic fuel use
- **WHEN** the worker pool is busy or two orders compete for one input
- **THEN** no unstaffed job advances, each delivered load has one owner and a waiting order can be cancelled without a charge.

#### Scenario: Interrupted delivery
- **WHEN** an active worker is recalled or a site is suspended or demolished before the batch completes
- **THEN** the inputs return once without output, and a completed batch on its way home delivers only its output even after restore.

#### Scenario: Find the new workshops
- **WHEN** a player selects a locked card, learns Metalworking and constructs each site
- **THEN** the card explains the prerequisite, distinct models progress through construction and each inspector shows shared inputs, output and the batch action.

### Requirement: Four village trades
The village SHALL offer four researched workplaces with staffed work, real deliveries and recoverable state.

#### Scenario: Furnish a chosen building
- **WHEN** a carpenter is ordered to furnish a cottage or tavern with spare timber
- **THEN** only the selected destination receives furniture after crafting and delivery, and interruption cannot duplicate or lose the plank.

#### Scenario: Direct the hauling crew
- **WHEN** the player chooses hall supply at a working post
- **THEN** an available porter carries rack timber to shared stock, with capacity and claims respected, and the original mill service remains available.

#### Scenario: Meet over a meal
- **WHEN** two off-duty residents visit a furnished tavern
- **THEN** a surplus serving can be consumed on arrival and residents return home, but a shortage preserves supper.

#### Scenario: Manage a woodland
- **WHEN** the player chooses a grove and species at a staffed lodge
- **THEN** workers plant only free land in the designated area with real seed, harvest mature trees and replant, with distinct growth and yield for birch and fir.

#### Scenario: Resume village work
- **WHEN** a same-build checkpoint restores active trade work
- **THEN** orders, cargo, staff and destinations remain consistent and a different build is rejected.
