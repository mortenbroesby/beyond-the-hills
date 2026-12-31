# A week, a full village and the last winter supper

After a restart Erik still has Marta’s building post. All 32 neighbours in the full village keep their beds. The six-person winter village runs out of bread on its last night. The same resident misses supper whether you stop halfway or stay in the game.

| Prepared start | Save and close | Reopen and continue |
|---|---|---|
| Eight adults on day 15. Marta gives Erik post 1. | Day 18, eight fed, 26 loaves left | Day 22, seven days recorded, eight fed, 18 loaves. Erik still holds the post. |
| 32 adults, homes and workshops on day 1 | At supper, 32 fed, 18 loaves left | Day 2, the same 32 residents with the same beds, 18 loaves left |
| Six adults on day 42 with 14 logs and 29 loaves | Day 50, six fed, 13 loaves and seven logs left | Day 57, spring begins. Five ate at the last supper. No loaves or logs left. |

## Look at the recovered villages

The pictures show the Generations page after the week, the household directory at full capacity and the first spring morning after winter. The directory shows its first rows. The [comparison records](records.txt) include all residents.

| Window | Mac | Web in Chrome |
|---|---|---|
| 1280×720 | [Erik](mac-1280-week.jpg) · [Homes](mac-1280-crowd.jpg) · [Spring](mac-1280-winter.jpg) | [Erik](web-1280-week.jpg) · [Homes](web-1280-crowd.jpg) · [Spring](web-1280-winter.jpg) |
| 390×844 | [Erik](mac-390-week.jpg) · [Homes](mac-390-crowd.jpg) · [Spring](mac-390-winter.jpg) | [Erik](web-390-week.jpg) · [Homes](web-390-crowd.jpg) · [Spring](web-390-winter.jpg) |
| 844×390 | [Erik](mac-844-week.jpg) · [Homes](mac-844-crowd.jpg) · [Spring](mac-844-winter.jpg) | [Erik](web-844-week.jpg) · [Homes](web-844-crowd.jpg) · [Spring](web-844-winter.jpg) |

## What was compared

Each layout uses four separate player launches. The first writes the week checkpoint. Each subsequent launch reads the previous checkpoint, compares it with a fresh simulation, continues both and compares again. The week and full village launches prepare the next trial before closing. Chrome keeps a temporary user profile between launches within each layout. Mac uses separate trial keys. Neither uses the player’s ordinary slots.

Each trial checks a second save, then rewrites its build identifier and encodes it normally. The older slot must load. When both slots carry a foreign identifier the load must fail. This simulates another build’s identifier in the current format. It tests the build boundary without migrating a save.

Each pair in the records gives the restart and continuation results. The header includes day/tick, diners fed, heating used and required, bread and timber. Resident fields give face number, home index, activity, last meal, builder post, retirement day and inheritance day. Brackets give the outgoing and incoming builders’ names, birth, adulthood, first build, hammer practice and predecessor and successor references. Face references use the face number plus one. Home indices start at zero.

The first two trials use the prepared River Meadow mayor workload with planning switched off and 32 loaves. The week starts with Erik’s birth, adulthood, first job and hammer practice prepared. The handover uses the ordinary retirement rule. See [the full family journey](../Generations/README.md) for Lykke’s earned experience. The last trial uses the no-trade winter with heating on, no garden or forest harvests and three shore fish a day. It checks every supper from day 42 through day 56 before spring. No goods are added after a trial starts.

## Repeat locally

With Unity 6000.3.31f1, build the performance players from the same source. The local browser runner needs Chrome and `playwright-core` available to Node. Keep the Web export on loopback. Run from the repository root.

```sh
dotnet run -c Release --project Tests -- --calendar
# After ValleyBuild.ProfileMac
node Tools/calendar.cjs mac
# After ValleyBuild.ProfileWeb, serve in a separate terminal
python3 -m http.server 8818 --bind 127.0.0.1 --directory Builds/ProfileWeb
node Tools/calendar.cjs web
```

The runner compares the six records across all sizes and both platforms. Local logs and PNGs are under `Builds/Calendar`. Mac build `f681cb3ad5d247e58917f4057f70d254` and Web build `d3a619852eda47e8af0c13e849d98e22` used the same gameplay and profile sources. These are development players with batched simulation and scripted reports. The narrow views use Mac windows and Chrome viewports with touch emulation. Physical phones and production hosting were outside this check.
