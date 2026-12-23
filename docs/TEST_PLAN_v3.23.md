# DHC Home v3.23 — in-game test plan (drone_platform, creative, 0 g asteroid)

Paste v3.23 (`scripts/DHC_Home_PB.cs`) on the base PB AND every drone first (lesson: one-side paste).
Report back: the drone PB screen text (or screenshot) + base Log view for each test. Pass/fail is what you see, not what compiles.

| # | Feature | Do this | Pass looks like |
|---|---|---|---|
| T1 | STOP (v3.22) | Send HOME/RECALL to a drone; while it's homing run the drone PB with argument `STOP` | Screen: "Stopped - full control returned (N gyros, M thrusters released, AI off)". In terminal: gyro Override unticked on all gyros and stays unticked for >3 s; AI blocks off; RC autopilot off; you can fly it by hand |
| T2 | Error #14 cause (ON HOLD — only if it recurs) | If T1 fails: screenshot the drone PB screen right after STOP, untick the gyro override by hand with the PB still running, wait 10 s | Tell me whether the override comes back, and which block re-enabled it (AI block on? RC autopilot on?) |
| T3 | AutoHome Join (v3.22) | Base defaults: add `DHC AutoHome Join=true` under [Drone Defaults]. Spawn/paste a fresh drone (clean PB: `DHC Homedest=auto`, `DHC Connect=auto`) floating free near the base, nobody in its cockpit | ~5 s after joining it flies to its assigned dock by itself: "Auto HOME: joined <base>". Repeat while sitting in its cockpit: it must NOT fly |
| T4 | Gravity thrust check (v3.22) | Needs natural or artificial gravity at a pad (gravity generator near a pad on drone_platform). Use a drone that can't hold a sideways/upside-down pose (e.g. ceiling pad) | Drone stops before final approach: "Dock X: not enough thrust to hold this pose in gravity (n.n x weight)". A pad it CAN hold → docks normally |
| T5 | Diag: duplicate drone name (v3.22) | Give a second drone a PB with copied Custom Data (same `DHC Name=`) | Base Diag view flags the name clash |
| T6 | Diag: unknown dock (v3.22) | Set a hand-set drone to `DHC Connect=Docking_99` (doesn't exist) | Drone preflight: "Dock 'Docking_99' not found on homebase"; base Diag flags the unknown dock name |
| T7 | Same-name bases (v3.23) | Second PB (separate grid) with the SAME `DHC Homebase=` name AND key, near a bound drone; then near a fresh auto drone | Bound drone keeps working with the first base; preflight "Two homebases named 'X' with the same key - ignoring the second". Auto drone: "Two homebases named X - not joining" and does not join |
| T8 | Wall pads | Side-connector drone (`DHC Connector Type=Side`), hand-set to Dock_13..18; `DHC Approach=20` on those pads | Docks on the wall pad, no contact with the roof/floor |
| T9 | Multi-drone | 3 drones on neighbouring pads (e.g. Dock_1-3): ATTACK all, then RECALL all | Launch staggered (LaunchGap), each returns to ITS OWN pad, no collisions. Note any near-misses: that's input for the holding pattern |
| T10 | Moving carrier launch | Only if a test carrier exists: drone docked on a ship flying straight at 10-20 m/s, ATTACK | Drone leaves cleanly with the carrier's velocity, no lurch into the hull |

PathLab tests wait until a test course exists (owner, 2026-12-06).
