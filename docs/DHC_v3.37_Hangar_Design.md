# DHC Home v3.37 — Hangar & Light-Path Design (DESIGN ONLY, no code yet)

Status (2026-12-26): **base side built** in v3.37 (untested in game): `DHC Hangar`, `DHC Light` memory, route graph (each light/dock links to its 6 nearest lights, clear centreline only), shortest route to node in / node out per dock, ceiling walk per dock, leg width walk, `FORGETLIGHTS`, Diag lines. **Not built:** drones flying routes, hover height, tube widened to drone size, per-leg lock, lanes, drone size reporting, camera scans, corridor speed. The routes are shown on Diag only, so the map can be checked in game first. Every item below is a decision
to check, not a fact about the current script. Game-API claims marked **[verify]** still need a check in game.

## 1. Settings

| Where | Key | Values | Meaning |
|---|---|---|---|
| Base PB | `DHC Hangar=` | `yes` / `no` (default: no) | Enables hangar mode for pads. Forces it off with `no`. |
| Base PB | `DHC Light=` | `node` / `node in` / `node out` / `path` | Tags a light. Matching is case-insensitive and space-tolerant. |

- `node` — two-way entrance node. Recall and launch both use it.
- `node in` — inbound only. Recall routes here; launch never does.
- `node out` — outbound only. Launch routes here; recall never does.
- `path` — a waypoint on the route between a pad and a node.
- Unknown values (e.g. `node entry`) show a warning on Diag. They are not silently ignored.
- A two-way node can be mixed with one-way nodes. Recall uses `in` nodes, launch uses `out` nodes, so each lane stays one-way.

## 2. Base memory

- Node and path positions are stored in the base's saved state, as **grid-local** coordinates. They survive the
  light being deleted, destroyed, or a script recompile.
- Each light is a separate entity, even with identical Custom Data. Five lights 5 blocks apart with the same tag are five lights.
- `RESCAN` re-reads lights. A removed light is kept in memory and flagged "light X missing" on Diag. Destroyed paths
  stay usable. Node memory can be cleared with an explicit command (not yet named).

## 3. Routing

- The base links two lights when the **tube** between them is clear: grid cells along the line, widened to the
  biggest drone in the roster. No maximum link distance.
- Routes come from shortest-path over those links. A dead-end branch is never chosen when a shorter route to a node exists.
- Every turn needs a light at the corner. A straight leg may be any length.
- Lights mark where the drone's **centre** flies, at flight height. Over stairs, place the light above the ramp.
- The base sends each drone its waypoint list with the dock assignment, in grid-local coordinates. The drone converts
  to world space each tick, so a moving mothership works the same way.

## 4. Flight

- **Corridor speed:** legs inside a hangar fly at `DHC LaunchSpeed` (10 m/s), not Creep (0.5 m/s, only the final drop).
  A low corridor speed key may be added later (proposed default 10 m/s).
- **Past the node:** the drone continues at its own Speed/AI settings after a `LaunchClear` distance. `AI Avoid` stays on for that first stretch.
- **Hover height:** pad type sets the clearance over the pad: 1 block (2.5 m) for a platform/landing pad, 2 blocks (5 m) for a vanilla connector. The drone flies in level, stops over the pad, then makes the short drop and locks. Launch lifts the same amount.
- Hover + drone height must fit under the measured ceiling. If not, the pad is flagged on Diag.

## 5. Ceiling and walls (per pad)

Order of checks when `DHC Hangar=yes`:
1. **Grid walk:** step up from each connector with `CubeExists` until a block or the grid edge. If a ceiling is found, use it.
2. **Camera scan** (base camera): a raycast up from the pad gives rock height on asteroid bases. **[verify]** camera raycast range/cost.
3. **No camera, no ceiling:** **low-hangar mode.** Hover clearance only. No vertical manoeuvres. Diag: "pad X: no ceiling found, no camera, low-hangar mode".

Wall width per leg: the base walks left and right of each leg at flight height, sampling the whole leg. The narrowest point sets the leg's width.
A leg with no walls found and no side camera is treated as narrow (one lane).

Stored scan results persist like node memory. A stored ceiling only drops automatically; a higher ceiling needs a manual `RESCAN`.

## 6. Drone size

- The drone reads its own block bounds (`CubeGrid.Min`/`Max`) times block size, in **metres**, not blocks. Small grid = 0.5 m, large grid = 2.5 m.
- It sends its size (largest horizontal dimension used for width checks, and height) with its status message.
- Sizes are stored per drone. Width checks use the real drones in the roster, not a fixed block count.

## 7. Traffic inside hangars

Priority when space allows, in order:
1. **Wide leg (fits both drones):** each drone flies on its own side, like a road. Outbound and inbound pass with no lock. Lane side is fixed by direction, so two drones never pick the same side.
2. **Narrow leg with a measured ceiling that fits two drones:** existing up/down split (senior up, junior down).
3. **Neither:** per-leg direction lock. One drone at a time on the leg. The inbound drone has right of way; the outbound drone waits at the previous light.

Width condition for two drones side by side: `width ≥ drone A width + drone B width + clearance to each wall and between them`.

Two nodes at one entrance with separate lanes: the lanes are one-way, so both directions run at once with no lock.

## 8. Failure handling

| Case | Behaviour |
|---|---|
| Camera destroyed mid-operation | Keep last scan; Diag "scan stale". No scan ever made → low-hangar mode. |
| Ceiling changes after scan | Periodic re-scan + `RESCAN`. Automatic updates only lower the stored ceiling. |
| Two drones on the same two-way leg | Lock held by the base, one owner. Second drone holds at its previous light. |
| Light destroyed on a route | Route kept from memory; Diag "light X missing". |
| Drone drifts beyond `Lateral` off the route | Stops and holds. |
| Asteroid hole, no walls, no camera | Low-hangar mode (step 3 in §5). |

## 9. Not in v3.37

- Free sideways/vertical dodging on a block grid inside hangars. Waiting at a light is safer than improvising.
- Altitude-sensor hybrid routing and traffic-density rules. Not needed for the hangar layouts discussed.
- Base-side camera scan for **launch** on asteroid bases is v3.38.

## 10. Open items to confirm before code

- Light placement: the light marks the drone's **centre** at flight height (agreed; confirm in game with the first test hangar).
- Name of the node-memory clear command.
- Whether `DHC Corridor Speed` is needed, or LaunchSpeed is enough.
- Camera raycast range/cost per scan **[verify]**.
