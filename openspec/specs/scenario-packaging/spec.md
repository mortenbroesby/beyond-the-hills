# scenario-packaging Specification

## Purpose
Keep development and stress scenarios available to verification tools while preserving the normal opening for players.

## Requirements

### Requirement: Ordinary opening
Normal Mac and Web players SHALL omit temporary village starts and test settlement constructors.

#### Scenario: Settings on the title
- **WHEN** a player opens Settings with or without a checkpoint
- **THEN** audio and controls remain grouped, the guide and Back remain reachable and there is no scenario action or empty row

#### Scenario: A real valley
- **WHEN** a player starts or continues a valley
- **THEN** the ordinary landscapes, solo and village choices and checkpoint rules remain available without a trial route

### Requirement: Isolated developer fixtures
Headless, proof and performance tests SHALL keep their existing deterministic workloads outside regular play.

#### Scenario: Stress and restore
- **WHEN** a developer runs Building rush or exercises a temporary village in proof
- **THEN** the workload can still run and leaving the trial preserves the ordinary checkpoint

### Requirement: Matched valley views

A proof-only journey SHALL record the current meadow, forest, crossing and street from fixed positions at two scales for visual comparison without changing normal play.

#### Scenario: Look around a place
- **WHEN** the developer captures each location
- **THEN** the same subject appears at close and village scales at four quarter turns and four intermediate bearings with unchanged simulation time
- **AND** the crossing has a finished deck and clear ramps, the street follows a placed road and woodland uses the existing tree distribution

#### Scenario: Repeat the comparison
- **WHEN** replaying the views with a proposed treatment
- **THEN** the viewpoint, season, lighting, seed and subject match the original
- **AND** no trial choice or altered art enters the regular player before owner direction

#### Scenario: An unobstructed reference
- **WHEN** a proof camera records a place
- **THEN** the complete world view is visible without the toolbar, the woodland frame includes the mixed grove and the crossing frame includes both ramps
- **AND** the existing landscape card command still captures both 768 × 384 images

### Requirement: Timed ordinary Meadow openings

The packaged proof SHALL time both ordinary starts without granting goods, replacing the settlement or imposing a gameplay deadline.

#### Scenario: An outing changes production

- **WHEN** a player opens River Meadow on Normal with hints off and travels from either start
- **THEN** the on-foot opening can earn repeat milling and deliver new flour and the settled opening can learn a faster shore cast and deliver fish while local work continues
- **AND** the production change survives a checkpoint and both trials report elapsed and normal-speed time within half an hour

#### Scenario: Decline the story

- **WHEN** the player leaves the mill and fishing lesson alone in each opening
- **THEN** ordinary work, the next day, checkpoint recovery and another choice remain available without a forced objective

#### Scenario: Resume after sunrise

- **WHEN** a player continues either quiet route on day two and reloads in the morning
- **THEN** the moon is down, the sky clock reads Morning and Runa can catch another fish without taking a story
- **AND** the settled route includes the wait from the day change through seasonal sunrise in the timed result

#### Scenario: An automatic catch is already on its way

- **WHEN** Runa is carrying a fish on the settled morning and the player requests another cast
- **THEN** the player sees “Finish delivery first”, Runa keeps the fish until she reaches the hall and a new cast succeeds after the deposit

### Requirement: Compare an ordinary market day

The proof SHALL compare active and unattended play from a single morning checkpoint with eight residents.

#### Scenario: The player acts

- **WHEN** the player follows the harvest, repairs the landing, trades with Yrsa, lays a road and invites a visitor
- **THEN** the harvest reaches storage, personal payment matches the repair and trade, and the road appears only after confirmation
- **AND** the visitor reaches a home and joins supper while the original eight remain traceable through the quiet night

#### Scenario: The player watches

- **WHEN** the same checkpoint runs through night without player orders
- **THEN** the eight still work and eat, the guest remains uninvited and no repair, sale or road is attributed to the player
- **AND** the comparison accounts for the different actions and outcomes at matching times

### Requirement: Replay calendar and recovery in both packaged players

Isolated verification SHALL cover the passage of time and the build boundary in packaged Mac and Web players at desktop and both phone orientations.

#### Scenario: Through the seasons

- **WHEN** a trial follows a week, a winter and a succession and exercises eight and 32 residents
- **THEN** residents, meals, heating and succession agree with the recorded calendar at the relevant milestones
- **AND** the actual player shows the recovered settlement at each size

#### Scenario: Come back after a restart

- **WHEN** a fresh process opens the same trial save and continues work
- **THEN** the expected household and job outcomes survive and the calendar continues
- **AND** an otherwise valid checkpoint with another build identifier cannot replace a same-build recovery or load alone
- **AND** ordinary player slots remain separate

### Requirement: Compare an inhabited street in changing light

The proof player SHALL let the owner compare the same street using the same landscape and buildings as ordinary play.

#### Scenario: Through the year

- **WHEN** the developer records the occupied River Meadow cottage at dawn, in rain, in summer and autumn daylight, at dusk and under winter snow
- **THEN** the same lane and shutters are visible for review at all four quarter turns and four intermediate bearings
- **AND** the proof checks fixed calendar time, seasonal colour and precipitation with ordinary and reduced motion

#### Scenario: A working streetlight

- **WHEN** power reaches the existing electric village at night and then fails
- **THEN** compare the same lanterns at all eight bearings while keeping the night, houses and camera positions fixed

#### Scenario: Count the cost

- **WHEN** timing the same street during a shower
- **THEN** the proof reports separate ordinary and reduced motion frame distributions from the packaged player without screenshot encoding in the samples

### Requirement: Compare household and sawmill yards in the proof player

The ordinary player SHALL show the selected yard fittings while retaining real site access, housing and stock. The proof SHALL inspect the resulting buildings without adding fittings.

#### Scenario: An occupied hillside
- **WHEN** comparing the same occupied turf and family cottages through occupancy and furnishing changes through eight bearings
- **THEN** show the fitted rack, fence and pegged washing as space permits within the covered rows
- **AND** furnishing leaves the dining set clear, vacancy removes household details and returning residents restore their own colours

#### Scenario: Cutting boards
- **WHEN** the sawyer starts and finishes a cut
- **THEN** the chip tray appears beneath the rollers during work and clears at idle
- **AND** compare the same mill through eight bearings with all logs and planks accounted for

### Requirement: Verify the fitted street after adoption

The proof player SHALL record ordinary household fittings at the reference times and bearings.

#### Scenario: Through the seasons with fitted homes
- **WHEN** running the street at all eight bearings
- **THEN** the designated occupied cottage has fittings throughout, including the powered home before and during a blackout
- **AND** the run reports normal and reduced frame intervals after warm-up and before capture

#### Scenario: Mist over the far bank
- **WHEN** viewing sunrise from all eight bearings with normal and reduced motion
- **THEN** a wider view includes the explored bank, discovery haze and dark distance
- **AND** the same discovery mask and dawn light remain when the mist clock stops

### Requirement: Compare household washing through weather changes

The game SHALL use household, location, daylight and weather for washing without changing inventory.

#### Scenario: Neighbours dry clothes outdoors
- **WHEN** three occupied family homes share a dry day
- **THEN** their wash lines have distinct arrangements within the covered walls
- **AND** a shared home shows a second towel and vacancy removes the household fittings

#### Scenario: Bring in the washing
- **WHEN** the same lane experiences rain, snow or darkness with or without power
- **THEN** the cloth and pegs disappear while fixed fittings remain
- **AND** clear daylight restores the original arrangement in normal and reduced motion
