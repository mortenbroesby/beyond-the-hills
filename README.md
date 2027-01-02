# Beyond the Hills

[Player roadmap](Assets/Resources/Roadmap.txt) · [Village economy](openspec/village-economy-roadmap.md) · [Resident roadmap](openspec/resident-roadmap.md) · [Exploration roadmap](openspec/adventure-roadmap.md) · [3D migration and progress](openspec/roadmap.md) · [Required OpenSpec workflow](AGENTS.md#mandatory-openspec-workflow)

[Play Beyond the Hills](https://beyond-the-hills.vercel.app/) in a browser. The web player supports portrait and landscape layouts. For an iPhone launch without Safari toolbars, open the link in Safari, tap **Share → Add to Home Screen**, turn on **Open as Web App**, then tap **Add**. Launch from the sleeping troll icon. [Apple’s instructions](https://support.apple.com/guide/iphone/open-as-web-app-iphea86e5236/27/ios/27) cover the different Safari layouts. The web app still needs an internet connection. Start in the Home Screen app if you plan to keep a save there.

Spend a day fishing as Runa or plan a Nordic village. Zoom out as you walk to see how the village uses your deliveries.

From the main menu or during play, choose **Settings → About & roadmap** to open [the player guide](Assets/Resources/Roadmap.txt). Scroll from the overview into the chapters, or open Contents to jump straight to a topic. [See the phone layout](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitRoadmap.png).

The game reads that file directly. Use `#` for a status, `##` for a chapter and `###` for a subheading. Each other nonempty line is a paragraph. When a feature lands, describe the playable version and move it out of the future chapters. Check both orientations. Changes ship with the next build.

![A working settlement in the Unity player](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Village.jpg?raw=true)

### Build a sawmill

Leave **three clear tiles** between the edges of the village hall and sawmill plots. Roads can use this space. Place a 5×3 sawmill on the first strip of clear land beside either riverbank. Look for **Waterwheel** in the preview before you commit. Leave the bridge clear. Bends without wheel clearance use a treadle. Turn the view to see the paddles reach the water. The wheel turns between orders, and the blade starts when [a worker pushes and pulls the feed lever](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/Sawyer.png) to cut a log.

[Compare the same delivery and build at the previous 1× speed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/BeforeAfter.mp4) (original left, revised right). The builder braces a board and [strikes the peg](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/Hammer.png). A fisher [supports the fresh trout](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/Trout.png) on the way to the hall.

At 1× speed the [waterwheel](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WaterPower.png) takes 10.5 seconds to cut a log and the foot treadle takes 14 before worker bonuses. Both use the same recipe. A nearby treadle can deliver the first plank sooner. [Rotate the door](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortHaul.png) and compare the distance to the hall or a stocked log rack. The hall takes precedence when public logs are available for work. Racks respect hauling priority and reservations. **No logs ready** means the mill would need to wait for supply.

A woodcutter shows the distance from its door to the mature tree it would target for cutting. The shed chooses by distance from the plot centre, skipping claimed trees and the far bank before a bridge. Only the forester’s lodge sends a worker to plant. Distances count horizontal and vertical grid steps. Actual walks can cross diagonally or detour around obstacles. Selecting a plot reserves nothing.

Farther inland the preview says **Foot treadle**. This workshop uses a lever to drive the saw. Both designs accept the same deliveries and make the same number of planks. Neither needs fuel. [Compare the two drives](#captures).

Zoom out to see the [woodland and riverbanks](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Habitats.png).

## First valley

Twist two fingers on the map or hold **Q** or **E** to rotate freely. Release to keep that angle. Outside, pan with one finger and spread or pinch with two to zoom. In the gesture trial the first clear movement chooses zoom or rotation. Lift a finger before switching. Inside a building, turning leaves the outdoor view unchanged. The brass cog still offers **Rotate left** and **Rotate right** for quarter turns. Each turn keeps the same centre, zoom and tilt. Walking stays relative to the screen. See the [front](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn0.png), [side](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn1.png), [rear](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn2.png) and [opposite side](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageTurn3.png). The hall, firs, residents and [bridge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgeTurn1.png) are solid. The workshops use solid models throughout construction.

Open **Play** and choose a landscape. **River Meadow** has open fields beside the river. **Grassy Highlands** adds a ridge, hillside homes and land shaping. The next screen shows your map name. Choose Easy or Normal, then **Start as Runa** to explore alone or **Start with a village** to build or explore from an existing settlement. **Back** lets you compare the maps again. **Continue** goes straight to your save. Starting a new valley replaces the old save.

[Watch a fresh River Meadow village grow for an hour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LivingVillage/Hour.mp4) or [review the six-start benchmark](captures/LivingVillage/README.md).

### Find a home in River Meadow

Choose **Start as Runa** to watch **The Village We Drew**. As children, Runa and Signe drew the village they wanted to build. Eleven winters after Runa left, Signe sends the drawing back to her. After six painted scenes, you take control on the riverbank beside Runa’s moored skiff. Tap, click, move the mouse or press a key to reveal **Skip** in the upper right for four seconds. Choose **Skip** or press Escape to return to Runa immediately. Reduced motion, village starts and saved journeys bypass the camera sequence. Runa steps into play on the western bank beside her skiff. Open **Journal → Unread → Signe** whenever you want to read her note. Reading makes no promise. Talk to her at the trading post to agree to help.

From Signe’s letter or **Overview → Missions** (**Actions → Missions** on desktop), follow supper, shelter, the mill and the inn in any order. Progress reflects the current valley. **Go fishing** starts a real trip. Use **Reel** on the cast to play for your catch.

**Lantern Night** begins with Edda’s invitation. Accept, walk to the inn and wait until 18:00. Ask **How does Lantern Night work?** and choose to go to the courtyard, call Signe and Nils and match each verse to a lantern. A mistake gives you a hint. Leaving early lets you start again that evening. The lights stay on until closing. You can also join the table directly.

Look for [washing and firewood beside occupied cottages](captures/MeadowPlaces/Selected/README.md). Washing comes in at night and during rain or snow. Follow the worn path to the river. Keep two clear tiles between a building and the bridge.

Both landscapes have two lakes west of the clearing. Follow the map compass southwest for a broad forest lake with sheltered bays or northwest for a long, narrow mountain lake. Explore the shores to reveal them on the map. Runa can fish from dry ground.

On Grassy Highlands, look northwest of the starting clearing for the grassy ridge. Runa runs uphill at her usual speed with the stick, keyboard or a destination. Workers still take longer to haul uphill.

In Village mode on the highlands, choose **Land** to shape explored highland ground. **Level** matches a 3×3 patch to its centre. Keep buildings, gates, crops, roads, equipment and riverbanks clear. Rotate a family cottage so its door faces downhill to tuck the rear wall into a bank. Save and continue to keep your changes.

[Village at 09:00](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Founding/VillageStart.png) · [Hall preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Founding/PlaceHall.png)

**Start with a village** gives you a finished hall, two occupied cottages, a village square, a separate bonfire and six neighbours plus Runa. The hall holds twelve loaves. Builders can finish a third cottage from its timber frame. Its plank is already on site. Look for a broken cart beside the notice board. The bonfire west of the square burns from 17:00 until 23:00. Look beside the square for ripe turnips and growing carrots and potatoes. Choose **I’ll build** to plan construction from Village view or **Explore as Runa** to start walking while Marta plans homes and workshops. Tap Runa’s portrait to explore or the house to return to the village. Switching views keeps the same planner. The clock waits for you. Watch the [village grow](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageHelp/Growth.png) or open **More → Mayor** to pause planning or take charge. Four planks remain. Try **Build** and choose a woodcutter or cottage. On the first day you can move the suggested site, cancel or confirm with **Build here**.

Choose **More → Mayor → Restorations** to see Marta’s suggestion under either planner. Each old site supplies one board. Spend two planks and one stone to restore the riverside sawmill, one stone to reclaim a grain field or one stone to repair a crossing. Easy keeps its first bridge. You can do all three, leave them for later or let the mayor build normally. The mill needs logs, so order a woodcutter if you plan the village yourself.

**More → Mayor → Requests** opens Nils’s seed store problem on days 4–5 and Signe’s injured traveller on days 9–10. Either can pass unanswered. Once ten villagers have a square and a pair can take a break, choose **Mayor → Gathering** to watch the dance or walk there. You can choose your direction after the party. Trade, farming and craft grant supplies immediately and every third day. Exploration extends Runa’s sight by three tiles.

**Start as Runa** lets you explore indefinitely or choose your own hall location right away. Runa starts walking. Double-tap Runa on the outdoor stick to switch between walking and running. Her picture shows the selected pace. The first hint disappears when you touch the stick. Tap once to see it again briefly. Drag lightly to slow down and release to stop. With WASD or the arrows, hold **Shift** to switch temporarily or press **Caps Lock** to toggle. Tapping empty ground leaves Runa in place. There is no camp at the starting point. Look west of the river for a broad, level meadow.

Runa starts alone with an axe, a flint pick, one log and three grain. The sky clock, Map, Journal and Settings stay in place when you found a village. Tap the book for **Today** and letters or **Pack** for equipment. On a phone, the [three shortcuts](captures/MeadowControls/MeadowArrival.png) stay in place when you select a resource.

| While guiding Runa outdoors | Before founding | After founding |
| --- | --- | --- |
| [Pack](captures/MeadowControls/Pack.png) | Equipment and smith | Equipment, crafting and storage |
| Build | [Camp and hall preview](captures/FieldNavigation/CampChoices.png) | Village projects and placement |
| Third shortcut | [Overview](captures/FieldFinish/Overview.png) for People, My day, Gather and Missions | [Ledger](captures/FieldFinish/Ledger.png) for People, Reports, Research, Tools and Supplies |

Select a [bank](captures/MeadowControls/ReadyBank.png) or a [fir](captures/MeadowControls/ReadyFir.png) to see the action above the shortcuts. Walking alone never starts work. The sickle selects ongoing work after founding. On desktop use **Actions** to open Build, People and Overview. In the instructions below, **Actions** means **Overview** before founding and **Ledger** afterwards on a phone. Open **Build** directly on the phone for camp and construction. Rooms and mines keep their own controls.

After founding, the clock adds speed and the daily report. Use **Journal → River lamp → Runa’s day** for care before or after founding.

- Tap a [veined boulder](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Flint/Inspect.png) and choose **Break boulder**. Runa uses her flint pick automatically. Three [pick swings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Flint/Swing.mp4) put two stone in her pack. Steer away to stop without breaking the rock. When travelling alone, **Actions → Gather → Break boulder** sends her to a nearby known rock. Look farther afield when the local supply runs out.
- In a village, guide Runa to a boulder. Take the stone to the hall, open **Pack**, select the stone and choose **Give stack**. The flint pick stays with Runa outside the pack. Underground mining still requires a crafted pickaxe.
- Stop beside a single marked fir. Press **Cut fir** once, or use **F** on the keyboard. Check where the result will go before committing. Steer away or press **Stop** to interrupt chopping.
- In a crowd, tap a specific tree or open **Choose** and select a numbered target. Confirm the named action, use **Walk here** to move without working, or cancel. To fish, tap a bank or tap water to preview a nearby dry bank. Choose **Fish** or press **F** to cast. Tap your camp to return or use it.
- While Runa travels or carries a catch home, look at the top of the Pack toolbar for her current task. The message clears when the task ends.
- **Actions → Build → Campfire → Light fire** spends a log on a temporary stop. **Actions → Gather → Fish** takes Runa to a known bank. Choose **Walk to camp → Cook** to grill the catch or make porridge. Each recipe shows the ingredients left and the servings ready to eat. Eat a portion or bring grilled fish to **Signe** at the trading post. **Sleep** takes you to the next waking morning. **Pack up** leaves no claim. Use **Actions → Gather → Cut fir** to walk to a mature fir and replace your log.
- Beside a fire, choose **Actions → Build → Pitch a tent** to spend another log and keep your food. You can also start with **Shelter**. Use **My chest** at the tent. Packing returns the shelter log and leaves your belongings available at the next tent.
- **Actions → Build → Shelter** uses a log to make a portable home. Cancel during construction to keep the log. You can cook, rest and move the shelter. Neither a camp nor a letter is required to settle.

- Use four logs to turn a tent into Runa’s blue cabin. Furnish it, plane boards and add a garden and hens. **Pack → Smith** compares each item with its upgrade. Check the price and return day before paying. An axe stays with the smith overnight.
- In the journal, choose **River lamp → Explore rumours** for twelve destinations, **Fish log** for your best catches, or **Cart in town** to visit Yrsa. She trades for personal logs on days 3, 6, 9 and so on from 07:00 until 19:00. Look beside the square or, without a square, the trading post.
- Try **Long cast** on a manual trip. Watch the species preview as the float crosses the band. Hold the river, the lift button or F to raise the net, then release to let it sink. Keep the fish inside until the catch meter fills. For silver trout, bring the fly from Silver Falls at dawn, in the evening or in rain.
- **Build → Found village** (**Actions → Found village** on desktop) previews the hall. Tap clear ground to move it. **Rotate** turns the entrance. Choose **Confirm site → Call the cart**. This packs any camp and returns a shelter log. When the cart unloads, choose **I’ll build** or **Appoint mayor**. You keep playing as Runa either way. The settlers start construction automatically. Both openings leave four planks, three stone and two loaves. Reserve one plank for a woodcutter and three planks and one stone for a sawmill.
- Tap or swipe the **Village** tab under the upper right navigation to manage the village. Choose **Runa** to return. On desktop, press **V** to switch in either direction without changing zoom. **More → Mayor** lets you change who plans. Raw fish and grain now feed the village. Prepared portions stay with Runa. Open **Actions → Tools → Village life → My supper** to [eat or grill a shared fish](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Community/VillageSupper.jpg) at the completed hall gate. **Journal → Signe** lets you finish her favour.

At the [village door](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Switch/Runa.png), choose **Enter** for the hall or **Meet** for a neighbour. Choose **Say hello** to speak. **Pack** shows all slots. Only occupied quick slots appear on the map and their number keys stay the same.

After founding, open **Ledger** (**Actions** on desktop) and choose [Tools](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/Tools.png) for a single task. Choose [Land and trees](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/Land.png) for planting firs, felling and decoration, [Village life](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/Life.png) for meals and visits, or **View and help** for the camera and tutorials. The sickle selects ongoing work. In Village, [Explore and trade](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/Explore.png) sits under More. The journal stays on Runa’s map.

On the solo trail, use **Actions → Find Runa** to centre the camera. Tap the sky dial to pause, resume or choose **Show time**. The choice is remembered on this device. The season and daylight phase are visible by default. **Settings** saves your progress.

### Meet your neighbours

After raising the hall, tap a villager and choose [**View** beside their portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Interaction/390x844Picked.png). **Cancel** returns to the map. You can also open **Journal → Unread → Village hall · Meet your neighbours → Neighbour book**. Use **Archive** after reading it.

**A neighbour’s wish.** Before saying hello, read the wish on the paper beneath the portrait. [Marta wants company on a woodland walk](captures/Wishes/Wish.png). With a reachable woodcutter or forester’s lodge, try **Suggest a walk** when both neighbours are free. Check the destination first. A familiar host or a child at home can draw the pair elsewhere. They need time for their first shared conversation of the day at the right gate. Cancelling on the way earns nothing.

[The check mark records the first day](captures/Wishes/Fulfilled.png). Every third conversation can bring up a wish or [a memory of who was there](captures/Wishes/Recalled.png). A building lesson takes precedence when both stories are due. Liv needs to bake bread, Erik to saw boards and Nils to mill flour themselves. Carrying someone else’s work home does not count. Oskar wants to work on a home as it is finished. Freja wants a break with a housemate at their own door. Signe and Ida seek company at the farm and forager’s hut respectively. Other neighbours seek company at a favourite workplace.

- [Marta](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Neighbours/Marta.png) likes woodland paths at 10:00. [Erik](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Neighbours/Erik.png) prefers woodworking at 15:00. Each of the 64 possible neighbours has a favourite subject and a preferred hour. Work comes first. Neighbours who like the same hour take turns when free.
- Listen for the [next part of a story](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Neighbours/Friends.png) in the village or at the Lantern. Once there are more than two adults, the evening seat rotates among available neighbours. An invitation still lets you choose a guest.
- **Lives with** names someone who shares the home, showing a child first. Equally familiar companions favour a housemate. Two adults sharing a home with a child prefer to visit their own doorstep when they can make it back for supper.
- **Walk over** brings Runa to a resting neighbour. Choose **Say hello** nearby. They remember one conversation with Runa per day. **Follow** moves the camera and leaves Runa where she is.
- **Suggest a walk** previews the companion and destination above the button. Pressing it sends two free adults out together, so both take time away from work. Try a nearby cottage. During daylight, a larger village can send a pair automatically while keeping at least two other adults available.
- Watch them [walk together](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Friends/Walk.jpg) and [meet at the door](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Friends/Cottage.jpg). They also chat after supper when waiting at the hall. Shared breaks count once per pair each day. Two shared days make [friends](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Friends/Friends.jpg), four make close friends. Given a choice, neighbours seek out familiar company and visit each other’s cottages.

### Finding your way

In River Meadow, press **Map** between the role button and the journal. Match the numbered markers to the parchment key below the chart. The separate door marks the gem mine. As Runa, choose a walk to the Lantern Inn, trading post or your camp or hall. In Village, the same choices move the camera. Closing the chart leaves everyone where they were. After founding, **Adventure map** opens the expedition chart.

### An evening at the Lantern Inn

Follow the lantern path at the western forest edge. Both roles can find the clearing on **Map**. For a visit from the starting hall, invite a free neighbour at opening time so they have time to walk home before closing.

Choose **Walk to inn** on the map or in Edda’s invitation. Runa walks to the gate and stops outside. Steering takes over the trip. Tap the inn or choose **Lantern Inn** to enter. The sky clock stays in the corner. Choose **Explore** to see labelled places. Tap the stairs to ask about a free bed or the hearth for supper and work. The red door leaves the room. **Back** returns from an activity or closes the visit.

Ask to join the table when invited. Tap Edda for conversation or choose to tell a story. Ask who’s here for company, news and rumours. Pick the stones on the felt or ask to play Last Stone.

At the door, ask to talk for a while and listen for tapping under the stairs. Choose a gift from the inn and ask about it on a later day. Return again after Edda has searched the loft. Sleeping is optional. The gift costs no coins or pack supplies.

Look for the illustrated faces in [Signe’s letter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/LetterForNils.png) and [Marta’s greeting](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Marta.png). [Edit Runa’s model, clothes and colours](Tools/Runa/README.md).

[Daylight](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FjordInn/LanternDay.png) · [Evening visitors](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FjordInn/LanternNight.png) · [Archived mail](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Journal/390x844Archive.png) · [Seated view](Assets/Resources/InnTable.jpg) · [Portrait view](Assets/Resources/InnPortrait.jpg)

An existing village starts without letters. Open **Today** to inspect the cottage or, as Runa, find the inn. Visit the inn or wait until 18:00 for Edda’s invitation. Neighbours write at supper and Signe writes on day two. If you help her earlier, the journal records your promise without a second invitation. Only the solo journey gets the cart offer.

Watching the arrival, skipping it and using reduced motion all leave Signe’s invitation unread in the journal. You can walk or fish straight away.

Tap the book in either view to see **Today**. Look for an available project or supper idea and open a letter directly. The gold badge counts unread letters. Scroll the parchment by dragging or using the mouse wheel. **Unread** lists them without opening them. Choose a letter to read it, then find it again in **Archive**. Use **Close journal** to return directly to the map. Edda replaces her invitation each day. Signe asks for supper, Nils writes after the repair and Marta writes when you build a shelter. Reading never accepts a request.

The five tabs stay in place as you scroll. The envelope opens **Letters**. The lantern opens **River lamp** for requests, Runa’s day and rumours. In Village, choose **Play as Runa** there to take part. The trout opens **Fish log**. The stones show game results and the invitation to **Last Stone**. The wagon shows **Market days** and Yrsa’s current offers when she visits.

- **Edda → Accept tonight** saves a place for the evening. After founding, the **Lantern Inn** action is under **Tools**.
- The table opens at 18:00 and closes at 22:00. If you wait for opening or sleep upstairs, time passes for the whole valley. The bed is free even before you choose a home. A fresh invitation comes each day. There’s no penalty for missing one.
- At the table, tap one to three stones or choose a count. Tap a selected stone to put it back. **Clear** cancels the selection. **Take** commits the move and Edda replies. Whoever takes the last one wins. You can leave and resume that evening. Edda remembers wins across visits.
- Tell a story once each evening. Runa can talk about the road, Signe’s guest, the repaired wheel or the completed hall as she reaches those milestones. The inn remains independent even if you build next door.

### Runa’s day

[Phone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreeTravel/Trail.png) · [Landscape](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreeTravel/Wide.png) · [Journal](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreeTravel/Journal.png) · [Runa’s day](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreeTravel/Care.png)

For this trial Runa can explore, fish, cut timber, build and mine without managing energy. Staying awake is safe on both difficulties. Sleep still advances the clock. In Village mode she leaves personal meals, snacks and the village fish supply alone. Villagers still need supper.

Open **Journal → River lamp → Runa’s day** to check health and coins, eat voluntarily or visit the Lantern Inn. Treat injuries by a fire, shelter, hall or the inn.

### Work and company at the Lantern

[Erik’s first visit](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternDay/Boat.jpg) · [A second evening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternDay/Return.jpg) · [Edda’s choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternDay/Advice.jpg) · [The river lamp](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LanternDay/Beacon.jpg)

- Open **Journal → River lamp → Runa’s day → Lantern Inn → Explore → Hearth** at the inn. Stay for a kitchen shift once a day. Walking away or changing roles cancels unfinished work. The initial wage is three personal coins. Village funds stay separate. Edda serves two bowls a day, initially for two coins each or a grilled fish.
- After raising the hall, join the evening table and ask who’s here. Invite a free neighbour early enough for the walk back, then wait or follow along. Talk again another evening to hear how their plans turned out. A larger village can spare a guest even without Runa. The first pair can send one when she joins them at the inn. Anyone with a job to finish stays at work.
- Choose **Edda** and ask about the river. Talk on two evenings or give her a grilled fish after learning her favourite food. As a friend, advise her to lower the price of stew to one coin or raise kitchen pay to four. The choice lasts.
- Ask who’s here, then ask about rumours to hear a merchant’s request. After accepting, use **Journal → River lamp** to reach Signe, hang the lamp and return to collect five coins. You can leave the task for another evening.

### Sindre’s lesson

In River Meadow, open **Pack → Smith → Talk to Sindre** by the campfire. [Ask about his first winter](captures/SmithLesson/Introduction.jpg), then [visit again on a later day](captures/SmithLesson/Return.jpg) to learn how he banks the coals. Talking is free. If an order is ready, **Collect** opens the same counter.

At the finished hall, reopen the conversation and [teach the named resident](captures/SmithLesson/Lesson.jpg) waiting at the gate. If everyone is working, come back when someone is free. [Your apprentice](captures/SmithLesson/Learner.jpg) gets first choice among equally suited workers at the blacksmith. Research Metalworking and order iron in Village view. [The forge shows who learnt from Sindre](captures/SmithLesson/Forge.jpg). Their smelt takes 108 base ticks instead of 120. It still costs two ore and one charcoal for one iron.

### The miller’s return

[The letter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/LetterForNils.jpg) · [The broken mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/BrokenMill.jpg) · [The lost hub](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/Hub.jpg) · [The repaired wheel](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/RunningMill.jpg) · [Collecting flour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/MilledGrain.jpg)

Tap a building on the map to inspect it. In River Meadow, [Nils’s turf cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/Cottage.png) stands farther north along the west bank. Tap its [roof or millstone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/InspectMill.png) before repair, or the wheel afterwards. Choosing **Walk to the mill** starts the trip. Tapping the [trading post](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillStory/WidePost.png) as a solo traveller lets you visit Signe. The cabin and ruins can be inspected before founding. Their exploration actions are available in resident play after founding.

As Runa, share grilled fish with Signe at the trading post. Read her letter and decide whether to take it. Reopen **Journal → River lamp → Mill story** on the trail or in the village. You can leave the story at any point to build your own home.

1. Deliver the letter to Nils. Follow the bank south and lift the wheel hub from the bank. Walking there leaves it untouched.
2. Cut a fir or visit a stocked woodcutter to take one log. Fit the wheel at the mill. Keep a second log if you want to pitch camp afterwards.
3. Pick up Nils’s first sack of flour and visit Signe to tell her the news. Either can wait.
4. With a completed hall, agree to mill grain at Nils’s door. At the hall, store your flour and pack one grain. Bring it to the mill and choose **Grind 1 grain**. After 28 seconds at 1× the sack is ready. It stays there until you have room for it. Bring it to the hall for your bakers.

**Mill rounds.** After the gift and agreement, open **Journal → River lamp → Mill story** and choose [Plan mill rounds in journal](captures/MillRounds/Offer.jpg). Open the journal for the next stop. Urgent village requests come first. The mill story remains available through River lamp.

At the hall, you can [store one flour and pack one grain](captures/MillRounds/Exchange.jpg) together when your pack has room, no grain is already packed and no batch is waiting. You can also use the separate buttons. If [grain runs out](captures/MillRounds/LastLoad.jpg), bring the flour home anyway. Walk to Nils and order each batch yourself. [Collect the waiting sack](captures/MillRounds/ReadyAgain.jpg) when you have space. **Stop mill rounds** leaves your pack, the agreement and paid orders intact.

Watch the bench by Nils’s door. His [thank-you sack](captures/WorkShifts/MillerThanks.jpg) sits on the left. The waterwheel keeps turning between orders. For your own batch, look for [grain on the turning stone](captures/WorkShifts/MillerGrinding.jpg) and listen for grinding nearby. A [striped sack on the right](captures/WorkShifts/MillerReady.jpg) means you can collect your flour. With a [full pack](captures/WorkShifts/MillerFull.jpg), you can leave it there and come back.

### Reading the sky clock

On the trail and in the open meadow, look for the painted fjord at the top left. The ivory marker moves from left to right as the day passes. Tap the clock to see the time controls. The compact round dial in rooms and the classic HUD reads clockwise from 03:00 at the lower left through noon at the top. The sun and moon follow local daylight, from 03:00–22:00 in midsummer to 08:00–17:00 in midwinter. Pause freezes the sky. Supper stays at 20:00 and rest at 22:00. The calendar turns at 03:00. Runa wakes at 07:00 or sunrise, whichever is later.

### Lighting

All four effects start enabled. Under **Settings → Lighting**, choose **Original** to disable them or adjust individual groups. Your choices persist. The simulation pauses while you compare. **Reduce motion** keeps the seasonal palette and still shadows.

| Switch | Where to look |
| --- | --- |
| Ambient shadows | Cottage foundations, tree roots, boards and eaves |
| Sun and clouds | Watch the workshop shadow cross the grass from morning to evening |
| Lamplight and bloom | At night in Electric city, compare the street and cottages before and after **Test blackout**. Watch for northern lights on clear winter nights. |
| Surfaces and focus | Inspect reflections, foliage and highlights up close, then zoom out to soften the edges of the view |

For a lighter effect, try **Ambient shadows** and **Sun and clouds** together. [Trial checks and performance](openspec/changes/trial-nordic-light/tasks.md)

### Seasons and winter stores

After founding, tap the clock in either view for pause, speed and **Daily report → Seasons**. The [outlook](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seasons/WinterOutlook.png) shows the next season, today's and tomorrow's weather, daylight hours and how many full village suppers you have left. It counts shared food and the packed first supper, up to 14+. It assumes no new deliveries, harvests or spending.

By default a season lasts 14 village days, about 196 minutes at 1×. Winter begins on day 43 and spring returns on day 57. When starting in Village, [**7 · Short**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/FirstYear.jpg) gives you seven days per season for the first year only.

Winter crops start at 75% of normal speed on Easy and 50% on Normal and Hard. In River Meadow the [Snowstead lesson](#snowstead) adds ten percentage points. They survive the cold. Bring in fish or bake bread before the first snow. Reduced motion hides falling rain and snow.

In autumn and winter, **Village overview** shows [what is short](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WinterWarning.png) over the next three suppers or until spring, whichever comes first. If the very next meal is short, Food options takes priority. Otherwise tap **Readiness** to see how far your food and firewood will go. In-transit goods count when delivered.

**Developer scenario.** Try winter opens a temporary Normal meadow on the last autumn morning with heating on. The village has four suppers in store but lacks four logs for [the first two fires](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FirstFires.png). Open **Readiness → Winter fires → Assign 1 shared hauler**. Tap × three times to resume, then check Overview again after delivery. Use **Settings → Exit trial** to compare without a hauler. Your regular valley stays separate.

Open **Seasons → Readiness**. In spring and summer, **Next 3 suppers** gives you a near-term target. Eight villagers with just the packed first supper need eight more loaves for the next two meals. Tap **Until spring** to see the full forecast. Autumn and winter open on the full forecast. Switch to **Next 3 suppers** while more than three remain. On the [last autumn morning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/AutumnMeals.png) the next three meals include two winter fires. After supper they include three. The heat bar counts winter nights with heating on. The forecast assumes the current population and furnishings stay the same. A loaf can feed two people at one supper. The gap shows the extra loaves and logs you would need if nothing else arrived. The farm estimate assumes each planted bed is tended and harvested once. It adds nothing to stored food.

After the last winter supper, **Readiness** shows how many people ate and how many logs burned. A village can [keep every fire lit](captures/TwoWinters/Hungry.jpg) and still miss a meal. Selling fuel to buy bread can [feed everyone but leave homes cold](captures/TwoWinters/Cold.jpg).

In Village, open the bread report, review winter fires or plan a cottage. As Runa, bring bread or logs in your pack. Use **Walk to the hall**, then reopen Readiness at the entrance. Tap **Give 1 loaf** or **Give 1 log** to donate one item and see the bars change. Walking alone keeps your pack intact.

With a completed hall, open [**Seasons → Winter fires → Start heating**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/HeatingOff.png) in Village. From autumn, haulers bring logs from woodcutters for up to three nights before sawmills and kilns take their share. No hauling post is needed. If deliveries stop, check **Winter fires**. When the crew is empty and a reachable woodcutter has spare logs that fit in shared stores, [assign one shared hauler](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WinterCrew.png). Close the panel to resume work. The stock count rises on delivery. With three logs in the reserve you can choose **Stop heating** to release them for planks. Personal withdrawals and crafting can still draw on the reserve.

A full reserve can still run out. [Winter fires](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/LaterFires.png) shows how many remaining winter nights your logs would cover at today's demand. Six logs at two per night will keep you warm for three nights. If hauling stopped, choose **Plan 1 shared hauler** while the reserve is full and a reachable woodcutter has spare logs. This staffs the crew immediately. Deliveries wait for space and demand. Only the reserve is protected from workshop use.

If the reserve is short and no reachable rack has a spare log, a woodcutter can take a free hand before routine quarrying. You still need a hauling crew. Logs on their way count toward dispatch, and the hall count changes only on arrival.

With heating on, each occupied cottage starts at half a log per winter supper. [Shelter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallShelter.png) halves its share and furniture halves it again. The village adds the shares and rounds up once. Four sheltered homes use one log instead of two. Empty homes use none.

For shelter, place a home three or four tiles from a completed hall or cottage along either axis, at most one tile off that line. A discovered ridge at least two levels higher exactly three tiles north, south, east or west also works. The preview assumes an occupied home without furniture. Building or removing a neighbour can change the winter forecast.

With **Winter fires** on and [eight or more beds built](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WinterHomes.png), the mayor favours nearby sheltered cottage plots with a gap between buildings. Exposed plots remain available when space is tight. You can still place cottages yourself. Compare the projected fuel cost in the preview and check **Winter fires** after residents move in.

A shortage pauses the happy work bonus and supper bonuses on Normal and Hard until a warm supper, spring or until you stop heating. Easy reports the shortage without a penalty. Runa can read the report. Heating starts off in every new valley.

| Spring | Summer | Autumn | Winter |
| --- | --- | --- | --- |
| ![Spring meadow](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seasons/Spring.png?raw=true) | ![Summer forest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seasons/Summer.png?raw=true) | ![Golden birches](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seasons/Autumn.png?raw=true) | ![Winter snow](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seasons/Winter.png?raw=true) |

### Timber choices

With a completed hall, open **Meals and homes → Seasons → Readiness → Timber**. As Runa use **Sky clock → Daily report** for the same route. Choose a row to compare it against the current village stores. Switching rows spends nothing.

- [Cottage](captures/TimberChoices/Home.jpg), [sawmill](captures/TimberChoices/Mill.jpg) and [bridge](captures/TimberChoices/Crossing.jpg) show the balance after active orders and timber reserves. The first sawmill can use its own reserve. Continue to the map to choose a legal site and confirm. Leave two clear tiles beside a bridge.
- [Winter fires](captures/TimberChoices/Fires.jpg) compares workshop logs with heating on and off. Warm nights assume current occupancy and no new deliveries. Choose **Winter fires** to change the reserve.
- [Merchant](captures/TimberChoices/Bid.jpg) compares selling one log with keeping it. Open **Post prices**, visit the merchant and check the price again before selling. A sale uses shared stock and pays village coins. The [updated comparison](captures/TimberChoices/Sold.jpg) excludes Runa’s pack.

### Free play and tutorials

After raising the hall you can switch between Runa and [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageMorning.png). Tap **Runa** to steer with the stick, WASD or arrow keys. Stretch the stick to run as Runa. Villagers keep walking. Tap the cottage icon to return. Select villagers to inspect their work.

**Settings → Village hints** is [off by default](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Hints/Default.png). Turn it on for one [next step above the Village controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Hints/Dock.png) after founding. Tap it to check [what a visitor needs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Hints/Guide.png). You can open a building category or [review a guest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Hints/Visitor.png) without committing. The guide ends when you welcome your first neighbour. Turning hints off hides it immediately. This choice stays on the device and is separate from tutorials.

For a guided start after founding, open **Actions → Tools → View and help → Tutorials**. The valley keeps running. Use **Back**, **Next** or **Skip step** in any order. **Exit** closes the lesson without changing an order. The current page or dismissal is saved with the valley.

- [Life as Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentWalk.png) covers movement, shore fishing, gathering, the pack and switching to Village.
- [Run the village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageLesson.png) covers the camp or hall, logs, planks, bridges and supper.
- To start again, open **Actions → Tools → View and help → Tutorials** as Runa or **More → View and help → Tutorials** in Village. In Village view you can also tap the clock and choose **Daily report → Tutorials**. Change views to see the other guide. [Phone lessons](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitTutorials.png)

### Difficulty

Winter crops grow at 75% of their usual rate on **Easy** and at 50% on **Normal** (default). Both begin with an axe, one log and three grain. You choose where and when to settle.

Each valley has one [village hall](captures/HallFir/Lane.jpg) at camp. Its 5×6 plot includes the front lane. Leave four tiles behind the marker when rotating the preview. The [17×16 floor](captures/HallFloor/Council.png) matches the outside walls and holds six [storage chests](captures/HallFir/BesideChest.jpg). Runa walks indoors even when the boot is set to run. Her outdoor pace returns when she steps outside. Select it in [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LongHall/Village.png) or [as Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LongHall/Runa.png) to see the same model as in Build.

### Crews and storage

[Tool pickup](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ToolPickup.jpg) · [Three builders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HammerStrike.png) · [Goods](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CrewGoods.png) · [Warehouse](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Warehouse.jpg)

[Village builders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageBuilders.png) · [Wide layout](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageBuildersWide.png) · [Project priorities](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BuildOrder.png)

At a building site, [one ochre rail](captures/WorkShifts/YardProtected.jpg) means the next plank or stone is missing or reserved for another project. [Crossed red rails](captures/WorkShifts/YardClosed.jpg) mean you suspended the site. Select it and choose **Resume**. A [yard without a stand](captures/WorkShifts/YardReady.jpg) may still be waiting for a worker or a delivery. When the carrier arrives, check the entrance again for the next supply.

Watch the stone pile shrink as the foundation goes in. Posts rise from the working edge, walls fill in as the stack of planks goes down and the roof closes in rows. Builders with hammers saw boards during framing and drive pegs in the other stages. Builders without a hammer push a plane along the board. A lone builder can lift a board into place. When helpers arrive, the crew spreads around the site and each builder works separately.

Turn on **Nature sounds** and move close to the trestle. Listen for the [hammer on the peg](captures/WorkShifts/BuildPeg.jpg) and the [rasp of the frame saw](captures/WorkShifts/BuildKerf.jpg). The saw falls quiet while a lone builder [fits a board](captures/WorkShifts/BuildFitting.jpg). With [three builders and two shared hammers](captures/WorkShifts/BuildHand.jpg), listen for the smoother scrape of the plane.

**Teach a builder.** In Village, check **Details** for Build 3/3. Assign that neighbour and a beginner to the same project and request two builders. Both must be working on site when it finishes. The beginner gains two points instead of one, up to 3/3. Multiple teachers give the same bonus. Travelling crew members earn no practice.

Afterwards, clear their appointments so they have time for a walk. In a founded River Meadow village, listen for the first teacher’s name on the learner’s third conversation with Runa, then every fourth conversation after that. When meeting counts and shared housing are tied, **Suggest a walk** favours a free teacher. They still need to spend time together to become friends.

**Green shingles.** Welcome a travelling carpenter and apprentice at the square in River Meadow. Check the carpenter’s **Details**, then assign the two to a shared build with a crew of two. Use a learner below Build 3/3. When they finish together, the learner’s Details will name the carpenter. The first job keeps its original roof.

Let the learner finish a later bakery. [Compare both roofs](captures/Shingles/README.md) and select the new bakery as Runa or the village planner to see the builder and teacher. The green shingles change its appearance. One sack of flour still makes two loaves before any baking bonuses. The bakery remembers both names even if the neighbours leave.

Open **Builders** at camp, at the hall or on an unfinished building. Choose a slot, browse neighbours with the arrows and tap **Assign**. **Automatic** clears the selected name. A busy builder finishes their trip and another neighbour can cover. **Limit** cycles from automatic staffing to one, two or three builders across the whole village. Reducing the limit clears names outside it. Existing jobs finish.

Tap **Priority** on a project to cycle through five levels. For example, put a cottage above a warehouse to give it the next free builder and plank. If the cottage needs stone or has no path, work can continue elsewhere. Equal priorities follow placement order.

Tap the camp on the map and choose **Build hall**, then tap **Crew 1/3** to request two builders. Tap again for three, or once more to return to one. For other projects, inspect an unfinished site. The limit includes the builder bringing the last load. Helpers join after the materials arrive. Each additional builder leaves another job waiting if everyone is busy.

Two shared hammers travel with builders and come back when they return. A personal hammer leaves both loans free. At 1× before bonuses, a lone builder needs 252 seconds by hand to put up a turf cottage, 84 with a loan, 56 with a personal hammer or 42 with an iron hammer. Two builders with borrowed hammers can halve the time spent building together. Travel, pickup and delivery take extra time.

With one borrowed hammer, a hall founded from the cart takes 63 seconds, a sawmill takes 84 and a family cottage takes 105. Other village buildings take 42 seconds per plank. A warehouse needs four planks and two stone, then 168 seconds of work once the last load arrives.

Open **Overview** for the Village Ledger. The supper card shows how many diners are covered. Tap the card or **View food supply** to check reserves. **Homes** opens the family report, **Work** opens the Register and **Power** shows the networks. **Construction** shows an unfinished site, its materials and an incoming delivery when available. Choose **View site** to locate it or **Projects** to see all orders.

Open **People** for the Village Register. Drag the brown scrollbar, swipe the list or use the mouse wheel. Tap **Everyone** to cycle through active and free workers. Open a portrait for details, then use **Find** to follow that person on the map. The back arrow returns to the same part of the list.

At 20:00, watch a [child at the cottage door](captures/BreadJourney/SupperChild.jpg) put away the pinwheel for supper. Neighbours with free hands [lift their bowls](captures/BreadJourney/SupperLift.jpg). A [busy porter](captures/BreadJourney/SupperPorter.jpg) keeps the serving at the belt and carries on working. When food runs short, look for [empty hands](captures/BreadJourney/SupperEmpty.jpg). Runa eats from her own pack.

Tap **Overview → Food** on the Village toolbar to check the next 20:00 supper. Gold marks one covered diner per segment. The [packed supper](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PackedOverview.png) counts once. After service, compare the last result with [tomorrow’s shortfall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortOverview.png). Two fish or one more loaf can [cover the last two places](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ReadyOverview.png). Fish includes smoked portions. The reserve assumes the same diners and no new deliveries.

If [anyone is short](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RescueShort.png), tap [**Food options**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RescueChoices.png). Check how much time remains at 1×. **Guide Runa → Tools → Fish once** sends her for one catch near a known bank. A [fish on its way home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RescueReturning.png) counts only on delivery. Check the [actual result after supper](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RescueServed.png).

For a lasting supply, use the lower button to inspect the camp or a workplace, or preview a missing building. It checks timber, stone and food inputs before suggesting a plan. You still choose where to place it. You can also reach Food options from a missing site in today’s bread chain.

In **Village overview**, check what changed as well as what is left. [Four suppers remain](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WeekEntry.png), yet yesterday used eight portions and made none. Tap **Yesterday** to inspect that day even when the [week gained twelve](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FoodWeek.png). **Trends** opens today instead. In this [recovery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FoodRecovery.png) the village started empty and gained 24 portions before supper. A carrier can already count towards that gain, but only delivered food counts towards supper.

Food options and winter warnings take priority over the Yesterday shortcut. Use **Trends → Older** for the same figures. Use the arrows to switch to [planks](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PlankWeek.png) or another good. **Older** and **Newer** show what changed on a particular day.

**Made** and **Used** count production and consumption. **Net** also includes trade, personal transfers and other changes such as salvage. Moving a loaf between a bakery, carrier and store leaves Net unchanged. Each loaf counts as two portions, even when only one person needs it. Packed meals cost no stored food. Today is partial and stays out of the totals until dawn.

Open [**Overview → Food → Goods**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Architecture/Inventory/Stock.png) or press **G**. The map stays clear of resource counters and shortage warnings. Overview shows supper coverage and project needs. Check **Meals and homes** for beds.

**Stock** shows the village total first. Free stock is available for transfer. Road counts cargo, and Held includes workshop stores, staged loads and protected building supplies. **Garden** covers fresh food and seeds, **Metals** shows ores and charcoal, **Parts** lists ingots and workshop products, and **Tools** includes shared hammers and supplies. Runa’s pack and private chests stay separate.

The camp holds four of each listed good. When the hall opens, its six [public chests](#go-inside) provide 144 stack slots. A new chest adds 24. A warehouse starts with another 144. Extra deliveries stay available in outdoor crates. Fish, seeds and iron have separate counters.

### Workshop orders

Look beside the entrance to a woodcutter, sawmill, quarry, farm, windmill, bakery, kiln or blacksmith. [Crossed red rails](captures/WorkShifts/StandStopped.jpg) mean you suspended work. Select the site and choose **Resume**. [One ochre rail](captures/WorkShifts/StandBlocked.jpg) means work is blocked. Check supplies, storage space, routes or power. The stand goes away when [work resumes](captures/WorkShifts/StandActive.jpg). A site waiting for staff or meeting its stock target keeps the yard clear.

With **Nature sounds** on, move close to the work. Listen for the [axe striking the tree](captures/WorkShifts/Bite.jpg), a rasp as the [saw cuts through a log](captures/WorkShifts/FirstCut.jpg), and stones hitting the [quarry skip](captures/WorkShifts/LoadedSkip.jpg). An automatic feeder makes the same cutting sound as a staffed mill.

Select a finished woodcutter, sawmill, quarry, farm, windmill or bakery and tap **Orders**. Check [why the mill is idle](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/OrdersIdle.png), [who is baking](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/OrdersBaking.png) and how much the site has made since dawn. The stock figure counts public stores across the village. A woodcutter uses its own log rack. A bakery counts finished loaves.

Look under the blue awning to see up to three loaves waiting for collection at that bakery. The baker rolls dough at the front counter while the oven heats. When the pin stops, look inside the oven for the batch. The loaves are ready to collect only when they reach the counter. At the woodcutter, the chopping block stays when the last log leaves the rack.

- **Work first** gives this site first choice of spare labour. It can keep producing past the usual two stacks while space remains. Named workers keep their jobs.
- **Haul first** favours this stop when choosing between waiting food pickups, eligible customers or timber routes. The quarry worker carries stone straight home, so there’s no haul switch there. The hauling post still sets whether hall logs come first.
- Each switch can favour one workplace. Tap again to clear it. A new preference leaves booked trips and active work alone.

Try giving the windmill **Work first** and the bakery [**Haul first**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulFirst.png). Tap **−** at the bakery four times to go from the usual 20 loaves to 16, 8, 4 and 2. At [two stored loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/OrdersMet.png) this bakery stops starting bread batches until someone uses a loaf. Other bakeries keep their own orders. Workers finish batches and deliveries already underway, so stock can exceed the target. **Auto target** restores the ordinary rules, including direct supply to a waiting customer.

### Where did the bread go?

**Developer scenario.** Try bakery A and bakery B. Each temporary valley has eight diners and four loaves. Can you feed everyone twice? Returning to the title restores your regular valley.

When shared stores cover exactly one supper, **Overview → Food** estimates how many more loaves would cover the following meal for the same diners. It counts food already in store. With one supper or less, tap the named bakery delay to inspect today's supply chain. Opening it leaves orders unchanged.

**Where is that load going?** Select a carrier or the [sack on the cart](captures/BreadJourney/Trace3.jpg). As Runa, choose **View** beside the portrait. The route names the pickup and destination. If a bakery closes, watch the [sack return to the hall](captures/BreadJourney/Trace5.jpg). Select a bakery to compare flour at the door with an assigned delivery. On a building site, **To send** excludes loads already on their way.

**What is this villager doing?** In Village, select a neighbour on the map or use **Find** in the Village Register. The card shows the current job and, when known, why it took priority or what the workplace needs. A hauler helping at the bakery keeps the hauler role. **Details** shows tools and training. **Work** or Back returns to the job. **Next** follows another resident without taking control.

**Temporary workshop help.** In villages with more than two adults, automatic haulers check deliveries first. If a hauler is still idle and a workshop is waiting for labour, they can bake, mill grain or saw planks for a shortage. The ingredients must already be there. Named haulers and appointed workers keep their jobs. A new pickup may wait while a helper finishes the batch and returns. Crew settings stay the same.

**Villagers help supply your building orders.** When a project lacks planks, a free villager can saw available logs or cut timber for an empty mill before routine extraction. When it lacks stone, a stone quarry can take precedence over logging. Higher construction priorities come first. Villagers deduct materials already delivered or heading to the site. This works with or without a mayor.

**Villagers plan for at least two suppers.** If tonight is covered and tomorrow is short, an idle villager can bake with available flour or mill grain before taking a routine logging or quarry job. This works while you manage the village or play as Runa. A batch in progress or on its way prevents an extra rush order. Only delivered food counts toward the forecast. Explicit priorities, named jobs and stock targets still apply.

**Winter preparation.** Open **Seasons → Readiness → Next 3 suppers**. When those meals include the first winter night, villagers start working toward three suppers in store. They keep that goal through winter until only two suppers remain before spring. Then ordinary two-meal planning resumes. A woodcutter who can replenish a short heating reserve gets first call ahead of the extra meal. Winter food planning also works with heating off.

Watch the landing and the workshop benches. A [sheaf](captures/Granary/WaitingSheaf.jpg) beside the blue door is ready for pickup. A [blue-striped sack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/WaitingFlour.png) at the mill means the flour is ready. Follow the [carrier](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CarrySack.png) to the bakery. A [lit oven](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BusyOven.png) means a baker is working. [Finished loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreshLoaves.png) still need a [ride home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CarryLoaf.png) before anyone can eat them. The [hall benches](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallLoaves.png) show up to four available loaves. Check the bread counter for the full amount.

Try placing your farm, windmill and bakery close together. The mayor favours two open cells around a new windmill and one around a bakery to keep trips to the hall short. The [farm gate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FarmPickup.png) holds one harvest. A reachable [windmill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillDelivery.png) can take the grain straight from the farm. The [bakery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/OvenDelivery.png) takes flour the same way. Each workshop holds one batch at a time. A customer with **Haul first** gets first choice. Otherwise the shortest eligible walk usually wins.

With an active hauling post, an available carrier can collect at the gate. Without one, a producer can make the delivery. After **Handcarts**, watch for a porter pushing an empty cart up to the bench. One sheaf, flour sack or loaf rides on the cart. Producers still carry goods by hand. **Nature sounds** controls the nearby wheel and loading sounds. If supper is short, an automatic bakery gets spare workers ahead of routine jobs. If it needs flour, an idle villager can work a reachable windmill before routine logging or quarrying. Grain already at a mill gets used first. If the first unfinished project is a windmill or bakery with its plank in place, spare workers also bring its stone before returning to routine work. Your explicit priorities still come first. Watch the building inspector for the carrier, destination and local stock. A closed customer sends a loaded worker home. Surplus and finished loaves go to public storage, where the loaves become available for supper.

Open **Goods → Stock** to see how much each supply has changed since dawn. From day two, **Yesterday** switches the last column to the previous day's net change. Total, Free, Road and Held always reflect current quantities. Unfinished buildings hold their delivered materials until completion. Cancelling returns them without a gain or loss. A porter taking flour to the bakery changes where that flour is, while the village total stays the same. Use **Trading post** on this panel to check prices or choose Visit.

Tap **Overview → Food → Bread report** or **Goods → Bread report**. The [report](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BreadReport.png) shows opening and closing totals, loaves baked and loaves eaten at supper. **Supper** counts loaves spent. **Fed** counts people who ate, including anyone covered by packed food, fish, berries or roots. Choose **Yesterday** to review the last full day. Other changes include trade and transfers to or from personal packs. A loaf still travelling counts towards the total but cannot feed anyone at the hall yet.

When food is short, an idle flour carrier can choose a bakery that gets bread home before supper if the nearest one would miss it entirely. The village compares up to four eligible ovens when a baker is available. Named jobs, targets, hauling posts and explicit priorities keep their normal routing. In a test with two loaves in storage and one sack of flour, giving **Haul first** to the [bakery nearest the mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SupperLate.png) meant the two new loaves arrived after supper. Four of eight villagers ate. The automatic choice and **Haul first** at the [bakery nearer home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SupperRouted.png) both fed the other four in time. Which route works best depends on distance, staff and time left.

In Village control, select a completed workplace and open **Bread chain** or **Supply routes** beside its last recorded activity. Browse the illustrated stages. Close to return to your original building or choose **View site** to inspect the displayed one.
Open **Bread report → Trace bread chain**. Choose Farm, Windmill or Bakery and use the arrows to compare individual workplaces. In [Bakery #4 · 2/2](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SiteChain.png), #4 stays with the building and 2/2 means the second of two bakeries. Look for #4 in **Buildings** and **Orders** even after another site comes down. A [missing ingredient](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FlourWait.png) points upstream to the mill. [No worker](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/LabourWait.png) means the job needs labour. A [delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/IncomingFlour.png) already has someone assigned. **View site** opens that workplace without changing its orders.

In Village, follow today’s last recorded delay. [No flour](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayNoFlour.png) offers **Check windmills**. No grain points to farms. Use the arrows to compare suppliers. At a [paused mill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayPaused.png), choose **Review pause** and decide whether to resume. [No worker](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayNoWorker.png) opens a route to the selected bakery’s [work priority](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayPriority.png) or its assigned baker. Opening the controls leaves the order intact. Check **Overview → Food → Last supper** after 20:00 to see [how many ate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DelayFed.png).

If two bakeries compete for one worker and one sack of flour, open **View site → Orders → Work first** at the bakery you want supplied. After two days have ended, return to that bakery and tap **Compare**. Check [loaves made and neighbours fed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SecondOvenDays.png) together. The same amount of bread can come from a different oven. Check [recorded time](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillDays.png) too. A new workplace may have operated for only part of its first day. A dash means no record.

Bars show time at that workplace at normal speed. Today highlights the latest observation. [Yesterday](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/YesterdayMill.png) highlights the longest activity. The same trip may occupy two workplaces, so avoid adding those durations as worker hours. Stored and carried quantities always describe the village now. The bread summary combines all bakeries. **Milling** opens the study that doubles flour per grain.

### Watch the village work

Order furniture and watch the [carpenter plane a board](captures/WorkShifts/ServiceStroke.jpg). Follow the [bundle](captures/WorkShifts/ServiceBundle.jpg) to the tavern. Compare the [empty tavern](captures/WorkShifts/ServiceTables.jpg) with the [smoking chimney](captures/WorkShifts/ServiceGuests.jpg) when two guests [share bread](captures/WorkShifts/ServiceMeal.jpg). At the school, look for the [lit tower](captures/WorkShifts/ServiceStudying.jpg) and listen for a page turning as study begins. Turn on **Nature sounds** and move close to hear the work.

Close the staffing panel and follow a worker. The forager [bends beside a ripe bush](captures/WorkShifts/Picking.jpg) and [takes the basket](captures/WorkShifts/Basket.jpg) back to the hut. The forester [plants a seed](captures/WorkShifts/Planting.jpg) and later [reaches up for apples](captures/WorkShifts/Orchard.jpg). With **Nature sounds** on, listen near the work for the rustle of a full basket, the pat of soil or the splash when a [fisher lands a trout](captures/WorkShifts/Trout.jpg).

- Follow a [catch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CarryTrout.png) from the bank to the [hall’s side bench](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallCatch.png). It displays up to four fresh fish. Smoked fish are counted separately.
- Watch a [woodcutter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FellingAxe.png) and follow the log to the mill. A [log on the saw](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SawLog.png) means the mill has timber. [Boards out front](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CutBoards.png) are waiting for pickup.
- A quarry worker winds the empty basket down, lifts the load and carries the cut stone home. Look for [delivered stone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SecondStone.png) beside the foundation before building begins.
- The [smith](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SmithStrike.png) puts the load on the hearth to work at the anvil. The [iron](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CarryIron.png) only becomes available when it gets home.

### Find a rich stone seam

Choose **Build → Materials → Quarry**. Compare the [round trip](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/QuarryWalk.png) with the stone per cut. Turn the door towards the bridge or hall to shorten the walk. The estimate covers both walks at 1× around the planned walls and over open bridges. Allow extra time for cutting, turns and passing neighbours. Starting-bank ground at elevation three or higher shares the [highland seam](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HighlandSeam.png). Across the river, every quarry shares the separate far bank seam. Each seam gives one extra stone for its first eight completed cuts across all quarries. The inspector shows the remaining cuts. A gold fitting still adds its own stone.

A cutter brings the two stones home together if there is space. With one free slot, the other waits at the quarry. A gold bonus still needs a separate pickup. Check **Orders** for stone made and public stock for arrivals. Other workers can use stone as soon as it arrives.

Compare the [walking time and stone delivered](openspec/changes/compare-quarry-deliveries/tasks.md) before committing to a long walk.

After the bonus runs out, ordinary cutting continues. Rebuilding keeps the same remaining reserve. Runa’s underground ore is separate.

### Building on slopes

On Grassy Highlands, cottages can fit a gentle slope with a reachable door. Other buildings need level plots. The road estimate includes the climb from the first point to the second for village workers. [River Meadow](Maps/README.md) spans 770 × 770 tiles. The suggested crossing lies east of the hall. The adventure chart keeps the three expedition destinations at local scale. Follow a resident into the [distant hills](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/DistantRidge.png) to uncover land beyond the chart.

- **Up close**, [watch Runa work](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentWork.png). **Hold** pauses the shared garden routine. Steer with the stick or tap a path. When she is idle, tap [the sickle](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWork.png) to pick a routine. Tap it again to close. Use **Plant** for a single seed or **Tend here** for planting and harvest. Planting costs one seed on arrival. [**Tools**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentDrawer.png) holds other jobs.
- Open **Actions → Build** for [construction](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillagePlan.png). Switching views keeps your choice of who builds. Tap **Overview → Food → Goods** for supplies, **Build** to preview a workshop or a site on the map to inspect it. **More → Village life → Buildings** lists sites, including paused work.

Pinch or scroll to change the view. Steer at any distance. Tapping empty ground leaves Runa in place. Tap the cottage icon to manage from the same view. Tap **Runa** to move the camera back to her at your current zoom. Zooming preserves the role, job, load and clock. If you pan away until Runa leaves the screen, **Actions → Find Runa** brings her back into view. While placing a building or choosing a garden square, zoom stays with that tool. Tap the clock and choose **Daily report**.

The [Village toolbar](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Toolbar/Village.png) has four actions. **Build** opens construction, **People** lists residents, **Overview** shows village reports and **More** opens services.

After founding, open **Build** to compare beds and materials in **Homes**. The book rests along the bottom of the map in portrait and on the right in landscape. Use the side tabs to switch categories. Food includes fields, mills, fishing and baking. Materials covers logging, sawing, forestry and stone. Workshops covers metal and furniture. Village contains the square, bonfire, school, tavern and riverside sauna. Transport includes the bridge, hauling post and warehouse. Power includes turbines, poles, batteries, generators and the engineering workshop. **All projects** shows the full list. Scroll with the wheel, swipe the page or drag the gold scrollbar. Tap an unlocked building in its category to preview it or choose **Details** to read the plan first. In All projects, tap a model to expand its plan. In the inhabited start, **See site** follows the current project. **Plan woodcutter** appears when you are planning, timber is nearby and the project is funded. Confirm separately on the map. To collapse the plan, tap its heading or go back. Locked plans show the study price. **Road** and **Research** stay at the foot of the book.

Pick a cottage or sawmill site to see its local variant. The [site preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillCost.png) shows what your plan costs and how much you would have left after existing orders. You can mark the site while waiting for stock. Tap **Rotate** or press **R** to turn the plan a quarter turn. The gold arrow marks the entrance. Aim it toward a path, then confirm with **Build here**. The entrance stays there once construction starts. Drag to move the map. Pinch or scroll to zoom. Open [More](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Drawers/More.png) for village services. **View and help** includes zoom and **Home** returns to the hall. Zoom out to see the [wider valley](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Valley.png). The opposite bank opens for development once a worker finishes a bridge.

On a wooded building site, **Clear & build** reserves the yard with a faint outline. Moving or cancelling the preview leaves the plants alone. A builder clears one plant at a time before anyone delivers planks or stone. Mature timber trees yield logs. Decorative brush gives no timber. Tap the outline to check progress, suspend the job or cancel the build. Crops, berry patches and trees already claimed for cutting stay protected.

If you see [Keep a path to the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BlockedDoor.png), a wall would cut off a doorway. Try [rotating the plan](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OpenPassage.png) before moving it. Liv checks the same routes. A walkable gap is enough, even without a road.

Choose **Turf cottage** for a low grass roof, red walls and a stone chimney. Its 2×3 plot houses two for one plank. The **Family cottage** has a sheltered entrance, dormers and two windows along each side on a 3×4 plot. It houses four for two planks and one stone. Both plans include the front path.

**Timber longhouse** houses six on a 5×3 plot for three planks and one stone. Choose **Manage** at any of the three veranda doors. Workers use the centre gate. **Loft house** houses six on a 3×3 plot for four planks and two stone. Look for the blue-green walls and outside stair. Tap **Floor** under **Manage** to cycle through three levels. Each has two beds and its own chest.

Watch the windows as neighbours move in. The first resident adds painted shutters and a second brings flowers. A carpenter’s delivery adds carved trim and a table outside. Select any completed village home to see who lives there and how many beds are taken. Choose **Meals and homes** to check supper. **Back** returns to the same house.

The preview adds active orders to finished beds, then two or four for the selected home. A paused order contributes nothing until resumed. [Eight beds plus two](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingSite.png) would make room for two newcomers in a village of eight. Another [queued cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingQueue.png) changes that calculation. The village can welcome up to 32 neighbours.

The reserve assumes every available place fills, and always includes everyone already here. It sets aside tonight’s meal if due, then checks two more suppers from current public stock. In the example, eight need four loaves tonight and ten need five each evening after that. Ten loaves leave a gap of four. [Fourteen cover all three meals](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HousingReady.png). The preview never invites a guest or spends food.

Open **Projects** from the preview or **Overview**. In [this cottage plan](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CottagePlan.png), a plank is already on its way to the windmill. The two planks in storage protect the first woodcutter and sawmill. Building the cottage needs one more plank. The missing stone belongs to the windmill. Use the arrows to check each site and **View site** to go there. Close with **×** to keep your current plan and rotation.

Choose **Projects → Supplies**. If the sawmill has [no logs but a rack holds one](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillWithoutLog.png), check Crew. At zero, open **Logs → View site** at the woodcutter and tap **+** beside Crew. Look for a [booked delivery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/MillHaul.png) under Planks before assigning more workers. [Compare](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SawDays.png) shows what the mill produced over the last two completed days. From a placement preview, **Projects** takes you back to the cost instead of opening a workplace.

**Stone** opens the quarry report. Quarry workers bring stone home themselves. The [kiln](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/KilnFuel.png) requires a log at the hall and a batch order. Two charcoal come back with the worker. A smith needs one delivered charcoal and two ore per iron. Production counts completed batches even while the output is travelling.

**Still to send** excludes supplies delivered or on the road. [Paused sites](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PausedProject.png) keep their deliveries and stop competing for new ones. The projection assumes no new production. Workers still follow your priorities, so a shortage can delay a different site.

A soft band of fog marks the edge of explored land. Beyond the fog the valley stays pure black in [daylight](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Discovery/Day.png) and [at night](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Discovery/Night.png). Start with the area within 13 walking steps of the hall. As Runa, choose **Walk** and tap beyond the known edge, or use the stick to scout. A slight push makes you stroll. Push farther to run, change direction mid-step or release to stop. Steering takes over from a tapped route. Pinch to zoom without dismissing anyone. Every traveller uncovers a circle seven steps around each square they reach. The village remembers that ground even after everyone leaves. Panning and zooming reveal nothing. Scout the entire yard before building and the full route before laying a road.

1. Order a woodcutter and sawmill for renewable planks. Add a quarry, farm, windmill and bakery. The last two need four stone in total. Workers choose jobs, move one load at a time and return products to the hall.
   Open **Staff** at a completed [windmill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillerStaff.png) or [bakery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BakerStaff.png). Use the arrows and **Assign** to choose a neighbour, or **Automatic** to leave that job open. The current worker finishes the batch before a replacement starts. A named miller or baker rests at night unless on the night shift.

2. Follow a villager in **People**. Select a building to prioritise or suspend it. Cancel an unfinished site to recover staged goods.
3. Follow a sack of flour from the windmill to the bakery. Check the bread report to see how much of the batch reached the hall and how much went to supper.

**Mark a path.** Watch which gates carriers use most often. In Village, choose **Build → Road → Start at hall gate** and tap a busy workshop to connect its gate. You can also pick open ground at either end. The [preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GateRoad.png) shows the walking time between endpoints. Confirmed roads appear as worn earth tracks. Walking speed and routes stay the same. Tap another destination or use **Flip bend** to avoid a building, planted ground or [existing stretch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoadOverlap.png). Choose **Lay road** to commit. Start on an existing road to branch toward a new gate. A junction can join separate networks. [Already connected by road](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SingleRoad.png) means the proposal would give two points a second road, even if they meet midway. Workers can still deliver across grass.

### Village knowledge

[Pack → Skills](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Toolbox/390x844Tools.png) shows a resident’s own experience with each tool. **Build → Research** or **More → Research** opens the Book of Knowledge. Scroll the illustrated plans with a swipe, wheel or scrollbar. The selected plan, points and scholar controls stay in view. Browsing never spends points.

After founding the hall, open **Build → Village → House of Learning** or **More → Research**. Choose a site for the [school](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/LearningHouse.png). It costs one plank. On Normal and Hard, the woodcutter and sawmill have first claim on your starter planks.

Select the school and open **Book of Knowledge**. Use **+ Scholar** to assign up to three free villagers. The tower lights up when someone arrives. Each working scholar adds one point every ten simulation ticks. At 1×, 80 points take about 140 seconds with one scholar or 47 seconds with three, plus walking. **− Release** frees one villager. Pausing, taking direct control or losing the school preserves points and partial work.

| Plan | Knowledge Points | What changes |
| --- | --- | --- |
| Workshop practice | 40 | Unlocks the fisher hut |
| Improved milling | 80 | Each grain yields two flour at the windmill |
| Batch baking | 80 | Every second batch at each bakery gives an extra loaf |
| Efficient sawing | 80 | Opens the warehouse and gives three planks per log at the sawmill |
| Handcarts | 80 | Build a hauling post and move two logs at once |
| Fish smoking | 80 | Prepare three portions from two fish and one hall log |
| Forestry | 30 | Unlock the forester’s lodge to establish renewable timber |
| Joinery | 80 | Complete a sawmill to unlock the carpenter |
| Timber framing | 40 | Shorten new building work by 20% |
| Hospitality | 80 | Complete a carpenter to unlock the tavern |
| [Metalworking](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MetalStudy.png) | 80 | Build the charcoal kiln and blacksmith |
| [River crafts](#river-crafts) | 80 | After a far bank discovery, choose Stonecutters or Millwrights |

Select an entry to see its benefit, price and missing requirements. **Unlock** deducts points once. Construction, materials and production orders are separate. The windmill, sawmill, bakery and fisher hut also link to their improvements.

With the mayor planning a growing village, the school can earn and spend for forestry, fishing, sawing, milling and hauling. **Take over** reserves learning decisions for you. Assigning or releasing a scholar also takes over. **Let mayor** hands control back. Optional baking, framing and regional trades remain your choice.

**Choose a workshop benefit.** Batch baking costs 80 points. Each bakery starts with two loaves, then three, then two again. Look for **Next batch · +1 loaf** at the bakery. A full hall can leave bread waiting on the rack. Raise the bread target if you want to stock up.

Timber framing costs 40 points. It saves labour once materials arrive. Builders already at work finish on their original schedule. Plank costs and delivery times stay the same. Both lessons are optional and the mayor leaves them to you.

**Plan a tavern.** Complete a sawmill and spend 80 points on Joinery. Build the carpenter, then spend 80 points on Hospitality. Tap the tavern in Build to see the next requirement. Demolition never revokes a purchase.

### River crafts

From **Village → Overview → Construction → Projects → Great Stave Hall** or the trading post’s **Offers**, choose [Find river notes](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverGoal.png). Review the suggested destination, plan a bridge if needed and send a scout separately. When the notes reach home, **View study** opens River crafts.

In Village, open **More → Research → River crafts**. Choose **Compare crafts**, select Stonecutters or Millwrights and choose **Open adventure map**. It points to a [far bank discovery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverNotes.png). Check the provision cost before sending Runa or a free villager. Normal and Hard require a [bridge](#build-a-crossing). On River Meadow the singing trees need one loaf. A scout must return with the find to deliver the notes.

Unlock River crafts for 80 points after the notes arrive. Choose a regional craft separately.

- **Stonecutters** halve quarry cutting time. Runa still mines at her own pace.
- **Millwrights** halve sawing time, including at a waterwheel.

In **Research → River crafts → Compare crafts**, check [today so far](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CraftWait.png) or [yesterday](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CraftYesterday.png). Gold shows the share of recorded workshop time spent cutting. The line below shows the largest other use of time. A long shift counts more than a short one. Only workshops still standing contribute. Goods made can still be on the way to storage.

For example, the sawmill spent its whole shift waiting for logs. Restoring supply [got it sawing again](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CraftSupplied.png). Faster cutting only helps once the mill has timber. Tap either craft to inspect its requirements and action. The comparison never changes your choice.

The craft applies to new batches across the village. It stays active until you switch. [Change it from the next dawn](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverActive.png). Neither craft changes walking, costs or yield. If the sawmill waits for logs most of the day, a closer woodcutter may help more.

### Regional offers

After choosing a river craft, open **Village → More → Explore and trade → Trading post → Offers**. Short of stone for a new building? [Offer two spare planks for one stone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RegionalOffers.png). A quarry village can trade two stone for one plank instead. Both routes require two stored suppers, spare goods after building and timber commitments, and room for the import.

The [merchant](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RegionalPromise.png) takes 70 seconds by the old road or 35 via [Rowan Pass](#rowan-pass) at 1×. Your villagers can still use the goods. If supplies fall short, the merchant [waits at the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RegionalWait.png) until the exchange is safe. Cancel any time before pickup. Check the [receipt](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RegionalReceipt.png) or Goods after delivery. Both offers reopen at dawn after a successful exchange. Runa can keep carrying her own parcels.

### Rowan Pass

As Runa, bring one log in your pack. Open **Journal → River lamp → Explore rumours** and find the ruined watchtower. Follow the clue to the [tower](captures/RowanPass/Tower.jpg). Select the tower, survey the valley and choose **Walk to Rowan Pass**.

At the far end choose **Inspect pass** above the work controls. [Mark the pass](captures/RowanPass/Choice.jpg) with the log or leave it for another day. You can do this before founding a village. Once you have a hall and a river craft, compare [the ordinary road](captures/RowanPass/OldRoad.jpg) with [the marked pass](captures/RowanPass/Relay.jpg) in Offers. Each new order checks the route through the tower to the hall. If access is blocked, the merchant takes the old road. An order already underway keeps its route.

**Come back with a neighbour.** Get two planks from the sawmill or trade a log by [skiff](#river-harbour). A bed at the Lantern Inn lets you start early. At the hall gate choose **Pack → Craft → Hammer**. The forge uses planks in your pack first. With the hammer equipped, reopen Rowan Pass in the journal. If the route is clear and a neighbour has time to walk there and back, [invite them](captures/RowanPass/Invite.jpg) or choose **Walk alone**.

If you switch to the village, your neighbour keeps walking. Take control of Runa again and reopen Rowan Pass to catch up or send them home. At the marker choose **Inspect pass**. If you arrive first, choose **Wait on map** and inspect again when your neighbour arrives. **Sign and walk home** records [both names](captures/RowanPass/Signed.jpg) and starts the trip home. You keep the hammer.

### Great Stave Hall

**Developer scenario.** Try the opening in a temporary autumn village. The [board](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OpeningChoice.png) shows one missing stone and the reason Quarry #7 stopped. Choose one route.

- **View orders → Auto target** resumes quarry work. Keep both spare planks and wait for stone to reach the hall.
- **Review offers → Offer 2 planks for 1 stone** leaves the quarry target alone. Close the trading post to start the 70-second wait at 1×.

After delivery, return to **Overview → Construction → Projects → Great Stave Hall**. Check the [remaining materials](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OpeningPayment.png) before choosing **Open the hall**. Switch to Runa to ring the bell at the entrance. **Settings → Exit trial** lets you try the other route. Trial checkpoints disappear on exit or refresh.

Choose a [river craft](#river-crafts), then open **Village → Overview → Construction → Projects → Great Stave Hall**. This trial upgrades the existing hall. Review [all three stages](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/StavePlan.png) before paying. Two stored suppers and the materials for active building orders stay protected. Paying for a stage spends the listed goods immediately. A regional merchant may have to wait.

If the hall needs ten more stone but the [quarry has met its target of eight](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallLimit.png), faster cutting alone won’t restart work. Choose **View orders** to inspect [that quarry](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallQuarry.png). Raise the target or select **Auto target** if you want to produce more. Wait for delivery before paying. Other building orders still have first claim.

Short one stone? Choose **Review offers** to [compare both exchanges](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallOffers.png). With eight spare planks and seventeen stone, trading two planks covers the footings. Selling stone instead leaves you three short. Close the post to let time pass. The [pending estimate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HallPending.png) can change if another project takes the timber. After collection, return through **Offers → Great Stave Hall** and choose **Lay footings**. Season and supper requirements still apply.

| Stage | Planks | Stone | Other |
| --- | ---: | ---: | --- |
| Footings | 6 | 18 | Start in any season |
| Frame | 24 | 8 | Wait for a later season |
| Opening | 14 | 6 | Another season and two stored suppers |

After [opening](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/StaveOpen.png), warm workers at full happiness save another five percentage points on work time. Bring Runa to the hall door, select the hall and [ring the opening bell](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/StaveBell.png) once for an extra five points until dawn. Nature sounds controls the chime. Progress appears in Projects and the hall inspector. Its exterior stays the same.

### Four village trades

A sawmill is needed for Joinery and a carpenter for Hospitality. Forestry and Handcarts are independent. In **Build**, select a locked building to review its plan. If you have enough points and meet the requirements, confirm **Unlock** right there. Tap the unlocked building separately to choose a site. If something is missing, **View research** opens the Book to the relevant study and Back returns to the same spot in Build. Each building costs a plank. The tavern also needs a stone.

- **[Carpenter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Carpenter.png)** — Select an unfurnished home or tavern with the arrows. [Compare the choices](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/OnePlank.png). The first number counts adults who qualify now. A table saves five more percentage points of work time for each eligible adult. **Table** places the order for one spare plank or reuses a recovered set. A worker collects it from the hall, builds the set and carries it to the terrace. Suspend the carpenter during delivery to recover the plank. The dining set stays outside.
- **House capacity** stays fixed. The carpenter makes tables and seats. Build another home for more beds.
- **[Hauling post](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulingPost.png)** — One post directs the village crew. After Handcarts, an [empty cart beside the bay](captures/WorkShifts/HaulReady.jpg) means at least one porter is free. If all are out, follow their loads on the road. A single rail means nobody can leave and no trip is underway. Crossed rails mean the post is suspended. Use + and − here or at any woodcutter to resize the crew. Tap **Haulers** at the post or **Crew** at the shed. The top arrows switch positions. Tap **Choose hauler**, use the lower arrows to browse villagers, then tap **Assign** with their name. Each [position](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulerPost.png) starts on Automatic. A named position waits while its worker rests. If you [change a hauler mid-trip](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HaulerChange.png), the original carrier finishes first. **Automatic** clears the appointment. Mill runs keeps the original rack-to-mill service. Hall first sends available haulers to collect logs for shared stock before filling mill requests. Existing trips finish. Suspend the post to return to basic hauling.
- **[Tavern](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Tavern.png)** — Furnish it first. Before supper, invite two idle neighbours to share a loaf. The pair walk there, eat and return. Bread is spent only once both arrive and enough remains to feed the village. Each successful gathering counts once. In Runa’s role, enter the furnished tavern and choose **Invite two · 1 loaf**. Wait for [both guests](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HearthFestival.png), then **Lead a toast** while they share the loaf. Runa can lead one toast a day across all taverns. It costs no extra bread.
- **[Forager’s hut](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/PaintBushes.png)** — Build near open ground. One neighbour plants up to three nearby bushes in a [loose group](captures/Forager/Clusters.jpg). In a founded River Meadow village, the mayor can order up to six more in two groups. Automatic planting leaves a strip beside buildings and keeps the approach to the counter open. If space is tight, a pair can fit where three cannot. Use **Paint bushes** to choose individual spots yourself. With two founders and one supper or less in reserve, the mayor can order the hut before the first cottage. An automatic hauler can help with construction, timber and sawing between deliveries. While the village is growing, the forager aims to cover tonight and a meal for the larger household. For more, choose [**Paint bushes**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/BushPlan.png) at the hut, tap or drag over clear ground inside the 12-tile circle from the door and **Confirm**. Stakes mark the orders until the forager walks out and plants them. Look for [white flowers, then red berries](captures/Forager/Growth.jpg). After picking, the bush keeps its leaves while the next fruit grows. The [striped counter](captures/Forager/Counter.jpg) holds up to three willow baskets. Each stays visible until collected. Select the hut, choose **Change forager**, browse with the arrows and tap **Assign** to confirm. A busy replacement finishes their current job first. **Suspend** frees the worker.

[Inspect the forager](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/InspectForager.png) to see their progress. They keep working while you watch or walk away as Runa.

The hut holds the harvest. A hauler collects [waiting baskets](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HutPickup.png) from the hut when the Hauling Post is staffed. Otherwise a free neighbour collects them. Each basket feeds one person once delivered to the hall.
- **Forester’s lodge** — Choose **Plant trees**, select a silhouette and tap or drag inside the 12-tile door range. **Pan** moves the map. **Paint** resumes the brush. Pale trees show the plan before you confirm. Confirm each species separately to mix trees. **Release** stops planting there without felling existing trees. A forester spends one shared seed on arrival and replants after harvest. Select birch (79s, one log), fir (158s, two), pine (280s, four) or oak (473s, eight) at 1× speed. Larger trunks take more strikes. The cutter carries one log and haulers collect the remaining sections individually. Wild and hand-planted firs still yield one.

### Build a crossing

In either River Meadow start, follow the river upstream from the village. The broad northern river meets a smaller eastern stream above the village. Follow the rocky narrows upstream to find quieter pools, or follow the main current past the cottage to the southern edge. You can fish from accessible banks of either river. Crossing below the fork opens the southern bank. The land between the rivers needs a separate crossing upstream. Bridges still span straight stretches of the main river. The currents carry water along the bends within fixed banks. They do not flood adjoining land.

**Developer scenario.** Try crossing starts a temporary River Meadow village with homes, a school and workshops. Practice and Handcarts are complete. The clock runs while the map is open.

1. Choose **Plan bridge → Build bridge**. Wait for the worker, then **Send hero** to Singing trees. The bridge costs one spare plank and the trip costs one loaf.
2. Wait for Runa to return. Choose **View study** on the map and unlock River crafts for 80 points.
3. Choose **Compare crafts**. Check [where the shifts went](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CrossingShifts.png) before choosing. Cutting faster helps a busy quarry more than a mill that spends most of its time waiting for timber. The trade takes effect only after you confirm your choice.

The map shortcut is available to Village until you choose a craft. Use Research → River crafts to revisit it. **Settings → Exit trial** discards temporary progress.

Normal and Hard start with open water. Easy gives you the first crossing. Open **Village → Build → Transport → Bridge**. The [outline](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgePlan.png) shows a possible crossing. Tap another explored bank to move it. Look for a straight reach with dry approaches. The preview fits the deck to the full width of the river, including wider pools. Leave [two clear tiles](captures/BridgeMargin/Completed.jpg) between the entire building yard and the bridge. Count from both ramps, the sides and the corners. If the [striped red yard](captures/BridgeMargin/TooClose390.jpg) says “Leave 2 tiles by the bridge”, the plan is too close. Move back until [Build here](captures/BridgeMargin/ClearPlan844.jpg) lights up. The same gap protects an ordered bridge or a yard under construction or demolition. It also applies to 2×2 engineering works. You can still [walk](captures/BridgeMargin/Walk1280.jpg) and lay roads in the gap. Tight bends, nearby bridges and active fishing can also rule out a spot.

The first crossing opens the far bank for scouting and work. Once the hall is ready, open **More → Explore and trade → Adventure map**. Pick a [rumour across the river](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ScoutLead.png) and choose **Plan bridge**. Compare the hall round trip at 1× by tapping explored banks. A suitable stretch shows the [walk even while saving a plank](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ScoutSaving.png). The time covers walking both ways from the hall with the proposed deck. Building time, a different starting point or a changed route can affect the actual journey.

**Back to atlas** returns to the same lead. [Build bridge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ScoutGrove.png) spends one plank. When ordered from the adventure map, [the selected lead stays open](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/AtlasBuilding.png) while the worker builds. Send a scout separately once the bridge opens. The provision pays for the expedition. Bring the first find home to unlock the discovery needed for [river crafts](#river-crafts).

For a second span, tap different stretches to compare the [largest saving](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BridgeSaving.png) on a round trip between the hall and a far bank building or foundation. The estimate covers walking at 1×. It excludes delays, work and the time to build the bridge. If no existing trip improves, you can still build for future expansion.

If a recent loaded delivery could take a shorter route, the [bridge preview](captures/Economy/ShortcutProposed.jpg) also shows the actual time from pickup to receipt and an estimate for that one-way trip. Try another row or cancel for free. After construction, open **Build → Transport → Bridge** again to check the [first matching delivery](captures/Economy/ShortcutMeasured.jpg). The load must depart after opening, carry the same goods and quantity between the same gates and arrive without a diversion. A layout change can invalidate the comparison. The report tells you whether the carrier took the new bridge. A quicker trip may still leave a mill waiting for logs.

In a [River Meadow trial](openspec/changes/preview-bridge-savings/tasks.md) the same quarry delivered six stones instead of two in 72 seconds at the previous speed with the shortcut open.

**Build bridge** spends one spare plank and sends a free worker from the hall. The woodcutter and sawmill keep their startup reserve. Watch the [posts and deck](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgeWork.png) appear as the worker fits the span. Inspecting the builder leaves the job and its plank in place. Only the [finished deck](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgeDone.png) carries people and roads. Build a second crossing to shorten a long detour.

### Follow a rumour

Guide **Runa** and open **Journal → River lamp → Explore rumours**. Use the arrows to browse the leads and choose **Follow the rumour**. Runa walks there. You can also find the sites yourself by exploring uncharted land on the starting side of the river. Walking reveals terrain. It never picks a reward.

| What you find | What to do |
| --- | --- |
| [The pine stone](captures/StoneCircle/Ring.jpg) | Choose **Read carving** to [reveal land beyond or take one stone](captures/StoneCircle/Choice.jpg). This choice is shared by the valley. |
| [The red coffer](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrailChest.png) | Inspect the treasure, then decide whether to take the parcel into your pack. |
| [The lost cabin](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrailCabin.png) | Choose **Visit cabin** at the door, then **Search chest**. This ruin provides no housing. |
| [The ancient ruins](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TrailRuins.png) | Guide Runa to the fourth lead and choose **Investigate vault** or [**Enter gem mine**](#the-gem-mine). You can do both in either order. |

A new valley rolls the positions, first three clues’ order and supplies. A parcel contains bread, grain, stone or a plank. Leave and return if your pack is full. A saved game keeps the same finds. Any resident can finish the first three leads, once each per valley. Return to the hall to share your supplies.

### Snowstead

Follow **Straw in the snow** from the journal in any season. Walk along [the cottages](captures/Snowstead/Door.jpg) and choose [**Meet the growers**](captures/Snowstead/Choice.jpg). You can leave both offers open.

- **Take 2 logs** puts the timber in Runa’s pack. Make room for both logs first.
- **Learn to cover beds** raises garden and farm growth every winter. Normal goes from 50% to 60% of ordinary growth and Easy from 75% to 85%. On Normal, turnips planted in midwinter take 88 seconds instead of 105 at 1×. Heating can stay off.

[Return in winter](captures/Snowstead/Snow315.jpg) and check [what the growers remember](captures/Snowstead/StrawTrail.jpg). You can take only one gift per valley.

### Birch Abbey

Follow **The abbey bell** to the [scribe at the door](captures/BirchAbbey/Door.jpg). Choose **Meet the scribe** to [hear both offers](captures/BirchAbbey/Choice.jpg). You can leave and return later. Only one gift is available.

- **Take 2 loaves** puts both in Runa’s pack. Make room for both before accepting.
- **Copy the manuscript** keeps [the text](captures/BirchAbbey/Copy.jpg) for a future scholar, even if Runa is still travelling alone. Build a woodcutter and sawmill first. The village reserves its starting boards for them. Use a new plank for the House of Learning and assign a scholar. When the scholar arrives, the village earns **20 Knowledge Points** on top of ordinary study.

Check [the journal](captures/BirchAbbey/CopyTrail.jpg) to see whether the copy has been read. The usual [research rules](#village-knowledge) still apply.

### Alder Ford

Follow **The broken span** in the journal to the [stone beside the ramp](captures/AlderFord/Broken.jpg). Choose [**Inspect span**](captures/AlderFord/Choice.jpg). You can leave both options open while you find a plank. On day three, [Yrsa trades two boards for a log](captures/AlderFord/Market.jpg).

- **Repair** spends one plank from Runa’s pack. [Walk across](captures/AlderFord/Crossing.jpg) immediately, even before founding a village.
- **Salvage** puts one plank in her pack and [removes the timber](captures/AlderFord/Salvaged.jpg). The river stays impassable here until you commission a new village bridge.

The broken and repaired spans keep buildings at least two tiles from both ramps and the sides of the deck. Salvaging releases the margin. The bank stone stays beside the path and [the journal](captures/AlderFord/RepairTrail.jpg) remembers what you chose.

### Reedbank

Follow **The silver herring** to the [fishing hut at Reedbank](captures/Reedbank/Hut.jpg). Choose [**Meet the Netters**](captures/Reedbank/Choice.jpg). Walking there leaves both offers open.

- Take a fish for supper. Alone, you can cook it at camp. With a village, Runa [carries the fish home](captures/Reedbank/Fish.jpg) before anyone can eat it.
- Learn the Netters’ knot. At 1× speed, Runa spends 3.5 seconds less on each ordinary [shore cast](captures/Reedbank/Cast.jpg), even with full fishing skill. The lesson leaves hut workers and the long cast challenge unchanged.

You can leave and return. After you choose, [the journal](captures/Reedbank/KnotTrail.jpg) remembers the season and the offer you took. The hut keeps the same two-tile bridge clearance as village buildings.

### Violet Wood

Follow **Among the firs** to [Violet Wood](captures/VioletWood/Clearing.jpg). Choose [**Inspect herbs**](captures/VioletWood/Choice.jpg). **Leave for later** keeps both choices open.

- **Take 3 mixed seeds** if you want to plant now. The flowers disappear and a herb harvest still makes one remedy.
- **Study the flowers** to leave them intact. From then on, each garden herb harvest delivered to the hall gives two remedies. Either way, you get one seed back at delivery.

Return through the journal with **Walk there**. The clearing remembers your choice, even if you visited alone and founded a village later.

### The seasonal stone circle

Look for a carved pine within a ring of stones. Read the carving to find the next rain or snow in the coming seven days. Rain brings trout out at midday. **Leave for later** keeps both gifts available, provided you have space for stone and there is still land to reveal.

After choosing, use **Walk there** from [the journal](captures/StoneCircle/MistTrail.jpg) to visit again. The circle remembers whether you [took the stone](captures/StoneCircle/StoneSummer.jpg) or [lifted the mist](captures/StoneCircle/MistSummer.jpg) and when. The weather reading changes with the days. The gift is given once.

### The gem mine

From day one, choose **Map → Walk to gem mine**. At the arch, open the map again and choose **Enter gem mine**. The separate ruins choice remains available. There are no enemies, damage or time limits underground.

The [outdoor shortcut row](captures/MeadowControls/Rest.png) stays in place [underground](captures/MeadowControls/MineArrival.png). **Pack** shows supplies and health. **Guide** offers mining tips, the gallery map and gemstones. **Chart** opens the gallery map directly. As Runa approaches a [seam](captures/MeadowControls/Mine.png), loose rock, ladder or red door, the matching action appears above the row.

Tap **Map** to see the current gallery and Mosgrim’s door. Open **Journal** for gemstones, then **Runa’s pack** for supplies and health. **Back** returns to gemstones and then to the same expedition. The clock and Settings stay in their usual places. Choose **Return home** to leave the mine.

Look for the round red door between blue and violet crystals in the wall beside each gallery entrance. You can visit before mining. Walk up to the door and choose **Open red door** or press **F**. Mosgrim sells seeds for village coins. Discoveries unlock varieties even after you sell the gems. **Leave → Leave shop** returns Runa to the same threshold.

Steer with the stick, WASD or arrow keys. Follow the tracks, look along the gallery walls for coloured seams and use the nearby action or **F**. Runa borrows a pick for gemstones and loose rocks. Moving cancels a stroke. For metal she needs her own equipped pickaxe and space in her pack.

Look for a ladder in a hole. Sometimes **Break rock** reveals it. Climb down for rarer stones. Each valley keeps its own six layouts, cleared ladders and spent seams. **Return home** takes Runa straight to the village hall, camp or her starting spot before camp. You can use it from any depth, even when paused. Re-enter on the first level.

Open **Journal → Gemstones** to see which stones you have discovered and how many you hold. Find all six to complete the collection. Choose **Gem trading → Visit post**, then reopen Gem trading at the post. Each sale exchanges one stone for the displayed coins. Even the last specimen stays illustrated in the journal. You can do this before raising the hall.

### Ember turnips

In River Meadow, mine quartz in the first gallery and buy [Ember turnips](captures/EmberTurnips/Receipt.jpg) from Mosgrim for three village coins. You get three mixed seeds and keep the quartz. Back outside, choose **Actions → Tools → Sow → Crops** and select the [starred turnip](captures/EmberTurnips/Varieties.jpg). [Plant one as Runa](captures/EmberTurnips/Demonstrate.jpg) to teach the farmers. Buying seeds or previewing a spot leaves the choice open.

In Village view, select a completed farm and open [Fields](captures/EmberTurnips/Fields.jpg). Choose **Turnips**, [mark a plot](captures/EmberTurnips/Plan.jpg) and confirm. Runa’s hand plantings start a quarter grown. Farmers grow theirs from seed. Each [basket](captures/EmberTurnips/Basket.jpg) adds one supper portion and returns one mixed seed at the farm gate.

### Risk the ruins

As Runa, open **Journal → River lamp → Explore rumours** and turn to **4 / 4**. Follow the lead to the [choice at the arch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RuinChoice.png). No courier rank is required.

- **Take 2 bread safely** adds both loaves to Runa’s pack. Free up space first if needed.
- **Risk both** leaves the loaves behind for a 50% chance of a brass compass. Otherwise the vault is empty. Nothing already in your pack is lost.

The result is fixed for this valley. The compass stays with Runa and appears in her [pack header](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CompassPack.png). While you guide her, movement uncovers a radius of 12 tiles instead of 7. A lantern still gives other explorers 10 tiles and never stacks with the compass.

**The cabin lantern.** After searching the chest, choose **Take lantern**. Keep one slot free or follow the rumour back later. Outside, open **Pack** and tap the lantern. Walking now reveals a radius of 10 tiles instead of 7. Select **Put away** or equip a different tool to stop using it. Explored land stays visible.

One lantern exists per valley. You can store it in your personal chest or exchange it with another resident at the hall. Only Runa can use its scouting bonus while you guide her. If the owner leaves the settlement, return to the cabin to recover it.

### Trade timber as Runa

Open **Goods → Trading post**, **Village → More → Explore and trade → Trading post** or **Actions → Tools → Village life → Trading post** while guiding Runa. Inspect the [price board](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PostPrices.png) and choose **Visit**. Stop within 2½ tiles of the [striped awning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TradingPost.png) from any side and choose **Trade & contracts**. Trade directly or choose **Read board** to check contracts. A price tap at the post trades one item immediately. The number beside each good is current village stock. The purse starts at zero and belongs to the village.

**Try a logging village.** Choose **I’ll build** if you want to decide the production mix. Build a woodcutter and sawmill. Let a hauler carry logs to the mill and wait for planks to arrive at the hall. Sell two spare planks for at least four coins, then buy two stone for a windmill. One stone also costs two stored logs. Timber still on the rack, protected planks and personal belongings stay off the market. Buy at fixed prices. The post buys up to four items per day across Stores, Ores and Districts. The first two items matching the daily order earn up to two extra coins each, included in the Sell price. Gem sales and contracts are separate.

[Runa](art/runa-study/README.md) has her own pack and lodges at the post. Walk, follow rumours or search the lost cabin as her. Tap the cottage icon to leave her waiting for [adventure orders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroOrders.png). To find her again, open **More → Explore and trade → Trading post → Guide Runa** or select her under **People**. Guiding Runa during her expedition recalls her to deliver her cargo first.

### Earn a district reputation

[Compare five futures on one plot](captures/Districts/README.md). In a founded River Meadow, open **Trading post → Stores or Ores → Districts**. Pick a workplace to build. Keep it finished and running when you sell its matching goods. The fisher hut counts smoked fish, the farm grain, the sawmill planks, the warehouse stone freight and the quarry copper. The village can trade goods from any source. Ordinary sales on Stores and Ores also count while the matching workplace is open.

Visit the post and tap the price on the board to sell one item. A smoked serving earns one coin and leaves the supper supply. The first district to sell two takes the lead. Ties keep the current leader. Sell more of another district’s goods to change the village’s reputation.

A leading sale invites two villagers to the square, or to the bonfire for fishing tales and timber songs when available. They wait for four free hands and enough time before supper. The first ten-person gathering takes priority. Check Districts again to see the last gathering and any invitation still waiting.

### Deliver a merchant parcel

1. Finish the village hall and guide Runa to the trading post. Open **Trade & contracts → Contracts** to read the [merchant notice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MerchantNotice.png). Check the time left until dawn. **Decline** closes the notice and leaves it available.
2. Choose **Accept for free**. Tap **Hall delivery** and choose **Walk to hall**, or steer there yourself. The sealed parcel stays with Runa even if her pack is full or you switch characters.
3. At the [hall entrance](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroDelivery.png), choose **Deliver parcel** before dawn. The village earns two coins, enough to buy one stone. Runa earns one reputation.

There is one paid delivery per day. At dawn an unfinished parcel expires without a penalty and the merchant changes. Runa becomes a [**Courier**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HeroStanding.png) after her first delivery and a **Trusted courier** after three. Standing leaves prices unchanged.

### Find the missing surveyor

After three deliveries, return to the trading post as Runa. Choose [**Search → Accept search**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SurveyOffer.png). There’s no deadline. You can still take a parcel, but its dawn deadline keeps running.

Choose **Walk to cabin** or steer there yourself. If interrupted, reopen **Trading post → Search**. At the [lost cabin](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SurveyShelter.png), choose **Visit cabin** and **Show the surveyor the way home**. You can do this even if you already emptied the chest. The surveyor’s chart reveals land beyond the cabin once per valley. Revisit **Trading post → Chart** to read the outcome.

### Paths beyond the bridge

Choose **Village → More → Explore and trade → Adventure map** or tap the hall and open **Adventure map**. The isometric chart turns with the village camera. The compass marks north. Gold traces the edge of explored land, and the faint lines in the mist are decorative. Tap a rumour, then tap the name beside the portrait to cycle through free villagers and Runa. If the destination lies on the other bank, build a bridge first. **Send hero** sends Runa. **Send scout** borrows a villager from the workforce instead. Either order commits the listed provision for one round trip. You can close the map and build while they travel.

| Destination | Pack | What arrives home |
| --- | --- | --- |
| [Slate ridge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SlateRidge.png) west of the hall | Free | One stone per trip, three trips. Try this before building a quarry. |
| Whispering grove in the northeast | One loaf | The next three sawmill loads each yield three planks instead of two. Use all three before returning for another blessing. |
| [Iron tor](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/IronTor.png) in the east | One loaf | Two ore per trip, three trips. A resident can [smelt the pair](#mine-and-refine) with one log. |

The question mark disappears when someone uncovers the ground. **Follow** takes you to the traveller. Open the map again to **Recall** before arrival. The pack stays with them until they reach the hall. After discovery they bring their find home while you continue exploring. Pause stops the journey. Compare the [trial plan and evidence](openspec/changes/chart-valley-expeditions/tasks.md).

## Village square

Open the sky clock or **Daily life** and choose **Free time**. An appointed mayor decides the hours, even during a temporary planning pause. If supper is short, the mayor allows a half-hour break and skips games. With no mayor, you start with an hour of company and half an hour of games. Drag **Social time** or **Fun** from Off to two hours in half-hour steps. Neighbours take turns leading the outing. They look for the free friend they’ve met on the most days, with at least two days together. Ties follow the usual rotation. Before 18:00 on evenings without a sauna visit they meet at the bonfire, then the square if there’s no fire, then outside the Lantern Inn. In rain they try the inn first if they know the way and have time to talk there. Games start from 18:00 at an open tavern or out in the square. Work comes first. The walk counts toward each outing. From the starting hall, set Social time to two hours for the walk to the inn if there’s no bonfire or square. Late arrivals have less time and everyone breaks for supper. Personal invitations and celebrations run separately.

During the day, free hands look for wild berries near mature trees. They bring baskets back to the hall until there’s one for every two residents, up to four. They leave planted patches and Runa’s seed finds alone. Residents wait by the hall between jobs.

Leave one clear tile around the square, including beside farms and at the corners. The square can also extend directly from the hall, centred on its front door. You can run roads through the gap.

Choose **Build → Village → Riverside sauna** to unlock the plan for **40 knowledge points**. The tavern is a separate purchase. Select the sauna again to preview a nearby shore. Move or rotate the 3×3 plot so its deck faces three straight river tiles and the entrance stays on dry land. Confirm construction for **1 plank and 1 stone**.

Up to two free neighbours can sit on the jetty during **Social time**. They try saunas first on odd days and other social places first on even days. Steam and a warm doorway mark a visit. Listen nearby for a short hiss as the first guest sits. Turning off nature sounds or reducing motion keeps the arrival quiet. Select the sauna to check seats or open **Free time**. Allow enough time for the walk from the hall. Suspending the sauna sends visitors home.

Choose **Build → Village → Bonfire** to place a separate 3×3 circle of benches for one spare plank. Two free neighbours can share stories there before supper and remember each other afterward. Visitors, the market and celebrations still use the square.

Choose [**Build → Village → Village square**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/SquareCard.png). Tap a clear, level 3×3 plot and choose **Build square** to spend one spare plank. You can walk through the [square](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/SquareDay.png). Two free neighbours can [meet by the benches](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Work/VillageSquare.png). Tap the square in Village to see [what one more neighbour would need](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/PreparingSquare.png). The **Workers** row counts the village workforce, including people already busy and excluding a neighbour under direct control. New cottage beds count as planned until finished. Check **Meals and homes** for addresses.

The square checks for a spare bed and stored food at dawn. With eight neighbours and only bread, [four loaves leave one guest short](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/ShortWelcome.png). Five feed all nine. A packed supper covers tonight without satisfying the stored food check. **Full suppers** includes that meal and shows up to 14 days.

The village has [32 illustrated resident portraits](openspec/changes/recognise-village-families/tasks.md) plus Runa and five people you can meet on your travels. Each neighbour keeps their face when a different person becomes mayor or a household moves.

Tap the square in Village or walk there as Runa and tap the square again when a guest is waiting. [Review the invitation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/GuestPreview.png), then choose **Welcome**. Back leaves the guest waiting, as does a shortage. Prepare beds and meals for one arrival at a time, up to [32 residents plus Runa](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FullVillage.png). Former neighbours can return after a departure. Sixteen basic cottages house 32. A bread-only supper then takes sixteen loaves.

### Growing the village

Place a square under **Build → Village**. In Village, open **Meals and homes → Families → Growth**. Pick a [bed goal](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/BedGoal.png) of 12, 16, 24 or 32. Check how many whole suppers your stores would cover at that size. The packed opening meal is excluded. If food is short, Growth shows the extra loaves needed after counting fish, berries and roots. Choosing fewer beds than current residents still counts everyone living here. The next guest can have enough even while the full goal is short. Use **Bread report → Trace bread chain** to investigate. Close both reports to return to Growth. **Explore** previews a useful plan without spending.

An empty bed can stay empty even when everyone has supper. The [square](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/DawnGap.png) checks again at dawn. With 20 people and only bread, tonight takes 10 loaves. A guest needs another 11 left in storage for 21 diners. A bakery on Auto aims for 20. If every active bakery aims too low, open [View bakery orders](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RaiseTarget.png) in Growth. Press **+** to raise Auto from 20 to 32. Check flour and deliveries in **Bread report**. Once someone is waiting, you can welcome them with one bed and one stored supper for the larger village.

**Developer scenario.** Try a guest on River Meadow. This temporary village has [28 neighbours and 20 loaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/GuestStock.png). Tonight takes 14. A visitor needs 15 left at dawn. The nine-loaf gap takes five flour to bake from scratch, yielding ten loaves. The forecast counts only food in public stores. Work in progress and deliveries can change it.

Compare two runs. First leave Auto alone. Then restart the trial and use **View bakery orders → +** to set 32. Let time run until dawn, about a minute at 3×. Reopen **Meals and homes → Families → Growth**. While bread is short and the target is high enough, [Trace Bakery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/TraceGuest.png) shows the chosen oven’s last recorded activity. When a visitor arrives, **Review guest at square** opens the [invitation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/Arrival.png). Only **Welcome** adds the neighbour. Your usual checkpoint is separate.

Growth shows the price of a suggested plan and the points saved. Choose what fits your bottleneck.

| Bed goal | Suggested plan | What to try |
| --- | --- | --- |
| 12 | Improved milling · 80 points | Turn one grain into two flour. If the bakery already meets its target, check the target and deliveries before expecting more loaves. |
| 16 | Joinery · 80 points | Build a carpenter and furnish a home. A table helps eligible adults finish their work sooner. |
| 24 | Handcarts · 80 points | Haulers can carry two logs when available. Choose **Hall first** at the hauling post to stock the hall. Watch the sawmill supply. |
| 32 | Hospitality · 80 points | Furnish a tavern and invite two free neighbours to share one spare loaf. Guests get a work bonus until supper. Runa can lead a toast. |

**Developer scenario.** Try expansion on River Meadow. Choose **Try expansion**. The temporary village has [20 people and no clear cottage site](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CottageSpace.png). Choose **Preview bridge**. **Cancel** returns to Growth. **Build bridge** spends one plank. Leave the suggested location selected and let time run for about three minutes at 1×. Reopen **Meals and homes → Families → Growth** to check for [two more beds](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/AcrossHomes.png). Invitations still need your approval. Exit the trial to return to your usual checkpoint.

A [crossing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/CottageBridge.png) lets the mayor look for homes across the river. Each cottage still needs discovered, level ground and clear access. If the far bank is already open or there is no suitable crossing, explore for more ground.

Place cottages yourself or delegate planning. Once the current residents have homes and the essential workshops are ready, the mayor can plan more cottages if food covers the next household. **Clear goal** leaves current orders intact. You still welcome visitors individually. Births are a separate choice.

The mayor favours homes whose chosen entrance opens onto a street or sits one step back. With a 32-bed goal, at least 24 residents and a spare bed, the mayor can order a second bakery if flour is available and stored food falls short of a full supper for 32. Setting a stock target on the first bakery prevents that order. If you plan by hand, check flour deliveries and give the bakery priority when bread runs short.

### Family growth

Look for [a child playing with a pinwheel](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Families/AtPlay.png) beside their own door from 07:00 until 20:00. They grow a little after each fed night at home.

**Developer scenario.** Try a household just before dawn. Choose **Try families**. Read the [forecast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/TrialDawn.png), then tap × twice to return to the map and let the clock run for about 52.5 seconds at normal speed. [Erik joins](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/TrialArrival.png) and Gunnar waits for an invitation. Choose **Settings → Exit trial** and try again with **Stop family trial** before closing the panel. Trial checkpoints disappear on exit or refresh. Choose **Regular game** for your usual save.

Place the square under **Build → Village**. Choose [**Meals and homes → Families → Allow births**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageChoices/BirthsOn.png). This switches on automatic growth for the valley. Build a family cottage, longhouse or loft house for at least two adults and leave a bed free. Leave room and stored food for a child and any waiting guest. Keep two full suppers for that larger village at [two consecutive dawns](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FamilyDawn.png). A missed supper resets the count. The packed opening meal does not count towards those stores.

Compare **Now** with **Dawn**. The forecast holds homes and supplies fixed, serves tonight first and protects a place for a guest who could arrive at the square. A waiting adult joins only when you welcome them. In [this eight-person village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FamilyShortfall.png), ten loaves look like enough for two suppers for ten. Tonight uses four, leaving only six. Supply four more before dawn to keep the count going. A new child adds a diner immediately. Only growing up adds an adult. Deliveries, departures and changes at home can change the forecast.

At most one child joins every two dawns. A [child at home](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/FamilyCottage.png) takes a bed and a share of supper straight away. Children eat first. A night without food or a bed delays growth. See [progress](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/GrowingUp.png) in **Meals and homes**. After four fed nights with a bed, the [new adult](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/NewAdult.png) can take a job. Adult guests still wait for your invitation. **Pause births** resets the dawn count. Existing children keep growing.

Look at the top of **Families** for the [next child who could start work](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/NextWorker.png). Tor has slept three fed nights at home. If he eats tonight, the village will have nine adults at dawn and still only nine diners. Astrid keeps her place at the square until invited. The plan below the forecast budgets for another child and the guest.

#### Pass on a building post

Open **Families → Households → Generations**. Browse with **Previous** and **Next** to see when a neighbour joined the workforce. For someone born here you can also see their birth day and the first day they helped finish a building.

In Village, open **Builders** at the hall. Give the young adult a post and let them finish a building. Once they return, clear their post with **Automatic**. Select the builder who wants to retire in **Generations**. They need a named post and 14 dawns as an adult in the village. Choose **Hand over**, check the successor and tap **Review**. Both need a bed and time off work. Leave two workers available and enough hands for the hauling roster.

**Cancel** keeps the post unchanged. **Retire now** permanently ends the older builder’s working life. They still need a bed and supper. Only the post changes hands. Tools, skills and memories stay with each person. [Follow Marta and Lykke through a handover](captures/Generations/README.md).

## River harbour

As Runa in River Meadow, open **Actions → Harbour** and walk to Willows and Bend. At either [landing](captures/Harbour/Bank.jpg), tap the bank to choose between fishing and harbour work. Exploring costs nothing.

Both landings must be known before you [repair the first](captures/Harbour/Repair.jpg). Each takes one log from your pack. The first repair reserves the channel for the skiff and keeps both landings clear of bridges and sauna decks. The skiff waits where you made that first repair.

After the second repair, return to the boat with another log. [Load it](captures/Harbour/Loaded.jpg) and choose whether to take it back or send it. [Only the timber travels](captures/Harbour/Midstream.jpg). Walk to the other end to [collect it](captures/Harbour/Receipt.jpg). If your pack is full, the log stays aboard. You can send the skiff back empty.

If you plan to collect the log yourself, walking can be quicker. In a [timed trip from Bend to the sawmill](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#harbour-4--a-matched-timber-delivery), Runa reached Willows 6.9 seconds ahead of the skiff at the previous 1× speed. Sending the log gave her a free pack slot on the walk.

For a round trip, come back to the bank where you sent the boat. A round trip takes 70 seconds at 1×. A one-way crossing takes 35. The load waits for you there.

- With the boat empty, choose **Send fishing**. [One fish comes back](captures/RiverOrders/Fish.jpg). Choose **Take 1 fish** for your camp or **Carry fish home** in a village. The hall gets supper when Runa arrives.
- On day 3, visit between 07:00 and 19:00 with a log. Load it and choose [Trade for planks](captures/RiverOrders/Offer.jpg). This buys Yrsa’s pair of planks as soon as the boat leaves. She marks the lot sold at the cart too. The boat [brings both back](captures/RiverOrders/Boards.jpg) even after closing. Make room for two before collecting. On later market days, check the wagon in the journal to see what Yrsa brought.

## Fishing for supper

**Join Runa while she fishes.** Tap her portrait while the line is in the water. Use **Reel** when you see **Reel now!**, or **Stop** to put the rod away. Switching back to Village lets her finish that cast. Selecting her while she is still walking to the bank stops the walk. You can also reel during the repeating **sickle → Fish** job.

To start a cast yourself, tap a known bank and choose **Fish**. Runa can finish the whole cast on her own. For a faster catch, watch the red float and tap **Reel** when it crosses the mint band between the gold marks. The button lights up and the card says **Reel now!** Each pass gives you one try. A miss costs nothing. **Stop** cancels the cast.

The [portrait controls](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Reeling/Portrait.png) sit beside the stick. In a [village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Reeling/Landscape.png) they sit above the pack. Fishing alone adds the catch to Runa’s own food. In a village she brings it back to the hall.

In Village, tap a valid fisher hut site and choose **Pin site to compare**. Move the plan and use **View river** to swap sites, including door rotation. The [river](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverWalk.png) and [sea](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SeaWalk.png) estimates cover walking from the hall to the selected bank and back at 1×. Allow extra time for building, finding a worker and casting. Only **Build here** orders a hut. Leaving placement clears the pin.

After learning **Fish smoking**, select a **Fisher hut → Fish smoking** or open **Book of Knowledge → Fish smoking → View recipe**. The second route works with a personal catch even without a hut. [Smoke one batch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SmokeFish.png) spends two delivered fish and one log in the hall. A log on the rack or in a personal pack cannot fuel the fire. Use **Goods → Trading post** to buy a log if needed. The hall uses fresh fish first, followed by smoked portions, berries, roots and bread. Packed supper leaves the portions for another day.

- **Resident** · Choose **Actions → Tools → Fish once** for one cast near an explored bank, or **sickle → Fish** to keep fishing. Watch the [rod and float](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Fishing.png). Move or choose **Cancel fishing** before the bite to stop. A catch earns one level of practice up to three, reducing the next cast from 28 seconds to as little as 17.5 at 1×. The resident carries the fish home and stays under your control.
- **Village** · Complete [Workshop practice](#village-knowledge), then choose **Build → Food → Fisher hut**. Spend one plank on a level yard within six tiles of a known dry bank. The [hut](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/NamedFisher.png) remembers the most experienced available fisherman. Once supper is covered they can help elsewhere. Select the hut and tap **Change fisherman**, browse with the arrows and tap **Assign** to replace them. One neighbour can hold only one hut appointment. **Suspend** frees the worker.
- **Inspect the fisherman** · [View the cast](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/InspectFisher.png) without interrupting the catch. Tap **Runa** to go fishing yourself.

Each fish feeds one villager. Save bread for expeditions, or feed everyone from the farm and use your spare worker elsewhere. The mayor leaves the hut decision to you.

### The first sheaf

To grow [four plots around one granary](captures/Crops/Plots.jpg), leave the corners beside the steps open. Lay roads out from the entrance and behind the farm first, then paint crops between them. The finished granary has a worn earth loop. It takes no extra land and grants no travel bonus. You can also paint a single uninterrupted field.

Look for long bristles on barley, feathery carrot tops and white flowers on mature potatoes. After the sickle passes, [cut stalks](captures/Crops/Cut.jpg) stay in the furrows until the next sowing.

Each land tile within three steps of the river along its row is fertile. Outside winter, those plots grow wheat and barley 25% faster. The bonus pauses in winter, when both crops follow the usual slower schedule. Weigh the shorter growing time against the walk to sow, tend and collect.

The farm preview shows the hall and the nearest open windmill. A windmill shows nearby farms and bakeries, and a bakery shows its nearest open windmill. Grid steps measure horizontal and vertical separation between doors. Actual routes can take diagonals and detours. Workers choose deliveries when goods are ready, using demand, priorities and available space.

1. Place a [3×2 farm](captures/Granary/Farm.jpg). Its raised granary starts without fields. In a founded River Meadow village, the mayor looks for a 4×3 field by the gate, or a 3×2 plot where space is tight. The order reserves the land while the crew builds the granary. The mayor leaves one tile between the granary or crops and neighbouring building yards. Separate farms get a tile between their fields. Later buildings also give berry plots a tile of space. You can still choose closer spacing by hand.
2. Select the finished farm, open [**Fields**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldOrders.png) and choose **Paint wheat**, **Paint barley**, **Paint carrots** or **Paint potatoes**. You can mark different crops for the same crew. [Tap squares or drag](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldPlan.png) within a [12-tile radius](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/FieldPlanWide.png) of the door. A square is in reach if its centre falls on or inside the circle. Choose explored, reachable, clear ground. Use **Pan** to move the view and **Paint** to resume. Tap a highlighted square again to undo it.
3. **Confirm** reserves the grass. Workers till each square without spending seed. Two raised rows appear on each tilled square. They join across the open field and remain after harvest until you clear the plot. Add fences yourself in the garden tools if you want them. Wheat and barley each spend one grain seed. Wheat grows faster and needs a tending visit. Barley takes twice the growing time and needs no tending. Carrots, potatoes and [unlocked turnips](#ember-turnips) each spend one mixed seed and grow without a tending visit.
4. Choose [**Staff**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FarmStaff.png) and tap **Crew** to cycle from one to four simultaneous field jobs. The default is two. Select **Sow & tend** or **Harvest** to assign someone by name. **Automatic** returns that role to rotation. A named worker finishes their current trip or rest first. A nearby active farm within reach can lend a worker.
5. Watch for the last sickle stroke. The farmer gathers the loose wheat or barley, ties it and lifts one sheaf. It counts as grain when the farmer starts carrying it. Suspend the farm before then and the ripe crop remains available. For roots, the hoe gives way to a [basket held in both hands](captures/WorkShifts/CarrotRising.jpg). Suspend during the lift and the plants reappear. The harvester brings each sheaf or basket to the gate of the farm that marked it. Grain goes on to the mill or hall. A basket of carrots puts two portions in the village root supply for supper. Potatoes give four and turnips give one. Each basket returns one mixed seed at the gate, even with a full grain store. **Repeat** replants prepared soil directly. **One round** allows one harvest per plot. **Finish crops** stops new planting and lets the crew bring in the rest. Choose **Release land** once every plot is empty and nobody is working there.

In **Fields**, try **Harvest first** when the mill needs grain. Tap it to switch to **Sow first** when you want empty beds planted before the next harvest. The current trip finishes either way. Suspending the farm clears both appointments. A harvest already on the road still arrives. Crops can grow to their next stage, but nobody tends or harvests them until you resume.

[Phone farm](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Farmstead/Farm0.png) · [Design and checks](openspec/changes/lay-out-farmsteads/tasks.md)

### Your first supper

For a five-step first harvest, choose **Actions → Tools → View and help → Tutorials → First harvest** as Runa. The counter follows what you do. You can play ahead or skip the first walk with **Show patch**.

1. Drag the stick, use WASD or tap a path to [take your first steps](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirstSteps.png).
2. Choose **[Show patch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Lesson.png)**. Tap **Seeds** in the meadow and confirm **Gather**.
3. Choose **[Find soil](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirstSoil.png)**. Tap **Plant** to spend one grain seed, or pick another spot. The stick returns while the crop grows. Use **View crop** to check growth.
4. When the grain turns gold, **Show crop** selects it for harvest. Tap **Harvest** once. The resident carries the grain back to camp or hall.
5. The delivery returns one seed on arrival. Open **Village life** to see who needs food and shelter.

These tips follow your actual actions. Dismiss them with **×** at any time. To bring them back, choose **Actions → Tools → View and help → Tutorials → First harvest**. The setting is saved with the valley.

**Give Runa a routine.** Tap [the sickle](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWalkingPhone.png) and choose [one of four jobs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RunaWorkPhone.png). Tap **Hold** to end the routine.

| Focus | What happens |
| --- | --- |
| Garden | Gather wild seeds, find clear soil, plant, wait for ripeness and bring the grain home. |
| Auto harvest | Pick reachable ripe grain and roots, bring each harvest home and wait for more. Tap a bed instead for a single manual harvest. |
| Gather | Collect discovered wild seed patches without planting them. Explore to reveal more. |
| Fish | Walk to a known bank, fish, bring the catch home for supper and go out again. |

Work pauses overnight. Steering interrupts an approach. A load already on its way home finishes its trip. Village farms keep their own workers.

**Try working in [free play](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FreeResident.png).** Open **Actions → Tools → Gather** and confirm **Gather**. When Runa has seed, open **Actions → Tools → Sow** and tap the ground to adjust the preview. **Plant** starts the walk and costs one seed on arrival. Steer away before arrival to cancel without spending a seed.

**Sow a row.** Tap [**Actions → Tools → Sow → Crops**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/SeedChoices.png) and **Hoe a row**. Choose the first square and confirm to prepare up to three clear squares along the grid. Hoeing costs no seed. Choose **Crops**, pick a variety and tap [**Sow 3**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PreparedRow.png) to plant the row. The count shrinks with available seed and prepared ground. Walk away to stop. Finished squares stay planted. **Plant** also works on a single unprepared square.

Each crop costs one seed. Wheat and barley share grain seed with village farms. Runa starts with three mixed seeds and finds two more in each wild patch. Tap a [ripe crop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TurnipRow.png) and **Harvest** to bring it home, or choose **Auto harvest** as Runa's work focus. Each delivery returns one matching seed.

| Crop | Seed | Time at 1× | Delivery |
| --- | --- | --- | --- |
| Turnip | Mixed | 52.5s | One supper portion |
| Herbs | Mixed | 87.5s | One remedy for a hungry villager |
| Carrot | Mixed | 105s | Two supper portions |
| Wheat | Grain | 105s | One grain for the mill |
| Flax | Mixed | 157.5s | One blanket for a villager without a bed |
| Barley | Grain | 210s | One grain for the mill |
| Potato | Mixed | 262.5s | Four supper portions |

At dawn a matching remedy or blanket postpones one warning or departure. It leaves the need for food or housing in place. These are trial values. Gardeners and farm crews share seed stocks. Field growth also depends on river soil and winter. See the [root crop checks](openspec/changes/grow-root-crops/tasks.md).

**Grow a pair.** Switch between crops, fir, harvest and gathering from the planting bar. [**Plant + next**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldNext.png) previews an adjacent bed after planting one seed. Confirm the second bed or cancel for free. Tap a crop to inspect it. Once the ears turn gold, [**Harvest**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FieldRipe.png) starts a single delivery.

A day lasts 14 minutes at 1×. Supper is 9 minutes 55 seconds after dawn. Timers show durations at 1×. Open the [day report](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Week.png) to check the supper countdown, available bread, beds and each resident’s mood. On Easy and Normal the settlers bring a packed first supper. It never enters the bread store. For every unpacked meal the hall serves fresh fish, smoked portions, berries and roots, then one loaf per two remaining diners, giving priority to villagers who missed a meal. A full meal clears hunger. Work continues during shortages.

During quiet hours, watch for [villagers heading out from the hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CasualWalk.gif). Look for a bend at the knee just after landing and a heel lifting as the other foot steps forward. Porters lean into their loads. At most two are out for a visit at once. They stroll both ways and pause for three or seven simulation seconds. They compare trips to nearby workshops and cottages, favour their own homes and plan enough time to walk back for supper. A new road can change their choice mid-trip. Watch the People panel for a brief visit or a longer rest. Jobs get first pick and two people stay available when a visit starts. You can inspect a visitor without stopping their walk.

**Watch a house go up.** Select the site to see who is bringing supplies from the hall. The last carrier stays to build. The percentage measures work at the gate. Watch the floor go down, the timber frame rise and the roof take shape. Suspend the project and the builder walks away. The next builder picks up where they left off. Cancel it and villagers recover the materials.

As mayor, Liv aims for a [two-bed cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Cottage.png) and renewable timber on day one. She checks more often during early construction so the bakery can supply the second supper. Long deliveries can still leave people hungry. Once all six workshops are running she aims for two beds per day until everyone has one. You can also build one for one plank. Matching numbers in the day report identify housemates. Residents without a bed sleep on the hall floor. At [night](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Night.png) workers finish their loads and go home, with two places on a rotating night shift. You can keep exploring.

### Go inside

The sawmill works outdoors. Select it and choose **Walk to sawmill**. At the [loading area](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Sawmill/Loading.png), **Deliver log** or **Take plank** moves one item. A reserved board stays with its carrier. Open **Workplace** for orders.

The blacksmith, woodcutter, quarry, hauling post, forester’s lodge and fishery also work outdoors. Tap **Workplace** for orders or staffing. To go underground, equip the pickaxe and choose **Go to mine** in Pack. Walking to the quarry keeps Runa above ground.

Step into the village hall, windmill, bakery, farm granary, school, warehouse, village tavern and every home, including Runa’s cabin. As Runa, approach the door and press **Enter**. In Village view choose **Inside**. Use the touch stick, WASD or arrow keys to walk. Turn with **Q** and **E**.

The screen fades through black as Runa crosses the [closed entrance](captures/HallFir/Lane.jpg). She appears [inside the door](captures/HallFloor/Resting.png) and returns to the outdoor gate on exit, even from beside the [hearth](captures/HallHearth/Fire.gif). Flames curl between the logs and cast a flickering glow on the stone and boards. Reduced motion holds the fire still and skips the fade. Choose **Logs** in the hall or **Supplies** in the [windmill](captures/WalkingHud/Mill.png). To place a chest, choose **Actions** then **Build**. Runa’s own cabin has fixed storage. Press **Exit** in the same part of the dock. Walking or tapping the threshold keeps you inside.

The hall’s [two open racks](captures/HallHearth/StockedHall.png) hold up to 16 visible logs at the same size as the woodcutter’s fir. Each rack stands on a thin oak sheet. A seven-tile aisle runs between them. Choose **Logs** to compare shared stock with Runa’s pack and the woodcutters’ supplies. If the racks are [empty](captures/HallHearth/EmptyRacks.png), bring a log in Runa’s pack and press **Store log** to see the [first log](captures/HallHearth/FirstLog.png).

In a home, choose **Room** to use the bed, open a chest or select **Floor** in a loft house. **Walk** puts you back on your feet. In Runa’s cabin, furnishing adds the bench. Switch between Pine and Fjord weave to change the textiles. In Village view, **Inside** shows the full floor and **Close** returns to the map.

The carpenter, forager and kiln keep their [Manage](captures/BuildingServices/WorkshopServices.png) controls in the valley. The Lantern Inn, underground merchant and discovery cabin keep their own encounters.

Choose **Plan chest** or **Plan bed** in Village view. Homes and outdoor management suggest a free spot. Inside, tap the floor to choose a spot or adjust the preview. Confirm the order to send a villager. A public chest costs one spare plank and adds 24 slots. Beds are free within the existing limit on each floor. Select a bed and choose **Remove bed** to make room for a replacement. Housing capacity stays the same. Each building takes one order at a time. **Cancel order** sends the worker home with any plank already collected.

At a furnished village tavern, choose **Room** to invite two neighbours for one loaf. For orders, recipes or staffing, choose **Workplace**. At the bakery, watch the oven light and the rolling pin move when the baker starts work. The fire goes out when the batch finishes.

At the [outdoor woodcutter rack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Outdoor/Rack.png), choose **Stack log** or **Take log**. It holds up to 18 logs. Carriers keep their reserved loads. At the farm, harvested grain waits in the barrow until pickup.

**Move supplies yourself.** Enter the granary or bakery and choose **Supplies**. In the windmill, tap the goods or **Supplies** and let Runa walk to the station. Check the supply and pack counts, then press **Give** or **Take** once per item. Choose **Done** to return to the building controls.

Take spare logs to a sawmill, carry a farm sheaf to the [windmill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/RackGrain.png), or [give flour to the baker](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Interiors/RackBake.png). You can collect unclaimed finished goods. A reserved item stays for its carrier. Incoming deliveries, full shelves or a full pack can block a transfer. Giving ingredients leaves the village’s production targets and recipes in effect.

The hall and each warehouse start with six blue chests. Two in the hall are permanent. Each cottage comes with a blue chest and a bed for each housing place. The woodcutter and sawmill each have one fixed outdoor store with the same shared capacity as a blue chest.

**Blue means public.** Choose **Open** on a blue chest to see [its own 24 slots](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageStores.png). Pick a stack in **Pack** to store one or the stack, or select a chest slot to retrieve goods. On [wide screens](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PublicChestWide.png) both grids appear together. On phones switch between **Pack** and **Chest**. Meals, trade and workers spend these same supplies. The forge can smelt public ore. Storing fresh grain or logs returns seed once. Reserved planks stay with the village. **Pack → Hall stores** still shows the combined supply at the gate.

**Red means private.** Select an empty movable chest and choose **[Make private](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PrivateAccess.png)**. Use **Open** to put items in this particular chest’s [24 slots](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RoomChest.png). Only Runa can retrieve them here. Villagers cannot spend them. Empty the chest before choosing **Make public**, removing it or demolishing its building. Your personal locker at the camp or hall entrance stays separate.

The warehouse loading doors show up to 24 items from its own public chests. A single ochre rail beside the warehouse or hall door means that building has no public storage space left. A partial stack still takes matching goods. Private chests never count. Bread on the hall benches comes from the whole village, even when the hall itself is full. Check **Overview → Food → Goods** for village totals.

Each floor you can furnish has space for up to nine pieces in addition to the fixed equipment. Choose **Build chest** or **Place bed**. Inside the hall and mill you can tap the floor to adjust the preview. Outside, confirm to use the available space. **Cancel** leaves the building unchanged.

- Each bed occupies two squares by three. Place up to two in a turf cottage, four in a family cottage, six in a longhouse or two per loft floor. Tap one and choose **Sleep**, then [confirm](captures/BuildingServices/SleepPrompt.png) to advance to the displayed wake time. If you sleep after 03:00 and before wake time, you wake that same morning. Work, supper and the dawn review still happen. Cancel to stay awake. Rearranging furniture leaves capacity unchanged.
- **Build chest** costs one spare village plank on confirmation. New chests start public and cover two squares side by side. Select the chest, then **Done** to return to the building controls.
- Empty a chest before changing its access or removing the chest itself. Choose **Remove** to free the floor. Leave the doorway, your feet and a path to each square clear. A same-build reload returns you outside with the layout saved.

### Happiness and warnings

Open the day report to see each villager’s happiness. A bed is worth 50 points. Keeping up with supper is worth another 50. At 100%, village construction, forestry and workshop jobs take about 15% less time. This stacks with tools and practice. Travel, personal actions and the cost of goods stay the same.

Open **Clock → Suppers** in either role. [Compare two evenings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/SupperTable.png) beside each resident’s current cottage. Bread every night keeps the standard 15% reduction for a fed, housed worker. A different food group from the previous supper adds five percentage points. Smoked fish tonight adds another five. With a plain home and no gathering, bread followed by smoked fish gives 25% less job time. Fresh fish followed by smoked fish gives 20% because both count as fish.

The village rotates the portions it used among the people who ate. Children and those who missed supper keep their priority. The packed first meal and a missed supper break the variety streak. New meals affect the next jobs. Returning to bread costs no happiness and creates no warnings. Cold homes can pause the entire bonus during the heating trial.

Tap **Comfort** to see how much work time each neighbour saves. A furnished cottage adds five percentage points. Sharing a loaf at the tavern adds five more until supper. With both and a varied smoked meal, a warm, fed and housed worker can save 35% on the work step. Travel takes the same time.

**Developer scenario.** Try one plank in a temporary valley. The woodcutter and sawmill start paused. Choose a table, wait for delivery, then check **Clock → Suppers → Comfort**. Or try two more beds and visit the square. Extra beds leave room for newcomers. They still need food. Reload the trial link to start again. Your ordinary valley stays separate.

Tap a neighbour’s [percentage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WorkList.png) in either view. [Marta’s example](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/WorkTime.png) shows how a bed, supper, variety and smoked fish cut the work for a new furniture set from 21 to 15.75 seconds at 1×. Walking still takes just as long. Opening the Great Stave Hall adds five points, or ten on the day the bell rings.

In Village, follow the suggestion to check essentials or explore an improvement. If you have a carpenter and a plain home, the [workshop](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/HomeOrder.png) opens with that home selected. Confirm the order there. Runa can read the same breakdown.

A toast gives each guest one chance to delay a warning or departure at the next dawn. Hunger and earlier warnings remain. After that help is used, another toast can only help once the guest has spent a dawn fed and housed.

At dawn, a missing bed or missed supper adds a [warning](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Warnings.png). **Three warnings still leave a full day to help.** Finish a cottage and make sure there is enough bread for supper. A fed, housed villager clears all warnings at the next dawn.

From the fourth unhappy dawn, at most one idle or sleeping villager [leaves](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Departure.png) each morning. Runa stays. At least two residents remain. A departing mayor hands over to an available resident. The hall gets the contents of the pack, recovered seeds, ore and the materials from recycling the tool. There are no new arrivals yet.

### Decorate the village

In **Village → More → Decorate**, choose a group and a [piece](captures/Decorations/Pieces.jpg).

| Garden | Farm | Borders |
| --- | --- | --- |
| Flowers, flower tub, stone | Scarecrow, haystack, lantern | Fence, hedge, stone wall |

Tap open ground to preview one small square. Tap again elsewhere to move the preview. Choose **Place** to keep it. The same piece stays selected for the next square. For a [winding border](captures/Decorations/Wall.jpg), put matching hedges or stone walls side by side. They turn corners automatically. Leave gaps where you want paths. **Clear** removes one decoration at a time. **Done** returns to the village.

Decorations use no workers or stock. Hay is ornamental, the lantern glows without powering buildings, and borders leave walking routes unchanged. Lay roads and paint fields first to keep space for them.

## Play as Runa

Runa is the only character you steer. In **Village**, tap a villager or choose **Find** in their **People** profile to see their current job, condition, equipment and trade practice. Inspection keeps them on the job. You can still appoint a mayor, assign a forager and dispatch scouts.

Tap **Runa** at the top to return to her. Use the stick, WASD or arrow keys to walk. You and the other villagers can walk in eight directions, including straight across the screen. Walking leaves the meadow clear. Only roads you confirm appear on the ground and the adventure map. A gold marker shows the destination. On touchscreens, hold the boot at the lower left and slide it toward the direction you want to walk. Release to stop. The camera stays with Runa. Drag elsewhere to look around. Tap **Tools** at the bottom right for personal commands. Use **Find me** to return to Runa.

Most [building yards](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scale.png) span three walking steps on each side, or **6 × 6** garden squares. A warehouse needs four steps on each side. Rotate the plan to move its extra row and column. The front row stays open for roads and deliveries. Each square is half a step wide. Keep planted ground clear of building yards and roads. Choose **Sow**, tap open ground and confirm with **Plant**. Wait for Runa to arrive before giving another order. **Clear** removes one item.

Grain turns golden after 105 seconds at 1×. Harvested grain goes home automatically. After **Fell fir**, choose **To hall** or **Pack**. Pulling back preserves deliveries. Use **sickle → Garden** to have Runa gather wild seed, sow and harvest. Use **sickle → Auto harvest** for hand-planted crops. Farm workers also rotate between trips.

### Demolish a building

In village view select a building and choose **[Demolish](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Demolition.png)**. Check who will lose a bed or an assignment and what you will recover. The hall stays. If a red private chest still holds anything, use **[Visit chest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PrivateDemolition.png)** to guide Runa to the door. Take the belongings into her pack before trying again. Blue public chests can stay full.

Confirmation releases the staff and beds. A [worker](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Dismantle.png) takes down the roof, walls and foundation. The site stays blocked until the last stage finishes. **Cancel build** skips those stages on an unfinished site.

All paid planks and stones, public contents and workshop stock wait [by the gate](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Salvage.png). Workers collect them automatically. Materials become spendable when delivered to public stores. For example, dismantling a family cottage returns two planks and one stone once the loads arrive. Tap the pile and choose **Walk to crate**, then **Pack** to take an unclaimed item yourself. A carpenter can reuse a recovered furniture set. If public storage is full, tools wait for space.

![One parcel with grain, flowers and a fence](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Planting.png?raw=true)

### Find seeds and grow a grove

You start with four grain seeds and three fir seeds. Check [Hall stores](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PackStores.png) in your pack or [Goods](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Seeds.png) to see the shared supply. **Plant** and **Plant fir** each spend one matching seed when you arrive. Changing your mind on the way costs nothing. Grain needs one garden square, a fir needs a full walking step. A young fir takes 157.5 seconds at 1× to mature.

Tap **Actions → Tools → Gather** to preview a known patch. Confirm **Gather** to approach it. Your villager must reach the patch to collect it. Each of the seven starting patches pays once. After the last one is picked, a new patch can grow at dawn on reachable clear ground. It stays there until someone gathers it. Longer trips yield more grain seeds. Each patch gives one fir seed on either bank.

Choose **[Fell fir](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Chopping.png)** and pan down from the hall to the three managed firs. Tap a **Fell** marker and confirm. Without an axe, felling takes three strikes. On the [last strike](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirCut.gif) the trunk tips over and wood chips scatter. Reduced motion skips the fall and chips. Deliver the log to return a seed. Harvesting grain also returns a seed with the load. Unmarked background trees are scenery.

A planted fir grows through [four stages](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirGrowth.gif). The seedling becomes a sapling after 52.5 seconds at 1×, a young fir at 105 seconds and a mature fir at 157.5 seconds. Only mature firs can be cut.

### Follow a log

An [empty shed](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackEmpty.png) stays empty while the cutter walks back. Each delivery adds [one real log](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackOne.png), settling from the centre out. At [18 logs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/RackFull.png) cutting stops until someone takes one.

In [Village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageRack.png), tap any completed woodcutter. **−** and **+** set the hauling crew for the whole village. One villager starts on duty. When a sawmill needs a log and hall stock is empty, the hauler collects one from a stocked shed and walks it straight to the mill. With [Handcarts](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Handcart.png), one hauler takes two logs if the second is free. A second mill keeps its booked log. Set the crew to zero to finish current trips and stop new ones.

**Why has the mill stopped?** Select the sawmill and open **Supply routes → Planks**. If it says [Storage full](captures/MillQueue/Full.jpg), check the hall before hiring another hauler. Free a whole slot by using or selling the last item in a stack. Check the [same shift](captures/MillQueue/Released.jpg) for new deliveries. If logs are scarce instead, compare the [woodcutter’s shift](captures/MillQueue/Trained.jpg) and how much the hauler brings each trip. Marking a road leaves walking speed unchanged.

As a [Resident](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentRack.png), tap a nearby woodcutter, then **Take log** or **Stack log**. With a log in your pack, tap a sawmill or warehouse, come within range and choose **Deliver log**. A mill holds one input. Warehouses share village stock. Keep your log for a mine brace or give it to the hall for forge fuel.

In Village, open a completed woodcutter or forester’s lodge and tap [**Staff**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ForesterStaff.png). Use the arrows to choose a neighbour, tap **Assign**, then **Done**. **Automatic** returns the job to the available crew. Replacing someone leaves the current trip intact. A named cutter can help elsewhere when the rack fills and returns when space opens. Suspending the workplace releases the appointment.

For a standing orchard, select **Apple** (210s at 1×). Automatic cutters leave it alone unless you mark it for cutting. For acorns or pine resin, plant **Oak** or **Pine** and use **Protect** on those cells. Leave the planting order active so the forester can collect from the mature trees. Outside winter, apples and acorns join berries as foraged supper portions. Pine yields resin year-round. The hall holds six resin. A charcoal kiln automatically uses one when starting an ordered batch for a 25% shorter burn. Each tree yields at most once per day. Picking costs no seeds.

Choose **Cut areas** at a woodcutter to mark land for every shed and for Runa’s automatic work. The panel separates available stores, racks, logs used today, cuttable timber and growing yield. Next maturity estimates assume 1× speed and exclude hauling. Confirming **Cut** limits harvesting to those areas. **Protect** prevents even a personal cut and removes that cell from the cutting plan. Use **Unprotect** to lift protection. **All areas** lets cutters work anywhere again while still respecting protection. A planting plan can overlap cutting or protection. Existing marks appear smaller than the pending selection. Reset clears the preview. Cancel leaves all confirmed orders alone.

A **woodcutter** only cuts mature trees. With planning delegated, the mayor can order a school after the sawmill and first homes, save a plank for a lodge and mark a grove at a lodge the mayor ordered. A founding village begins with four planting cells and can expand to nine with demand, people and seed supply. A shortage favours birch. Editing the planting plan takes it out of the mayor’s hands. When managing learning yourself, buy **Forestry** in the Book of Knowledge for 30 points. A forester needs a marked grove, an available worker and seeds. If the last tree is gone, plant a fir by hand or gather a seed patch first. Farms draw from the same grain seed supply as your garden. A sown field can finish after a suspension.

### Leave someone in charge

**You can plan every building and still leave daily work to the villagers.** While you play as Runa or manage the village, two founders can share an automatic hauler to run a loaded sawmill. A named hauler keeps their assignment. A forester can put a depleted, marked grove ahead of routine quarry work when seeds are available. Foragers use your population goal to decide whether to gather extra berries for a newcomer.

When supper will run short, the mayor can bring the first bakery forward before ordering the forestry school. The village needs flour, available workers and enough building supplies left for the school and lodge. The mayor checks the walk, building work and first batch against supper. If a later review still leaves enough time, or even an immediate start would be too late, the school keeps its place. A player order takes precedence.

The mayor turns new buildings toward nearby streets or the hall. Lay a road beside a clear plot to encourage a row of houses. Homes favour other homes and some distance from noisy mills and quarries. Sawmills favour woodcutters, windmills favour farms, bakeries favour windmills and schools favour the square. The mayor can still use another plot if space is tight. Buildings you place keep the direction you choose.

<a id="orchard-cousins"></a>

**The orchard cousins.** In River Meadow, follow the fifth rumour as Runa and take the apple seedling. Two cousins need a log to mend their cart. You can [leave and come back](captures/TrailFamily/BrokenCart.jpg) or choose **Give 1 log from pack**. The hall keeps its timber. Look for [the same pair at the square](captures/TrailFamily/FamilyOffer.jpg) on the next family morning with room for them. The repair works even before you found a village.

From day two, a carpenter and an apprentice can bring their cart to a free square every fourth morning in a founded village with at least six neighbours. Tap the square to offer the cousins a shared home, shelter them for two more nights or wish them safe travels. They leave at dawn if you do nothing. Permanent admission needs two beds together and enough food for everyone. The carpenter takes 20% less time on hammer work. The apprentice starts with one level of practice. Only you can welcome the pair.

When both beds and supper are ready, the offer names the cottage. Choose **Offer a home together** during the day as planner to follow the carpenter if there’s time for the walk. Close the card to look around without interrupting them. Look for painted shutters and flowers under the windows. The neighbour book shows who lives together and where they met. If you welcome them as Runa, you keep control of her.

The mayor still works ordinary jobs. You can appoint a mayor when you first see your village or anytime later. Continue remembers your choice. The mayor orders timber and food workshops, builds a square with a 32-bed goal and welcomes individual visitors when a bed and supper are available. Larger homes, a forager, a school, a forester’s lodge and a fisher hut follow as land, staffing, materials and study allow. Change the target or stop expansion in **Meals and homes → Families → Growth**.

While you play as Runa she waits for your instructions, even if you leave the controls alone. In Village view, after eight idle simulation seconds in a founded village, she can fish for supper or cut timber. Food comes first when supper is short. Otherwise she helps an open woodcutter with low logs before stocking more fish. Select Runa to interrupt a walk or unfinished cut. If she already has a log or fish, she finishes that delivery and waits. Her personal supplies stay in her pack.

The mayor chooses projects and clear yards as the village grows. Zoom out to [watch the village grow](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Growth.png) without changing who’s in charge.

Open **Actions → Tools → Village life → Mayor** as Runa or **More → Mayor** in Village. Choose [**Pause planning**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MayorProfile.png) to stop new mayor orders while you place your own. Runa stays under your control and workers keep their jobs. [**Resume planning**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PlanningPause.png) lets the same mayor continue, even after saving and restoring. Workshop priorities stay in effect until you change them.

**Take charge** ends the appointment. During a pause the same action is called **Dismiss mayor**. Choose [**Appoint mayor**](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MayorVacancy.png) to start a new appointment. To choose a specific mayor, open **People**, select a villager, choose **Find** and tap **Appoint mayor**. Cancelling or demolishing leaves the mayor in charge. The mayor may replace it later. You can place one immediately on clear ground.

### Packs and tools

Runa keeps a [24-slot pack](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Pack.png) across jobs and role changes. Tap **Pack** or press **I**. Scroll the grid with a swipe, mouse wheel or the brass scrollbar. On desktop the first six numbered spaces double as [six quick slots](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/QuickSlots.png). On touch screens, the pack hides those key labels and keeps the quantity on each stack. In River Meadow, open Pack to change equipment or press **1–6** on a keyboard while in the world. The phone controls keep Pack first, with nearby work above the shortcuts. Select a tool while idle above ground to equip it. Looking at supplies keeps your tool equipped. Walking never spends an item.

On a regular portrait phone the [Pack](captures/MeadowControls/Pack.png) fits all 24 positions in five columns. [Smaller phones](captures/MeadowControls/SmallPack.png) and [short landscape](captures/MeadowControls/WidePack.png) keep four columns and scroll. A teal line marks the equipped tool. A gold border marks the selection. In the solo phone Pack choose **Done** to return to the world.

In the [backpack](captures/MeadowControls/Stack.png), select a slot, choose **Move**, then select a destination to move, combine or swap. **Split** moves half a stack, rounded down. Logs and bread stack to 10, planks, stone, flour and ore to 20, and grain to 50. Each tool takes one slot.

At the hall, open [Hall stores](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PackStores.png) on a phone or use the right pane on desktop. Select a supply to see how much is free and how much you carry. Take one or the amount shown. To give a single stack, select it in your pack. **Deposit all goods** shows the total before you confirm with **Give all**. Your tools stay in your pack. Fresh grain and logs return seeds once. Planks reserved for timber production stay at the hall.

**Private storage.** At the [camp or hall entrance](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChestGate.png), choose **Pack → My chest** from any angle. Runa has a [private 24-slot chest](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PersonalChest.png). On a [phone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ChestPhone.png), switch between Pack and Chest. Each side shows how many slots are occupied. Select a stack and check the arrow before storing or retrieving one or the displayed amount. Select an equipped tool and choose **Unequip first** before storing it. Retrieved tools keep their upgrades. Select one in the pack to equip it again.

A private chest keeps fresh logs with their seeds. **Give** at the hall returns the seed. Village workers cannot spend private items. A permanent departure returns belongings and tool materials to the village.

**Crafting.** Open **Pack → Craft** anywhere to [browse recipes](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperBook.png). Choose a tool to see [its cost](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PickaxeRecipe.png). **Pack** and **Hall** show what each will contribute. **Short** shows how many you still need. Retrieve any chest supplies first. At the entrance, confirm the craft to pay and equip the result. If the supplies have changed, refresh the cost and review it again.

An axe or pickaxe costs one plank and one stone. A hammer costs two planks. The camp protects its planks until the hall is built. Choose an ingot to unload ore and smelt at the hall. Choose **Recycle tool** to reclaim the equipped tool’s materials.

**Your first copper pickaxe.** Equip a basic pickaxe before choosing **Map → Walk to gem mine** and entering at the arch. Look for copper on level one and gold on level four. Choose **Mine copper** with room for two ore. Moving cancels the swing. Each pays out once. You can also choose copper in the quarry, sharing the remaining seam with iron, or [buy ore for four coins each](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperTrade.png) under **Trading post → Ores**. Purchases go to village stores.

At the hall, open **Pack → Craft → Copper ingot**. Unload any packed copper. [Choose a batch](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperSmelt.png) and smelt two copper ore and one hall log per ingot. Equip a basic pickaxe and choose [Copper pick](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CopperUpgrade.png) to spend one ingot. Mining takes 7.875 seconds before practice bonuses. Exchange the pickaxe with a worker at the hall to shorten their quarry processing time by 25%. Travel takes the same time. You can go straight to iron, or reforge the copper pickaxe using one iron and recover the copper.

**Choose a fitting.** Any grade of working tool can take one fitting. Choose the equipped tool in **Pack**, then open **Craft** at the hall. Unload the ore on its ingot page. Choose a batch, smelt it and return to the recipe list to fit the tool.

| Fitting | Ingredients per ingot | When to choose it |
| --- | --- | --- |
| [Brass grip](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BrassRecipe.png) | 1 copper ingot, 1 zinc ore, 1 hall log | An axe, hammer or pickaxe takes about 20% less working time. Travel time stays the same. |
| [Gold inlay](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GoldInlay.png) | [2 gold ore and 1 hall log](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GoldRecipe.png) | Pickaxes yield one more ore on a full swing if there’s room. A quarry worker cuts two stones per batch and leaves the second for another trip. |

[Mine zinc from level two and gold at level three](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/GoldQuarry.png). Bring two logs to descend twice. All four metals draw from the same seam on each level. The trading post sells zinc for three coins and gold for nine per ore. Exchange tools at the hall to share the benefit. Fittings survive reforging. Recycling dismantles the tool and returns its fitting as an ingot.

Open **Pack → Skills** to [compare trades](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Practice.png). Finish three buildings alone (fewer with a [teacher](#crews-and-storage)), fell three firs or complete three mining swings to become skilled in that trade. Skilled workers cut about a tenth off the work time. Practice stays with the person when they change jobs. For building and forestry, available workers with the right tool get first choice, then experience breaks ties.

At the hall, select a neighbour who is available there to [give, take or swap tools](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Exchange.png). Iron stays with the tool. Packs stay with their owners. Try giving a neighbour an iron hammer before ordering a cottage.

### Charcoal and iron

If you need just one iron, the [hall forge](#mine-and-refine) takes two ore and one log. For a steady supply, research **Metalworking**. Choose **View both workshops** and [build the pair](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MetalBuild.png) for one plank and one stone apiece.

1. Select the [charcoal kiln](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CharcoalKiln.png) and choose **Fire kiln**. A worker brings one log from the hall, fires the kiln and carries two charcoal back.
2. Unload ore at the hall. Select the [blacksmith](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Blacksmith.png) and choose [Smelt iron](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/IronOrder.png). A worker takes two ore and one charcoal to the forge and returns one iron to the hall.
3. Order another smelt with the remaining charcoal. Four ore now cost **one log for two iron**, half the timber of the hall route. Allow time for the work and both trips.

The blacksmith works outdoors. As Runa, walk to the forge and select **Add 2 ore** to fill the open bin in pairs, up to six ore. Open **Workplace** to order one smelt or queue two or three when supplies allow. Each smelt costs two ore and one charcoal. Villagers fetch missing ore from the hall for queued orders.

When the blue chest opens, choose **Take iron**, then **Give** from your pack at the hall. If you leave the bar, a worker carries it back. Cancelling a queue stops future batches. Material already in the bin stays there.

With **Nature sounds** on, move close to hear the [log catch in the kiln](captures/WorkShifts/Ignition.jpg). Listen for the [hammer striking iron](captures/WorkShifts/Impact1.jpg) as sparks fly. The ring stops when the [bar is ready](captures/WorkShifts/Output0.jpg). With reduced motion the hammer stays raised and quiet.

The smith puts on a leather apron, grips the iron with tongs and works the treadle. Rotate the plan to put the left side of the open front beside a river. **Waterwheel** in the placement preview means a batch takes three quarters of the hand-powered work time. From Village view, select the finished forge and choose **Fit motor**. One gear and one wire connect the drive. With 10 local power it works at twice hand speed. If power drops, the smith keeps working with the wheel or treadle. Recover the motor between batches. Every drive needs a worker and the same ore and charcoal.


Each order runs once. Cancel a waiting order or suspend a working shop to send its worker home with the unspent materials.

### Village copper and parts

After Runa founds a village in River Meadow, switch to **Village**. Finish a woodcutter and sawmill, then build a quarry. With only Marta and Erik, prioritise quarry construction and use **Orders → Work first** there if both villagers are busy. Select the **quarry → Mine copper**. A worker finishes any current stone trip, then brings copper home one piece at a time. **Orders** starts with a target of two copper in public stock. It refills after spending. Choose **Cut stone** after the first pair to save the remaining ore for later. All quarries and Runa share the six units on the first mine level.

Select the **village hall → Bench**. Tap the copper ore row to inspect the seam or tap **Smelt**, **Draw** or **Carve** to order one batch. The smaller line shows the cost and the right column shows current stock. Once the first pair arrives, turn off **Work first** so a villager can take the bench order.

Choose **Inspect parts** on the idle [hall bench](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Parts.png) to see the ore, ingot, wire and gear up close. The arrows cycle through models without spending supplies. Inside the hall, the [shelf above the map table](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Bench/Shelf.png) displays a sample of each material currently in public stock.

| Order | Public supplies | Result |
| --- | --- | --- |
| Smelt | 2 copper ore and 1 log | 1 copper ingot |
| Draw | 1 copper ingot | 4 wire |
| Carve | 1 spare plank | 1 wooden gear |

An order waits for supplies and a worker. Cancel while waiting. A hauler can bring a log from a stocked woodcutter once ore is ready. Heating logs and planks protected for the timber chain stay reserved. Check the bench for progress and finished parts. Wire now pays for power poles. Keep gears for future machinery.

### Power poles

During placement, check [pole span and device reach](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Power/390x844SpanPreview.png). A [device preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Power/844x390Shortage.png) highlights its nearest pole in gold. The reading describes that grid before placement. **Unmet** counts requested power the grid cannot deliver.

Open **Build → Power** and expand a plan to check its effect and cost. Choose **Manage grid** below the list for network operations. **Machines** leads to the hall workbench, engineering workshop and sawmill upgrades. **Networks** shows one connected line at a time. Compare [a supplied line](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/Grid.png) with [a separate line](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HybridFjord/Planning/SecondGrid.png).

In Village, open **Build → Power → Power poles → Place poles**. Tap clear, explored ground near a finished sawmill. Review the proposed wires, then choose **Place pole** to spend one spare public plank and one wire. One ingot supplies enough wire for four poles. Tap a different spot to revise the preview. **Cancel** clears it.

A pole reaches other poles up to eight tiles away. The grid favours short connections and avoids redundant loops. Each completed sawmill takes one lead from the nearest pole within six tiles of its centre. Separate grids stay separate even if both reach the same mill.

To move a post, tap it in **Power poles**. Check the remaining links, then choose **Remove pole** to recover both materials. Make space for the plank in public storage first. **Done** returns to the village.

### Wind power

For a compact first circuit, draw **four wire** from one ingot. Start with **six spare planks**, carve two into gears and keep four for construction.

1. Place one pole within six tiles of your finished sawmill.
2. Select **Build → Power → Wind turbine → Place turbine**. Tap clear ground within six tiles of the same pole. The tower takes three planks, one gear and two wire. Keep three tiles between towers on the same row for the blades.
3. Select the sawmill and choose **Drives → Install motor** for one gear and one wire. Keep a log and a worker available.
4. Open **Motor · Grid** to compare local supply, demand and power in use. Each running motor needs 10 power. Wind varies every two game hours between calm, breeze (10) and strong wind (20). Separate grids cannot lend power.

The motor can halve ordinary hand cutting time. The faster existing drive wins, so Millwrights do not draw power for work they can do just as quickly. Losing wind or a connection during a cut leaves the operator working at ordinary speed. The drive panel names the sawyer. A motor doubles treadle speed or runs at 1.5 times the waterwheel’s speed. Check [Marta on the motor](captures/Sawyer/Motor.jpg) and [her return to the treadle](captures/Sawyer/Fallback.jpg). The grain windmill is independent.

Each sawmill holds one log on the saw and up to four more on the rack. Finished planks wait on the opposite side. Select **Motor · Grid → Install feeder** to automate the same building. Finish the current job and clear the output first. A feeder needs 2 gears, 1 brass ingot and 1 wire. With 10 power it makes two planks per log in 40 powered ticks (7 seconds at 1×). If the grid fails, the panel shows [how far the cut got](captures/Sawyer/Held.jpg). Restore power to finish the same log. Haulers still deliver logs and collect planks. Clear the output before another cut. Use **Feeder · Grid → Recover feeder** to return to staffed work.

Recover an idle motor before demolishing the mill. Select a tower with the turbine tool to recover it and its components. [Electrical roadmap](openspec/changes/electrify-village-workshops/tasks.md).

### Powered equipment

In Village, open **Build → Power**. Choose a source, battery or engineering workshop and press its placement button. Tap clear level land. Check the preview for a lead to a pole within six tiles of the placement point. Tap **Build**, then tap the equipment on the map whenever you want to check its grid, give an order, suspend it or recover it.

| Equipment | Cost in addition to one wire each | What to try |
| --- | --- | --- |
| Engineering workshop · 2×2 | 3 spare planks, 1 gear | Draw four wire from an ingot or carve a gear from a spare plank. Wait for a villager to arrive. Processing takes half the hall time by hand and a quarter on power. |
| Battery bank · 1×1 | 1 spare plank, 1 zinc ore | Each cell holds 120 power-hours and charges or discharges at up to 20 power. Tap **Add cell** to stack up to three cells on one tile at the same cost per cell. |
| Log generator · 2×2 | 2 spare planks, 1 gear | Order two logs. Haulers respect the village heating reserve. Backup runs only when wind and batteries fall short. One log supplies 20 power-hours at up to 20 power. |

Watch the engineering bench from the front. Both spindles are fitted when it is [idle](captures/WorkShifts/EngineerIdle.jpg). Order wire and only the [copper reel](captures/WorkShifts/EngineerWaiting.jpg) stays in place. A [single rail](captures/WorkShifts/EngineerMissing.jpg) means the input is missing. [Crossed rails](captures/WorkShifts/EngineerClosed.jpg) mean you suspended work. The reel or [wooden gear](captures/WorkShifts/EngineerCarving.jpg) turns once the engineer starts. Listen for a final clack as the parts go straight into shared stock.

On a generator or boiler, an [ochre rail](captures/WorkShifts/GeneratorNoCrew.jpg) across the rack means a fuel order lacks a hauling crew or spare timber. Tap the machine to [check the reason](captures/WorkShifts/BoilerShortage1280.jpg). Homes keep their heating reserve. [Crossed rails](captures/WorkShifts/BoilerFullStop844.jpg) mean the machine is suspended. Listen for the knock as a [carried log](captures/WorkShifts/GeneratorCarry.jpg) reaches the rack. A cold machine under load can [start burning it](captures/WorkShifts/BoilerBurning1280.jpg) immediately.

The grid powers automatic feeders first, then staffed sawmill motors, then engineering. Wind supplies the grid before batteries and ordered fuel. The grid estimate assumes steady demand and wind and excludes fuel. With no wind, a single full cell can run two feeders continuously for six game hours. **Reserve 25% for feeders** keeps the bottom quarter of that stack for automatic cutting. Staffed drives can still work by hand.

Adjacent stacks on the same grid join with copper rails at matching heights. Each tile still needs a pole within six tiles. Neighbours on different networks stay separate. **Recover → Recover cell** returns one empty layer at a time. Discharge the top layer first. For generators, finish partially burned fuel before removal. Whole logs left in the generator return to public storage.

Look for a rail across the battery hatch or in front of a steam flywheel. [Crossed red rails](captures/WorkShifts/BatteryClosed.jpg) mean you suspended that machine. A [single ochre rail](captures/WorkShifts/EngineSupply.jpg) means supply is missing. Check the boiler and its logs for a steam drive. A battery or dynamo needs a nearby pole and an open grid. A connected bank can stand empty or full without a rail. A [ready engine](captures/WorkShifts/EngineIdle.jpg) waits quietly until a workshop needs it. Listen for a short clack as the wheel starts.

### Steam works

Open **Build → Power** and scroll past the engineering workshop. Place each 2×2 building separately on level ground. The preview shows nearby connections. The copper pipe carries steam. A belt carries motion from the mechanical converter to a fitted workshop.

| Plan | Full cost | Use |
| --- | --- | --- |
| Steam boiler | 2 spare planks, 1 gear | Select **Deliver 2 logs**. A hauler brings spare wood while protecting the heating reserve. Water is implicit. |
| Steam generator | 3 spare planks, 1 gear, 1 wire | Place within six tiles of both a boiler and a power pole. Supplies unmet demand on that grid after wind, eligible batteries and log generators. |
| Mechanical converter | 2 spare planks, 1 gear | Place within six tiles of a boiler and a sawmill or quarry. Works without poles. |

On a finished sawmill or blacksmith choose **Drives → Steam adapter**. Select **Steam adapter** on a quarry or **Steam** at the bakery or carpenter. **Fit adapter** costs one gear. Recover any electric motor first. Existing district drives keep their own equipment. A steam drive still needs a worker. If steam runs out, ordinary work continues. **Recover adapter** returns the gear when the workshop is idle.

A boiler supplies up to 20 power at once and each log gives 20 power-hours. Select **Twin · 2 planks + 1 gear** to add a second vessel on the same pad. This increases the rack to four logs and the output limit to 40. Order up to two logs at a time. Staffed mechanical jobs draw 10 each before electricity generation. Connections use the nearest source within six tiles, keeping the earliest placed on a tie. A suspended source stays connected. Select a converter and choose **View linked boiler** to check fuel or resume it. Recovering a boiler returns whole logs and loses any leftover heat.

### Electric city

**Developer proof only.** Use the Electric city fixture in the [scenario proof](#developer-village-scenarios). In Village view, open **Build → Power → Manage grid → District**. The four equipment buttons move the camera. This trial stays separate from ordinary settlements.

- **Waterwheel** supplies 20 power even in calm weather. Compare **Stop wheel** and **Start wheel** with the Networks tab. The riverside sawmill devotes its shaft to generation while sawing is suspended. Resume sawing there to switch uses.
- **Evening lights** draw 1 power per pole lamp and 2 per family cottage after sunset. Try **Test blackout** at night and close the panel. This cuts supply across the trial, including batteries and backup. Reopen District and choose **Restore power**.
- **Grain mill and bakery** use 10 power each while processing. Workers process twice as fast with a motor and keep working by hand without it. Hauling and batch sizes stay the same.
- **Cold store** uses 6 power to protect four fish in the warehouse. A full buffer lasts two game hours without power (70 seconds at normal speed). Restore power before it runs out to recharge it. **Send fish to village** transfers the remaining catch once and stops cooling. Only this sample can spoil.

Try these other experiments in the temporary village.

1. Follow the timber road. Compare the feeder’s moving carriage and rollers with the staffed sawmill. Check the log rack, boards and incoming haulers before adding another mill.
2. Follow the poles from the three turbines to the workshop. Order more gears or wire, then check **Build → Power → Manage grid → Networks** to see how much electricity the active jobs use.
3. Tap the two-by-two battery block. Each stack starts two cells high. Add a third cell or toggle its reserve. When the wind drops, watch the gauges fall. Stop the waterwheel and suspend the banks during calm weather to test the fueled generator.
4. Remove a pole, check the separate networks, then reconnect them. Exit and reopen the trial to restore the initial equipment and stock.

One pole, one turbine, one motor, a feeder, a workshop, a generator and a single battery cell take eight wire altogether. Reserve a third copper ingot for brass. Extra poles need more wire.

### Mine and refine

For a guided trip, choose **Actions → Tools → View and help → Tutorials → [Iron tools](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/IronLesson.png)**. The prompts follow your supplies and equipment. Hide them with **×** or choose another lesson from Tutorials.

1. Equip a pickaxe. Once a quarry is running, pack a log and choose **Go to mine**. Your character walks to the quarry. The village clock keeps running in the [mine](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Mine.png).
2. A first haul takes 10.5 seconds at 1×. The three levels yield one, two or three ore per haul and hold six, twelve and eighteen ore respectively. All quarries share these deposits. Each descent consumes one packed log as a brace. When space or ore runs short, [chip one ore](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Chip.png) for the same time as a full swing. For example, chip the last ore when a deposit has too little for a full haul.
3. Choose **Surface** to leave for free. Leaving mid-swing cancels that swing. In **Pack**, open **Hall stores** on phones and choose **Walk to the hall**. On arrival, open **Craft → Iron ingot**. Unload ore and smelt two ore with one hall log into one iron.
4. Choose **Iron tool** and spend one iron to upgrade the equipped tool. Before training bonuses, a pickaxe now mines in 5.25 seconds at 1×, an axe fells in one strike instead of two, and an upgraded hammer cuts work on a turf cottage from 56 seconds to 42. Deliveries still take time.

### Settings and saves

On the web, the aurora and lantern lights move while the game loads. A gold star tracks the download beneath Runa’s blue cape. When the game is ready, daylight fills the valley. The title fades in first, followed by the menu buttons. Tap or click the scenery to show the menu immediately. Reduce motion and returning to the menu skip this sequence. Choose **Play**, pick Easy or Normal and start with a village or as Runa. If a settlement is saved, choose **Continue** or confirm **New valley** to open setup.

The guide and settings are available in the game. Detailed artwork arrives separately. A smaller version stays visible if an image takes longer to arrive.

If a download fails while you switch apps, return to the game and reconnect. The loading screen can retry once automatically. Tap **Try again** if the interruption continues. After 45 seconds without progress you can also keep waiting. Retrying reloads the page without clearing browser storage. A newer build still starts fresh.

For a bug report, include the version shown on the web loading screen, at the bottom of the [main menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening/Title.png) or under the Settings heading. For example, **v1.0.7** identifies **Valley 7**. Include your device and whether you were playing in a browser, from the Home Screen or in the Mac app.

Use **Goods** in Village or inspect the hall for stock, carried loads and materials held elsewhere. Build shows available planks and stone. Resident play hides village stocks.

[Settings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Settings.png) groups sound and controls. In play, save and restore are grouped under Checkpoint. [Phone view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Grouped/Settings.png). You can toggle music, nature sounds and reduced motion independently. *Lights on the Fjord* plays over the opening and map selection. On the Web, the first screen tries to start the theme while the game downloads. Use the speaker in the upper-right corner during loading or on the main menu. Tap the slashed speaker to enable music, including when a browser requires a gesture. Tap the speaker with sound waves to mute it. When the browser cannot determine an older Music preference, it waits for the game to read it or for you to choose. The theme fades into village music when you enter the world.

Entering the valley fades into a shuffled set of six original pieces. *Snowmelt* and *Across the Footbridge* bring soft piano, plucked strings and a whistle to *Rowan at the Ford*, *The Weaver’s Waltz*, *Turning Tide* and *Hearth Embers*. The first piece is random. When preferences are available, a new session opens with a different piece from the last session, including when you choose Continue. Each plays once per round, with 2.5 seconds of overlap between pieces. A full round takes just under six minutes.

Crossing into the mine fades the outdoor playlist into *Below the Hills*, a one-minute original instrumental loop created with Sound. Music controls the score, while Nature controls the drips and the trickle that grows louder near the pools on levels 2 and 5. Returning home restores the outdoor playlist. Follow the sound down a side passage and pause beside the deeper pool to see glowworms light up. Look for an earlier miner’s tally beside the seam. Four tiny black spiders climb the stone opposite the cart and hide when Runa approaches. They are harmless. Reduced motion hides the spiders and stops the ripples and shifting mineral light.

Listen for birds and wind, then pan to the river to bring the brook forward. Reduced motion also hides the chimney smoke.

Autosave runs every minute of simulation time. Save before closing a browser tab. Keep using the same browser and address to continue. **Every new build starts fresh.** Continue and restore work only in the same build on the same device and browser. Starting over replaces the current game.

The population limit is 32 residents plus Runa.

Each valley keeps two local checkpoints. If the newest is unreadable, the game tries the previous one. Clearing browser storage removes both checkpoints. A save warning means your latest changes may be missing.

| Key | Action |
| --- | --- |
| WASD or arrows | Walk outdoors as Runa. Toggle running with **Caps Lock** or hold **Shift** for the opposite pace. |
| Space | Pause or resume |
| B / R / G | Build / roads / goods |
| Esc or secondary click on map | Back |
| F3 / F5 | Frame and simulation readout / save in desktop player |

## Build and check

Use [Village Lab](Tools/VillageLab/README.md) to compare seeded villages, trace missed meals, try a recipe in isolation and replay results without opening Unity.

Run `dotnet run --project Tests -c Release -- --mayor-housing` to check street access and 40 days of Normal River Meadow with Runa occupied. Use `--growth` for the older Easy comparison with player invitations and a bakery shutdown, or `--hall-spacing` for arrivals at the full hall. The default suite includes both growth routes and the inhabited start.

Run `DOTNET_TieredCompilation=0 dotnet run --project Tests -c Release -- --crowd-profile` to time one simulated day in an opening village and the playable 32-resident test. Compare the state digests on the same runtime before comparing timings. See [measurements and remaining costs](openspec/changes/profile-crowded-simulation/tasks.md). These timings exclude rendering.

### Developer village scenarios

Run `dotnet run -c Release --project Tests -- --village-replay` to compare automatic routing, an explicit oven order and interrupted mayor planning with eight and 32 residents. For the same checks in the performance players, launch ProfileMac with `-villageProfile` or serve ProfileWeb on loopback port 8800 and run `node Tools/profile-web.cjs --villages`. Compare the 20 lines starting with `PROFILE village` in order. Each player checks an uninterrupted control against a save and reload in its own profile slot. Set `VALLEY_VILLAGE_SHOTS` to an existing absolute directory for Mac captures.

Normal Mac and Web players start or continue a real valley. Run `dotnet run -c Release --project Tests -- --scenarios` to check the fixtures and `--crowd-profile` for the eight and 32 resident workloads. The [Mac proof player](#build-and-check) with `-valleyScenario scenarios` opens the following villages directly, tests retry and returns to the ordinary checkpoint. The other “Try” examples in this guide are developer fixtures.

| Scenario | What to look for |
| --- | --- |
| [Established village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios/Established.png) | Four residents and six beds. Choose who plans new buildings while the village is paused. Start beside a farmer sowing, a harvester and a forager working the neighbouring berry patch. Watch the [field crew](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios/Harvest.png) or guide Runa. |
| [Electric city](#electric-city) | Twelve residents. Follow the road from the logging camp to two sawmills. Compare a staffed motor with an automatic feeder. Inspect the eight-cell battery block, engineering workshop, copper quarry and backup generator. The mayor’s expansion plans are paused. |
| [Steam village](#steam-works) | Twelve residents. Follow the copper pipes from two boiler houses to the green converters. Compare five staffed drives with an electric sawmill. |
| Building rush | Follow 32 residents as they tackle twelve construction projects. Look for the timber yard above the homes and the mill and bakery along the farms’ lane. |

Established village and Building rush have working fields. In [Building rush](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scenarios/Food.png), look for the two turf-roofed granaries and the nearby forager’s hut. Watch workers carry sheaves to the granary and baskets to the hut. A carrier brings the berries to the hall. Once the grain store fills, crews wait for demand.

For packaged frame, checkpoint and memory measurements use the [Building rush profile](openspec/changes/consolidate-valley/players.md). See the [resident costs and memory comparison](openspec/changes/trim-village-refresh/tasks.md). It starts 32 residents and 12 projects in Mac and Web development builds. Older measurements used sixteen small cottages. Record a fresh baseline for the eight-home layout.
See [Unity worker skinning](openspec/changes/skin-village-workers/tasks.md) for the pose comparison, frame times and memory trade-off.

See [Tune village production](Economy/README.md) to edit building costs, pack sizes, trading prices and workshop batches.

### Live Editor with Unity CLI

Use [Unity CLI](https://docs.unity.com/en-us/unity-cli/replace-mcp-server-unity-cli) for live Mac Editor work. Install Unity 6000.3.31f1 in the system or user Applications/Unity/Hub/Editor directory. Sign in to Unity Hub for registry downloads. Use a licensed Editor, Python 3 and `unity` on PATH (verified with CLI 1.0.1). Start the launcher from your worktree and leave it running until you close the Editor.

```sh
python3 Tools/unity_editor.py
```

In a second dedicated shell, run the exact `export UNITY_PROJECT_PATH=…` printed when the scene opens. Verify the path in `unity status` before sending commands. Stop on any failure.

```sh
unity status --json
unity command console status
unity command editor status
unity command editor set_auto_tick
unity command editor.playmode set_run_in_background
unity command editor.playmode start
unity status --until-ready
unity command job wait -- --condition '{"member":"UnityEngine.Time.frameCount","op":"changed"}' --timeout 10
unity command scene get_hierarchy
unity command capture game_view -- --source screen --output-path Builds/title.png
```

The [launcher](Tools/unity_editor.py) opens `Assets/Valley.unity` directly in this worktree and reuses its Library. It checks the Editor process and project path before opening the scene. The first import needs network access for [Pipeline](Packages/manifest.json). Leave both Pipeline runtime options off for players.

Edit files in place. Unity can reimport changes while it runs, and Editor edits affect the real worktree. Normal Editor saves and settings use a worktree-specific prefix. Moving the worktree gives it a new prefix. Keep the path bound for every command. The [game](Assets/Play/ValleyGame.cs) starts in Play Mode. Check the actual PNG under `$UNITY_PROJECT_PATH/Builds` since a capture can reuse an earlier frame. [Issue #301](https://github.com/mortenbroesby/beyond-the-hills/issues/301#issuecomment-8110787945) shows how to submit the live Runa controls.

Finish in the same shell. Replace 1 with the cursor from your initial console status. If setup fails, check Hub sign-in and the Editor log for package errors. The launcher stops its own Editor on readiness or scene failure.

```sh
unity command editor.playmode stop
unity status --until-ready
unity command editor.playmode set_run_in_background -- --enabled false
unity command editor set_auto_tick -- --enabled false
unity command console get -- --since 1 --level error
unity close "$UNITY_PROJECT_PATH" --if-saved
unset UNITY_PROJECT_PATH
```

Close the Editor before running a batch build in this worktree. Check `git status --short` for intentional edits. Keep the Library for the next launch.

### Packaged players

Build players from the source worktree with Mac and Web support installed. Use **Valley → Build Mac** or **Valley → Build Web** with the corresponding platform selected, and .NET 8 for independent simulation tests. Keep packaged checks separate from Editor captures. For unattended builds, close the source project in the Editor and set U to the Unity executable.

The Mac and Web commands select a versioned [Unity Build Profile](Assets/Settings/Build%20Profiles) explicitly. Inspect them in **File → Build Profiles** or with `unity build --list-profiles`. Use the Valley commands below for packaging so shader validation, versioning and output paths stay consistent.

| Command | Profile | Purpose |
| --- | --- | --- |
| `ValleyBuild.Mac` | Mac | Ordinary game without test or profiling entry points |
| `ValleyBuild.ProofMac` | Mac Proof | Scripted journeys with separate saves (`VALLEY_PROOF`) |
| `ValleyBuild.ProfileMac` | Mac Performance | Development player that measures Building rush (`VALLEY_PROFILE`) |
| `ValleyBuild.Web` | Web | Ordinary browser game for release packaging |
| `ValleyBuild.ProfileWeb` | Web Performance | Clean development export for Building rush (`VALLEY_PROFILE`) |

All five share the Valley scene and project settings. Both Web commands include the loading artwork and icon. Use the same platform argument for each variant and change the method name to select the profile. See [Mac checks](openspec/changes/try-mac-build-profile/tasks.md) and [Web checks](openspec/changes/adopt-web-build-profiles/tasks.md).

The commands below use the Hub-authenticated Editor and the checked-in project settings. Keep Valley first in the profile’s enabled scenes. A numbered build applies `VALLEY_RELEASE` only during export.

For a local Mac proof you can also [build directly with Unity CLI](openspec/changes/simplify-player-packaging/tasks.md). It can prompt for keychain access even in noninteractive mode. Use the Valley commands for releases because the direct build skips release numbering, shader checks and Web artwork.

```sh
dotnet run --project Tests -c Release
"$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod ValleyBuild.Mac -logFile /tmp/hills-mac.log
"$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget WebGL -executeMethod ValleyBuild.Web -logFile /tmp/hills-web.log
```

For generated .NET checks, run `dotnet restore Tools/SimulationProperties --locked-mode` and
`dotnet run --project Tools/SimulationProperties -c Release --no-restore`. Append `-- 1739` to replay the default seed or supply another unsigned seed. Failures print the property and counterexample. These dependencies stay outside Unity and the ordinary Tests project.

On the publisher Mac, Unity can hang during audio device discovery even with `-nographics`. If a process sample shows `AudioDriverPlugInOpen` in `AppleHDAHALPlugIn`, prefix the editor or player command with [`Tools/unity-batch.sh`](Tools/unity-batch.sh). The launcher hides that hardware plug-in only from the command and its children. Game audio stays enabled. It runs the command directly when the plug-in or the macOS sandbox tool is absent.

Open `Builds/Mac/Beyond the Hills.app`. The ordinary build excludes scripted checks. For an automated player run with separate saves and a visible graphics session, use the following command and check the log for `VALLEY PASS`.

```sh
"$U" -batchmode -nographics -quit -projectPath "$PWD" -buildTarget OSXUniversal -executeMethod ValleyBuild.ProofMac -logFile /tmp/hills-proof-build.log
"Builds/ProofMac/Beyond the Hills.app/Contents/MacOS/Beyond the Hills" -valleyProof "$PWD/Builds/Proof" -logFile /tmp/hills-proof.log
```

For the steam supply, twin upgrade and all five workshop drives, append `-valleyScenario steam`. The check starts a Meadow village with materials, exercises placement and hauling, supplies a wire order and restores both drives. Use `-valleyScenario steam-film` to capture the generator, sawmill and quarry under load in separate staged villages.

Use `-valleyScenario furnace-contacts` to compare the kiln charge with hand, water, electric and steam hammer strikes. For the blacksmith, append `-valleyScenario forge` for the four staffed drives, grip and impact checks, reduced motion, outdoor-only access, motor controls, the ore bin, queued deliveries and shared iron collection. Use `-valleyScenario forge-motion` for 24 fps stroke frames.

For the solo start, append `-valleyScenario meadow` to follow Runa from a temporary stop through fishing, cooking, a favour, building, invitation and recovery.

For a focused check, append `-valleyScenario population` (eight arrivals, full supper, recovery and both roster pages), `-valleyScenario square` (five cottages, invitation, personal welcome, restore and supper for nine), `-valleyScenario orders` (workshop preferences, targets and restore), `-valleyScenario millstory` and `-valleyScenario mill-yard` (repair with reclaimed or woodcutter timber, recover a flour order and deliver it to the hall), `-valleyScenario fuel-rack` and `-valleyScenario boiler-rack` (follow fuel through recall, recovery, delivery and a cold start), `-valleyScenario winding` (order wire on wind power, interrupt the batch, then carve a gear by hand), `-valleyScenario busy-shift` (mix overlapping tool sounds, then watch a 32-person building rush from eight angles), `-valleyScenario power-signals` (compare active, idle, isolated and suspended machinery in Steam village and Electric city), `-valleyScenario home-fittings` (watch all four homes fill, order a table, reload during delivery, inspect the household and cancel demolition), `-valleyScenario service-work` (follow a furniture order, shared meal and school attendance from the street into each room), `-valleyScenario outdoor-work` (follow berries, apples and a trout from the work site to delivery), `-valleyScenario workshop-stops` (compare missing logs, suspension, recovery, cutting and replacement, then inspect all eight yards), `-valleyScenario trade-contacts` (listen for an axe, saw and quarry load through pause, mute and recovery), `-valleyScenario trade-shift` (fishing, timber, quarry, building and forge handoffs), `-valleyScenario bridge-margin` (try the closest legal cottage, reload and cross), `-valleyScenario trace-load` (select the sack, close the bakery and restore the return), `-valleyScenario trace-supply` (found as Runa and [check outstanding deliveries](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#delivery-inspection-within-321)), `-valleyScenario bread-count` ([pause at each food transfer](openspec/changes/archive/2026-12-31-grow-river-meadow-life/tasks.md#checks-within-312), divert a cart and reload), `-valleyScenario supper-plates` (mixed portions, shortage, packed food and a loaded porter), `-valleyScenario bread-work` (follow a milling and baking shift inside and out), `-valleyScenario grain-bind` (pause, interrupt and restore a harvest), `-valleyScenario haul-bay` (see the hauling crew change during a flour delivery), `-valleyScenario food-cart` (compare a flour delivery before and after Handcarts), `-valleyScenario bread-shift` (five minutes of production without menus), `-valleyScenario gem-mine` (descent, hidden ladders, discovery, recovery and sales), `-valleyScenario quick-village` (appointment on arrival and checkpoint recovery), `-valleyScenario place-hall` (Runa calls the cart and keeps control), `-valleyScenario scenarios` (Established village choice, Retry and protected saves), `-valleyScenario mayor` (both mayor handoffs, restore and supper comparison), `-valleyScenario dialogs` (retained title controls, guide navigation, Settings, confirmation guards and opening), `-valleyScenario residents` (resident controls and crops), `-valleyScenario crops` (Runa’s crop choices, short row and basket restore), `-valleyScenario carrot-lift` and `-valleyScenario potato-lift` (interrupt and restore a root harvest, then follow the basket to the gate), `-valleyScenario roots` (farm orders, carrot and potato delivery, recovery and a staged comparison of mature beds), `-valleyScenario public-stores` (follow a bread cart to the last public space, restore, then withdraw goods), `-valleyScenario yard-stops` (supplies, suspension and all four building facings), `-valleyScenario trestle` (construction sounds, interruption, recovery, demolition and three builders), `-valleyScenario crew` (construction and warehouse capacity) or `-valleyScenario studies` (school and production). Use a separate capture directory for each run. Expect `VALLEY SCENARIO PASS` followed by the name. An unknown name fails. Keep the full proof for integration, including shared setup across [scenario chapters](Assets/Play/Proof).

For dedicated development builds, see [Profiling a busy valley on Mac and Web](openspec/changes/measure-valley-runtime/baseline.md).

For browser input checks, serve the ordinary Web build with `python3 -m http.server 8819 --bind 127.0.0.1 --directory Builds/Web`. With Chrome and `playwright-core` available to Node, run `node Tools/settings-web.cjs` and `node Tools/screens-web.cjs`. They use fresh browser contexts for mouse and emulated touch. Inspect the screenshots under `Builds/SettingsEvidence` and `Builds/ScreenEvidence`, including scrolling, placement and the return to village services. The tests compare visible regions and cannot judge every label or layout.

Serve the web export over HTTP. On a trusted network, run `python3 -m http.server 8874 --bind 0.0.0.0 --directory Builds/Web` and open the Mac's LAN address on port 8874. Check both phone orientations. The WebGL player shares the Mac game's C# and art. There is no native iOS package or cloud sync.

## Captures

**River Meadow at two scales.** In ProofMac, append `-valleyScenario places` to capture a paused spring village at eight angles in 45° steps. The camera records the ground without the toolbar. Compare the [bridge at 45°](captures/MeadowPlaces/CrossingClose45.jpg) with the [street at 315°](captures/MeadowPlaces/StreetClose315.jpg). The road was placed by the village.

| Place | Close | Village |
| --- | --- | --- |
| Meadow | [Close](captures/MeadowPlaces/MeadowClose0.jpg) | [Village](captures/MeadowPlaces/MeadowVillage0.jpg) |
| Woodland | [Close](captures/MeadowPlaces/WoodlandClose0.jpg) | [Village](captures/MeadowPlaces/WoodlandVillage0.jpg) |
| Crossing | [Close](captures/MeadowPlaces/CrossingClose0.jpg) | [Village](captures/MeadowPlaces/CrossingVillage0.jpg) |
| Street | [Close](captures/MeadowPlaces/StreetClose0.jpg) | [Village](captures/MeadowPlaces/StreetVillage0.jpg) |

**Solid buildings** · [Riverside wheel](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Wheel.jpg) · [All four bearings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MillBearings.gif) · [Treadle saw](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-TreadleMill.jpg) · [Hall](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Hall.jpg) · [Woodcutter](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-TimberLodge.jpg) · [Quarry](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-StoneYard.jpg) · [Farm](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Farm.jpg) · [Bakery](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Bakery.jpg) · [Windmill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Milling.jpg) · [Cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FinishedCottage.png). See [building checks and remaining review](openspec/changes/model-nordic-buildings/tasks.md). Older captures below include the illustrated workshops.

**3D clearing** · [Marta, the hall and three firs](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/HallGrove.png) · [Felling a fir](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FirWork.png) · [Proof and depth checks](openspec/changes/model-hall-and-firs/tasks.md). Switch to Runa and zoom out slightly to see the grove in front of the hall. The [eight residents](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PaintedFolk.png), hall, managed firs and bridge use 3D geometry. Workshops still use illustrated surfaces. See the [camera checks](openspec/changes/rotate-village/tasks.md) and [first harvest trial](openspec/changes/try-resident-harvest/tasks.md).

**[Meet the valley](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ValleyCast.jpg)** · This early lineup shows the original designs. Each new valley draws from 64 neighbours, with four unique designs and twelve templates with five variations each. Liv is the default mayor. [Rebuild the models and check the lineup](openspec/changes/shape-cozy-cast/tasks.md).

**Earlier adult resident models** · [All eight at one scale](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageCast.jpg) · [Marta in portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentPortrait.png) · [Walking and carrying](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/ResidentHeadings.gif) · [Checks and limitations](openspec/changes/refine-village-detail/tasks.md). These are staged player captures. The menu portraits still use the illustrated sheets.

**Earlier Marta prototype** · [Eight headings with and without timber](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/MartaBearings.gif) · [Prototype checks](openspec/changes/archive/2026-12-21-model-marta/tasks.md). These are staged close-ups from the Mac player. The other seven residents now use the same rig. Earlier captures below show the pre-trial baseline.

[Cottage foundation](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Foundation.png) · [Timber frame](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/TimberFrame.png) · [Enclosure](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Enclosure.png) · [Finished cottage](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/FinishedCottage.png)

[Waterwheel in motion](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Waterwheel.gif) · [Portrait sawmill](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitWheel.png) · [Timber crossing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Crossing.png) · [Walking across the bridge](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/BridgeWalk.png) · [Windmill at work](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Nordic-Milling.jpg) · [Portrait crossing](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBridge.png)

[Village commands](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/VillageCommands.png) · [Workshop inspection](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Workshop.png) · [Personal tools](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Tools.png) · [Settings](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Settings.png)

[Meet the villagers](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Folk.png) · [People menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/People.png) · [Portrait village](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitOpening.png) · [Build menu on a phone](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitBuild.png) · [Planting in portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/PortraitPlanting.png) · [Placement preview](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Preview.png) · [Building and garden scale](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Scale.png)

[Main menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening/Title.png) · [Phone menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening/TitlePhone.png) · [First valley](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Opening.png) · [Build menu](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Build.png) · [Construction](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Construction.png) · [Settlement](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Settlement.png) · [Close view](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Mill.png) · [Constructed road](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Road.png)

Set `VALLEY_WHEEL_FRAMES=1` on a separate Mac player proof run to capture 40 frames of the sawmill at 20 simulation frames per second. The player exits after recording. Omit this option for the full check.

Set `VALLEY_WALK_FRAMES=1` when running the Mac player proof to record 40 consecutive frames of a [morning walk](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/CasualWalk.gif) at 20 simulation frames per second.

The [Mac proof](Assets/Play/Proof/PlayerProof.cs) checks the solid bridge, cottage mesh and windmill motion while a worker mills flour. It verifies that reduced motion stops the sails and waterwheel, and that pausing or suspending the sawmill holds the wheel still. It drives production code with accelerated time and programmatic orders. It checks projection and picking, restores a delivery, checks the bread supply and builds a road. It checks both zoom limits, cancelling dismissal and confirming the return to village work. It also picks every square in one garden parcel, restores the crops and follows a harvest to hall stock. It restores a mayor appointment and checks that all six workshops are completed while another villager remains under personal control. It also collects a seed patch, restores a villager mid-chop, delivers a log and regrows a fir. It exercises both mayor handoffs and restores equipment and a mining swing before smelting and upgrading. It restores a partial haul and an iron hammer given to a neighbour. It follows the guided harvest, restores the first night and checks seven suppers and four cottages. It checks a visitor halfway through a step, verifies weight transfer with and without cargo, and samples the 3D boots over 32 poses. It checks that a visiting villager stays still when time stops and that the woodland remains free of temporary visitors. It checks the three audio sources, independent muting, distance mix and output signal. The [simulation checks](Tests/Program.cs) also cover different opening orders, supply shortages, road timing, conservation, recovery and a week of foot spacing and building clearance. These checks do not establish human playtime or iPhone performance.

### Art and sound sources

The mine uses the [original prototype C profiles](Assets/World/MineStone.cs) and [curved track, cart and timber shaft](Assets/World/CaveHall.cs). [Rock Face 03](https://polyhaven.com/a/rock_face_03) supplies colour and relief under [CC0](https://polyhaven.com/license). The [mine shader](Assets/World/Resources/Cave.shader) projects the same texture scale across walls and ledges. See [model review](art-direction.md#model-fidelity).

To reproduce the textures, take the 2K JPG Diffuse and Displacement entries from the [Poly Haven file listing](https://api.polyhaven.com/files/rock_face_03). Save them unchanged in `Assets/World/Resources` as `MineRock.jpg` and `MineRelief.jpg`, retaining their import settings. The published MD5 values are `657add9e8a8dffaeed19bdfc58078b59` and `e7629af66fe9420fe3e73b937f3eba40` respectively.

The web loader uses the original [portrait](Assets/Editor/Dusk.jpg) and [wide](Assets/Editor/DuskWide.jpg) night paintings. Runa’s lantern casts a warm, flickering glow. Fireflies drift over the riverbanks beneath the aurora. Reduced motion keeps the glow steady, stills the sky and hides the moving lights. Runa wears her red mantle on the same bridge in daylight on the [portrait](Assets/Resources/Morning.jpg) and [wide](Assets/Resources/MorningWide.jpg) menus. The [toolbar icons](Assets/Resources/Toolbar.png) are original game art. Controls use [Lato Medium](https://github.com/google/fonts/tree/ba5b6e57f9ba58c967fbe54dafb5eaa12fcc77c9/ofl/lato) with its [SIL Open Font License](Assets/Resources/Lato-OFL.txt). The [illustrated game title](Assets/Resources/LanternTitle.png) appears in daylight with a flickering lantern. Reduce motion keeps its light steady. The night sky stays clear of lettering. Interface headings use TypeTogether’s [Bree Serif](https://github.com/google/fonts/tree/main/ofl/breeserif), distributed with its [SIL Open Font License](Assets/Resources/BreeSerif-OFL.txt). The score, woodland and river loops are included in the game. Regenerate the [original recordings](Tools/score.py) with `uv run Tools/score.py` from the repository root.

## Scope and history

Four authored valleys, Runa and eight starting villagers, six workshop types, cottages and shared meals. Villagers learn trades and may leave. The valley has [four seasons](#seasons-and-winter-stores). Population growth is still to come. Each of the [eight villagers](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Folk.png) has a distinct illustrated outfit and a matching [portrait](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/People.png). Cargo uses the same illustrated goods as the inventory. One [delegated expedition](#paths-beyond-the-bridge) can travel at a time. Explore the peaceful [gem mine](#the-gem-mine). Parties remain deferred. The previous implementation remains in [the earlier revision](https://github.com/mortenbroesby/beyond-the-hills/tree/3dc60ee). Roads are permanent. The [manual](game-design.md) separates the longer-term design from the [current game](game-design.md#implementation-index). See [art direction](art-direction.md) and [agent instructions](AGENTS.md).

The former Godot game is preserved on [archive/godot-main](https://github.com/mortenbroesby/beyond-the-hills/tree/archive/godot-main). The later crew checkpoint is on [archive/godot-crew](https://github.com/mortenbroesby/beyond-the-hills/tree/archive/godot-crew). Old saves are incompatible.

### Browser verification

Serve the numbered Web export on loopback port 8819. With the same Chrome and Playwright Core setup as the Web replay, run `node Tools/opening-web.cjs`. It holds back game data to check the animated opening, enters a village from the ready menu, reloads and requests a different start. Check the resulting save confirmation in `Builds/OpeningEvidence`. Run `node Tools/recover-web.cjs` to exercise interrupted and stalled loads against the source template.

The Web player loads Runa’s full colour and relief maps through Unity Addressables on first world entry. The `Resident detail` group packs both together. The `.residentmap` files in `Assets/ResidentMaps` point by filename to PNG originals in `Assets/Resources`. Edit the originals once. The importer keeps their original compressed bytes for linear decoding. All three views share the same shader textures. If the bundle fails the small Web copies stay in use. Native builds still import the originals.

Use the WebGL target with `ValleyBuild.Web` or `ValleyBuild.ProfileWeb` so Unity builds the catalog and records the active bundles before packaging. The packager fingerprints the catalog, settings and active bundles as one tree. Workbox reuses it until the tree changes. Keep this group out of the standalone illustration list.

For standalone illustrations the Web exporter discovers top-level PNG and JPG images in `Assets/Resources` with a WebGL size override of 512 pixels or less. Use `Illustration` to replace a preview when full detail arrives. Check pixel coordinates, UVs and model dependencies before opting in. Native imports stay unchanged. The PR replay job compares resource source sizes with the base commit and flags images of at least 1 MB for review. PR jobs have no Unity license. The trusted build estimates startup using gzip level 6 for the four Unity files, HTML and worker plus the larger opening background, illustrated title, opening music, icon and manifest. Packaging temporarily stops above 200,000,000 bytes. Reassess the ceiling after asset consolidation. Images fetched on demand are separate.

On secure origins a locally bundled [Workbox Cache First strategy](https://developer.chrome.com/docs/workbox/modules/workbox-strategies) reuses identical Unity files, backgrounds and illustrations across visits. Only requested assets enter the cache. An uncontrolled page waits up to 1.2 seconds for worker control while the menu stays usable. Packaging gives each file a content-specific path. A new worker removes superseded entries in its own cache. Navigation, version checks and checkpoints stay outside this cache. Browsers can deny storage or evict entries. The game still loads from the network and needs a connection to open. For local packaging, first run `(cd Tools/WebCache && npm ci --ignore-scripts && npm run build)`. The cloud build, replay and Mac installer do this automatically. Run `python3 Tools/test-web-assets.py --browser` with the replay job’s Playwright dependency for repeat visits, changed art and eviction. Refresh the installed Mac release helpers before choosing that fallback publisher.

In ProofMac, launch `-valleyScenario dock` and `role-tab` with `VALLEY_PHONE_INSETS=1` to simulate 47 pixels above and 34 below at 390 × 844, or 47 on both sides and 21 below at 844 × 390. Compare the [rounded docks](captures/PhoneFooters) without the variable too. Desktop browsers keep mouse and keyboard controls, even in a narrow window. For mobile browser testing emulate the device and its touch input together.

On an iPhone, fully close the Home Screen app. Enable portrait rotation lock and launch from the icon. Check the bottom edge of the loader, title and playable valley before rotating. The picture should reach behind the Home indicator, with text and controls inside the safe area. Recheck after returning from another app. A full-size canvas can still be clipped by a short page, so check the visible pixels on the device. See the [iPhone viewport measurements](https://livingsparks10.github.io/ios-pwa-status-bar-gap/) behind the installed app’s root sizing. Unlock rotation. Rotate with the menu open. Check that the troll, pause button, thumbstick and Settings remain visible and respond to taps. At 390 × 844 in portrait, use Decorate to preview and move one stone before confirming. Select a villager, steer with the boot, tap to walk and plant grain. Add flowers and a fence. When the grain turns gold, harvest it and check that the hall receives it. Pinch out to the widest view and back. Check that the same villager still walks on command. Tap Village during a delivery. Return by name and check the same load and mayor. Place a workshop, save, reload and rotate. Check the command panel in both orientations. Listen with both layers on, each layer alone and both off.

At 844 × 390 in landscape, use touch to place a woodcutter. Save, return to the title, reload and continue. Check Buildings for the site. Order the five remaining workshops and run at 6×. Check the bread report after four loaves reach the hall. Zoom in and out and lay a road. Check the hall, settlement and the far bank on an iPhone before drawing conclusions about device performance.

## Publishing

Before merging, require [OpenSpec coverage and the simulation suite](.github/workflows/openspec.yml) plus [WebGL replay](.github/workflows/rehearse-web.yml). The three checks run in parallel without Unity credentials. Replay runs the proposed packaging and Chrome tests against a checksum-pinned Valley 39 export. It cannot verify new game visuals. Check candidate rendering separately when changing the player.

The [release queue](.github/workflows/valley.yml) keeps one active main push and the newest waiting push. Intermediate versions can be skipped. The repository variable `VALLEY_PUBLISHER` selects the publisher. Keep only one running. [Cloud publishing took over at Valley 46](https://github.com/mortenbroesby/beyond-the-hills/actions/runs/50651540763).

**Cloud** · When set to `cloud`, the existing push run number identifies the version. The [build](.github/workflows/build-web.yml) uses the pinned Unity WebGL image with the main-only `unity-build` environment. Only licensing steps use its Unity email and password. A confirmed seat return and package integrity checks precede ZIP upload. Only the current main push can start a build. If main advances during export, the finished player can still reach players while the newest push waits. Before release and automatic Pages deployment, verify that the commit remains on main and that no newer release or draft exists. Compare [Pages](https://mortenbroesby.github.io/beyond-the-hills/version.json) and the [game](https://beyond-the-hills.vercel.app/version.json). Manual Build WebGL runs are isolated trials without publication. If seat return fails, check Unity account activations before retrying. Keep the environment restricted to main and review changes to workflows, editor scripts and dependencies.

The [development gallery](art/interface-study/index.html) links to the live game and [queue](https://github.com/mortenbroesby/beyond-the-hills/actions/workflows/valley.yml). It checks the Pages manifest and public push runs every two minutes while visible. A running version can still be building or deploying.

Trusted cloud pushes restore the Unity Library while pulling the pinned editor. This reuses imports, shader data and incremental WebGL files. Each build starts with a fresh project export and disposable editor. Editor, package or settings changes start a new cache series. Cache writes follow successful seat return and packaging. For a cold retry after a suspected bad cache, remove that cache series in Actions before rerunning the current push.

**Switching publishers** · Before enabling cloud, prove the manual trial, finish the chosen final Mac upload and confirm the next cloud commit includes pending changes, stop its agent and move its plist outside LaunchAgents. Set the variable to `cloud` before the next push. Retry only the current main push by rerunning its entire Valley release queue workflow. An older rerun can displace the pending push and then skip itself. This preserves its number. To roll back, set it to `mac`, wait for active cloud jobs to finish and check the last verified release number. Advance the stopped Mac’s `processed` file to that number before reinstalling the agent. For a failed cloud release, rerun the entire push workflow in Mac mode so the queue sees a successful handoff. Avoid retrying old deployments over newer releases.

**Mac fallback** · With the variable absent or set to `mac`, a [Mac LaunchAgent](Tools/release-mac.sh) reads the successful push runs in order every 90 seconds, checks the commit belongs to main, builds the Unity Web player in its own directory, and publishes a versioned ZIP as a [release](https://github.com/mortenbroesby/beyond-the-hills/releases). A [Pages workflow](.github/workflows/pages.yml) publishes the ZIP from the main branch workflow. Check [the live version](https://mortenbroesby.github.io/beyond-the-hills/version.json) against the release. Saves are local to the browser and site address.

The Mac must be awake, signed in to GitHub CLI and licensed for the specified Unity Editor with Web support. After sleep the backup publisher considers only the latest main push and waits for a successful handoff. It checks the current commit again after export. Only trusted contributors should have permission to change main. Unity imports and executes project code under the signed-in Mac user. Pull request branches are excluded. No Unity credentials are copied to GitHub.

Run `Tools/install-releases.sh` on the designated Mac after reviewing changes to the publisher. It installs the publisher, Web packager, main-commit check and Unity batch launcher together. The installed scripts, build log, releases.log, queue state and disposable build workspace live in `~/Library/Application Support/Beyond the Hills/Release`. For failed Pages uploads, rerun the failed workflow in GitHub Actions. Publication waits for the deployed version before moving on. Stop the agent with `launchctl bootout gui/$UID/dk.broesby.beyondthehills.publish` and remove its plist from `~/Library/LaunchAgents` to disable it on login.
