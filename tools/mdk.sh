#!/usr/bin/env bash
# Paste build: wrap scripts/DHC_Home.cs into the MDK2 project on windows-build (C:\SE-Dev), build,
# and copy the minified result back to scripts/DHC_Home_PB.cs.
set -euo pipefail
cd "$(dirname "$0")/.."
t=$(mktemp -d); trap 'rm -rf "$t"' EXIT
scp -q windows-build:C:/SE-Dev/Program.cs "$t/old.cs"
python3 -I - "$t" scripts/DHC_Home.cs tools/pb_header.txt <<'PY'
import sys
t,src,hdr=sys.argv[1:]
old=open(t+'/old.cs',encoding='utf-8-sig').read().replace('\r\n','\n')
cls='public partial class Program : MyGridProgram'
open(t+'/Program.cs','w',encoding='utf-8').write(old[:old.index(cls)]+cls+'\n    {\n'+open(src,encoding='utf-8-sig').read().rstrip()+'\n    }\n}\n')
# MDK2 adds the // itself
open(t+'/Instructions.readme','w',encoding='utf-8').write(''.join(l[2:].lstrip(' ') for l in open(hdr,encoding='utf-8') if l.startswith('//')))
PY
scp -q "$t/Program.cs" "$t/Instructions.readme" windows-build:C:/SE-Dev/
ssh windows-build 'cd /d C:\SE-Dev && dotnet build DHC_Home_MDK.csproj -c Release'
scp -q 'windows-build:C:/Users/Stryder/AppData/Roaming/SpaceEngineers/IngameScripts/local/DHC_Home_MDK/script.cs' scripts/DHC_Home_PB.cs
python3 -I -c "print('paste build:', len(open('scripts/DHC_Home_PB.cs',encoding='utf-8-sig').read()), 'chars (limit 100000)')"
