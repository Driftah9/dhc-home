# Building DHC Home

DHC Home is a Space Engineers Programmable Block script (C# 6, PB whitelist, 100,000-character limit).

## Files
- `scripts/DHC_Home.cs`: the full commented source. Edit this one.
- `scripts/DHC_Home_PB.cs`: the minified paste build. Generated, never hand-edited.
- `tools/pb_header.txt`: the short header lines placed at the top of the paste build.

## Compile check
`tools/build.sh` wraps the script in a `Program : MyGridProgram` class and compiles it with Mono's `mcs` against `tools/stubs/Stubs.cs`.
The stubs are a hand-made stand-in for the game's PB API. They catch C# errors, **not** game behaviour.
If you use an API member the stubs lack, add it to the stubs after confirming it exists in the real PB API.

## Paste build
The source is over 100,000 characters, so the paste build is minified with [MDK²](https://github.com/malforge/mdk2) (comments stripped, symbols renamed).
Enums whose names show on screen are kept inside `#region mdk preserve`.
`tools/minify.py` is a simpler comment/indent stripper; its output is over the limit at current size.

## Release checklist
1. Bump the version in the `DHC_Home.cs` header, in the `DHC Home vX.YY` diag line, and in `tools/pb_header.txt`.
2. Run `tools/build.sh`.
3. Regenerate the paste build with MDK² and confirm it is under 100,000 characters.
4. Update both guides if behaviour or settings changed: `docs/DHC_User_Guide.md` and `docs/DHC_User_Guide_Steam.txt` (Steam parts must stay under 8,000 characters each).

## Testing
Compile checks do not prove in-game behaviour. Test on a copy of your save.
