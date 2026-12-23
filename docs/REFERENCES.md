# DHC Home — Workshop reference index

Subscribed items live on the Windows PC (10.0.0.2, `ssh windows-build`):
`G:\SteamLibrary\steamapps\workshop\content\244850\<WorkshopID>\` (299 items as of 2026-12-06; folders are numeric IDs only).
**Identify an ID by public Steam lookup (owner-approved 2026-12-06), not by reading files:**
`POST https://api.steampowered.com/ISteamRemoteStorage/GetPublishedFileDetails/v1/` (no key; itemcount + publishedfileids[n]).
Query only the specific IDs needed — never dump the whole subscription list.
Reference use only: study how they solved a problem; don't copy code into a release.
Windows temp files go in `%TEMP%` (`C:\Users\Stryder\AppData\Local\Temp`), not the user profile root.

## Subscribed (verified titles)
| Reference | Workshop ID | Notes |
|---|---|---|
| ComeAndSee's Combat Drone Deployment System v0.4 | 3255835980 | DHC Home works hand in hand with this (Action Relay deploy/recall driven by AI Offensive detection). Script.cs only 6.9 KB — read it first |
| [PAM] Path Auto Miner (Keks, original) | 1507646929 | home-finding + docking reference |
| [PAM] Path Auto Miner – Reborn (Panasync) | 3716046052 | v1.0, updated 2026-04-28 |
| [APck] AutoPillock Core 1.0 (cheerkin) | 3158053231 | newest; docking lock + queue |
| [APck] Commander (fleet RTS control) | 2903142046 | fleet command layer |
| AutoPillock – universal flight automaton [SUPERSEDED] | 2900108843 | older APck |
| [SCAM] Simple Concurrent Adaptive Min3r | 2572154209 | echelon-offset, getAbove-altitude |
| SAM's Autopilot Manager v2TC | 2892105352 | |
| GMDS V0.637B (Mining Drone Script) | 3290807667 | sequential undock delay + timeout |
| Rdav's AI Autominer Script | 1356607768 | learns dock route from a manual docking |
| Blueprints (pro100tv): XB-2 Combat Drone 2754241217, XU-2 Mining Drone 2762422844, Basic Dispatcher 2790769342, XU-3 Auto mining drone 2790770110 | | APck/SCAM-based ships |

## Public on Workshop but NOT in the local subscription folder
| Reference | Workshop ID |
|---|---|
| Spug's Easy Auto-Docking 2 | 2146371052 (+ Auto Dock Menu 2192527407; original by Abrasax 3339151390) |
| Rdav's Fleet Command MKII | 1162841676 |
| Whornet ASF (Area superiority drone) | 1693197654 (refit 1697626289) |
| WCCS – Dock (Wicorel) | 883865519 |
Subscribe to read their source, or tell me to skip.

## Not Workshop items
Vanilla AI Flight / Offensive / Recorder (game blocks); MDK² (malforge, NuGet/VS tool).
