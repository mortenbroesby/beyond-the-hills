## ADDED Requirements

### Requirement: A skippable river arrival

The game SHALL introduce fresh solo play with a live cinematic, using the chosen landscape and ending at Runa, without advancing the simulation or consuming a gameplay action.

#### Scenario: The player skips
- **WHEN** a player skips the sequence
- **THEN** the ordinary camera returns to Runa and no work or promise starts

#### Scenario: Returning or managing
- **WHEN** a save is loaded or the village start is chosen
- **THEN** the arrival does not run

### Requirement: A personal first day

Letters SHALL lead to optional missions that reflect actual progress and keep reading distinct from agreeing.

#### Scenario: A letter can wait
- **WHEN** the player postpones Signe's note
- **THEN** the journal still provides the letter and no promise is made

#### Scenario: Supper progresses
- **WHEN** Runa catches and grills a fish
- **THEN** the next suggestion changes to bringing the meal to Signe

### Requirement: Play during the mission

Runa SHALL encounter optional games through real story activities, without a practice menu or automatic orders.

#### Scenario: Supper on the river
- **WHEN** Runa needs fish and chooses to go fishing
- **THEN** the ordinary cast and reeling game can provide her real catch

### Requirement: Physical feedback on arrival and during play

The introduction and optional games SHALL show the consequences of movement and input on the subject in the scene.

#### Scenario: Approaching the bank
- **WHEN** the boat approaches land
- **THEN** its motion leaves a wake that settles at the bank and Runa lands alone alongside the empty skiff

### Requirement: Lantern Night at the inn

Edda SHALL offer a voluntary celebration during a real evening visit on Runa's journey.

#### Scenario: An evening together
- **WHEN** Runa accepts the invitation, reaches the inn and joins Lantern Night
- **THEN** she can gather guests, follow the lights with them and see the celebration at the inn

#### Scenario: A missed cue
- **WHEN** Runa selects the wrong lantern
- **THEN** she can try again without losing the evening or paying anything

#### Scenario: After the lights
- **WHEN** a player returns to a completed evening including after a save
- **THEN** the inn stays lit until closing, with no duplicate visit or reward

#### Scenario: Travelling by skiff
- **WHEN** the boat rounds the bend
- **THEN** Runa remains seated on a thwart until the scene dissolves to her ordinary stance on land

### Requirement: The red ribbon

Runa’s arrival SHALL open with four painted memories framed for the display, gentle camera movement, first-person captions and music respecting the player's settings.

#### Scenario: From memory to play
- **WHEN** the story reaches Runa’s decision to come home
- **THEN** the painted skiff fades through dark blue into her live arrival and the music gives way to ordinary play

#### Scenario: Leave during a painting
- **WHEN** the player skips the story before the boat appears
- **THEN** both film and score end and ordinary controls return with the letter available

#### Scenario: Dissolving to shore
- **WHEN** the skiff comes to rest on either landscape
- **THEN** its long side lies alongside the bank and the image of Runa seated aboard crossfades directly to Runa already standing on the playable bank, without a rise, stride or rail crossing

#### Scenario: Phone memories
- **WHEN** a player watches in portrait or short landscape
- **THEN** the mill wheel, ribbon, letter and seated Runa stay identifiable in their respective shots and the painted and live boats never appear on top of each other

#### Scenario: Detail on the Web
- **WHEN** the first painting appears on Web, even before optional art downloads finish
- **THEN** all four shots use the original sheet resolution from the first frame without a second network request for the painting

### Requirement: Portrait memories

The four painted memories SHALL fill tall phone displays with compositions made for portrait viewing.

#### Scenario: Watching upright
- **WHEN** the story plays on a tall phone
- **THEN** the mill, ribbon, letter and seated Runa appear in order without empty bands, stretching or a neighbouring painting, with legible captions and Skip inside the safe area

#### Scenario: Turning the phone
- **WHEN** the display changes between tall portrait and landscape during a memory
- **THEN** the painting switches framing on the same narrative beat and the player can still skip to ordinary play

### Requirement: Quiet river playback
The intro SHALL show a discreet Skip action only on interaction.

#### Scenario: Watching uninterrupted
- **WHEN** Runa starts the intro or four seconds of inactivity elapse
- **THEN** Skip is absent visually and from input after any fade

#### Scenario: Revealing and activating
- **WHEN** the player taps or clicks even at the hidden control, moves the mouse deliberately or presses a non-Escape key
- **THEN** playback continues and the upper-right caption-style action appears
- **AND** a separate activation skips to ordinary play without triggering work

#### Scenario: Direct keyboard shortcut
- **WHEN** Escape is pressed while the control is hidden
- **THEN** the intro ends immediately

### Requirement: Play directly from the bank
The solo River Meadow opening SHALL use the actual playable landing position.

#### Scenario: Watching to the end
- **WHEN** the boat docks and the dissolve completes
- **THEN** the view eases into play without a second cut, dialogue or mail panel and Runa can move immediately beside the moored boat

#### Scenario: Alternate entries
- **WHEN** skipping, using reduced motion or restoring the first save
- **THEN** Runa starts on the same dry bank with the letter unread in her journal and no promise made

#### Scenario: Choosing a first fire or shelter
- **WHEN** Runa previews camp at the landing and the square ahead is too close to water
- **THEN** suggest a nearby valid square if available and leave movement, construction and spending to the player
