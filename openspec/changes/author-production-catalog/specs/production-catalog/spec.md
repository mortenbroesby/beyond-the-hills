## ADDED Requirements

### Requirement: Authorable economy
Authors SHALL be able to tune existing building, good and batch definitions without editing gameplay logic.

#### Scenario: Regenerate
- **WHEN** an author changes a supported cost, stack, price or batch parameter and regenerates
- **THEN** the compiled consumer uses that setting and the unchanged catalog regenerates byte for byte

#### Scenario: Invalid definitions
- **WHEN** an identifier is missing or duplicated, references disagree, quantities are invalid or output is stale
- **THEN** validation fails before shipping the catalog

### Requirement: Stable settlement
The default catalog SHALL preserve construction costs, transactions, output quantities and delivery order.

#### Scenario: Run a workshop
- **WHEN** workers supply, process and collect a batch
- **THEN** dispatch, consumption, output and relevant accounting agree including bread, biscuits and learned bonuses

#### Scenario: Restore play
- **WHEN** existing maps are replayed with same-build restore
- **THEN** settlement results and existing menu text are preserved and foreign checkpoints remain rejected

#### Scenario: Tune sawmill inputs and study yields
- **WHEN** a batch needs more than one log or a studied yield changes
- **THEN** direct hauling and manual delivery allow the required logs and the study, daily goods and tutorial text reflect the authored amounts
