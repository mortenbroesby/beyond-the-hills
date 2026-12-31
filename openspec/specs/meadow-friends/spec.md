# meadow-friends Specification

## Purpose
Give neighbours individual ambitions, shared outings and homes that reflect who has moved in. Keep their relationships and possessions intact across changes of work and household.

## Requirements

### Requirement: A neighbour remembers a personal ambition

A founded Meadow neighbour SHALL have a visible wish and remember the first matching completed activity across job changes and same-build recovery.

#### Scenario: Eight distinct lives

- **WHEN** a player inspects Marta, Liv, Erik, Signe, Nils, Ida, Oskar and Freja before greeting
- **THEN** each describes a distinct attainable wish involving their work, favourite place or household without starting any action

#### Scenario: Work has to finish

- **WHEN** a neighbour completes the desired batch or works on their desired building at completion
- **THEN** the worker remembers the day and can describe it after switching occupations
- **AND** an order, delivery, collected batch made by someone else or interrupted job gives no credit

#### Scenario: A real afternoon together

- **WHEN** a pair share a qualifying conversation at a desired workplace or at their shared home
- **THEN** the resident remembers that day and companion, even after another visit and reload
- **AND** a cancelled or interrupted walk leaves the wish open

#### Scenario: Preserve the household

- **WHEN** a preferred outing competes with a household visit with a child
- **THEN** the existing household priority and return before supper still apply

#### Scenario: Recover only possible memories

- **WHEN** a save claims a future memory, a self visit or a partner on a solo trade ambition
- **THEN** validation rejects it without displacing a valid checkpoint

### Requirement: Follow friends on public outings

The villager card and neighbour book SHALL identify the companion and public destination without requiring a workplace index.

#### Scenario: An outing has no site

- **WHEN** a player follows a pair walking to the Lantern, bonfire, square or tavern
- **THEN** the companion line names the place and the other resident, uses walking language until arrival and leaves the outing running when closed

#### Scenario: End of the shift

- **WHEN** a resident walks home to sleep or sleeps at their cottage
- **THEN** the follow card identifies the cottage as home and retains its number

### Requirement: Watch a family settle

A planner SHALL see the offered home and be able to follow its new household from the square to their cottage.

#### Scenario: An offer is ready

- **WHEN** a carpenter and apprentice have two beds together and enough food
- **THEN** the square names the same numbered home that acceptance assigns
- **AND** if food or beds become unavailable the existing shortage prevents admission

#### Scenario: Follow from the cart

- **WHEN** a planner accepts and the pair starts the move-in walk
- **THEN** the follow card tracks the carpenter with the apprentice and identifies the home by number through arrival
- **AND** closing the card leaves the walk intact, while personal acceptance retains control of Runa

#### Scenario: Return to their cottage

- **WHEN** a completed empty cottage gains both residents and they meet at its door
- **THEN** the household shutters and flower box appear and the conversation is recorded
- **AND** a same-build reload preserves that appearance, both claims, their meeting and separate pack possessions outside public stock

#### Scenario: The hall lies between the cart and the home

- **WHEN** a resident falls behind their companion passing a crowd near the hall
- **THEN** both residents’ feet reach the cottage frontage during the meeting without walking through the hall or teleporting
- **AND** the route deadline and existing wall and step limits still apply

#### Scenario: Leave from the waiting places

- **WHEN** a carpenter and apprentice accept the offer
- **THEN** each starts from their own visible waiting position on the square and neither replaces the other

#### Scenario: The first meeting is with a housemate

- **WHEN** the book shows one recorded meeting with a friend living in the same cottage
- **THEN** the book identifies them as housemates and retains the meeting date and place
- **AND** first meetings between residents of different homes still show acquaintances

### Requirement: Welcome the family Runa helped on the trail

The game SHALL let Runa help a named carpenter and apprentice at the wild orchard and recognise them again at the village square.

#### Scenario: An optional repair
- **WHEN** Runa takes the apple seedling and chooses to give the cousins one log at the orchard
- **THEN** their names and pack cost are shown, only her pack pays once and their cart can reach the village
- **AND** walking, browsing, Back, a missing log, another resident, remote attempts and repeats cannot spend or enrol the pair

#### Scenario: Two people on the road
- **WHEN** a repair is saved, the village is founded or roles change
- **THEN** both names stay the same without taking beds or food or becoming available as unrelated arrivals
- **AND** the next eligible family morning at a free square brings those same two people without replacing a waiting visitor
- **AND** recovery rejects duplicate, occupied or impossible reservations

#### Scenario: Recognition is separate from admission
- **WHEN** the planner or Runa sees the family at the square
- **THEN** the cousins remember the repair and retain the normal options of shelter, settlement or farewell
- **AND** missing beds or food block settlement, and declining or timing out ends the visit without another charge or automatic admission
- **AND** an explicit welcome and reload retain the shared home, carpenter and apprentice skills and orchard memory without duplicating residents
