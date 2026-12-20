## ADDED Requirements

### Requirement: Trusted courier search
The post SHALL offer a single optional search to Runa after three deliveries without replacing or resetting paid contracts.

#### Scenario: Locked or declined
- **WHEN** another resident tries to accept, Runa is away from the post or below three reputation, or the player closes the offer
- **THEN** no search starts and ordinary contracts remain available

#### Scenario: Interrupted trail
- **WHEN** Runa accepts at the post and dawn, a handoff or a same-build restore interrupts the trip
- **THEN** she can resume directions to this valley’s cabin without automatic rescue or payment

#### Scenario: Chart the frontier
- **WHEN** Runa explicitly helps the surveyor inside the correct cabin during the search
- **THEN** record the chart once and reveal the distant survey area without changing the chest, lantern, purse, reputation or pack, even if the cabin was previously searched

#### Scenario: Invalid checkpoint
- **WHEN** a checkpoint has an undefined search state or a search without the required standing
- **THEN** reject it

#### Scenario: Touch the trail controls
- **WHEN** a player taps the trail or active parcel shortcut on the map or the help action inside the cabin
- **THEN** the tap cannot also issue a walking order to the terrain or floor underneath

#### Scenario: Meet someone in the shelter
- **WHEN** Runa enters the lost cabin during the search
- **THEN** a visible surveyor waits beside the chest, walking routes avoid the occupied square, and helping frees it without blocking the door
