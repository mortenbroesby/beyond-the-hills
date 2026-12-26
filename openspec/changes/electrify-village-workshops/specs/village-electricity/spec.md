## ADDED Requirements

### Requirement: Village supply without electricity
The village SHALL be able to make gears and wire by hand and smelt public copper at the hall without taking control of Runa.

#### Scenario: Stone storage is full
- **WHEN** a staffed quarry has accessible copper, available copper storage and a copper order while stone storage is full
- **THEN** the worker extracts copper against the shared seam and delivers it once, even if the next order changes to stone

#### Scenario: First components
- **WHEN** the player orders smelting with two available public copper ore and one log, then wire and wooden gears with sufficient planks
- **THEN** villagers can finish the orders without power, spending each input once and leaving personal goods untouched

#### Scenario: Expanded production
- **WHEN** a staffed engineering workshop and hall complete equal supplied component batches under comparable conditions
- **THEN** the workshop takes less processing time and the hall remains usable

### Requirement: Local electrical networks
The game SHALL automatically connect eligible nearby poles and buildings and show the result before construction.

#### Scenario: Remove a critical pole
- **WHEN** the only link between a turbine and a running motor is removed
- **THEN** the motor loses that supply and retains work in progress, and replacing the pole restores connectivity without duplicate spans

#### Scenario: Wind returns
- **WHEN** a staffed inland mill has a log and sufficient connected wind generation
- **THEN** its visible motor speeds up the cut without changing yield or removing the operator

### Requirement: Conserved energy and delivered timber
Each grid SHALL store surplus locally and burn only explicitly delivered fuel for unmet demand.

#### Scenario: Calm night
- **WHEN** a bank has 120 energy, output limit 20 and constant demand 20 with no generation
- **THEN** it covers six simulation hours including any same-build save and reload, after which even plentiful public logs cannot start an empty generator

#### Scenario: Cancel during transport
- **WHEN** a two-log delivery is cancelled with one load travelling and one reserved
- **THEN** the carried log returns to storage, the reservation is released and neither produces power

#### Scenario: One authorised log
- **WHEN** one eligible log reaches the fuel rack during a shortage
- **THEN** the rack visibly receives it, the generator can spend its energy once and no replacement is requested without another order

### Requirement: Dedicated automation
Unattended production SHALL require a separate larger factory with physical input and output logistics.

#### Scenario: A full factory
- **WHEN** a powered factory with delivered inputs and no operator fills its output storage
- **THEN** production waits for collection and resumes when space is available without hiring an operator

#### Scenario: Tight site
- **WHEN** a motorised workshop fits but the factory footprint does not
- **THEN** the placement preview rejects the factory and the workshop cannot bypass staffing by upgrading in place

### Requirement: Finite copper orders and staffed hall bench
Village orders SHALL preserve the shared first seam, public reserves and existing personal supply paths.

#### Scenario: Last unit under a personal pick
- **WHEN** a villager finishes a copper cut with only one seam unit remaining during a first-level personal swing
- **THEN** the personal swing retains its unit and the quarry cannot produce an extra load

#### Scenario: Rack to bench
- **WHEN** a smelt order has ore and an accessible staffed rack but no spare hall log
- **THEN** a hauler can bring one physical log before the bench starts, preserving heating stock

#### Scenario: Cancellation and recovery
- **WHEN** an unpaid order is cancelled
- **THEN** no inputs are spent, and a paid batch restored mid-work completes once without repeating payment

#### Scenario: Handcrafted parts
- **WHEN** villagers finish wire and gear orders at the hall
- **THEN** one copper ingot yields four wire and one spare plank yields one gear without spending protected construction planks

#### Scenario: Follow the load
- **WHEN** a quarry worker carries copper to public storage
- **THEN** a solid copper-bearing rock is visible in the worker's hands at all four bearings and the public count increases only after delivery

### Requirement: Inspectable hall materials
The bench SHALL pair physical models of copper ore, ingot, wire and wooden gear with public quantities and visible recipe costs.

#### Scenario: An empty shelf and a full shelf
- **WHEN** a resident enters the hall and public material counts change
- **THEN** each stocked material has one representative model on the shelf, empty positions clear, and no goods or floor cells are spent

#### Scenario: Phone and high density inspection
- **WHEN** the player opens the bench at phone size or on a high density display
- **THEN** all four materials have separate detailed portraits, readable quantities and accessible orders without covering the dismissal control

#### Scenario: Inspect parts without ordering
- **WHEN** a player opens Inspect parts and steps through the four materials
- **THEN** the selected model fills the bench panel with its source and live public count, and returning to orders spends nothing

#### Scenario: Order from the flat list
- **WHEN** a Village player opens the bench
- **THEN** the four models and stock counts align without nested frames or pill-shaped recipe buttons, and the smaller cost text sits below each batch action
- **AND** tapping a production row requests one batch, active work is visible, and inspecting ore spends nothing

### Requirement: Reversible Village pole trial
The game SHALL let the player preview, place and recover individual poles and see the resulting sawmill connections without producing power.

#### Scenario: Confirm a pole or cancel
- **WHEN** a player selects clear explored land from the Village pole tool
- **THEN** the map previews a pole and its proposed spans before charging one spare plank and one wire on confirmation
- **AND** cancellation, occupied ground, insufficient stock or protected planks cause no spend

#### Scenario: Equal links and split grids
- **WHEN** several spans have equal length or a sawmill is near two groups
- **THEN** coordinates break ties consistently across bearings and insertion order, each tree has no redundant spans and a completed mill takes at most one service lead without bridging groups

#### Scenario: Reclaim and restore
- **WHEN** a player selects a pole for removal
- **THEN** the preview reports disconnected mills and resulting groups, and confirmation restores one plank and one wire exactly once or refuses if storage is full
- **AND** reconnecting and restoring the same build reproduce the layout while invalid and foreign saves are rejected

#### Scenario: Inclusive span limits
- **WHEN** a pole is eight tiles from another pole or six from a completed sawmill
- **THEN** it is in range, using straight-line horizontal distance, and anything beyond the respective limit is out of range

### Requirement: First working wind circuit
The village SHALL allocate reproducible wind output only to active connected loads without multiplying speed bonuses or changing commodity yields.

#### Scenario: Explicit wind equipment
- **WHEN** a player uses the Village electrical tools to select a wind site or a completed sawmill
- **THEN** the preview names the equipment and its cost before any change, and confirmation consumes only available public components and spare boards
- **AND** a generator connects to one nearest pole within six tiles without joining independent networks, while the grain windmill remains separate

#### Scenario: Supply follows work
- **WHEN** a staffed motor has a log and wind in its own grid
- **THEN** the generator rotor, motor and saw communicate the drive, a local readout reports generation, demand and supplied work, and output per cut stays unchanged
- **AND** the faster existing drive wins if equally good or better, without drawing unnecessary power

#### Scenario: Service interrupted
- **WHEN** wind stops, the generator disappears or the network splits during a cut
- **THEN** the remaining cut continues at ordinary speed and can regain assistance without recharging its inputs
- **AND** a disconnected, idle, suspended or unstaffed motor consumes nothing

#### Scenario: Reversible installation
- **WHEN** a player recovers an idle installation with sufficient storage
- **THEN** the paid parts return once, and restoring a valid checkpoint retains equipment, progress and wind while rejecting invalid overlaps

#### Scenario: Room to turn
- **WHEN** another turbine stands on the same row less than three tiles from the proposal
- **THEN** the preview explains the blade clearance and the player cannot spend materials there

### Requirement: Working machinery yards
A player SHALL be able to reserve distinct outdoor equipment footprints, preview full public costs and connection state, and operate the equipment from the Village map.

#### Scenario: An occupied proposal
- **WHEN** a single tile of a pad overlaps existing infrastructure, crops, another pad or unsuitable land
- **THEN** the placement is refused with no charge and later construction also respects every occupied tile

#### Scenario: Affordable early equipment and later metals
- **WHEN** a player prepares a workshop, bank, generator or factory
- **THEN** the costs match the trial table and leave protected timber intact. Zinc ore is needed for the bank and a brass ingot for the factory
- **AND** reclaiming idle equipment returns its components only once and a full store or ongoing work cannot discard them

#### Scenario: Workshop order
- **WHEN** the player requests wire or gears and a villager is available
- **THEN** the villager takes the same public cost as the bench, travels to work, takes 40 processing ticks by hand or 20 powered and returns the same output
- **AND** absence of staff, inaccessible stock and an interrupted trip do not grant free goods or recharge paid inputs

#### Scenario: Charge stays in its own grid
- **WHEN** a fully charged bank supplies two constant ten-power loads during a calm six hours
- **THEN** it delivers 120 power-hours. No bank charges or discharges faster than 20 power and excess supply is curtailed
- **AND** disconnecting and restoring a bank retains its own remainder, including through a same-build restore, and a paused inspector cannot consume stored energy

#### Scenario: Ordered fuel only
- **WHEN** the player orders generator logs, cancels, or suspends generation
- **THEN** haulers respect heating stock, deliver only the explicit order and return uncollected reservations on cancellation. In-transit goods stay accountable and delivered logs are visible on the rack
- **AND** each log supplies at most 20 power-hours only after wind and available battery output, and only while active connected demand exists

#### Scenario: Unattended cutting
- **WHEN** a player requests a factory cut
- **THEN** it needs a physically delivered log and 40 powered ticks at 10 power with no operator, retains partial progress when disconnected and produces a normal plank batch
- **AND** a real carrier delivers finished boards to public storage, with no second batch while output is blocked

#### Scenario: Recover a live yard
- **WHEN** a same-build save includes a job, reserved stock, cargo, partial energy or unfinished factory work
- **THEN** restoring continues from exactly that state, malformed equipment and foreign builds are rejected, and repeating an inspector or preview causes no change
