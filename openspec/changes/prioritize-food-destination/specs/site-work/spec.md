## ADDED Requirements

### Requirement: Avoid unnecessary food route searches
The simulation SHALL preserve the selected receiver and existing shipment when reducing route queries.

#### Scenario: Explicit preference
- **WHEN** a reachable preferred mill or bakery accepts a new unclaimed load
- **THEN** the carrier selects it without routing to lower priority customers

#### Scenario: Unavailable receiver
- **WHEN** the preferred stop cannot take delivery
- **THEN** the shortest eligible trip wins with original site order on equal times, retaining the hall fallback

#### Scenario: Waiting for pickup
- **WHEN** no carrier can leave
- **THEN** the source distinguishes no storage from no worker without claiming a trip and rechecks the current order when a worker becomes available
