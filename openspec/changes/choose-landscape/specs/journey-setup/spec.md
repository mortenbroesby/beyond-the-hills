## ADDED Requirements

### Requirement: Preview a landscape before choosing a role
New games SHALL present illustrated map choices followed by difficulty and role choices.

#### Scenario: Choose a home
- **WHEN** a player opens Play on desktop or a phone
- **THEN** both maps have distinct game views and short terrain descriptions, and selecting one opens the named start sheet

#### Scenario: Reconsider
- **WHEN** a player backs out of the role step or leaves the map step
- **THEN** the preceding screen returns without starting a game or replacing an existing save

#### Scenario: Start or continue
- **WHEN** a player starts with a village or Runa on either map
- **THEN** the selected landscape and difficulty apply and Continue still enters a saved game directly
