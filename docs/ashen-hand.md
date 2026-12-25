# The Ashen Hand (content mod)

A shadow order built on [Rivalry Core](https://github.com/Meitou-Modding-Ecosystem/RivalryCore/blob/beta/docs/rivalry-core.md) (`ashen.hand`, needs `rivalry.core` 0.6.7+ and Meitou 0.22.2 or later). Code: `AshenHand/`; tests:
`AshenHand.Tests/`. The name is a working title.

## Lore

- Publicly a cult of a spirit said to sleep under the Ashlands. Its inner circle knows what is buried there: a behemoth, a skeleton war
  machine of the Second Empire, which the order means to wake and turn on the continent.
- The dig needs money, hands and silence, hence its three arms: thieves fund it, takers supply labour (captives sold on, later kept), hunters
  answer anyone who hurts the order.
- It owns no town and holds no relation: neutral to all until crossed. Its hunters set out from the Ashlands. Future steps: the dig as a world
  state, takers who keep their captives; leaders' personalities and recruitment ([roadmap](https://github.com/Meitou-Modding-Ecosystem/RivalryCore/blob/beta/docs/roadmap.md)).

## Rules

| Rule | Fires when | Does |
| --- | --- | --- |
| `ashen.hand.thieves` | a player outpost is calm, the player's net worth (`PlayerReport.Wealth`: cats, gear, stored goods, buildings) ≥ 40000 and the outpost holds ≥ 10000 (the player's cats + goods in its containers + what its people carry, worn gear aside); chance 0.2 a day; once per outpost per 72 h | `rivalry.burgle` with "Thief squads per visit" (2) thief squads, each on its own and together one party: goal 1000 cats each, stealth 40 to 60, martial arts 30 to 50 |
| `ashen.hand.hunters` | the order's grudge against a standing player character ≥ Rivalry Core's `HuntThreshold` (60; a hit on one of its people adds 1, on a downed one 3, a kill 25); no hunter squad of the order out, the last one finished ≥ "Hours between hit squads" (72) ago; once per character per 48 h | `rivalry.pursue` with the hunter squad: melee attack, melee defence, strength and toughness 35 to 55, the order's names, lines and home (see "Hunters") |

The player's cats are not in any container, so an outpost that holds only cats gives thieves nothing to take but pockets.

Both rules pass `evidence` = the ledger, so each squad's leader carries an Ashen Hand Ledger (Rivalry Core's [Evidence](https://github.com/Meitou-Modding-Ecosystem/RivalryCore/blob/beta/docs/rivalry-core.md#evidence)):
a log of days spent watching a mark. Right-clicked in a player character's inventory it puts a bounty on its owner with every lawful faction,
2 × the run's goal and at least 3000 (3000 for both today), so turning the owner in pays where executing them does not.

## Hunters

Every member of a hunter squad is the same Ashen Hand Hunter; its leader takes a name from `AshenHandVoice.LeaderNames` and keeps it in
Rivalry Core's [rival roster](https://github.com/Meitou-Modding-Ecosystem/RivalryCore/blob/beta/docs/rivalry-core.md#rival-leaders) until it dies, is jailed or recruited, so a leader the player beats or leaves for
dead can come back, and speaks of the last fight (`AshenHandVoice.Lines`: original starter lines for each outcome, a predecessor handed to the
law, first words, the distracted and engage lines). Owning no town, the order names its homes in Rivalry Core's `Options.Homes`: the Ashlands
region and Cat-Lon's Exile, the Second Empire exiles' town there ([factions](https://github.com/Meitou-Modding-Ecosystem/RivalryCore/blob/beta/docs/factions.md#bases); **Unknown** whether the region's BIOME_GROUP is
named "Ashlands"). With neither found, the squad's road takes Rivalry Core's fallback (12 h). Handing a leader to the law alive (carried to a lawful cage, or its bounty
claimed) wipes the order's grudges.

## Data file

The records are added at load, in the mod's data phase (`AshenHandMod.EditData`, MeitouClient `docs/modding.md` "Data phase"), from the
loaded game's own records, so nothing copied from the game ships: `AshenHand.mod` is empty and builds without the game. Record ids `<n>-AshenHand.mod`: 1 the faction (default relation 0, no roaming population), 2 the thief and 3 the hunter
(copies of the game's CHARACTER `Dust Bandit`: every field and link but those whose list starts with `dialog`; `faction` the order; the
thief also without `weapons` and `crossbows`), 4 the thief squad (`squad`: thief, 1 to 3) and 5 the hunter squad (hunter, 3 to 5). The squads
have no AI package: Rivalry Core drives them. 6 the ledger: an ITEM copying every field and link of the game's ITEM "Books" (else the first
ITEM by id with "book" in its name; with none, no look, 0.2 kg), with its own name and text, `stackable` 1, `value` 20, no trade item.

They copy the merged data, so another mod's change to the Dust Bandit or the books loaded before the Ashen Hand carries over. A game
without a CHARACTER `Dust Bandit` makes the data phase throw, and the game leaves the mod out for the session. An `AshenHand.mod` from
before 0.3.3 holds the same records generated offline: delete it, and Play deploys the empty one. **Unknown**: whether the copied Dust Bandit carries links besides talk that make it act as a bandit, and how
the game treats a FACTION record with only these two fields (Meitou reads absent fields as its defaults).

## Settings

Mod settings page: Thieves, Hunters (switches), Hours between hit squads (72), Thieves from net worth (40000), Outpost holds at least (10000), Thief squads per visit (1 to 4, 2),
Thief chance per day (0.2), Thieves' place in line (200: the thieves' grudge in Rivalry Core's "Who goes next" score, 0 to 1000; the
order holds no grudge against an outpost, so without it any hit squad for a grudge went first; it is no grudge and sends no hunters).
The rules read the settings object directly at each assessment.

## Installing and trying it

`Kenshi/mods/AshenHand/`: `AshenHand.dll`, `meitou.json`, `AshenHand.mod`; in `mods.cfg` below `RivalryCore`. In play, F10 `Rivalry: fire rule`
with `ashen.hand.thieves` (or `ashen.hand.hunters, <character name>`) starts either at once, whatever the conditions.

## Evidence

**Verified** by `AshenHand.Tests` (synthetic data and worlds, no population system): the entry has a data phase; the built records (copied fields, the thief
disarmed, no talk, squad counts), the file reading back as written, the thieves rule's two thresholds, the hunters rule's grudge.
**Unknown**: everything in play; the data phase against the real game data.

## What's new

Once a world runs, when the mod is newer than the version the player last saw, the shared What's new window (GutenStructure
docs/whats-new.md) lists each release since from `AshenHand/changes.json` (newest first). Its X, Esc or a click outside it closes it and keeps
the version in the hidden setting `SeenVersion`. Each player-facing version bump adds an entry at the top.
