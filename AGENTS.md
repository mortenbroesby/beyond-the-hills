# Working on Beyond the Hills

## Reading order

1. Read the opening and contents of [game-design.md](game-design.md), the authority for design intent. Follow the relevant numbered questions, their dependencies and worked examples. Distinguish decisions from proposals, later ambitions and open tuning.
2. Check the [implementation index](game-design.md#implementation-index) against [README.md](README.md), the current working tree, relevant code and tests. The index is dated evidence. The code determines what runs today.
3. For visual, camera, interaction or asset work, read [art-direction.md](art-direction.md) and inspect the [five ranked local references](art-direction.md#reference-order). This is the visual authority. Follow the revised [fjord menu and aurora](art-direction.md#first-interaction). Keep the main title as restrained ivory text like the web loader. The large green logo and old title landscape in 01 are retired. Use 02 for strict isometric gameplay and 03 for wardrobe. Treat 04 and 05 as layout studies only. Compare against [actual captures](README.md#captures). The earlier styles and [Session 01](prototype.md) are historical.
4. Distinguish the [target interaction](art-direction.md#first-interaction) from [current behaviour](game-design.md#play-today). Preserve the economy and controls unless a task explicitly changes them. Present evidence and a plan for owner review before substantial rendering changes.

## Mandatory OpenSpec workflow

Every implementation requires OpenSpec **before coding**, including fixes, refactors, tests, assets, build tools and automation. This applies to every contributor and agent. Only explanatory documentation and evidence alone are exempt.

1. Find the relevant change with `openspec list` or run `openspec new change <verb-and-scope>` (CLI 1.11.0). Read related canonical specs under `openspec/specs`. For migration work consult the [3D roadmap](openspec/roadmap.md).
2. Commit a proposal, design, delta spec with observable WHEN/THEN scenarios and ordered checkbox tasks before starting implementation. For an existing change confirm coverage and extend it first if necessary. Run `openspec validate --all --strict`. Keep design amendments and owner review gates intact.
3. Include the change ID and relevant task updates with every implementation PR. Check off only verified work. Record commands, evidence, limitations and the next open question. Stage new files before running `python3 Tools/check-openspec.py origin/main` and strict validation. CI checks the cumulative diff. Reviewers must reject unrelated or retroactive coverage and check each scope individually.
4. After delivery and acceptance run `openspec archive <change-id>`, inspect the synced canonical specs, validate again and update roadmap links. Keep unfinished work active.

## Before choosing an implementation

State the requested outcome, relevant decision IDs and what the player should see or be able to change. Trace the existing behaviour and identify an observable check. A missing future feature is a scope gap. If two rules genuinely conflict, explain the conflict and preserve the agreed intent until the owner resolves it. Follow the assigned task only.

## Playing a resident

Follow [decision 27](game-design.md#decision-27) for personal controls. Keep the resident free of floating jewels, arrows and persistent selection marks. The portrait identifies the resident. Indicate the object of an action only while it matters.

Design ordinary work so players can do it from the world with the main menu closed. Keep walking safe. Never infer consent to cut, spend, clear or fight from movement. Check the first harvest with hints off in phone portrait and with a mouse. The proposed buttons in the manuscript still need a playtest before adoption. Combat remains deferred.

## Compatibility

Every release starts fresh. Support save and restore only in the same build. Do not implement migrations, compatibility layers, aliases or fallback readers for previous versions. Remove superseded code and tests. Retain historical work in Git. Verify that a different build’s checkpoint is rejected and same-build recovery still works.

## Delivery

Keep the simulation independent of Unity and testable without a window. Extend the same playable game in small steps. Use original assets, reproducible imports and one art set across zoom levels. The owner directs the art. Keep the reference folder out of the game. Use native controls and derive gameplay geometry from the camera. Minimise manual editing, modelling and animation. Prefer existing tools.

Use the [build and verification instructions](README.md#build-and-check) for relevant changes. Report decision IDs, commands, results, visual evidence where applicable, and untested platforms. For documentation alone check claims, navigation and scope. Update affected status and evidence links. For a design change follow [the amendment process](game-design.md#amending-a-decision).

Keep the game version visible throughout web loading, on the main menu and in Settings. Use the same build version in all three places. Check the loading screen in portrait and landscape.

## Reusable handoff

> Read AGENTS.md and the game manual in game-design.md. Identify the decisions relevant to this task, check the current playable behaviour, and explain what the player should see before choosing an implementation.
