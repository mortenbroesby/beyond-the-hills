## 1. River crafts

- [x] 1.1 Test all four maps, recall, arrival, school gates, queue, pause and recovery.
- [x] 1.2 Implement regional research and explicit choice. Compare timings and delivered goods across matched branches.
- [x] 1.3 Check the Adventure map, Trades, confirmed benefit, day lock and Runa handoff at desktop and phone sizes.
- [x] 1.4 Run simulation, Lab comparisons, OpenSpec and record roadmap evidence.
- [x] 1.5 Verified [review and public desktop and phone layouts](https://github.com/mortenbroesby/beyond-the-hills/pull/173) on v198, 2ae801f.
- [x] 1.6 Confirm a legal crossing suggestion on the expanded Meadow opening and preserve blocked feedback.

## Stage 7a trial

- `dotnet run --project Tests -c Release -- --river-crafts` checks recall, local journey, notes in transit, return, paused and queued study, adoption, next-day change and invalid combinations. For the ordinary run, start Normal seed 7 at 09:00 on each map. Liv plans five days. Take charge, order the suggested bridge, place the school, send Runa with available provisions and study Practice, Handcarts and River crafts. All four reached a choice on day six. Pine reached Slate ridge and the other three reached Whispering grove. On Meadow the nearest legal row replaced the blocked default. No free buildings, food or studies in these four runs.
- The separate matched Meadow trial used a cleared yard and identical supplies. Each workshop's first delivery arrived on tick 117 without the matching trade and 77 with it. Both inputs and batch yields are unchanged. Swapping five ticks into work and restoring left the first batch alone. This is a timing comparison, not a long-term productivity forecast.
- Mac rivercraft, bridgegain and stoneplots passed at 390×844 and 1280×720. The rivercraft player scenario built the school, staged Handcarts and bread, sent Runa from the [map](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverNotes.png), assigned a scholar, restored during study and checked the [choice](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverChoice.png), [day lock](https://github.com/mortenbroesby/beyond-the-hills/blob/7076672b3964814a3e84a055bafcec4b6165750c/captures/Economy/RiverActive.png), save and handoff. Physical phone and owner pacing remain open.
- Full simulation passed 96 groups. Village Lab winter.json with four maps, seeds 7 and 17, Normal mayor 56 days replayed. Those eight runs and eight Hard opening.json runs matched v197 excluding dawn state hashes which changed with save fields. Five Lab tests passed.
- Trial values are 48 seconds of study after Handcarts, one active trade, half processing time and a switch available from the next dawn. Check the incentive with the owner before accepting stage 6 or 7. Regional contracts and a civic project remain separate.
