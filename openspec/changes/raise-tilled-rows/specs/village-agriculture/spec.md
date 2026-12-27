## ADDED Requirements

### Requirement: Raised grain beds
Cultivated farm ground SHALL have shallow continuous ridges without affecting the walkable surface.

#### Scenario: A worker tills another square
- **WHEN** a planned square becomes tilled
- **THEN** two ridges rise 0.06 to 0.10 tiles above the underlying surface, exposed ends slope down and shared boundaries meet without gaps

#### Scenario: Grain grows and is gathered
- **WHEN** wheat or barley is sown and harvested
- **THEN** plants sit on the crests and bare furrows remain through harvest and same-build recovery

#### Scenario: The planted area meets meadow
- **WHEN** a field has exposed sides or a corner beside unworked ground
- **THEN** the perimeter blends gently into grass with softened corners and continuous soil across adjoining tilled cells
