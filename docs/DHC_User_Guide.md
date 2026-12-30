# DHC Home: User Guide

**Version 3.37** (in-game testing pending)

DHC Home is a Programmable Block script that launches your drones, hands them to the AI to fight, and flies them home to dock on their own pads.

> The Steam-formatted copy of this guide is [`DHC_User_Guide_Steam.txt`](DHC_User_Guide_Steam.txt).

## Contents

1. [How it works](#1-how-it-works)
2. [Quick start](#2-quick-start)
3. [Setting up a homebase](#3-setting-up-a-homebase)
4. [Building a drone](#4-building-a-drone)
5. [Running the fleet](#5-running-the-fleet)
6. [Status screens](#6-status-screens)
7. [Settings reference](#7-settings-reference)
8. [Troubleshooting](#8-troubleshooting)

---

## 1. How it works

There is **one script**. What it does depends on the Programmable Block's (PB) Custom Data:

| Role | What it is | What it does |
|---|---|---|
| **Homebase** | Ship, carrier or station drones return to | Broadcasts its position and docks, keeps the drone roster, gives orders |
| **Drone** | Ship that launches from a dock | Launches, hands over to the AI to fight, flies home and docks |

The same script goes on both. One PB can even be both (a carrier that is also a drone of a bigger mothership).

### The life of a drone

1. **Docked**: AI blocks off, batteries charging.
2. **Launch** (`ATTACK`): unlocks, backs straight out along the dock axis while matching the carrier's motion, then switches on the AI blocks.
3. **Fight**: the AI Flight and AI Offensive blocks fly and shoot. DHC Home only watches battery, damage and distance.
4. **Home** (`RECALL`): AI off, flies nose-first home, moves out in front of its pad, lines up, comes straight in and locks.

### Words used in this guide

| Term | Meaning |
|---|---|
| **Dock / pad** | A connector on the homebase with `DHC Connect=` in its Custom Data |
| **Facing** | Which side of a connector ships lock onto. Vanilla connectors: the front. Modded or landing-pad connectors: often the top (DHC Home learns it) |
| **Up** | The base's idea of up, used to sort pads into floor (Up), ceiling (Down) and wall (Side) |
| **Staging point** | The spot in front of a pad (50 m by default) where a drone lines up |
| **Auto drone** | A drone with `DHC Connect=auto`: the base names it and gives it a pad |
| **Reserve** | An auto drone with no free pad. It still fights, and takes the first pad that frees up |
| **Roster** | The base's list of its drones and their state |

---

## 2. Quick start

1. **Base PB:** load the script and set Custom Data:
   ```
   DHC Homebase=MyBase
   ```
2. **Each dock connector:**
   ```
   DHC Connect=All
   ```
3. **Each drone PB:** load the script and set Custom Data:
   ```
   DHC Homedest=auto
   DHC Connect=auto
   DHC LaunchAI=true
   ```
4. **Tell it which way is up:** put `DHC PadClass=Up` on one standard connector that faces up.
5. **Landing pads only:** dock a ship on one by hand, once.
6. **Fly:** run `ATTACK` on the base PB to launch, `RECALL` to bring everyone home.

---

## 3. Setting up a homebase

### The PB

```
DHC Homebase=MyBase
```

The name is what drones look for. The base also needs an **antenna**, broadcasting, with enough range.

### Docks

Simple (the base names them Dock-01, Dock-02 and so on):

```
DHC Connect=All
```

Customised:

```
DHC Connect=Dock_1
DHC Approach=50
DHC Group=Alpha
DHC Face=Up
DHC PadClass=Up
```

You normally never write `DHC Face` or `DHC PadClass` yourself. The script learns and writes them.

`DHC Connect=Charging` reserves a connector for charging. It is never given to a drone as its home.

### Which way the pads face

Drones come in from the open side of a pad, so the base has to know which side that is.

- **Vanilla connectors:** known automatically.
- **Landing pads / multi-block connectors:** the game does **not** tell scripts which side connects. **Dock a ship on one by hand, once.** That teaches every pad of the same block type, whether on floor, ceiling or wall. It is saved as `DHC FaceDocked=` on each connector. Until then those pads are not used.
- **Or set it yourself:** `DHC Face=Up` (the block's own side, not the world's).

The base screen shows each dock as **Up** (floor), **Down** (ceiling) or **Side** (wall). A `?` means unconfirmed. Drones are **never sent to an unconfirmed pad**.

### Which way is up

Pick **one**:

1. **Stations (recommended):** put `DHC PadClass=Up` on **one standard connector** facing up. It doesn't have to be a dock.
2. **Ships and carriers:** nothing to do. The top of the Remote Control (or cockpit) is used. Keep it upright.
3. **`DHC BaseUp=Up`** on the base PB: which axis of the PB points up.

The script then stamps every confirmed connector with `DHC PadClass=Up/Down/Side`. This lives on the connectors, so recompiling or replacing the base PB changes nothing.

> **Why not use a landing pad as the up marker?** Any block can be placed upside down, and the game doesn't expose which side of a landing pad connects. Use a standard connector for up, and one hand docking per pad type.

### Drone defaults

Lines under `[Drone Defaults]` are handed to every drone when it joins. Only blanks are filled, so a drone's own settings win.

**A good general setup:**

```
DHC Homebase=Last_stand
DHC NamePattern=Drone-##
[Drone Defaults]
DHC LaunchAI=true
DHC DisableAI=true
DHC Speed=95
DHC Creep=0.5
DHC AlignDist=50
DHC Lateral=0.5
DHC LaunchClear=30
DHC LaunchSpeed=10
DHC Leash=5000
DHC AutoHome Damage=40
DHC AutoHome Battery=20
DHC Combat=true
```

<details>
<summary><b>Every option at once</b></summary>

```
DHC Homebase=Last_stand
DHC Key=MySecret
DHC NamePattern=Viper-##
DHC DockPattern=Bay-##
DHC Lease=600
DHC LaunchGap=3
DHC LaunchSpacing=30
DHC BaseUp=Up
[Drone Defaults]
DHC LaunchAI=true
DHC DisableAI=true
DHC Speed=95
DHC Creep=0.5
DHC AlignDist=50
DHC Lateral=0.5
DHC LaunchClear=30
DHC LaunchSpeed=10
DHC Leash=5000
DHC AutoHome Damage=40
DHC AutoHome Battery=20
DHC Combat=true
DHC AI Setup=true
DHC AI Speed=30
DHC AI Precision=false
DHC AI Avoid=true
DHC AI Scan=5
DHC AI Pattern=Circle
DHC AI Priority=Closest
DHC Rename=true
DHC BlockPattern=<drone> - <block>
DHC Relocate=true
```

</details>

Good to know:

- `DHC Key` is never handed out. If the base has a key, add the same line to every drone PB, or they can't join.
- Defaults reach a drone when it joins. To change drones that already joined, run `PUSH` (fills blanks) or `PUSH FORCE` (overwrites) on the base. Both take an optional target, e.g. `PUSH Dock_4`.

---

## 4. Building a drone

### Blocks

| Block | Notes |
|---|---|
| Programmable Block | Runs DHC Home |
| Remote Control | Its front is the drone's nose. With more than one, add `[DHC]` to the name of the one to use |
| Connector | Vanilla connector (not the small 1x1 for large-grid pads). With more than one, add `[DHC]` to the docking one. Any side of the drone works |
| Antenna | On and broadcasting |
| Thrusters | All 6 directions |
| Gyroscope | At least one |
| Power | Battery, reactor or engine |
| AI Flight (Move) | For combat |
| AI Offensive (Combat) | For combat, plus weapons |
| Camera (recommended) | Facing forward, so the drone can see asteroids |

For an unarmed cargo shuttle, set `DHC Combat=false`.

### Drone PB setup

This is all any drone needs:

```
DHC Homedest=auto
DHC Connect=auto
```

The drone joins the nearest homebase, gets a name, a free pad that fits its connector and the base's drone defaults, then flies to its pad. The script writes what it got back into Custom Data.

<details>
<summary><b>Fully customised drone PB</b></summary>

```
DHC Homedest=Last_stand
DHC Connect=Dock_3
DHC Name=Viper-1
DHC Key=MySecret
DHC Connector Type=Up
DHC LaunchAI=true
DHC DisableAI=true
DHC Speed=95
DHC Creep=0.5
DHC AlignDist=50
DHC Lateral=0.5
DHC LaunchClear=30
DHC LaunchSpeed=10
DHC LaunchGap=3
DHC LaunchSpacing=30
DHC Leash=5000
DHC AutoHome Damage=40
DHC AutoHome Battery=20
DHC Combat=true
DHC AI Setup=true
DHC AI Speed=30
DHC AI Precision=false
DHC AI Avoid=true
DHC AI Scan=5
DHC AI Pattern=Hit
DHC AI Priority=Largest
DHC Rename=true
DHC BlockPattern=<drone> - <block>
DHC Relocate=true
DHC IgnoreMerge=false
```

</details>

- If the pad you asked for is taken, the base gives a free one and logs it.
- With `DHC Name` set, the base manages the drone (roster, defaults, `MOVE`). Without a name (on a hand-set drone) it keeps your own block names, is only listed on the roster, and gets no drone defaults.

### Turning the AI on at launch

Use one of these:

- **`DHC LaunchAI=true`**: the script switches AI Flight and AI Offensive on once clear of the dock.
- **A timer named `[DHC] Launched`** with: AI Flight On, AI Offensive On, AI Flight Activate Behavior, AI Offensive Activate Behavior. Never put a PB `LAUNCH` action on this timer.

AI blocks are switched off on recall and while docked.

### AI combat setup

At launch the script configures the AI blocks (`DHC AI Setup=true`, the default):

| Setting | Default | Effect |
|---|---|---|
| `DHC AI Speed` | 30 | AI Flight speed limit |
| `DHC AI Scan` | 5 | Seconds between target scans |
| `DHC AI Avoid` | true | Collision avoidance |
| `DHC AI Precision` | false | Precision mode |
| `DHC AI Override` | false | Intercept override of collision avoidance, if your block has it |
| `DHC AI Pattern` | blank | Circle, Intercept, Hit and so on. Only changed if set |
| `DHC AI Priority` | blank | Closest, Largest, Smallest. Only changed if set |

### Optional timers

Name a timer to include `[DHC] Launched`, `[DHC] Homing`, `[DHC] Docked` or `[DHC] Failed` and the script triggers it at that moment.

### Preflight

The drone's PB screen shows **PREFLIGHT: READY**, or lists what is missing, damaged or misconfigured. A drone that isn't ready won't launch. A drone that loses thrust, gyros or control in flight reports itself nonfunctional with its GPS, and its pad goes to a reserve.

### Printing drones

A projector-built drone stays quiet while merged to the printer. Release the merge block and it joins within seconds. Save the blueprint with `DHC Homedest=auto` and `DHC Connect=auto` in the PB.

---

## 5. Running the fleet

### Orders

| What | Base PB | Single drone PB |
|---|---|---|
| Launch | `ATTACK` or `ATTACK Drone-03` | `LAUNCH` |
| Come home | `RECALL` or `RECALL Dock_2` | `HOME` |
| Take manual control | | `STOP` |

Orders are repeated to each drone until it confirms (up to 2 minutes). A drone obeys `RECALL` even while fighting.

**Combat Deployment script:** wire Action Relay **channel 35** to run `ATTACK` on the base PB, and **channel 36** to run `RECALL`.

### Launch

Each drone backs out along its pad's axis at 1 m/s, speeds up to clear 30 m (`DHC LaunchClear`), matches the carrier's motion, then hands over to the AI. Docks close together launch in turns (`DHC LaunchGap`). Docks in the same `DHC Group` go together.

### Recall

The drone:

1. Switches its AI off.
2. Flies nose-first home, around the base and any asteroids it has seen.
3. Moves out in front of its pad to the approach distance.
4. Slides onto the pad's axis and turns to its docking attitude.
5. Checks the lane with a camera, comes straight in and locks.

The base prefers a pad that matches the drone's connector. When those are full it offers any pad the drone can hold. In gravity that needs thrust of 1.2x its current weight in that position.

`STOP` releases thrusters and gyros and turns the AI off. A drone given its pad by hand can dock on any pad that fits, even upside down, as long as it has the thrust.

### Automatic return

| Setting | Goes home or acts when |
|---|---|
| `DHC AutoHome Battery=20` | Battery below 20% |
| `DHC AutoHome Damage=40` | 40% of blocks lost |
| `DHC AutoHome Ammo=true` | Out of ammo (needs DHC Ammo) |
| `DHC Leash=5000` | More than 5 km from home |
| `DHC AutoHome Join=true` | Joins while floating free (good for printed drones) |

Related:

- `DHC AmmoGate=true`: **EMPTY** ammo blocks launching. **LOW** still launches.
- `DHC FirstDock=true`: a drone must dock once at a DHC dock before it will launch.
- `DHC Charge=true`: docked batteries Recharge while the dock supplies power, then go back to Auto before undocking.

**The antenna follows the leash.** Drones only hear orders inside the base antenna's range. If the antenna is shorter than the leash in your drone defaults, the base raises it to leash + 10% while drones are out, then puts it back.

### Roster states

| State | Meaning |
|---|---|
| READY | Healthy |
| NOT READY | New or half-built, never passed preflight |
| DAMAGED | Lost something but can still fly home |
| NONFUNCTIONAL | Still talking but can't fly. Pad freed, GPS shown |
| LOST | Silent longer than `DHC Lease` (600 s). Pad and name freed |

Reserves take freed pads automatically, most battery first. A new print takes the lowest free name.

### Drone traffic

On by default (`DHC Peers=false` turns it off). A drone waits for one ahead of it. Two in each other's way split, the senior going up and the junior down. A drone dropping into its dock has right of way.

A drone left holding within 500 m of the base (`DHC Ring`) with its own dock empty is sent home again. If its dock is broken or missing it goes to parking and returns when the dock works.

### Charging rotation (reserves)

Put `DHC Connect=Charging` on one or more spare connectors. The emptiest waiting reserve gets a free charger. When all are taken, the fullest docked drone makes room. The rest wait at the parking point (`DHC Park=Up 200` on the base PB, or a pasted `GPS:`). Keep it inside antenna range.

| Setting (base PB) | Default | Meaning |
|---|---|---|
| `DHC ParkSpacing` | 40 | Meters between parked drones |
| `DHC ChargeLeave` | 50 | Battery % at which a drone may give up its charger |
| `DHC ChargeMin` | 25 | A waiter below this gets a charger even before that |
| `DHC ChargeGap` | 20 | The leaver must have this much more battery than the waiter |
| `DHC ChargeStay` | 60 | Minimum seconds docked before being bumped |

### Moving a drone to another pad

- On the base: `MOVE Drone-03 Dock-07`
- Or change the drone's `DHC Connect=` by hand.

The pad must be free and its facing known. `DHC Relocate=false` keeps a drone where it is.

### Pad types

Each drone writes `DHC Connector Type=` from where its connector sits:

| Connector on | Type | Pads it gets |
|---|---|---|
| Belly | Up | Floor |
| Roof | Down | Ceiling |
| Nose, tail or side | Side | Wall |

Set `Any` to allow every pad.

### Docking by hand

Unlock a docked drone yourself and its dampeners switch on so it doesn't drift.

---

## 6. Status screens

**Base PB screen:** base name, key, motion source, where "up" comes from, one line per dock, roster summary, warnings and the last action.

```
Dock-01  | Connected   | Up    | Pad       | 50 m | Drone-01
Dock-02  | Unconnected | Up    | Pad       | 50 m | group Alpha | Drone-02
Bay-03   | Unconnected | Down? | Pad       | 15 m
Bay-04   | Unconnected | ?     | Pad       | 50 m
Dock-05  | Unconnected | Side  | Connector | 50 m
```

`?` means guessed or unknown. `Pad` is a multi-block landing pad, `Connector` is a vanilla connector.

If it warns that a docking side is against your own hull, set `DHC Face=Up` on that pad as it says.

**LCD views:** on any LCD or cockpit on the base:

```
DHC Display=Roster
```

| View | Shows |
|---|---|
| `Roster` | The fleet: name, dock, state, activity, battery, last heard, GPS for lost drones |
| `Diag` | What's wrong and why, then the full state and the last 5 events |
| `Log` | Full history with times |

Screens size and scroll themselves. `DHC Screen=2` picks a screen on a multi-screen block. `DHC Lines=` forces a line count.

### Hangars and light paths (preview)

`DHC Hangar=yes` on the base PB turns on hangar measuring. `DHC Light=node` (or `node in`, `node out`, `path`) on a block marks a light. Diag then shows the space above each pad and the route in and out.

**Drones do not fly these routes yet.** This is for checking the map in game. Lights are remembered even if destroyed; run `FORGETLIGHTS` to clear them.

---

## 7. Settings reference

All settings are `DHC <name>=<value>` lines in Custom Data. Spaces and capitals in names don't matter. Custom Data is re-read every 5 seconds, so no recompile is needed.

### Base PB

| Setting | Default | What it does |
|---|---|---|
| `DHC Homebase=` | none | Makes this PB a homebase with this name |
| `DHC Key=` | none | Shared secret; drones need the same key |
| `DHC NamePattern=` | Drone-## | Names for auto drones |
| `DHC DockPattern=` | Dock-## | Names for `Connect=All` docks |
| `DHC Lease=` | 600 | Seconds of silence before a drone is LOST |
| `DHC LaunchGap=` | 3 | Seconds between launch turns |
| `DHC LaunchSpacing=` | 30 | Docks closer than drone size + this launch in turns |
| `DHC BaseUp=` | none | Which PB axis is up |
| `DHC Park=` | Up 200 | Where waiting reserves fly |
| `[Drone Defaults]` | | Lines below are given to joining drones |

### Dock connector

| Setting | What it does |
|---|---|
| `DHC Connect=` | Dock name, `All` (auto-named) or `Charging` (reserved) |
| `DHC Approach=` | Staging distance, default 50 m |
| `DHC Group=` | Launch together with docks of the same group |
| `DHC Face=` | Connecting side: Forward, Backward, Up, Down, Left, Right |
| `DHC FaceDocked=` | Written by the script after a docking |
| `DHC PadClass=` | Up, Down or Side; written by the script, edit to reclassify |

### Drone PB

| Setting | Default | What it does |
|---|---|---|
| `DHC Homedest=` | none | Homebase name, or `auto` |
| `DHC Connect=` | none | Dock name, or `auto` |
| `DHC Name=` | none | Drone name (auto drones get one) |
| `DHC Key=` | none | Must match the base's key |
| `DHC Speed=` | 60 | Max speed flying home (m/s) |
| `DHC Creep=` | 0.5 | Final approach speed (m/s) |
| `DHC AlignDist=` | 100 | Distance where it turns to docking attitude |
| `DHC Lateral=` | 0.5 | Max sideways error on final approach (m) |
| `DHC LaunchClear=` | 30 | How far out before the AI takes over (m) |
| `DHC LaunchSpeed=` | 10 | Launch speed (m/s) |
| `DHC LaunchGap=` / `DHC LaunchSpacing=` | base's | Override the base's launch-turn settings |
| `DHC Leash=` | 0 (off) | Auto-home beyond this distance (m) |
| `DHC AutoHome Battery=` | 0 (off) | Auto-home below this battery % |
| `DHC AutoHome Damage=` | 0 (off) | Auto-home after this % of blocks lost |
| `DHC AutoHome Ammo=` | true | Auto-home when out of ammo |
| `DHC AutoHome Join=` | false | Fly to its dock right after joining |
| `DHC AmmoGate=` | true | Don't launch when ammo is EMPTY |
| `DHC FirstDock=` | true | Must dock once before it will launch |
| `DHC Charge=` | true | Recharge batteries while docked |
| `DHC Peers=` | true | Drone-to-drone traffic avoidance |
| `DHC Ring=` | 500 | Base check distance (m) |
| `DHC LaunchAI=` | false | Script turns the AI on after launch |
| `DHC DisableAI=` | true | AI off while homing and docked |
| `DHC Combat=` | true | false = no AI blocks or weapons needed |
| `DHC AI Setup=` | true | Set the AI blocks up at launch |
| `DHC Connector Type=` | auto | Up, Down, Side or Any |
| `DHC Relocate=` | true | Fly to its own pad if parked on another |
| `DHC Rename=` | true | Prefix blocks with the drone's name |
| `DHC BlockPattern=` | `<drone> - <block>` | Block name format |
| `DHC IgnoreMerge=` | false | Don't wait while a merge block is locked |

### Commands

| PB | Commands |
|---|---|
| **Base** | `ATTACK [target]`, `RECALL [target]`, `MOVE <drone> <dock>`, `PUSH [FORCE] [target]`, `RELEASE <drone or dock>`, `FORGET <drone>`, `FORGETLIGHTS`, `RELOAD` |
| **Drone** | `LAUNCH`, `HOME`, `STOP`, `RESCAN`, `RELEARN` (forget the learned docking attitude), `STRIPNAME <name>` (remove a name prefix from all blocks) |

### Block name tags (drone)

`[DHC]` picks the Remote Control or connector to use, or shows status on an LCD. `[DHC:2]` on a cockpit shows status on screen 2.

---

## 8. Troubleshooting

### Read the screens first

- **Drone PB:** preflight result, state, route, distances and last message. After a failed docking it also shows a trace of the last 10 steps.
- **Base:** put `DHC Display=Diag` on an LCD to see every issue with its reason, or `DHC Display=Log` for history.

### Common problems

| You see | Cause / fix |
|---|---|
| Drone comes in sideways and pushes into the platform | Pad facing is wrong. Dock a ship on that pad once, or set `DHC Face=` |
| Dock shows `?` | Landing pad unconfirmed. Dock a ship on one of that type by hand |
| `Up: ... (assumed)` | Put `DHC PadClass=Up` on one standard connector facing up, or set `DHC BaseUp=` |
| AI stays off after launch | No `DHC LaunchAI=true` and no `[DHC] Launched` timer, or the timer lacks the "On" actions |
| Drone fights at 10-15 m/s | AI Flight speed limit. Keep `DHC AI Setup=true` or raise it by hand |
| `Blocked - full thrust but not moving` | Touching a drone, structure or rock. It backs out and retries; check pad spacing |
| `Lane blocked: rock X m along the way` | Asteroid between staging point and pad. Use another pad or clear the rock |
| Never locks, keeps creeping | Something sticks out further than the connector, or a small 1x1 connector on a large pad |
| Printer ship got renamed | Run `STRIPNAME <drone name>` on a PB on the printer |
| Drone keeps getting its old pad back | Use `MOVE`, or the new pad is taken or unknown (see base log) |
| `KEY MISMATCH` | `DHC Key=` differs between base and drone |
| `two drones use this name` | Copied PB or blueprint. Give one a new name |
| `asks for dock '...' - no dock by that name` | Typo in the drone's `DHC Connect=` |
| `not enough thrust to hold this pose` | That pad means hanging sideways or upside down in gravity. Use another pad or add thrust |

### Limits

- Asteroids are avoided as whole spheres, so routes near big ones can be long.
- Asteroids are only known after a camera has seen them. Other ships are not avoided (drone traffic covers fellow drones).
- Enclosed hangars must be open on the side drones slide in from.
- Reserves don't patrol. Waiting ones may only engage with turrets.

### Reporting a problem

Include screenshots of the drone PB screen (right after the problem), the base PB screen and the base Diag view. Say what you expected and what it did.
