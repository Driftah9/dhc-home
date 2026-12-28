#!/usr/bin/env bash
# Build + compile-check for DHC Home (Linux / WSL / Git Bash with mono's mcs installed).
# Usage:  tools/build.sh            -> compile-checks DHC_Home.cs
#         tools/build.sh <file.cs>  -> compile-checks any PB script (PathLab, Diag, Reset ...)
# The stubs are a hand-made stand-in for the game's PB API: they catch C# errors, NOT game behaviour.
# When the MDK2 minifier is set up on Windows, it replaces minify.py (MDK2 also renames symbols
# and saves far more space).
set -e
cd "$(dirname "$0")/.."
wrap() {  # PB scripts are class bodies: wrap them in a Program class for mcs
  { echo "using System; using System.Text; using System.Linq; using System.Collections.Generic; using System.Collections.Immutable;"
    echo "using VRageMath; using VRage; using VRage.Game.ModAPI.Ingame; using Sandbox.ModAPI.Ingame; using Sandbox.ModAPI.Interfaces;"
    echo "public class Program : MyGridProgram {"; cat "$1"; echo; echo "}"; } > "/tmp/P_$(basename "$1")"
  mcs -target:library -nowarn:0162,0168,0219,0414,0649 -out:/tmp/check.dll tools/stubs/Stubs.cs "/tmp/P_$(basename "$1")" \
    && echo "OK   $1  ($(wc -c < "$1") chars)"
}
if [ -n "$1" ]; then wrap "$1"; exit; fi
# Compile check only. The paste build is made with MDK2 (see docs/BUILDING.md); minify.py output is over 100k.
wrap scripts/DHC_Home.cs
echo "Paste build: MDK2, see docs/BUILDING.md. Bump the version in DHC_Home.cs (2 places) and tools/pb_header.txt."
