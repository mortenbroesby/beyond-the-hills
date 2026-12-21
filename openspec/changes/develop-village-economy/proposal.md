## Why

A player sees sixteen loaves and eight residents. Will everyone eat tomorrow? If the bakery was idle, should the village train a miller, move flour closer or leave more grain for bread? Today's stock totals cannot answer that. Even finding the trading post requires knowing which menu to open.

Give players the pleasure of recognising a problem, trying a change and watching people carry it out. A resident coming home from an outing should see what the steward decided and what their own discoveries made possible.

## What Changes

Use the [village economy roadmap](../../village-economy-roadmap.md) for the current delivery order and acceptance checks. The original proposal below groups work by capability.

This is a proposal for staged implementation. Start with **one bread shortage and one useful research choice**. Let a player inspect yesterday, follow a delivery, choose a study or leave it to Liv, and compare the next day. Prove this with the existing farm, windmill, bakery and school before expanding the catalogue.

| Order | Player outcome | Acceptance scenarios |
| --- | --- | --- |
| 1 | Find the trading post, explain a shortage and trace a load | [Economy and navigation](specs/economy-inspection/spec.md) |
| 2 | Turn practice, study and exploration into useful inventions | [Knowledge](specs/applied-knowledge/spec.md) |
| 3 | Change where goods go and what they become | [Production and transport](specs/local-supply/spec.md) |
| 4 | Give Liv a direction and trade the surplus | [Village specialisation](specs/steward-policy/spec.md) |
| 5 | Make different landscapes worth settling | [Geography](specs/regional-industry/spec.md) |
| 6 | Prepare for the first winter and recover in spring | [Seasons](specs/seasonal-provision/spec.md) |
| 7 | Exchange cargo, people and ideas with neighbours | [Regional exchange](specs/valley-exchange/spec.md) |

See the [design and worked example](design.md) and [ordered implementation backlog](tasks.md). An early release can combine the first two milestones. Each later milestone has its own playable stopping point.

## Capabilities

### New Capabilities
- economy-inspection: trace stock changes to the people and places responsible.
- applied-knowledge: choose discoveries that change production.
- local-supply: direct deliveries, storage policies and competing uses.
- steward-policy: explainable autonomy, trading limits and village ambitions.
- regional-industry: land, resources and optional water power.
- seasonal-provision: seasonal preparation and recovery.
- valley-exchange: long-distance trade and knowledge transfer.

## Impact

Extends [manual decisions](../../../game-design.md#contents) 01–03, 05, 07–09, 11–25 and 26–30. Decisions 15–20 connect study, ownership, deliveries, needs, labour and production. Decisions 21–25 guide later landscape and regional work. The [current epic](../../../valley-epic.md) keeps its existing boundaries.

Future work touches the independent simulation, saves, world feedback, controls, player guide and proofs. This proposal changes no game behaviour. It excludes combat, a new art direction, mandatory quests, full fluid simulation and cross-build migrations. Research costs, branch sizes, winter penalties and prices need trials. No existing decision is amended here.

## Milestone three selection · 20 December 2026

The owner selected five buildings. [The five workplaces](design.md#five-workplaces) start with a playable charcoal kiln and blacksmith together. The nursery, carpenter and tavern are planned next. Other buildings suggested earlier remain ideas. The first pair demonstrates work and deliveries at real sites without requiring a redesign of every store.

## Four village trades
Replace the proposed standalone nursery with a forester's lodge. Deliver the carpenter, hauling post, tavern and lodge as the next playable part of milestone three. Defer resin. Preserve the existing seed study, early hauling and the ability to play without these buildings.

## Village overview · 1a

The owner approved a Village overview and clearer reasons to expand. Start with one question. At the next supper, how many people can eat from what is already available? Link directly to the existing bread chain and stores. Keep production history and construction demand for 1b and 1c.

## Village overview · 1b

After checking a meal, compare a week of food and material flows. Let the player distinguish sustainable supply from a store emptied by consumption or filled by trade, and trace the result back to the existing reports.

## 1c · Construction commitments

A shared plank can look free in several previews while builders still need it elsewhere. Show the village's outstanding building costs, the timber safeguard and what another order would leave. Preserve placement, site priority, Runa and all movement rules.

## 2a · Trace a supper delay

A bakery waiting for a delivery, a named baker or storage can look equally empty. Let the player trace a meal through the actual farm, windmill and bakery. Show time spent on work, incoming loads, waiting and deliberate stops before changing orders.

## 2b.i · Check a decision after dawn

The player can change a bakery's orders but an early morning cannot fairly be compared with all of yesterday. Let Village compare the last two closed days at the same site alongside the village supper. Preserve the existing order controls and simulation rules. Timber, stone and fuel follow separately.

## 2b.ii · Trace construction supplies and fuel

A plank shortage could mean empty racks, a booked haul or a busy mill. A kiln needs logs at the hall even when the mill is supplied directly. Connect Projects to the actual woodcutters, sawmills, quarries, charcoal kilns and smiths. Show the difference between no batch requested and a blocked order. Winter heating remains stage 4.
