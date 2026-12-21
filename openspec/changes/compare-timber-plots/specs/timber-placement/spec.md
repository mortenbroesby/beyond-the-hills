## ADDED Requirements

### Requirement: Evaluate a timber site
The player SHALL be able to compare timber sites using the same machine and source rules as village work.

#### Scenario: Choose power
- **WHEN** a player compares a valid waterwheel site and an inland sawmill
- **THEN** the preview shows the machine and its base processing time and a powered mill cuts for three quarters of the ordinary base ticks for the same recipe

#### Scenario: Turn the door
- **WHEN** a player turns a mill with a supply of logs
- **THEN** the preview reflects grid distance from the new gate to public supply or the eligible rack chosen by timber dispatch, and a shortage is explicit when neither is available

#### Scenario: Look for trees
- **WHEN** a woodcutter plot is selected
- **THEN** the preview shows distance to the chosen visible mature tree or reports no known target without counting immature, claimed or inaccessible far-bank trees

#### Scenario: Change plans
- **WHEN** the player rotates, moves to a blocked yard or cancels
- **THEN** no stock or work is committed and an invalid site keeps its placement warning without stale production advice
