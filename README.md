# DHC Home: drone carrier & base docking

> ⚠️ **Development phase.** This project is still in active development and changes often. It is not a complete product. Expect rough edges, untested features, and behaviour that shifts between versions. Test on a copy of your save before relying on it.

**DHC = Drone Host Controller.** A Space Engineers Programmable Block script for both ends of a drone fleet. Put it on your carrier or base and on every drone. It launches your drones, hands them to the AI to fight, and brings them home and docks them on their own pads, whether home is a station on an asteroid or a carrier flying at speed.

- **Script:** [`scripts/DHC_Home.cs`](scripts/DHC_Home.cs) (current: v3.37, in-game testing pending)
- **User guide:** [`docs/DHC_User_Guide.md`](docs/DHC_User_Guide.md) ([Steam version](docs/DHC_User_Guide_Steam.txt))
- **Mods required:** none

## What it does

- **Docks on moving ships**: drones track the carrier's position, velocity and rotation and dock while it flies.
- **Docks on static bases**: stations and asteroid bases, including connectors facing up, down or sideways.
- **Safe launch**: drones back straight out along the dock axis before the AI gets control. Several drones launch in a staggered order so they don't collide.
- **Clean approach**: drones get out in front of their pad, line up, then come straight in. No recorded paths, no cameras required for docking.
- **Asteroid avoidance**: with a camera, drones spot asteroids on the way home and route around them, then check the final lane before committing.
- **Fleet management**: new drones join by themselves, get a name and a free pad, and are tracked on a roster: ready, damaged, nonfunctional, lost. Spare drones wait as reserves and take over the pads of lost ones.
- **Pads of any type**: vanilla connectors and multi-block / modded landing-pad connectors. One docking teaches the base which way every pad of that type faces, and it is stored on the connectors themselves.
- **Combat handoff**: sets the AI Flight / AI Offensive blocks up for combat at launch (speed, scan rate, pattern, priority) and switches them off on recall and while docked.
- **Preflight**: every drone checks its own blocks and tells you what is missing or broken.
- **Orders that arrive**: attack / recall orders are repeated until each drone confirms.

## What you need

- **Base or carrier:** a Programmable Block, an antenna, connectors for the drones.
- **Each drone:** Programmable Block, Remote Control, connector, antenna, gyroscope, thrusters in all 6 directions, power. For combat: AI Flight (Move) and AI Offensive (Combat) blocks and weapons. A forward camera is recommended (asteroid avoidance).

## Quickstart (5 minutes)

1. **Base PB**: load the script, Custom Data: `DHC Homebase=MyBase`
2. **Each dock connector**: Custom Data: `DHC Connect=All` (the base names them) or a name of your own, e.g. `DHC Connect=Dock_1`
3. **Each drone PB**: load the script, Custom Data:
   ```
   DHC Homedest=auto
   DHC Connect=auto
   ```
   That's all a drone needs: it finds the base, gets a name and its own dock. Turn its AI on at launch with `DHC LaunchAI=true`, or put it in the base's drone defaults (see below).
4. **Mark up once**: add `DHC PadClass=Up` to **one standard connector** facing up (ships: just keep the Remote Control upright). **Landing pads:** dock a ship on one by hand once, because the game doesn't tell scripts which side of a pad connects.
5. **Fly**: on the **base PB** run `ATTACK` to launch every drone and `RECALL` to bring them all home (add a drone or dock name to target one, e.g. `ATTACK Drone-03`). On a **single drone's PB** the same orders are `LAUNCH` (take flight) and `HOME` (return to base and dock).

### Combat deployment (Action Relay 35 / 36)

DHC Home works with a combat deployment script that drives the drones' AI Offensive / AI Defensive blocks. That script signals over Action Relay: **channel 35 = launch**, **channel 36 = home**. Wire 35 to run `ATTACK` and 36 to run `RECALL` on the base PB (or `LAUNCH` / `HOME` on a drone PB). Orders are repeated to each drone until it confirms.

Check the PB screens: drones show **PREFLIGHT: READY**, the base shows each dock and its facing.

## Example base setup

`DHC NamePattern` sets how drones are named, and the lines under `[Drone Defaults]` are handed to every drone that joins. A fully customised example of every option is in the [user guide](docs/DHC_User_Guide.md).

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

## Guide

The [user guide](docs/DHC_User_Guide.md) covers base and drone setup, all Custom Data settings, commands, status screens, fleet behaviour and troubleshooting.

## Status

In active development and tested on a live server. Core docking (moving carrier, asteroid base, platform pads), launch, asteroid routing and auto-join are tested in game. Newer fleet features (pad types, moving drones between pads, AI setup) are newer and may still get fixes. Please report problems as an issue with a screenshot of the base and drone PB screens (the drone screen includes a trace of its last flight home).

## Repo layout

| Path | What |
|---|---|
| `scripts/` | Source. `DHC_Home.cs` is the full commented source; `DHC_Home_PB.cs` is the minified paste build |
| `docs/` | User guide, Workshop description (Steam BBCode), v3.37 hangar design notes, and [`BUILDING.md`](docs/BUILDING.md) (how it is built) |
| `tools/` | Compile-check script, minifier, PB header, and API stubs |

## Credits

Written for Drifts Vanilla Server. Ideas borrowed (not code) from Path Auto Miner (docking approach), AutoPillock (carrier-relative flight) and SAM (one script, many roles).
