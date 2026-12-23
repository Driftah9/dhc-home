# DHC Home — full handoff (claude.ai chat → Claude Code)

State as of 2026-12-06, DHC Home **v3.23** (test build 96,112 / 100,000 chars).
Test matrix (Claude Sheet, for PathLab runs): https://claude.ai/artifact/35B7DTZ5oA77x7EzxYHB52

---

## 1. What DHC Home is

One Programmable Block script; its role is set by the PB's Custom Data.

- **Homebase role** (`DHC Homebase=<name>`): station, asteroid base, ship or carrier. Owns the docks,
  the drone roster, orders, status screens.
- **Drone role** (`DHC Homedest=<base|auto>`, `DHC Connect=<dock|auto>`): launches safely (also from
  moving carriers, staggered), hands off to vanilla AI blocks (AI Flight + AI Offensive) to fight,
  flies home around asteroids, docks on its own pad.

Fleet management: auto-join with naming + dock assignment, roster (READY / NOT READY / DAMAGED /
NONFUNCTIONAL / LOST), reserves + promotion, preflight self-check, orders with ack + resend, pad facing
learning, pad classes (Up / Down / Side), drone connector types, MOVE between docks, AI combat setup,
status LCDs (Roster / Diag / Log, auto-fit, scrolling).

Quick setup (current, v3.21+):
1. Base PB: `DHC Homebase=<name>`
2. Each dock connector: `DHC Connect=<name>` or `DHC Connect=All` (base names them `Dock_##` /
   `DHC DockPattern=`)
3. Up: `DHC PadClass=Up` on ONE **standard** connector facing up (needn't be a dock) — or
   `DHC BaseUp=` on the base PB — ships: Remote Control/cockpit top is used.
4. Landing pads: dock a ship on one pad of each pad type **by hand, once**. Until then they show `?`.
5. Drone PB: `DHC Homedest=auto` + `DHC Connect=auto` (or hand-set base name + dock).

All settings are documented in the header comment of `scripts/DHC_Home.cs` and in guide Part 5.

---

## 2. IGC protocol (keep compatible — drones and bases update separately)

- **TAG_HOME `DHC_HOME`** broadcast by base:
  `MyTuple< MyTuple<name, key, MatrixD pbMatrix, Vector3D vel, Vector3D angVel, Vector3D com>,
  Vector3D sphereCenter, double sphereRadius,
  ImmutableArray< MyTuple<string dockName, Vector3D localPos, Vector3D localFwd, Vector3D localUp,
  int status|(conf<<4), MyTuple<double approach, string group>> >,
  MyTuple<double gap, double spacing> >`
  Local = `TransformNormal(world - pb.Translation, Transpose(pbMatrix))`.
  conf: 0 confirmed, 1 guessed (no longer produced since v3.21), 2 unknown (drones hold).
- **TAG_CMD** unicast base→drone: `MyTuple<host, key, target, cmd, long seq>`, resent until ack, 120 s max.
- **TAG_STAT** drone heartbeat:
  `MyTuple< MyTuple<homedest, key, long pbId, name, dock, bool managed>,
  MyTuple<int level, string state, string why, string connectorType>,
  MyTuple<Vector3D pos, double battery, long ackSeq> >`
- **TAG_ASSIGN** unicast base→drone: `MyTuple<host, key, name, dock, defaultsText>`.

Dock frame (base and drone use the same rule): face = connecting side; FaceUp = block Up unless parallel
to face, then block Forward.

---

## 3. Version history (highlights)

| Version | What changed |
|---|---|
| ≤ v2.4 | Original two-script approach; drone docking to vanilla connectors. |
| v3.0 | One script, both roles. Phase 1: auto-join, naming, roster. |
| v3.1–3.6 | Merge-block attach detection + STRIPNAME; camera raycast asteroid spheres; multi-obstacle routing; face learning from docking; learnedConn + RELEARN. |
| v3.7 | Pad-facing confidence; docking on vanilla AND platform pads worked in game; under-asteroid routing. |
| v3.8+ | AI block setup (speed, precision, avoidance, scan, pattern, priority), dampener handling, DHC LaunchAI / DisableAI. |
| v3.1x | Type propagation by SubtypeId, Connect=All, connector types (Up/Down/Side), PadClass stamping, MOVE + relocation, drone defaults section. |
| v3.17 | Compact base PB dock lines. |
| v3.18 | LCD views Roster / Diag / Log, auto-fit, scroll. |
| v3.18.1 | Up recovery ignores unconfirmed pad blocks; combined unknown-pad warning. |
| v3.19 | PadClass=Up "registration marker" with MarkerFace geometric guess. **Wrong in game — see errors.** |
| v3.20 | Words (Up/Down/Side) instead of arrows; docks in natural number order; flipped-pad warning; DHC Symbols removed. |
| v3.21 | **No guessing for landing pads.** Up from a standard connector marker (dock or not) / BaseUp / RC top on ships. Pads need one hand docking per type. `DHC FaceDocked=` replaces `DHC FaceLearned=` (old lines auto-deleted). MarkerFace/GuessFace removed (saved ~1.9k chars). |
| v3.22 | STOP releases everything + repeats 3 s + AI off + reports counts. No pad facing in PB Storage (connector Custom Data is the only record). Diag: name clash, unknown dock name. Gravity thrust check before final approach (1.2x weight). `DHC AutoHome Join=true`. Hint texts fixed. |
| v3.23 | Two homebases with the same name AND key: a bound drone keeps the first one it heard and ignores the second (warning in preflight); an auto drone hearing two of them does not join (message "Two homebases named X - not joining"). Identified by IGC source address. **Untested in game.** Test build 96,112 chars. |

---

## 4. Errors found and how they were fixed

| # | Symptom (in game) | Cause | Fix |
|---|---|---|---|
| 1 | v3.0 drone renamed the welding/printer ship | Drone treated anything mechanically attached as itself | Attach detection: any locked merge block or a homebase PB on the construct (`DHC IgnoreMerge`); `STRIPNAME <name>` arg to undo |
| 2 | Drone crashed into the ice asteroid | No voxel awareness | Camera raycast → asteroid spheres (bounding box half-extents + margin), AvoidAll with 29° steps |
| 3 | Stale learned orientation after swapping the drone's connector | Learned pose not tied to connector | learnedConn (EntityId); legacy data dropped; `RELEARN` arg |
| 4 | Horizontal approach to platform pads | Platform pad's face isn't Forward | Face learning from docking, `DHC Face=`, type propagation (guessing later removed, see 13) |
| 5 | Old behaviour after update | User's base PB still on v3.3 | Process: always paste the new PB build on base AND drones |
| 6 | Drones flew under the asteroid after a new base PB | Blind guess picked Down | Facing stored on connectors; references; UNKNOWN (conf 2) = not used |
| 7 | Retries didn't back out | Stage didn't require reaching staging | Stage must be within 3 m of staging |
| 8 | Oscillation over the pad | Home spheres re-routed while on the approach plane | Skip home spheres when onPlane; longer on-axis shortcut |
| 9 | Diag read empty state during descent | Throttled ticks | Echo lastShown |
| 10 | CS0136 compile error | variable `fm` clash | renamed `fmb` |
| 11 | "Up: set by Dock_1" while Dock_1 facing unknown | Up recovery trusted unconfirmed pads | v3.18.1 skip default-facing pad blocks |
| 12 | Arrows ↑↓↔ showed as ◆ on LCDs | LCD fonts lack arrow glyphs (PB terminal font has them) | v3.20 words Up/Down/Side |
| 13 | **v3.19/3.20: drone approached Dock_1 from underneath and tried to dock on the pad's bottom** | MarkerFace guessed the pad side from geometry; on this platform the base's centre is ABOVE the floor pads (wall + roof), so "away from centre" = down. Up was then derived from the wrong side, all pads copied it, and stamped PadClass lines turned every pad into a marker (spreading the error). | v3.21: no guessing for pads. Standard connector = exact up. One hand docking per pad type. Old `FaceLearned` lines deleted automatically. In game: hand-docked Dock_1 → learned **local Up** (opposite of the guess) → all 18 pads correct. |
| 14 | STOP left gyro override on | Not confirmed (candidates: something re-set it after STOP, gyro not in list, AI block) | v3.22 defensive STOP (see v3.22). **Needs in-game confirmation.** |
| 15 | After DHC Reset, pads still "learned" | (a) drones docked on Dock_1/2 re-taught the base instantly — correct; (b) PB Storage also held a facing dictionary | v3.22: dictionary removed; connector Custom Data is the only record |
| 16 | Log: "Drone-01 joined (hand-set Docking_8)" for X-Drone | First heartbeat carried copied Custom Data (DHC Name=Drone-01, typo dock); log only records first join | v3.22 Diag flags duplicate names and unknown dock names |
| 17 | 50 m approach wrong for ceiling/wall pads under an overhang | Fixed approach distance | Workaround `DHC Approach=20` on Dock_7–18; real fix = auto approach length (roadmap #1) |

---

## 5. In-game test status

**Passed in game**
- Launch from platform pad (straight up); asteroid routing from under/behind the rock; 2.4 km return.
- Docking on vanilla connector and on platform pads (v3.7.x); auto-join + naming.
- v3.21: `DHC PadClass=Up` on a spare standard connector → "Up: set by Connector".
- v3.21: hand docking on Dock_1 → all 18 pads learned (floor Up, ceiling Down, wall Side; pad type
  `LargeBlockStructural_PlatformConnector`, connecting side = block-local Up).
- DHC Reset + re-enable: base re-learned from docked drones; classes recomputed and correct.
- **Drone-02 (auto) docked by itself on floor pad Dock_2** (first correct landing-pad approach after the fix).
- **X-Drone (hand-set `DHC Connect=Dock_8`, belly connector `DHC Connector Type=Up`) docked by itself on a
  CEILING pad after HOME** — i.e. flipped and came up from below.

**Not yet confirmed in game**
- Everything new in v3.22 (STOP fix, AutoHome Join, gravity thrust check, Diag clash/unknown-dock).
- Wall pad (Side) docking; several drones launching/recalling together onto neighbouring pads.
- AI setup details (v3.8+), MOVE / relocation, connector-type auto matching on Down/Side pads.
- DHC PathLab (built, compiles, cleanup simulated only).

**User's test base "drone_platform"** (asteroid, 0 g): 6 floor pads Dock_1–6, 6 ceiling pads Dock_7–12
under a 13-block solid roof + 13 blocks of pads, 6 wall pads Dock_13–18 on an 18-block (45 m) wall.
Up marker: spare standard connector "Connector". Drones: Drone-01 (Dock_1), Drone-02 (Dock_2), X-Drone (Dock_8).
Base drone defaults: LaunchAI, DisableAI, Speed 95, Creep 0.5, AlignDist 50, Lateral 0.5, LaunchClear 30,
LaunchSpeed 10, Leash 5000, AutoHome Damage 40, AutoHome Battery 20, Combat true.

---

## 6. Design decisions (and why)

- **Up comes from something the game reports exactly**: `DHC BaseUp=` → standard connector with
  `DHC PadClass=Up/Down` → a confirmed pad with PadClass → (ships) Remote Control/cockpit top, assumed →
  artificial gravity, assumed → PB up, assumed. Nothing guessed is shown as certain.
- **Landing pads need one hand docking per block type** until Keen exposes the pad's connecting side.
  One docking teaches all pads of that SubtypeId (floor/ceiling/wall).
- **Hand-set drones dock anywhere they're sent** ("in space down is relative"): a belly drone on a
  ceiling pad docks upside down — no warning. Only gravity matters → thrust check before final approach.
- **Auto drones are matched by connector type** (belly→Up pads, roof→Down, else Side). Connector SIZE
  matching was dropped: players who mix sizes find out; same-size small-grid setups work.
- **Drones don't fly on their own after joining** unless `DHC AutoHome Join=true` (protects a drone a
  player is flying/building).
- Release is one script; test tools are separate PBs.

---

## 7. Roadmap (agreed order)

1. **Auto approach length** (~400–500 chars, fits now): per pad, walk own-grid cells along the facing,
   approach = open distance − margin, capped at `DHC Approach`; warn if < drone size + margin. Fixes the
   ceiling/wall pads on drone_platform.
2. **Minifier on the user's PC** (MDK² by malforge). Required before anything below.
3. **Holding pattern / traffic** (est. 2–3k chars):
   - Base grants landing clearance; conflicts judged on **paths** (staging → pad), not pad distance —
     on drone_platform the wall-pad staging sits under the ceiling pads' columns.
   - Hold points: default outside the base edge (distances from the hull/bounding sphere, not centre);
     `DHC Hold=GPS:...` (static, converted once to base frame), `DHC Hold=Behind 200 / Above 100 / Left 500`
     (relative to RC/cockpit axes; "behind" = behind direction of travel when moving), `DHC Hold=Orbit 300`.
   - Queue by arrival; damaged / low battery first; clearance timeout 30–45 s so a stuck drone can't block.
   - Launch also waits for a conflicting landing.
   - Fallback: no answer from base → land after a short wait.
4. **Layout measuring + auto naming by class/position** (own-grid cell scans; Layout lines in Diag).
5. **Hangar / tunnel paths** — via DHC PathLab first, then port:
   - `EXIT` run: player flies out (remote), drone records crumbs in base frame; one forward camera's
     45° ray fan measures walls/ceiling/floor; floor known from the up marker (fly 1–3 m over it);
     cleanup = centre between walls, Douglas–Peucker straightening, kink removal, segments with
     width/height/one-way; GPS output to check in game; replay later; auto-crawl last.
   - Lanes narrower than ~2 drone widths = one drone at a time (lock + queue, APck style).
   - Own-grid path search finds openings automatically; voxel (stone/ice) only via camera →
     first flight learns, recorded path is the fallback.
   - Fleet-shared obstacle memory (drones report rocks, base rebroadcasts).
   - Planets: optionally hand transit to AI Flight with collision avoidance.
6. **Overflow**: reserves park at hold slots; `DHC Connect=Charging` connectors used in rotation.
7. Later / ideas: Hit-and-Run weapon list (SetSelectedWeapons), `DHC AI Circle` (CircleDistance),
   push defaults to existing fleet, connector compatibility learned from real dockings, DHC Entry
   waypoints, printed-drone duplicate-name auto-rename (Diag detection exists).

---

## 8. Research notes (from the chat)

- **APck (cheerkin)**: carrier holds a docking lock + queue; `cancel-current-route` releases it; hangar
  paths are hand-placed nodes/entries; a damaged drone can block the queue (→ we use timeouts).
- **SCAM**: `echelon-offset` (lane spacing > drone height), `getAbove-altitude` for walls; dispatcher
  issues one lock at a time.
- **Spug's Auto-Docking**: recorded waypoints + "hangar height" variable; flies straight to connector
  and hits things otherwise; ceiling-connector docking slams into the floor.
- **Rdav Fleet Command**: launch distance from hangar, not ship centre → fewer launch collisions.
  **Rdav AI miner** (user shared source): learns dock route from a manual docking; drops overrides when a
  cockpit is under control; Storage guarded by grid EntityId (blueprint copies).
- **GMDS**: sequential undock delay; undock timeout so one drone can't block others.
- **Vanilla AI Recorder**: follows recorded path exactly with collision avoidance off. (Whether a PB can
  read its waypoints is unconfirmed — PathLab records its own crumbs instead.)
- Camera raycast charge ~2,000 m/s per camera (forum figure); sensors detecting voxels cause lag.
- Gravity generator: mounted side = down.

---

## 9. Test tools

- **DHC Reset** — spare PB on base, arg `RESET`: every connector with `DHC Connect=` is cut to that line.
  Connectors without it (up marker) untouched. Docked drones re-teach their pads within seconds.
- **DHC Diag v1.2** — second PB on a drone; logs into its own Custom Data, reads the main PB's DetailedInfo.
- **DHC PathLab v0.1** — second PB on a test drone (turn DHC Home OFF on that drone). Needs LCD `[PL]`,
  forward camera, cockpit/RC. Args `EXIT` (start/stop), `CANCEL`, `CLEAR`, `RESCAN`. Settings `PL Home`,
  `PL Key`, `PL Step=2`, `PL Range=60`, `PL Tol=1`, `PL ExitMargin=30`, `PL Clear=3`, `PL MaxSpeed=8`.
  Result in the LCD's Custom Data. Simulated: 5x5-block hall, 20 straight / right 8 / left 6 →
  ~50 m straight, right ~90° ~18 m, left ~90° ~15 m, width 12.1–12.4 (true 12.5). Known weakness:
  a corner sometimes splits into two smaller turns.
- **tools/sims**: Sim/Sim2/Sim3 drive `TransitTarget` via reflection (asteroid routing); SimPL drives
  PathLab's cleanup. Build: `mcs tools/stubs/StubsSim.cs <wrapped script> tools/sims/SimX.cs` then `mono`.

---

## 10. Open items for the next session

1. Confirm v3.22 in game: STOP while homing (overrides stay off?), AutoHome Join, Diag clash/unknown dock.
2. Add `DHC Approach=20` to Dock_7–18 (re-add after each DHC Reset) — or build roadmap #1.
3. Wall-pad docking test (side-connector drone on Dock_13–18).
4. Multi-drone launch/recall test.
5. Set up MDK² minifier, then the holding pattern.
6. Publish: replace `LINK_TO_GUIDE` in the description.
7. **DHC Mining script** (separate PB, not inside DHC Home — DHC Home is at 96k of 100k). Rewrite of the
   Rdav AI Mining Code (`reference`: pasted 2026-12-13): GPS in Custom Data as the target; DHC Home does
   launch/dock via `LAUNCH`/`HOME` and the `[DHC] Launched` / `[DHC] Docked` timers; DHC Mining does the
   bore pattern. Keep: GPS target, row/column bore, "don't leave mid-row", FIN cancel. Drop: own docking
   (`DockingIterator`), sensor-bounding-box size (use camera raycast for the real surface), single gyro /
   single-grid / 15-thruster cap, `SHIP_DRILLS[0]` fullness, `@`-delimited Custom Data and the `Savable_*`
   serializer. Open checks before design: DHC Home `LaunchHold` (gyro/thruster handoff) and whether
   AutoHome Damage/Battery/Leash could start a homing flight from inside a tunnel. Expand later.
8. **Research: ore detector deposit readout.** Can the script read ore deposit locations from an ore
   detector (`GetOres()` / ModAPI), so a target stays visible after the ore is mined out? Check
   `se1-game-code-search` and the PB API before building on it.

---

## 11. Decisions from the claude.ai chat, relayed 2026-12-06 (answers to the 7 handoff questions)

**Decided (owner):**
- **First drone teaches the base.** One flight out (script or person) is learned, cleaned up, stored on the base, shared by every drone. No separate recorder block (minimum stays 2 AI blocks).
- **Layered learning, one output format** (crumbs in base frame -> cleanup: centre between walls, Douglas-Peucker, kink removal, per-segment width/height, one-way/two-way):
  1. Manual `EXIT` run — build FIRST, agreed safe first version.
  2. Auto-crawl with forward camera (45 deg ray fan, stop and look at corners/dead ends) — owner asked for it: PathLab "designed to explore and learn".
  3. Own-grid block search (exact, no cameras) — PROPOSED, owner did not object, NOT explicitly confirmed.
- PathLab is the proving ground for drone-side learning, then ported into DHC Home. Stages: 1 record -> 2 camera measuring -> 3 cleanup+GPS -> 4 replay -> 5 auto-crawl. v0.1 = stages 1-3, never run in game.
- Floor known from the up marker; fly half-height + 1-3 m over it, down ray tracks real floor. One forward camera is enough. Cameras keep verifying learned paths in flight; short ray where lane says open = stop, report, flag segment for relearn.
- **Entry = learned exit path reversed.** One trunk-and-branches route serves every pad (pad joins nearest trunk point). Holding pattern outside the entrance. Lanes < ~2 drone widths = one at a time (lock + queue); launch uses the same lock. Ceiling/upside-down pads: fly hallway upright, flip only at that pad's staging point, never in a narrow hallway. Straight approach stays for open pads with no learned path.
- **Moving carrier:** everything stored/planned in the base frame (DHC_HOME broadcast). Ship hold points relative to RC/cockpit axes; holding = match carrier velocity.

**Not yet true / untested:** nothing tested inside an enclosure (moving or not); launch from a moving carrier unconfirmed in game; PathLab shifts frame by velocity only, NOT spin — fix before a turning carrier. Subgrids (rotors/pistons), other ships in the hangar: not designed. Doors: optional ("a bay may have a door, it may not — think tunnel"); passable-door handling proposed, not built; PathLab test D2 (closed door) pending.

**Open — ask owner, do not settle:** closed-door behaviour (wait? timing? door groups); order of work (owner last said "next setup is the holding pattern???"; chat order = approach length -> MDK2 -> holding pattern -> layout -> hangar paths; Claude suggested paths before traffic); error #14 needs owner's DHC Home PB screen right after STOP + whether override returns after being unticked by hand.
PathLab work costs zero DHC Home chars and is blocked only by in-game runs, not by MDK2.

**Owner clarification (2026-12-06, later):**
- Path learning applies ONLY to enclosed bases (e.g. a base dug into a mountain/asteroid with drones docked inside). Launch from a ship = computed from the ship's frame; launch from a base on open flat ground = rise straight up. Neither needs to learn an exit.
- Doors: not encountered yet — parked, do not design.
- PathLab is new and untested in game because no test environment (tunnel/hangar course) exists yet; only its cleanup maths was simulated offline. Building that test course is the blocker.

## 12. Open list reconciled (2026-12-06, after owner answers)
Decisions still owed by owner: (1) order — holding pattern vs exit/entry paths; (2) where drones wait — default hold point, ships Behind/Above/Orbit; (3) own-grid search confirmed as part of path learning?
Doors: PARKED (owner: not encountered yet). Path learning: only for enclosed/dug-in bases (open pads = rise up, ships = computed).
In-game tests: see docs/TEST_PLAN_v3.23.md (T1-T10). Room: ~3.9k chars left after v3.23 (96,112).

Error #14 (STOP gyro): ON HOLD per owner 2026-12-06 — watch for recurrence; T2 only if it happens again.

## v3.35 (2026-12-22): antenna follows the leash — built, NOT yet tested in game
- Owner spec: base reads `DHC Leash` (from [Drone Defaults]). Base antenna shorter than the leash → raised to leash + 10% while drones are out; back to its normal range once every drone is docked or within 1 km (min(1000, 80% of normal)). Antenna already ≥ leash → left alone.
- One antenna managed: the longest broadcasting one on this construct. State in Storage `A|id|normal|set` so a reload mid-sortie still restores. Hand edit of the slider while raised = new normal range, no re-raise until drones are home.
- Drones not heard since reload are ignored (no position yet). Per-drone leash overrides aren't visible to the base (only the [Drone Defaults] value).
- Margin is 10% (owner example was +50 m): a drone overshoots the leash before it turns back.
- Also in this round: DH→DHC rename had left the Custom Data parser matching `dh` → every `DHC` key read blank (fixed 8d67423).
- Test: base antenna 2200 m, [Drone Defaults] DHC Leash=6000 → ATTACK → base screen "Antenna: 6.6 km for leash 6 km (normal 2.2 km)" once a drone passes 1 km → RECALL → back to 2.2 km after the last drone is within 1 km / docked.
