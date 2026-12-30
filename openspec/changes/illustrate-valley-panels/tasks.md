## 1. Illustrated panels
- [x] 1.1 Prepare painted artwork and fit the travelling smith comparison.
- [x] 1.2 Fit supper coverage and preserve ledger navigation.
- [x] 1.3 Illustrate both campfire recipes with preparation and eating controls.
- [x] 1.4 Frame actual neighbours, replies and relationships.
- [x] 1.5 Exercise packaged player scenarios and review three screen shapes, controls and strict coverage.

## Player review

The initial ValleyBuild.ProofMac player passed smith-order, ledger, meadow and friends at 390×844, 844×390 and 1280×720. This covered both axe orders, pack upgrade, fire cooking and eating, register scrolling, inspection, a greeting and a walk. Reviewed the four surfaces and their Back or Close controls. Cooking stays anchored to the bottom safe edge below the clock. These panels replace the walking controls while open.

After #533, the 390×844 rerun passed the smith comparison before paying, the new food button and both portraits. The order proof now captures comparison and submission on separate frames. Reuse existing story portraits over one shared inn landscape in response to the owner’s concern about art per resident. No full-scene portraits, gameplay changes or new dialogue.

Ran openspec validate --all --strict and python3 Tools/check-openspec.py origin/main. See PR for final integrated checks. Owner review of portrait treatment and physical touch remain open. No WebGL run.

## 2. Illustrated planning books
- [x] 2.1 Paint original research, construction, village and register headings and fit them to the existing books.
- [x] 2.2 Improve selected study and building directory readability without changing commands.
- [x] 2.3 Verify the return from research, directory inspection and ledger navigation in portrait, landscape and desktop players.
- [x] 2.4 Correct the shared bell and bridge crop where the light selected state reveals the adjacent picture.

ValleyBuild.ProofMac on b946720b passed builder-book, ledger, numbers, studies, toolbar and planning at 390×844, 844×390 and 1280×720. The 390×844 player also passed hall, research-rewards and dock. See the [planning book captures](../../../art-direction.md). A locked warehouse showed Sawing, Back restored the expanded plan and scroll offset, and the cottage tap entered preview. In Buildings, Bakery #4 reopened the rebuilt oven. Ledger → Construction → carrier → Back led to the same job. The ledger anchors at the bottom, Build at the bottom or right and research and the directory are centred modal panels. The portrait stick stayed at the lower-left edge through drag and release before and after founding.

The first review found a repeated landscape, a gap beneath small directories, a crowded longhouse title and bridge pixels on Hospitality. Retained one ledger heading, sized the directory to its entries and gave direct plans extra title space. The full-size atlas has transparent space between x=278 and x=304. Bell and bridge now use separate square crops scaled to the imported width.

ValleyBuild.ProofMac on e3e061f4 includes the #569 sync and the adjusted study crops. The 390×844 planning and builder-book runs passed and [Hospitality](../../../captures/PlanningBooks/TavernRequirement.png) now has a clean selected edge. Checked the 512 WebGL preview setting and full-resolution key statically. Physical touch, browser streaming, live rotation and directory paging beyond eight buildings remain untested.

## 3. World selections
- [x] 3.1 Illustrate resource choices and preserve exact targeting and exit actions.
- [x] 3.2 Frame the neighbour choice and resident and building inspectors.
- [x] 3.3 Check packaged phone portrait, landscape and desktop selections, dismissal and joystick placement.

ValleyBuild.ProofMac on 29c1a537 passed targets, boulders, friends, building-taps, worker-card and workplaces at 390×844, 844×390 and 1280×720. The mill, inn and trading post were tapped from four bearings. Cancel left the tree intact, Walk here issued a walk, Fish retained the selected bank, and Back from Details kept the same resident. Inspected the phone stick at the lower left and the landscape controls against opposite lower edges. Desktop uses a bottom panel without a stick.

The first portrait pass exposed a tool badge on the edge of the curve. Inset the badge, retained the desktop F hint and framed the disabled action. ProofMac on c30273ec passed portrait targets, boulders and friends again. [Player views](../../../art-direction.md) include a blocked bank after founding. Synced #573 after packaging. The tested game changes are unchanged. Physical touch, live rotation and WebGL remain untested.
