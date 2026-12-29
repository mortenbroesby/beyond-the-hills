## ADDED Requirements

### Requirement: Steam works
Steam equipment SHALL support voluntary placement, fuel and conversion with visible connections and finite supply.

#### Scenario: Supply the grid
- **WHEN** a villager delivers ordered spare logs to a boiler and its generator has connected unmet demand
- **THEN** the boiler consumes fuel for power on that grid alone
- **AND** repeated inspections consume nothing

#### Scenario: Mechanical drive
- **WHEN** a player fits an adapter to a staffed sawmill or quarry within mechanical reach
- **THEN** supplied steam accelerates productive work and an interruption leaves ordinary work possible
- **AND** removal returns the gear once

#### Scenario: Inspect and restore
- **WHEN** equipment is selected and the same build is restored
- **THEN** stock, fitted adapters and connections agree with the operating state and no delivery is duplicated
- **AND** the world distinguishes steam pipes, moving mechanisms and idle equipment

#### Scenario: Safe placement
- **WHEN** a player previews a machine or lacks materials
- **THEN** show actual costs and connection guidance before spending and allow cancellation

#### Scenario: Recover a stopped boiler
- **WHEN** a player recovers a boiler with remaining heat
- **THEN** disclose heat loss before confirmation and return unburned logs once

#### Scenario: Side connections
- **WHEN** a boiler supplies a converter or a mechanical converter drives a workshop
- **THEN** the pipe and drive connect through side fittings rather than roof penetrations
- **AND** placement previews and restored links use the same fittings

#### Scenario: Test village
- **WHEN** a player opens Settings → Scenarios → Steam village
- **THEN** a temporary settlement starts with supplied steam generation, electrical demand, a mechanical converter and staffed sawmill and quarry adapters
- **AND** ordinary simulation powers both kinds of load and leaving the scenario preserves the normal save

#### Scenario: Workshop power
- **WHEN** a staffed blacksmith, bakery or carpenter has a fitted adapter and available steam
- **THEN** productive work runs faster without stacking with a second drive or changing output per batch
- **AND** ordinary work continues without steam and the adapter can be recovered when idle

#### Scenario: Larger village
- **WHEN** a player spends another boiler's parts to add a second vessel
- **THEN** the boiler stores four logs and provides up to twice the simultaneous power without increasing the energy per log
- **AND** the additional vessel, stock and connections persist on same-build recovery

#### Scenario: Visible pressure
- **WHEN** boilers and converters are under load
- **THEN** pale steam rises from their valves, separately from the fire smoke
- **AND** idle and reduced-motion machines have no moving exhaust

#### Scenario: Windmill remains independent
- **WHEN** a player inspects a grain windmill, including the one in Steam village
- **THEN** it has no steam adapter, mechanical link or steam demand
