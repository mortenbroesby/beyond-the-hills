## 1. Follow the reward

- [x] 1.1 Test study order, remaining time, interruption and four-map opportunity cost.
- [x] 1.2 Connect Village boards to the existing atlas, study and craft comparison.
- [x] 1.3 Verify both layouts, Runa separation and explicit actions.
- [x] 1.4 Run Lab, replay, simulation and coverage. Record outcomes and update roadmap.
- [x] 1.5 Verify reviewed main and public release. [#187](https://github.com/mortenbroesby/beyond-the-hills/pull/187) shipped in v212.

## Matched river decisions

Run `dotnet run --project Tests -c Release -- --river-crafts`. On Normal seed 7 Liv manages five days. Copy the village on day six at 09:00. The control stays home. The other village commissions a bridge and a school, sends Runa when possible, and staffs Practice, Handcarts and River crafts. Copy at the decision and choose each trade separately.

All twelve branches fed eight at supper. Through day six the controls made no new planks or stone, retained 40 planks and 41 stone and could neither pay for footings nor order an exchange. Both craft branches made two replacement planks, no stone, and could do both at dawn. Pine also brought a stone from Slate ridge. The difference in access is immediate. A full store gives little reason to accelerate cuts.

On day seven pay for identical footings in the two craft branches. Measure time to regain six planks and sixteen stone in stores. Use sixteen because Pine stopped one short of replacing all eighteen stone spent. Times in seconds at 1× rounded up, sampling stock once per simulation second. The first column of times includes construction, walking and study in parallel. The last two compare elapsed time after payment.

| Valley | Time to choice | Six planks, Stonecutters / Millwrights | Sixteen stone, Stonecutters / Millwrights |
| --- | ---: | ---: | ---: |
| Meadow | 137 | 62 / 60 | 90 / 123 |
| Pine | 146 | 58 / 57 | 167 / 196 |
| Crown | 155 | 54 / 51 | 106 / 141 |
| Inlet | 137 | 62 / 60 | 90 / 123 |

The two branches ended day seven with the same net gains on each map. These results depend on the layout, supplies and order size. Further seeds and owner judgement of the reward remain open.

## Verification

- Release Tests passed 103 groups. Eight Normal 56-day Lab starts with replay and eight Hard openings matched v211. Five Lab tests passed.
- Mac ambition, rivercraft, offers and halltrade passed at 390×844 and 1280×720. The prepared Easy [hall board](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverGoal.png) and Offers led to the atlas, Runa returned the notes, and all three [studies](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverRemaining.png) ran at a staffed school. Restored during the third and explicitly chose Millwrights. The separate personal post retained its own controls. Physical phone remains open.
