## ADDED Requirements

### Requirement: Raised grain beds
Cultivated farm ground SHALL have shallow continuous ridges without affecting the walkable surface.

#### Scenario: A worker tills another square
- **WHEN** a planned square becomes tilled
- **THEN** two ridges rise 0.06 to 0.10 tiles above the underlying surface, exposed ends slope down and shared boundaries meet without gaps

#### Scenario: Grain grows and is gathered
- **WHEN** wheat or barley is sown and harvested
- **THEN** plants sit on the crests and bare furrows remain through harvest and same-build recovery
