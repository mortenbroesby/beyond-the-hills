## ADDED Requirements

### Requirement: Timely construction supplies
Automatic construction SHALL support timely bread deliveries while keeping the hall's one-load-at-a-time rule per site.

#### Scenario: Supply the first mill and bakery
- **WHEN** an appointed mayor runs the four Hard village openings on seeds 1 through 36
- **THEN** more than 1112 second-supper portions arrive without reducing any matched second meal or dawn bed count

#### Scenario: A delivery is underway
- **WHEN** a worker is taking material to an unfinished building
- **THEN** a second carrier cannot take another load to that site until the first arrives and construction waits for all required goods
