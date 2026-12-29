# Working on Beyond the Hills

## Required session delivery

A session that changes this repository is done when its pull request is merged and the delivered changes are verified on remote `main`. This applies to code, tests, assets, OpenSpec, documentation and agent instructions. Read-only sessions need no PR.

1. Check the starting branch, worktree and active owners. Each session owns its PR through integration, including work delegated to other agents. Preserve unrelated edits.
2. Run the relevant checks, review the diff, commit and push. Open or update a PR against `main`. For stacked work, land dependencies first, retarget the remaining PRs to `main` and verify the combined result.
3. Monitor the PR. Address review findings, resolve conflicts and rerun required checks on the current head. Respect branch protection and required approvals. The owner authorizes routine merges of verified, in-scope PRs by default. Honor any explicit hold or narrower instruction. Do not bypass checks, push directly to `main` or manually release or deploy without separate authorization.
4. Merge the reviewed head, verify GitHub reports the PR merged and confirm the result on remote `main`. Check `git status --short` in each delivery worktree. Report the PR link, merge commit, checks and any remaining acceptance work.
5. A draft, open PR, queued merge, local commit or pushed branch is work in progress. If blocked, pursue safe recovery, preserve useful changes in a PR and involve the owner for the specific decision or access needed. Record the blocker, work location and next step. Only an explicit owner decision permits stopping with unfinished work, uncommitted changes or a branch outside a PR. Silence is never approval.

## Reading order

1. Read the opening and contents of [game-design.md](game-design.md), the authority for design intent. Follow the relevant numbered questions, their dependencies and worked examples. Distinguish decisions from proposals, later ambitions and open tuning.
2. Check the [implementation index](game-design.md#implementation-index) against [README.md](README.md), the current working tree, relevant code and tests. The index is dated evidence. The code determines what runs today.
3. For visual, camera, interaction or asset work read [art-direction.md](art-direction.md) and its [reference status](art-direction.md#reference-order). The five Nordic illustrations are historical. Compare actual player captures with owner-approved 3D targets when available. Preserve the fjord menu, ivory title, aurora and free rotation at a fixed isometric tilt. Check the four reference bearings and intermediate angles. Require owner selection before adopting a new visual identity.
4. Distinguish the [target interaction](art-direction.md#first-interaction) from [current behaviour](game-design.md#play-today). Preserve the economy and controls unless a task explicitly changes them. Present evidence and a plan for owner review before substantial rendering changes.

## Mandatory OpenSpec workflow

Every implementation requires OpenSpec **before coding**, including fixes, refactors, tests, assets, build tools and automation. This applies to every contributor and agent. Only explanatory documentation and evidence alone are exempt.

1. Find the relevant change with `openspec list` or run `openspec new change <verb-and-scope>` (CLI 1.11.0). Read related canonical specs under `openspec/specs`. For migration work consult the [3D roadmap](openspec/roadmap.md).
2. Commit a proposal, design, delta spec with observable WHEN/THEN scenarios and ordered checkbox tasks before starting implementation. For an existing change confirm coverage and extend it first if necessary. Run `openspec validate --all --strict`. Keep design amendments and owner review gates intact.
3. Include the change ID and relevant task updates with every implementation PR. Check off only verified work. Record commands, evidence, limitations and the next open question. Stage new files before running `python3 Tools/check-openspec.py origin/main` and strict validation. CI checks the cumulative diff. Reviewers must reject unrelated or retroactive coverage and check each scope individually.
4. After delivery and acceptance run `openspec archive <change-id>`, inspect the synced canonical specs, validate again and update roadmap links. Keep unfinished work active.

## Before choosing an implementation

State the requested outcome, relevant decision IDs and what the player should see or be able to change. Trace the existing behaviour and identify an observable check. A missing future feature is a scope gap. If two rules genuinely conflict, explain the conflict and preserve the agreed intent until the owner resolves it. Follow the assigned task only.

## UI changes

For every UI change, use the [game-ui-review skill](.agents/skills/game-ui-review/SKILL.md#check-for-floating-ui-on-every-ui-change). Check the whole affected screen for floating UI, including the mobile joystick. Do not accept a layout with floating controls.

## Playing a resident

Follow [decision 27](game-design.md#decision-27) for personal controls. Keep the resident free of floating jewels, arrows and persistent selection marks. The portrait identifies the resident. Indicate the object of an action only while it matters.

Design ordinary work so players can do it from the world with the main menu closed. Keep walking safe. Never infer consent to cut, spend, clear or fight from movement. Check the first harvest with hints off in phone portrait and with a mouse. The proposed buttons in the manuscript still need a playtest before adoption. Combat remains deferred.

## Model fidelity

Do not add low-poly models. Match the visible detail of playable Runa and the villagers, and follow the owner-selected concept art for the subject. Apply this to scenery, buildings, props, tools and characters, including imported and generated assets. Give silhouettes, joints, edges and material transitions enough geometry to read at the same scale as the cast. Use [the model review](art-direction.md#model-fidelity) before accepting any new model.

If the level of detail or style is uncertain, stop at a trial, show the owner matching in-game views beside the reference and ask for a decision before adoption. Never resolve that uncertainty by silently simplifying the model.

## Character modelling

For every character, follow the [cast review](art/village-cast/README.md#review-every-character). Inspect front, both profiles, three-quarter and rear views. Check headwear, hair around both ears, skin beneath facial hair, palm depth, finger curl, clothing and load fit. Compare standing height with playable Runa at the same scale. Inspect actual moving and working player views before accepting a model.

## Tool and weapon proportions

Model every handheld tool and weapon at realistic scale for its wielder. Compare handle thickness with the palm and overall length, head and blade with standing height. Check the grip and working end at rest, through the swing or thrust and at contact in player views. Keep one scale across zoom levels. Use silhouette and material contrast for readability. Include a scale comparison when adding or changing equipment.

## Compatibility

Every release starts fresh. Support save and restore only in the same build. Do not implement migrations, compatibility layers, aliases or fallback readers for previous versions. Remove superseded code and tests. Retain historical work in Git. Verify that a different build’s checkpoint is rejected and same-build recovery still works.

## Live Editor

Use the [Unity CLI workflow](README.md#live-editor-with-unity-cli) for live Editor work on Mac. Pin every command to your own snapshot and verify the project path before acting. Keep source edits in the worktree. Preserve the packaged Mac and Web checks.

## Delivery

Keep the simulation independent of Unity and testable without a window. Extend the same playable game in small steps. Use original assets, reproducible imports and one art set across zoom levels. The owner directs the art. Keep the reference folder out of the game. Use native controls and derive gameplay geometry from the camera. Minimise manual editing, modelling and animation. Prefer existing tools.

Use the [build and verification instructions](README.md#build-and-check) for relevant changes. Report decision IDs, commands, results, visual evidence where applicable, and untested platforms. For documentation alone check claims, navigation and scope. Update affected status and evidence links. For a design change follow [the amendment process](game-design.md#amending-a-decision).

Keep the game version visible throughout web loading, on the main menu and in Settings. Use the same build version in all three places. Check the loading screen in portrait and landscape.

## Reusable handoff

> Read AGENTS.md and the game manual in game-design.md. Identify the decisions relevant to this task, check the current playable behaviour, and explain what the player should see before choosing an implementation.
