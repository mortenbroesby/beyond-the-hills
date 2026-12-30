## ADDED Requirements

### Requirement: Live settlement decisions
The simulation SHALL preserve fixed-step ordering and consult live claims and permissions before assigning work.

#### Scenario: Another worker releases a mill
- **WHEN** a mill is reserved at step entry and becomes free before a receiver query
- **THEN** the query sees the release and any subsequent assignment is visible to the next worker in that pass

#### Scenario: Delivery loses its receiver
- **WHEN** a receiver is suspended or fills after an estimate
- **THEN** the original assignment rules revalidate the trip and preserve all cargo without creating an additional claim

### Requirement: Shared production forecasts
The simulation SHALL estimate usable output by a deadline for food and timber using live inputs, labour, handling, route, processing and receipt constraints without moving stock.

#### Scenario: The final delivery ties with supper
- **WHEN** a loaf becomes usable in the delivery phase of the step that already served supper
- **THEN** it contributes nothing to that supper and a loaf already available before service remains eligible under existing meal rules

#### Scenario: Two lines share one worker
- **WHEN** two otherwise feasible batches need the same worker at overlapping times
- **THEN** the forecast cannot count both as simultaneous work and identifies the constrained operation or an unknown availability

#### Scenario: A plank is already in transit
- **WHEN** a site has one incoming plank and another project asks for that same plank
- **THEN** the forecast reports a single committed unit and preserves the existing timber reserve

### Requirement: Bounded decision work
The simulation SHALL bound planning by deterministic work counts and preserve its answers across camera changes, batching and same-build recovery.

#### Scenario: A derived result becomes stale
- **WHEN** a route changes, a site is replaced or a town is restored
- **THEN** obsolete results cannot authorize action and a direct query or the existing safe decision is used when required

### Requirement: Observation before autonomy
The village SHALL allow proposed choices to be observed without changing simulation state or granting new authority.

#### Scenario: Replay with observation
- **WHEN** identical commands run with diagnostics off and on
- **THEN** decisions, sampled state, stock, random progression and day outcomes match and disabled diagnostics allocate no trace records

#### Scenario: The player takes responsibility
- **WHEN** the player withdraws delegation, directs a project or resumes personal control before commitment
- **THEN** the recommendation cannot issue an unauthorized order, spend reserved goods or take control of Runa

#### Scenario: Trace capacity is reached
- **WHEN** more food receiver evaluations occur than the opt-in record limit
- **THEN** the trace preserves the first records in decision order, reports overflow, and later workers make the same claims as with diagnostics disabled

#### Scenario: Clock partitions
- **WHEN** a fixed command stream is batched or advanced in individual steps with zero-time pauses
- **THEN** each executed step observes the same worker order, service boundary and live receiver decisions and pauses add no records
