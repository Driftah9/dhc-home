# DHC Home — project instructions for Claude Code

Space Engineers in-game script (C# 6, Programmable Block whitelist, 100,000-character limit) for
Driftah's server "Drifts Vanilla Server". Full history, errors, test results and roadmap: **HANDOFF.md**.

## How we work (the user's rules)
- **Discuss before changing.** Propose what you'd change and why, wait for agreement, then build.
  ("lets discuss vs updating each time so we are on the same page then update")
- **Release = DHC Home** + (planned, decided 2026-12-13) a **standalone ammo script** any player can drop on
  any ship to keep it topped up; DHC Home reads its result rather than duplicating it.
  DHC Diag, DHC PathLab and DHC Reset are test tools, never released.
- **Source vs PB build:** the full commented source is the record even when it no longer fits a PB;
  the pasted build is minified (MDK² on the Windows PC once we pass 100k).
- Reference scripts (read-only, for comparing approaches): `../reference/isy/` (Isy's IM 2.9.5),
  `../reference/pam/` (PAM, 1507646929).
- Direct, peer-level technical register. No filler, no unearned praise.
- DHC Home is "concept-based" (ideas from PAM / APck / SAM), not a replacement for them.
- No guessing presented as certainty. If the game can't tell us something, say so and ask the player
  for one clear action (see "standard connector for up / one hand docking per pad type").

## Files
- `scripts/DHC_Home.cs` — full commented source, the record. **Edit this one.**
- `scripts/DHC_Home_PB.cs` — generated test build (comments/indent stripped) the user pastes into the PB.
  Regenerate with `tools/build.sh`. Never hand-edit.
- `scripts/DHC_Diag.cs` v1.2 — flight recorder on a second drone PB (test only).
- `scripts/DHC_PathLab.cs` v0.1 — path-learning test bench (test only, on hold).
- `scripts/DHC_Reset.cs` v1.0 — wipes base connectors to `DHC Connect=<name>` only (test only).
- `docs/DHC_User_Guide.txt` — Steam BBCode guide, 6 parts, each part < 8,000 chars (Steam limit).
- `docs/DHC_Workshop_Description.txt` — Steam BBCode description (~4.8k chars, `LINK_TO_GUIDE` placeholder).
- `archive/` — older full sources (v2.4, v3.0, v3.19, v3.20, v3.21, v3.22) for diffing.
- `tools/` — minify.py, pb_header.txt (4 header lines of the PB build), build.sh, API stubs, simulations.

## Every change
1. Edit `scripts/DHC_Home.cs`. Bump version in the header line AND `sb.AppendLine("DHC Home vX.YY")`,
   and in `tools/pb_header.txt`.
2. `tools/build.sh` compile-checks the source against the stubs. Stubs only prove it compiles; if you use an API
   member the stubs lack, add it to `tools/stubs/Stubs.cs` after confirming it exists in the real PB API
   (malforge.github.io/spaceengineers/pbapi or Keen's docs).
3. `tools/mdk.sh` makes the paste build with MDK² on windows-build (since v3.27, over 100k without it) and copies it
   back to `scripts/DHC_Home_PB.cs`. Raw .cs stays unminified. Enums whose names are shown on screen go inside
   `#region mdk preserve`.
4. Update the guide/description if behaviour or settings change. Keep each guide part < 8,000 chars.
5. Tell the user what to paste, what to expect on screen, and what's untested.

## Game facts we rely on (verified the hard way — don't relearn them)
- A **standard (vanilla) connector's** connecting face = its WorldMatrix.Forward. Exact.
- **Landing pads** (`LargeBlockStructural_PlatformConnector`, vanilla) — the PB API does NOT expose which
  side connects. Known only from a real docking (`-OtherConnector.Forward`) or `DHC Face=`.
- No block has a fixed "up": anything can be placed upside down. Gravity generator's down is its mounted
  side (the only block where orientation has a functional effect).
- LCD fonts have no arrow glyphs (↑↓↔ render as ◆). Use words.
- Connectors only lock to the same size; the small 1x1x1 connector is small-grid only.
- Camera raycast: only inside the camera's cone (RaycastConeLimit), costs range from charge.
