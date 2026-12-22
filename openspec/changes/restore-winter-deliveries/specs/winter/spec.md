## ADDED Requirements

### Requirement: Respond to short winter reserves
Players SHALL be able to check near-term supplies and act on missing transport without converting promised logs to stock.

#### Scenario: Approaching winter
- **WHEN** Readiness opens in autumn or winter
- **THEN** show all remaining needs until spring by default and let the player compare the next three suppers when that horizon differs, excluding already served meals and non-winter fires

#### Scenario: Lost crew
- **WHEN** heating needs deliveries and a stocked reachable woodcutter has no shared hauler
- **THEN** Village can explicitly request one shared hauler from Winter fires without transferring stock or changing other crew sizes, while Runa cannot

#### Scenario: Unavailable delivery
- **WHEN** a reserve is covered by inbound claims or lacks a source or space
- **THEN** explain the constraint without counting cargo as stored fuel or offering an ineffective crew change

#### Scenario: Autumn intervention
- **WHEN** a growing village loses hauling in autumn
- **THEN** compare actual winter fuel, cold and meals through thaw against restoring hauling from the same save under both first-year calendars
